using System.Collections.Generic;
using System.Text;
using InTheGame.Player;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace InTheGame.Editor.Character
{
    /// <summary>
    /// Configura o FBX base do Mixamo como Humanoid, valida o Avatar, gera o AnimatorController
    /// (Idle/Walk com parâmetro Speed) e posiciona o personagem no caminho de terra com
    /// CharacterController, ThirdPersonMotor e ThirdPersonFollowCamera.
    /// </summary>
    public static class VillageCharacterSetup
    {
        private const string CharacterFbxPath = "Assets/Personagem/personagem-base-walking.fbx";
        private const string ControllerPath = "Assets/Personagem/AC_BaseCharacter.controller";
        private const string PlayerObjectName = "Player";
        private const string VisualObjectName = "Visual";
        private const float TargetHeightMeters = 1.75f;
        private const float InitialGlobalScale = 162f;

        private static readonly Vector3 SpawnWorldXZ = new Vector3(-15f, 0f, -24f);
        private static readonly Vector3 LookTargetWorldXZ = new Vector3(-1f, 0f, -2f);

        private static readonly string[] RequiredHumanBones =
        {
            "Hips", "Spine", "Head",
            "LeftUpperLeg", "LeftLowerLeg", "LeftFoot",
            "RightUpperLeg", "RightLowerLeg", "RightFoot",
            "LeftUpperArm", "LeftLowerArm", "LeftHand",
            "RightUpperArm", "RightLowerArm", "RightHand"
        };

        [MenuItem("InTheGame/Character/Setup Base Character In Scene")]
        public static void SetupBaseCharacterMenu()
        {
            Debug.Log(SetupBaseCharacter());
        }

        public static string SetupBaseCharacter()
        {
            var report = new StringBuilder();

            ModelImporter importer = AssetImporter.GetAtPath(CharacterFbxPath) as ModelImporter;
            if (importer == null)
            {
                return $"ERRO: ModelImporter não encontrado em {CharacterFbxPath}.";
            }

            ConfigureHumanoidImporter(importer, InitialGlobalScale);
            importer.SaveAndReimport();

            // Ajusta escala fina para ficar exatamente na faixa humana (~1,75 m).
            float measuredHeight = MeasureFbxHeight(CharacterFbxPath);
            if (measuredHeight > 0.001f && (measuredHeight < 1.70f || measuredHeight > 1.80f))
            {
                float correctedScale = importer.globalScale * (TargetHeightMeters / measuredHeight);
                ConfigureHumanoidImporter(importer, correctedScale);
                importer.SaveAndReimport();
                measuredHeight = MeasureFbxHeight(CharacterFbxPath);
            }

            // Validação obrigatória do Avatar Humanoid.
            Avatar avatar = LoadAvatar(CharacterFbxPath);
            if (avatar == null)
            {
                return "ERRO_AVATAR: nenhum Avatar gerado no FBX após reimportar como Humanoid.";
            }

            if (!avatar.isValid || !avatar.isHuman)
            {
                return $"ERRO_AVATAR: Avatar inválido (isValid={avatar.isValid}, isHuman={avatar.isHuman}).";
            }

            var mappedBones = new HashSet<string>();
            HumanBone[] humanBones = importer.humanDescription.human;
            for (int i = 0; i < humanBones.Length; i++)
            {
                mappedBones.Add(humanBones[i].humanName);
            }

            var missingBones = new List<string>();
            for (int i = 0; i < RequiredHumanBones.Length; i++)
            {
                if (!mappedBones.Contains(RequiredHumanBones[i]))
                {
                    missingBones.Add(RequiredHumanBones[i]);
                }
            }

            if (missingBones.Count > 0)
            {
                return $"ERRO_AVATAR: ossos obrigatórios não mapeados: {string.Join(", ", missingBones)}.";
            }

            AnimationClip walkClip = LoadWalkClip(CharacterFbxPath);
            if (walkClip == null)
            {
                return "ERRO_CLIP: AnimationClip 'Walk' não encontrado no FBX.";
            }

            report.AppendLine($"AVATAR_OK: name='{avatar.name}', isValid={avatar.isValid}, isHuman={avatar.isHuman}, ossosMapeados={humanBones.Length}");
            report.AppendLine($"ESCALA_OK: globalScale={importer.globalScale:F2}, alturaMedida={measuredHeight:F3}m");
            report.AppendLine($"CLIP_OK: name='{walkClip.name}', length={walkClip.length:F2}s, loop={walkClip.isLooping}, humanMotion={walkClip.humanMotion}");

            AnimatorController controller = CreateOrUpdateAnimatorController(walkClip);
            report.AppendLine($"ANIMATOR_OK: {ControllerPath}");

            float footOffsetY = SetupPlayerAndCameraInScene(avatar, controller);
            report.AppendLine($"CENA_OK: Player posicionado em {SpawnWorldXZ} sobre o terreno, visualOffsetY={footOffsetY:F4}");

            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());

            return report.ToString();
        }

        private static void ConfigureHumanoidImporter(ModelImporter importer, float globalScale)
        {
            importer.animationType = ModelImporterAnimationType.Human;
            importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            importer.autoGenerateAvatarMappingIfUnspecified = true;
            importer.globalScale = globalScale;
            importer.importAnimation = true;

            ModelImporterClipAnimation[] defaults = importer.defaultClipAnimations;
            if (defaults != null && defaults.Length > 0)
            {
                ModelImporterClipAnimation clip = defaults[0];
                clip.name = "Walk";
                clip.loopTime = true;
                clip.loopPose = true;
                clip.lockRootRotation = true;
                clip.keepOriginalOrientation = true;
                clip.lockRootHeightY = true;
                clip.keepOriginalPositionY = true;
                clip.heightFromFeet = true;
                clip.lockRootPositionXZ = true;
                clip.keepOriginalPositionXZ = true;
                importer.clipAnimations = new[] { clip };
            }
        }

        private static float MeasureFbxHeight(string assetPath)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
            if (prefab == null)
            {
                return 0f;
            }

            SkinnedMeshRenderer smr = prefab.GetComponentInChildren<SkinnedMeshRenderer>(true);
            if (smr != null)
            {
                return smr.bounds.size.y;
            }

            return 0f;
        }

        private static Avatar LoadAvatar(string assetPath)
        {
            Object[] assets = AssetDatabase.LoadAllAssetsAtPath(assetPath);
            for (int i = 0; i < assets.Length; i++)
            {
                if (assets[i] is Avatar av)
                {
                    return av;
                }
            }
            return null;
        }

        private static AnimationClip LoadWalkClip(string assetPath)
        {
            Object[] assets = AssetDatabase.LoadAllAssetsAtPath(assetPath);
            AnimationClip fallback = null;
            for (int i = 0; i < assets.Length; i++)
            {
                if (assets[i] is AnimationClip clip && !clip.name.StartsWith("__preview__"))
                {
                    if (clip.name == "Walk")
                    {
                        return clip;
                    }
                    fallback = clip;
                }
            }
            return fallback;
        }

        private static AnimatorController CreateOrUpdateAnimatorController(AnimationClip walkClip)
        {
            if (AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath) != null)
            {
                AssetDatabase.DeleteAsset(ControllerPath);
            }

            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
            controller.AddParameter("Speed", AnimatorControllerParameterType.Float);

            AnimatorStateMachine sm = controller.layers[0].stateMachine;

            // Sem clip de Idle separado: usa o primeiro frame do Walk congelado (speed = 0).
            AnimatorState idleState = sm.AddState("Idle");
            idleState.motion = walkClip;
            idleState.speed = 0f;
            idleState.writeDefaultValues = true;

            AnimatorState walkState = sm.AddState("Walk");
            walkState.motion = walkClip;
            walkState.speed = 1f;
            walkState.writeDefaultValues = true;

            sm.defaultState = idleState;

            AnimatorStateTransition toWalk = idleState.AddTransition(walkState);
            toWalk.hasExitTime = false;
            toWalk.duration = 0.15f;
            toWalk.AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");

            AnimatorStateTransition toIdle = walkState.AddTransition(idleState);
            toIdle.hasExitTime = false;
            toIdle.duration = 0.15f;
            toIdle.AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed");

            EditorUtility.SetDirty(controller);
            return controller;
        }

        private static float SetupPlayerAndCameraInScene(Avatar avatar, AnimatorController controller)
        {
            UnityEngine.Terrain terrain = Object.FindAnyObjectByType<UnityEngine.Terrain>();
            float spawnY = terrain != null
                ? terrain.SampleHeight(SpawnWorldXZ) + terrain.transform.position.y
                : 0f;

            Vector3 spawnPos = new Vector3(SpawnWorldXZ.x, spawnY, SpawnWorldXZ.z);
            Vector3 lookDir = LookTargetWorldXZ - SpawnWorldXZ;
            lookDir.y = 0f;
            Quaternion spawnRot = lookDir.sqrMagnitude > 0.0001f
                ? Quaternion.LookRotation(lookDir.normalized, Vector3.up)
                : Quaternion.identity;

            GameObject oldPlayer = GameObject.Find(PlayerObjectName);
            if (oldPlayer != null)
            {
                Object.DestroyImmediate(oldPlayer);
            }

            var player = new GameObject(PlayerObjectName);
            player.transform.position = spawnPos;
            player.transform.rotation = spawnRot;
            player.transform.localScale = Vector3.one;

            var cc = player.AddComponent<CharacterController>();
            cc.height = TargetHeightMeters;
            cc.radius = 0.30f;
            cc.center = new Vector3(0f, TargetHeightMeters * 0.5f, 0f);
            cc.stepOffset = 0.35f;
            cc.slopeLimit = 45f;
            cc.skinWidth = 0.04f;

            GameObject fbxPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(CharacterFbxPath);
            GameObject visual = (GameObject)PrefabUtility.InstantiatePrefab(fbxPrefab, player.transform);
            visual.name = VisualObjectName;
            visual.transform.localPosition = Vector3.zero;
            visual.transform.localRotation = Quaternion.identity;
            visual.transform.localScale = Vector3.one;

            Animator animator = visual.GetComponent<Animator>();
            if (animator == null)
            {
                animator = visual.AddComponent<Animator>();
            }
            animator.avatar = avatar;
            animator.runtimeAnimatorController = controller;
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;

            // Alinha a base dos pés exatamente com o y=0 do Player (chão).
            float visualOffsetY = AlignFeetToLocalZero(player.transform, visual.transform);

            Camera mainCam = Camera.main;
            var motor = player.AddComponent<ThirdPersonMotor>();
            var motorSo = new SerializedObject(motor);
            motorSo.FindProperty("cameraTransform").objectReferenceValue = mainCam != null ? mainCam.transform : null;
            motorSo.FindProperty("animator").objectReferenceValue = animator;
            motorSo.ApplyModifiedPropertiesWithoutUndo();

            if (mainCam != null)
            {
                ThirdPersonFollowCamera followCam = mainCam.GetComponent<ThirdPersonFollowCamera>();
                if (followCam == null)
                {
                    followCam = mainCam.gameObject.AddComponent<ThirdPersonFollowCamera>();
                }
                var camSo = new SerializedObject(followCam);
                camSo.FindProperty("target").objectReferenceValue = player.transform;
                camSo.ApplyModifiedPropertiesWithoutUndo();
                mainCam.fieldOfView = 55f;
                followCam.SnapBehindTarget();
            }

            return visualOffsetY;
        }

        private static float AlignFeetToLocalZero(Transform playerRoot, Transform visualRoot)
        {
            SkinnedMeshRenderer smr = visualRoot.GetComponentInChildren<SkinnedMeshRenderer>(true);
            float lowestLocalY = 0f;

            if (smr != null)
            {
                // Usa os bounds reais da malha no espaço do mundo e converte para o local Y do Player.
                lowestLocalY = smr.bounds.min.y - playerRoot.position.y;
            }

            float offsetY = -lowestLocalY;
            visualRoot.localPosition = new Vector3(0f, offsetY, 0f);
            return offsetY;
        }
    }
}
