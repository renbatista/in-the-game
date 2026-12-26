using System.Collections.Generic;
using System.IO;
using System.Text;
using InTheGame.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace InTheGame.Editor.Kits
{
    /// <summary>
    /// Vincula os 3 kits de classe SKINNED (exportados do Blender sobre a Armature
    /// real do ProtagonistaTripo) como SkinnedMeshRenderers remapeados para os ossos
    /// reais do Player, aplica os materiais URP Lit 4K, configura Cloth híbrido na capa,
    /// FloatingProp no grimório, HandGripPose nos dedos e ClassKitSwitcher (1/2/3/0).
    /// </summary>
    public static class ClassKitsSetup
    {
        private const string SkinnedDir = "Assets/Kits/Skinned";
        private const string MeshesOutDir = "Assets/Kits/Skinned/Meshes";
        private const string MaterialsDir = "Assets/Kits/Materials";
        private const string PrefabsOutDir = "Assets/Prefabs/Kits";

        private static readonly Dictionary<string, string> MeshToMaterial = new Dictionary<string, string>
        {
            { "KIT_Mago_Capa", "capa-mago" },
            { "KIT_Mago_Cajado", "cajado" },
            { "KIT_Mago_Grimorio", "grimorio" },
            { "KIT_Guer_OmbreiraEsq", "armadura-guerreiro" },
            { "KIT_Guer_OmbreiraDir", "armadura-guerreiro" },
            { "KIT_Guer_Cintura", "armadura-guerreiro" },
            { "KIT_Guer_BotaEsq", "armadura-guerreiro" },
            { "KIT_Guer_BotaDir", "armadura-guerreiro" },
            { "KIT_Guer_LuvaEsq", "armadura-guerreiro" },
            { "KIT_Guer_LuvaDir", "armadura-guerreiro" },
            { "KIT_Guer_Espada", "espada-guerreiro" },
            { "KIT_Guer_Escudo", "escudo-guerreiro" },
            { "KIT_Arq_Jaqueta", "jaqueta-arqueira" },
            { "KIT_Arq_Mochila", "mochila-arqueiro" },
            { "KIT_Arq_Arco", "arco-arqueiro" }
        };

        [MenuItem("InTheGame/Kits/Setup Skinned Class Kits")]
        public static void SetupMenu()
        {
            Debug.Log(SetupAllKits());
        }

        public static string SetupAllKits()
        {
            EnsureFolder(PrefabsOutDir);
            EnsureFolder(MeshesOutDir);
            var log = new StringBuilder();

            GameObject player = GameObject.Find("Player");
            if (player == null) return "ERRO: Player não encontrado na cena ativa.";

            Transform protag = player.transform.Find("ProtagonistaTripo");
            if (protag == null) return "ERRO: Filho 'ProtagonistaTripo' não encontrado no Player.";

            Animator anim = player.GetComponent<Animator>();
            if (anim == null || anim.avatar == null || !anim.avatar.isHuman)
            {
                return "ERRO: Player sem Animator/Avatar Humanoid válido.";
            }

            // Limpa qualquer montagem anterior (inclusive nos ossos).
            CleanupOldPieces(player);

            // Garante isReadable na capa para o Cloth.
            ConfigureImporter("mago-skinned.fbx", isReadable: true);
            ConfigureImporter("guerreiro-skinned.fbx", isReadable: false);
            ConfigureImporter("arqueiro-skinned.fbx", isReadable: false);

            // Mapa nome -> Transform de TODOS os ossos reais do ProtagonistaTripo.
            var boneMap = new Dictionary<string, Transform>();
            foreach (Transform t in protag.GetComponentsInChildren<Transform>(true))
            {
                if (!boneMap.ContainsKey(t.name))
                {
                    boneMap[t.name] = t;
                }
            }

            // Mapa nome -> bindpose REAL do bodySmr (escala 1.0, Y-up) para corrigir o bindpose 100x do FBX do Blender.
            var bodySmr = protag.Find("tripo_node_604d1d64")?.GetComponent<SkinnedMeshRenderer>()
                          ?? protag.GetComponentInChildren<SkinnedMeshRenderer>(true);
            var bodyBindMap = new Dictionary<string, Matrix4x4>();
            if (bodySmr != null && bodySmr.sharedMesh != null)
            {
                var bBones = bodySmr.bones;
                var bBinds = bodySmr.sharedMesh.bindposes;
                for (int i = 0; i < bBones.Length && i < bBinds.Length; i++)
                {
                    if (bBones[i] != null && !bodyBindMap.ContainsKey(bBones[i].name))
                    {
                        bodyBindMap[bBones[i].name] = bBinds[i];
                    }
                }
            }

            // Cápsulas de colisão nas pernas/quadril para o Cloth da capa.
            var clothCols = BuildClothLegColliders(boneMap);

            var magoList = BindKitFromFbx("mago-skinned.fbx", protag, boneMap, bodyBindMap, log);
            var guerList = BindKitFromFbx("guerreiro-skinned.fbx", protag, boneMap, bodyBindMap, log);
            var arqList = BindKitFromFbx("arqueiro-skinned.fbx", protag, boneMap, bodyBindMap, log);

            // Configura Cloth híbrido na capa do Mago.
            GameObject capaGo = magoList.Find(g => g != null && g.name == "KIT_Mago_Capa");
            if (capaGo != null)
            {
                SetupHybridClothOnSkinnedCape(capaGo, boneMap, clothCols);
                log.AppendLine("Mago: Cloth híbrido ativado na capa skinned.");
            }

            // Configura flutuação suave no grimório (se presente).
            GameObject grimGo = magoList.Find(g => g != null && g.name == "KIT_Mago_Grimorio");
            if (grimGo != null && grimGo.GetComponent<FloatingProp>() == null)
            {
                grimGo.AddComponent<FloatingProp>();
            }

            // Salva um prefab lógico por kit em Assets/Prefabs/Kits/
            SaveKitPrefab($"{PrefabsOutDir}/PF_Kit_Mago.prefab", "PF_Kit_Mago", magoList);
            SaveKitPrefab($"{PrefabsOutDir}/PF_Kit_Guerreiro.prefab", "PF_Kit_Guerreiro", guerList);
            SaveKitPrefab($"{PrefabsOutDir}/PF_Kit_Arqueiro.prefab", "PF_Kit_Arqueiro", arqList);

            // Liga ClassKitSwitcher (teclas 1/2/3/0) e HandGripPose (fechamento dos dedos)
            ClassKitSwitcher switcher = player.GetComponent<ClassKitSwitcher>();
            if (switcher == null) switcher = player.AddComponent<ClassKitSwitcher>();
            switcher.SetReferences(magoList.ToArray(), guerList.ToArray(), arqList.ToArray(), ClassKitSwitcher.KitType.Mago);
            switcher.SetKit(1);

            HandGripPose grip = player.GetComponent<HandGripPose>();
            if (grip == null) grip = player.AddComponent<HandGripPose>();

            EditorSceneManager.MarkSceneDirty(player.scene);
            EditorSceneManager.SaveScene(player.scene);
            AssetDatabase.SaveAssets();

            return $"[ClassKitsSetup] OK | Mago={magoList.Count} | Guer={guerList.Count} | Arq={arqList.Count}\n" + log.ToString();
        }

        private static List<GameObject> BindKitFromFbx(string fbxName, Transform protagRoot, Dictionary<string, Transform> boneMap, Dictionary<string, Matrix4x4> bodyBindMap, StringBuilder log)
        {
            var result = new List<GameObject>();
            string path = $"{SkinnedDir}/{fbxName}";
            GameObject src = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (src == null)
            {
                log.AppendLine($"AVISO: {path} não encontrado.");
                return result;
            }

            var smrs = src.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            foreach (var srcSmr in smrs)
            {
                string pieceName = srcSmr.gameObject.name;
                if (!pieceName.StartsWith("KIT_")) continue;

                var go = new GameObject(pieceName);
                go.transform.SetParent(protagRoot, false);
                // Espaço idêntico ao tripo_node_604d1d64 (localScale=1, rot=0).
                go.transform.localPosition = Vector3.zero;
                go.transform.localRotation = Quaternion.identity;
                go.transform.localScale = Vector3.one;

                // Clona a malha para converter Z-up (Blender) -> Y-up (Unity) e corrigir bindpose 100x -> 1x!
                Mesh mesh = Object.Instantiate(srcSmr.sharedMesh);
                Vector3[] verts = mesh.vertices;
                Vector3[] norms = mesh.normals;
                for (int v = 0; v < verts.Length; v++)
                {
                    // Rotação pura (det = +1, Quaternion.Euler(-90, 0, 0)): Z-up (Blender) -> Y-up (Unity)
                    // sem espelhar mão direita/esquerda e sem virar triângulos do avesso.
                    Vector3 sv = verts[v];
                    verts[v] = new Vector3(sv.x, sv.z, -sv.y);
                }
                if (norms != null && norms.Length == verts.Length)
                {
                    for (int v = 0; v < norms.Length; v++)
                    {
                        Vector3 sn = norms[v];
                        norms[v] = new Vector3(sn.x, sn.z, -sn.y);
                    }
                    mesh.normals = norms;
                }
                mesh.vertices = verts;

                Transform[] srcBones = srcSmr.bones;
                Transform[] dstBones = new Transform[srcBones.Length];
                Matrix4x4[] srcBinds = mesh.bindposes;
                Matrix4x4[] dstBinds = new Matrix4x4[srcBones.Length];
                int missing = 0;

                // Inversa exata da rotação pura (x, z, -y) -> (x, -z, y).
                Matrix4x4 bodyToSrc = Matrix4x4.zero;
                bodyToSrc.m00 =  1f; // x_src =  x_body
                bodyToSrc.m12 = -1f; // y_src = -z_body
                bodyToSrc.m21 =  1f; // z_src =  y_body
                bodyToSrc.m33 =  1f;

                // Matriz que remove o fator 100x do bindpose exportado pelo Blender.
                Matrix4x4 scaleFix = Matrix4x4.Scale(new Vector3(0.01f, 0.01f, 0.01f));

                for (int i = 0; i < srcBones.Length; i++)
                {
                    string bName = srcBones[i] != null ? srcBones[i].name : "";
                    if (!string.IsNullOrEmpty(bName) && boneMap.TryGetValue(bName, out Transform realBone))
                    {
                        dstBones[i] = realBone;
                    }
                    else
                    {
                        dstBones[i] = boneMap.TryGetValue("Hips", out Transform hips) ? hips : protagRoot;
                        missing++;
                    }

                    if (!string.IsNullOrEmpty(bName) && bodyBindMap.TryGetValue(bName, out Matrix4x4 bodyBind))
                    {
                        // Usa exatamente o bindpose real do ProtagonistaTripo!
                        dstBinds[i] = bodyBind;
                    }
                    else
                    {
                        // Osso não usado pelo bodyMesh (ex.: dedos/olhos extras): converte matematicamente.
                        dstBinds[i] = scaleFix * srcBinds[i] * bodyToSrc;
                    }
                }
                mesh.bindposes = dstBinds;
                mesh.RecalculateBounds();

                // Persiste a malha como asset para não se perder ao recarregar a cena ou os prefabs.
                string meshAssetPath = $"{MeshesOutDir}/{pieceName}.asset";
                Mesh existingMesh = AssetDatabase.LoadAssetAtPath<Mesh>(meshAssetPath);
                if (existingMesh != null) AssetDatabase.DeleteAsset(meshAssetPath);
                mesh.name = pieceName;
                AssetDatabase.CreateAsset(mesh, meshAssetPath);

                var dstSmr = go.AddComponent<SkinnedMeshRenderer>();
                dstSmr.sharedMesh = AssetDatabase.LoadAssetAtPath<Mesh>(meshAssetPath) ?? mesh;
                dstSmr.bones = dstBones;
                dstSmr.updateWhenOffscreen = true;

                if (srcSmr.rootBone != null && boneMap.TryGetValue(srcSmr.rootBone.name, out Transform realRoot))
                {
                    dstSmr.rootBone = realRoot;
                }
                else if (boneMap.TryGetValue("Hips", out Transform hips))
                {
                    dstSmr.rootBone = hips;
                }

                // Material URP Lit 4K correspondente.
                if (MeshToMaterial.TryGetValue(pieceName, out string matKey))
                {
                    Material mat = AssetDatabase.LoadAssetAtPath<Material>($"{MaterialsDir}/M_{matKey}.mat");
                    if (mat != null) dstSmr.sharedMaterial = mat;
                }

                result.Add(go);
                log.AppendLine($"  Bind OK: {pieceName} (ossos={dstBones.Length}, missing={missing})");
            }

            return result;
        }

        private static void SetupHybridClothOnSkinnedCape(GameObject capaGo, Dictionary<string, Transform> boneMap, CapsuleCollider[] legCols)
        {
            var smr = capaGo.GetComponent<SkinnedMeshRenderer>();
            if (smr == null || smr.sharedMesh == null) return;

            var cloth = capaGo.GetComponent<Cloth>();
            if (cloth == null) cloth = capaGo.AddComponent<Cloth>();

            cloth.stretchingStiffness = 0.90f;
            cloth.bendingStiffness = 0.65f;
            cloth.damping = 0.45f;
            cloth.useGravity = true;
            cloth.worldVelocityScale = 0.22f;
            cloth.worldAccelerationScale = 0.30f;
            cloth.clothSolverFrequency = 120f;
            cloth.capsuleColliders = legCols;

            // Calcula o limite em espaço local/mundo: topo (capuz, ombros, fecho de estrela) travado (0),
            // barra inferior livre até 0.24 m para balançar sem atravessar as pernas.
            Mesh mesh = smr.sharedMesh;
            Vector3[] verts = mesh.vertices;
            Transform t = capaGo.transform;
            float minY = float.MaxValue;
            float maxY = float.MinValue;
            float[] ys = new float[verts.Length];
            for (int i = 0; i < verts.Length; i++)
            {
                float wy = t.TransformPoint(verts[i]).y;
                ys[i] = wy;
                if (wy < minY) minY = wy;
                if (wy > maxY) maxY = wy;
            }
            float h = Mathf.Max(0.01f, maxY - minY);
            float pinnedCutoff = maxY - h * 0.40f;

            var coeffs = new ClothSkinningCoefficient[verts.Length];
            for (int i = 0; i < verts.Length; i++)
            {
                if (ys[i] >= pinnedCutoff)
                {
                    coeffs[i].maxDistance = 0f;
                    coeffs[i].collisionSphereDistance = 0f;
                }
                else
                {
                    float k = Mathf.Clamp01((pinnedCutoff - ys[i]) / Mathf.Max(0.01f, pinnedCutoff - minY));
                    coeffs[i].maxDistance = Mathf.Lerp(0.01f, 0.24f, k * k);
                    coeffs[i].collisionSphereDistance = 0.02f;
                }
            }
            cloth.coefficients = coeffs;
        }

        private static CapsuleCollider[] BuildClothLegColliders(Dictionary<string, Transform> boneMap)
        {
            var list = new List<CapsuleCollider>();
            void AddCap(string boneName, string colName, float radius, float height, Vector3 center)
            {
                if (!boneMap.TryGetValue(boneName, out Transform bone)) return;
                var go = new GameObject(colName);
                go.transform.SetParent(bone, false);
                var cap = go.AddComponent<CapsuleCollider>();
                cap.radius = radius;
                cap.height = height;
                cap.center = center;
                list.Add(cap);
            }
            AddCap("Hips", "ClothCol_Hips", 0.16f, 0.36f, new Vector3(0f, 0.04f, -0.02f));
            AddCap("Left_UpperLeg", "ClothCol_LUpperLeg", 0.10f, 0.42f, new Vector3(0f, 0.18f, 0f));
            AddCap("Right_UpperLeg", "ClothCol_RUpperLeg", 0.10f, 0.42f, new Vector3(0f, 0.18f, 0f));
            AddCap("Left_LowerLeg", "ClothCol_LLowerLeg", 0.085f, 0.40f, new Vector3(0f, 0.18f, 0f));
            AddCap("Right_LowerLeg", "ClothCol_RLowerLeg", 0.085f, 0.40f, new Vector3(0f, 0.18f, 0f));
            return list.ToArray();
        }

        private static void CleanupOldPieces(GameObject player)
        {
            var toDestroy = new List<GameObject>();
            foreach (var t in player.GetComponentsInChildren<Transform>(true))
            {
                if (t == player.transform) continue;
                if (t.name == "ClassKits" || t.name.StartsWith("KIT_") || t.name.StartsWith("ClothCol_"))
                {
                    toDestroy.Add(t.gameObject);
                }
            }
            foreach (var go in toDestroy)
            {
                if (go != null) Object.DestroyImmediate(go);
            }
        }

        private static void ConfigureImporter(string fbxName, bool isReadable)
        {
            string path = $"{SkinnedDir}/{fbxName}";
            var imp = AssetImporter.GetAtPath(path) as ModelImporter;
            if (imp == null) return;
            bool dirty = false;
            if (imp.isReadable != isReadable) { imp.isReadable = isReadable; dirty = true; }
            if (imp.animationType != ModelImporterAnimationType.Generic) { imp.animationType = ModelImporterAnimationType.Generic; dirty = true; }
            if (dirty) imp.SaveAndReimport();
        }

        private static void SaveKitPrefab(string path, string rootName, List<GameObject> pieces)
        {
            var root = new GameObject(rootName);
            foreach (var p in pieces)
            {
                if (p == null) continue;
                var copy = Object.Instantiate(p, root.transform, true);
                copy.name = p.name;
                var c = copy.GetComponentInChildren<Cloth>(true);
                if (c != null) c.capsuleColliders = new CapsuleCollider[0];
            }
            PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            string folder = Path.GetFileName(path);
            if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, folder);
        }
    }
}
