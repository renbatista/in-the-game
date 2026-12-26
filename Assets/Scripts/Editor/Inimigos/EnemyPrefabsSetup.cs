using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace InTheGame.EditorTools.Inimigos
{
    /// <summary>
    /// Gera material do atlas, AnimatorControllers (com nomes reais de clipes) e
    /// 4 prefabs de inimigos em Assets/Prefabs/Inimigos/.
    /// </summary>
    public static class EnemyPrefabsSetup
    {
        private const string BaseDir = "Assets/Inimigos";
        private const string PrefabDir = "Assets/Prefabs/Inimigos";
        private const string AtlasPath = "Assets/Inimigos/Atlas_Monsters.png";
        private const string MatPath = "Assets/Inimigos/M_MonstersAtlas.mat";

        private struct EnemySpec
        {
            public string FbxName;
            public string PrefabName;
            public string ControllerName;
            public float TargetHeight;
            public float FloatOffsetY;
            public float CapsuleRadiusFactor;
        }

        private static readonly EnemySpec[] Specs =
        {
            new EnemySpec
            {
                FbxName = "Slime.fbx",
                PrefabName = "PF_Inimigo_Slime.prefab",
                ControllerName = "AC_Slime.controller",
                TargetHeight = 0.85f,
                FloatOffsetY = 0f,
                CapsuleRadiusFactor = 0.48f
            },
            new EnemySpec
            {
                FbxName = "Goblin.fbx",
                PrefabName = "PF_Inimigo_Goblin.prefab",
                ControllerName = "AC_Goblin.controller",
                TargetHeight = 1.35f,
                FloatOffsetY = 0f,
                CapsuleRadiusFactor = 0.30f
            },
            new EnemySpec
            {
                FbxName = "DemonioVoador.fbx",
                PrefabName = "PF_Inimigo_DemonioVoador.prefab",
                ControllerName = "AC_DemonioVoador.controller",
                TargetHeight = 1.50f,
                FloatOffsetY = 1.20f,
                CapsuleRadiusFactor = 0.34f
            },
            new EnemySpec
            {
                FbxName = "Troll.fbx",
                PrefabName = "PF_Chefe_Troll.prefab",
                ControllerName = "AC_Troll.controller",
                TargetHeight = 3.20f,
                FloatOffsetY = 0f,
                CapsuleRadiusFactor = 0.34f
            }
        };

        [MenuItem("InTheGame/Inimigos/Gerar Prefabs dos Inimigos")]
        public static void BuildAll()
        {
            string report = BuildAllInternal();
            Debug.Log(report);
        }

        public static string BuildAllInternal()
        {
            EnsureFolder(PrefabDir);

            Material mat = EnsureAtlasMaterial();
            var log = new System.Text.StringBuilder();
            log.AppendLine("[EnemyPrefabsSetup] Iniciando geração de prefabs...");

            foreach (EnemySpec spec in Specs)
            {
                string fbxPath = $"{BaseDir}/{spec.FbxName}";
                GameObject source = AssetDatabase.LoadAssetAtPath<GameObject>(fbxPath);
                if (source == null)
                {
                    log.AppendLine($"  ERRO: não encontrou {fbxPath}");
                    continue;
                }

                // Garante importação como Generic com animação.
                var importer = AssetImporter.GetAtPath(fbxPath) as ModelImporter;
                if (importer != null && importer.animationType != ModelImporterAnimationType.Generic)
                {
                    importer.animationType = ModelImporterAnimationType.Generic;
                    importer.importAnimation = true;
                    importer.SaveAndReimport();
                    source = AssetDatabase.LoadAssetAtPath<GameObject>(fbxPath);
                }

                // Coleta clipes reais do FBX.
                AnimationClip[] clips = AssetDatabase.LoadAllAssetsAtPath(fbxPath)
                    .OfType<AnimationClip>()
                    .Where(c => !c.name.StartsWith("__preview__", StringComparison.Ordinal))
                    .OrderBy(c => c.name)
                    .ToArray();

                string clipNames = string.Join(", ", clips.Select(c => c.name));
                AnimatorController ac = BuildAnimatorController(
                    $"{BaseDir}/{spec.ControllerName}", clips,
                    out string idleName, out string moveName, out string atkName, out string deathName);

                // Monta prefab com raiz limpa, pivô no chão e escala ajustada para TargetHeight.
                var root = new GameObject(Path.GetFileNameWithoutExtension(spec.PrefabName));
                var model = (GameObject)PrefabUtility.InstantiatePrefab(source);
                model.name = "Model";
                model.transform.SetParent(root.transform, false);
                model.transform.localPosition = Vector3.zero;
                model.transform.localRotation = Quaternion.identity;
                model.transform.localScale = Vector3.one;

                // Aplica material do atlas em todos os renderers.
                Renderer[] renderers = model.GetComponentsInChildren<Renderer>(true);
                foreach (Renderer r in renderers)
                {
                    Material[] mats = new Material[Mathf.Max(1, r.sharedMaterials.Length)];
                    for (int i = 0; i < mats.Length; i++) mats[i] = mat;
                    r.sharedMaterials = mats;
                }

                // Calcula bounds reais do modelo para normalizar a altura e apoiar no chão.
                Bounds bounds = CalculateWorldBounds(renderers);
                float rawHeight = Mathf.Max(0.01f, bounds.size.y);
                float scale = spec.TargetHeight / rawHeight;
                model.transform.localScale = Vector3.one * scale;

                // Recalcula bounds após escalar para posicionar base exatamente em Y = FloatOffsetY.
                Bounds scaledBounds = CalculateWorldBounds(renderers);
                float offsetY = spec.FloatOffsetY - scaledBounds.min.y;
                float offsetX = -scaledBounds.center.x;
                float offsetZ = -scaledBounds.center.z;
                model.transform.localPosition = new Vector3(offsetX, offsetY, offsetZ);

                // Vincula AnimatorController ao Animator do modelo.
                var animator = model.GetComponentInChildren<Animator>(true);
                if (animator == null) animator = model.AddComponent<Animator>();
                animator.runtimeAnimatorController = ac;
                animator.applyRootMotion = false;

                // Colisor simples no objeto raiz.
                var col = root.AddComponent<CapsuleCollider>();
                float finalH = Mathf.Max(0.5f, spec.TargetHeight);
                col.height = finalH;
                col.radius = Mathf.Clamp(finalH * spec.CapsuleRadiusFactor, 0.25f, 1.35f);
                col.center = new Vector3(0f, spec.FloatOffsetY + finalH * 0.5f, 0f);

                string prefabPath = $"{PrefabDir}/{spec.PrefabName}";
                PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
                UnityEngine.Object.DestroyImmediate(root);

                Bounds finalLogBounds = CalculateScaledInfo(scaledBounds, offsetY);
                log.AppendLine($"  OK {spec.PrefabName}: rawH={rawHeight:F2}m scale={scale:F2} finalH={finalLogBounds.size.y:F2}m minY={finalLogBounds.min.y:F2}m | clips=[{clipNames}] | map=(Idle:{idleName}, Move:{moveName}, Attack:{atkName}, Death:{deathName})");
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            return log.ToString();
        }

        private static Bounds CalculateScaledInfo(Bounds scaled, float offsetY)
        {
            return new Bounds(new Vector3(0f, scaled.center.y + offsetY, 0f), scaled.size);
        }

        private static Material EnsureAtlasMaterial()
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(MatPath);
            if (mat == null)
            {
                Shader urpLit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
                mat = new Material(urpLit);
                AssetDatabase.CreateAsset(mat, MatPath);
            }

            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(AtlasPath);
            if (tex != null)
            {
                mat.SetTexture("_BaseMap", tex);
                if (mat.HasProperty("_MainTex")) mat.SetTexture("_MainTex", tex);
            }

            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.25f);
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", Color.white);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static AnimatorController BuildAnimatorController(
            string path, AnimationClip[] clips,
            out string idleName, out string moveName, out string atkName, out string deathName)
        {
            if (AssetDatabase.LoadAssetAtPath<AnimatorController>(path) != null)
                AssetDatabase.DeleteAsset(path);

            AnimatorController ac = AnimatorController.CreateAnimatorControllerAtPath(path);
            ac.AddParameter("Speed", AnimatorControllerParameterType.Float);
            ac.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
            ac.AddParameter("Die", AnimatorControllerParameterType.Trigger);

            AnimationClip idleClip = FindClip(clips, "idle") ?? clips.FirstOrDefault();
            AnimationClip moveClip = FindClip(clips, "walk", "run", "fly", "bounce", "jump", "move") ?? idleClip;
            AnimationClip atkClip = FindClip(clips, "bite", "attack", "punch", "headbutt", "weapon", "hit", "jump") ?? idleClip;
            AnimationClip deathClip = FindClip(clips, "death", "die", "dead") ?? idleClip;

            idleName = idleClip != null ? idleClip.name : "NONE";
            moveName = moveClip != null ? moveClip.name : "NONE";
            atkName = atkClip != null ? atkClip.name : "NONE";
            deathName = deathClip != null ? deathClip.name : "NONE";

            AnimatorStateMachine sm = ac.layers[0].stateMachine;
            AnimatorState sIdle = sm.AddState("Idle");
            sIdle.motion = idleClip;
            sm.defaultState = sIdle;

            AnimatorState sMove = sm.AddState("Move");
            sMove.motion = moveClip;

            AnimatorState sAtk = sm.AddState("Attack");
            sAtk.motion = atkClip;

            AnimatorState sDeath = sm.AddState("Death");
            sDeath.motion = deathClip;

            // Transições Idle <-> Move.
            var tToMove = sIdle.AddTransition(sMove);
            tToMove.hasExitTime = false;
            tToMove.duration = 0.12f;
            tToMove.AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");

            var tToIdle = sMove.AddTransition(sIdle);
            tToIdle.hasExitTime = false;
            tToIdle.duration = 0.12f;
            tToIdle.AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed");

            // Ataque via Trigger.
            var tAtk = sm.AddAnyStateTransition(sAtk);
            tAtk.hasExitTime = false;
            tAtk.duration = 0.08f;
            tAtk.AddCondition(AnimatorConditionMode.If, 0f, "Attack");

            var tAtkOut = sAtk.AddTransition(sIdle);
            tAtkOut.hasExitTime = true;
            tAtkOut.exitTime = 0.90f;
            tAtkOut.duration = 0.12f;

            // Morte via Trigger.
            var tDie = sm.AddAnyStateTransition(sDeath);
            tDie.hasExitTime = false;
            tDie.duration = 0.10f;
            tDie.AddCondition(AnimatorConditionMode.If, 0f, "Die");

            EditorUtility.SetDirty(ac);
            return ac;
        }

        private static AnimationClip FindClip(AnimationClip[] clips, params string[] keywords)
        {
            foreach (string kw in keywords)
            {
                AnimationClip exact = clips.FirstOrDefault(c =>
                    c.name.IndexOf(kw, StringComparison.OrdinalIgnoreCase) >= 0);
                if (exact != null) return exact;
            }
            return null;
        }

        private static Bounds CalculateWorldBounds(Renderer[] renderers)
        {
            if (renderers == null || renderers.Length == 0)
                return new Bounds(Vector3.up * 0.5f, Vector3.one);

            Bounds b = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
                b.Encapsulate(renderers[i].bounds);
            return b;
        }

        private static void EnsureFolder(string assetPath)
        {
            string[] parts = assetPath.Split('/');
            string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                    AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
        }
    }
}
