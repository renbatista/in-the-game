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
    /// Monta os 3 kits de classe (Mago, Guerreiro, Arqueiro) alinhando cada peça
    /// primeiro em ESPAÇO DE MUNDO em relação à pose do protagonista (imune às
    /// rotações locais arbitrárias dos ossos do Tripo), e então parenteando ao osso
    /// correto (worldPositionStays = true).
    /// </summary>
    public static class ClassKitsSetup
    {
        private const string LimposDir = "Assets/Kits/Limpos";
        private const string TexturesDir = "Assets/Kits/Textures";
        private const string MaterialsDir = "Assets/Kits/Materials";
        private const string PrefabsOutDir = "Assets/Prefabs/Kits";

        [MenuItem("InTheGame/Kits/Setup Class Kits On Player")]
        public static void SetupMenu()
        {
            Debug.Log(SetupAllKits());
        }

        public static string SetupAllKits()
        {
            EnsureFolder(MaterialsDir);
            EnsureFolder(PrefabsOutDir);
            var log = new StringBuilder();

            GameObject player = GameObject.Find("Player");
            if (player == null) return "ERRO: Player não encontrado na cena ativa.";

            Animator anim = player.GetComponent<Animator>();
            if (anim == null || anim.avatar == null || !anim.avatar.isHuman)
            {
                return "ERRO: Player sem Animator/Avatar Humanoid válido.";
            }

            CleanupOldPieces(player);

            ConfigureFbxImporter("capa-mago.fbx", isReadable: true);
            foreach (var fn in new[] {
                "grimorio.fbx", "cajado.fbx", "espada-guerreiro.fbx", "escudo-guerreiro.fbx",
                "arco-arqueiro.fbx", "mochila-arqueiro.fbx", "jaqueta-arqueira.fbx", "armadura-guerreiro.fbx" })
            {
                ConfigureFbxImporter(fn, isReadable: false);
            }

            Transform pt = player.transform;
            Transform upperChest = anim.GetBoneTransform(HumanBodyBones.UpperChest) ?? anim.GetBoneTransform(HumanBodyBones.Chest);
            Transform hips = anim.GetBoneTransform(HumanBodyBones.Hips);
            Transform rightHand = anim.GetBoneTransform(HumanBodyBones.RightHand);
            Transform leftHand = anim.GetBoneTransform(HumanBodyBones.LeftHand);
            Transform leftLowerArm = anim.GetBoneTransform(HumanBodyBones.LeftLowerArm);
            Transform rightLowerArm = anim.GetBoneTransform(HumanBodyBones.RightLowerArm);
            Transform leftLowerLeg = anim.GetBoneTransform(HumanBodyBones.LeftLowerLeg);
            Transform rightLowerLeg = anim.GetBoneTransform(HumanBodyBones.RightLowerLeg);
            Transform leftUpperLeg = anim.GetBoneTransform(HumanBodyBones.LeftUpperLeg);
            Transform rightUpperLeg = anim.GetBoneTransform(HumanBodyBones.RightUpperLeg);

            Material matCapa = GetOrCreateKitMaterial("capa-mago");
            Material matGrim = GetOrCreateKitMaterial("grimorio");
            Material matCajado = GetOrCreateKitMaterial("cajado");
            Material matArmadura = GetOrCreateKitMaterial("armadura-guerreiro");
            Material matEspada = GetOrCreateKitMaterial("espada-guerreiro");
            Material matEscudo = GetOrCreateKitMaterial("escudo-guerreiro");
            Material matArco = GetOrCreateKitMaterial("arco-arqueiro");
            Material matMochila = GetOrCreateKitMaterial("mochila-arqueiro");
            Material matJaqueta = GetOrCreateKitMaterial("jaqueta-arqueira");

            var clothCols = BuildClothLegColliders(hips, leftUpperLeg, rightUpperLeg, leftLowerLeg, rightLowerLeg);

            var magoList = new List<GameObject>();
            var guerList = new List<GameObject>();
            var arqList = new List<GameObject>();

            // Convenção do Player: +Z = frente, +X = direita, +Y = cima.
            // Os FBXs exportados do Blender com Z-up ficam de pé quando rotacionados no filho interno por X=-90.
            // Aqui usamos um nó wrapper alinhado ao Player (frente=+Z, cima=+Y) e ajustamos a rotação do mesh dentro dele.

            // --- KIT 1: MAGO ---
            GameObject capa = SpawnAligned("capa-mago.fbx", pt, upperChest, "KIT_Mago_Capa", matCapa,
                playerOffset: new Vector3(0f, 0.28f, -0.09f),
                worldEulerRelativeToPlayer: new Vector3(0f, 0f, 0f),
                scale: 0.90f);
            if (capa != null)
            {
                SetupHybridClothOnCape(capa, upperChest, clothCols);
                magoList.Add(capa);
                log.AppendLine("Mago: Capa alinhada (Cloth híbrido com bindposes).");
            }

            GameObject cajado = SpawnAligned("cajado.fbx", pt, rightHand, "KIT_Mago_Cajado", matCajado,
                playerOffset: new Vector3(0.03f, 0.0f, 0.05f),
                worldEulerRelativeToPlayer: new Vector3(8f, 0f, -6f),
                scale: 0.95f);
            if (cajado != null) { magoList.Add(cajado); log.AppendLine("Mago: Cajado alinhado em RightHand."); }

            GameObject grimorio = SpawnAligned("grimorio.fbx", pt, leftHand, "KIT_Mago_Grimorio", matGrim,
                playerOffset: new Vector3(-0.34f, 0.32f, 0.16f),
                worldEulerRelativeToPlayer: new Vector3(-28f, 155f, 10f),
                scale: 0.85f);
            if (grimorio != null)
            {
                grimorio.AddComponent<FloatingProp>();
                magoList.Add(grimorio);
                log.AppendLine("Mago: Grimório flutuante alinhado em LeftHand.");
            }

            // --- KIT 2: GUERREIRO ---
            GameObject armorSrc = AssetDatabase.LoadAssetAtPath<GameObject>($"{LimposDir}/armadura-guerreiro.fbx");
            if (armorSrc != null)
            {
                AddArmorAligned(armorSrc, "Ombreiras", pt, upperChest, "KIT_Guer_Ombreiras", matArmadura,
                    new Vector3(0f, 0.12f, -0.02f), new Vector3(0f, 0f, 0f), 0.92f, guerList);
                AddArmorAligned(armorSrc, "Cintura", pt, hips, "KIT_Guer_Cintura", matArmadura,
                    new Vector3(0f, 0.01f, 0.01f), new Vector3(0f, 0f, 0f), 0.92f, guerList);
                AddArmorAligned(armorSrc, "Bota_Esq", pt, leftLowerLeg, "KIT_Guer_BotaEsq", matArmadura,
                    new Vector3(-0.01f, -0.20f, 0.05f), new Vector3(0f, 0f, 0f), 0.96f, guerList);
                AddArmorAligned(armorSrc, "Bota_Dir", pt, rightLowerLeg, "KIT_Guer_BotaDir", matArmadura,
                    new Vector3(0.01f, -0.20f, 0.05f), new Vector3(0f, 0f, 0f), 0.96f, guerList);
                AddArmorAligned(armorSrc, "Luva_Esq", pt, leftLowerArm, "KIT_Guer_LuvaEsq", matArmadura,
                    new Vector3(-0.01f, -0.14f, 0.0f), new Vector3(0f, 0f, 0f), 0.95f, guerList);
                AddArmorAligned(armorSrc, "Luva_Dir", pt, rightLowerArm, "KIT_Guer_LuvaDir", matArmadura,
                    new Vector3(0.01f, -0.14f, 0.0f), new Vector3(0f, 0f, 0f), 0.95f, guerList);
                log.AppendLine("Guerreiro: 6 peças de armadura alinhadas.");
            }

            GameObject espada = SpawnAligned("espada-guerreiro.fbx", pt, rightHand, "KIT_Guer_Espada", matEspada,
                playerOffset: new Vector3(0.03f, 0.0f, 0.08f),
                worldEulerRelativeToPlayer: new Vector3(82f, 0f, 0f),
                scale: 0.95f);
            if (espada != null) { guerList.Add(espada); log.AppendLine("Guerreiro: Espada alinhada em RightHand."); }

            GameObject escudo = SpawnAligned("escudo-guerreiro.fbx", pt, leftLowerArm, "KIT_Guer_Escudo", matEscudo,
                playerOffset: new Vector3(-0.12f, -0.05f, 0.06f),
                worldEulerRelativeToPlayer: new Vector3(0f, -90f, 0f),
                scale: 0.88f);
            if (escudo != null) { guerList.Add(escudo); log.AppendLine("Guerreiro: Escudo alinhado em LeftLowerArm."); }

            // --- KIT 3: ARQUEIRO ---
            GameObject jaqueta = SpawnAligned("jaqueta-arqueira.fbx", pt, upperChest, "KIT_Arq_Jaqueta", matJaqueta,
                playerOffset: new Vector3(0f, 0.22f, 0.0f),
                worldEulerRelativeToPlayer: new Vector3(0f, 0f, 0f),
                scale: 0.96f);
            if (jaqueta != null) { arqList.Add(jaqueta); log.AppendLine("Arqueiro: Jaqueta alinhada em UpperChest."); }

            GameObject mochila = SpawnAligned("mochila-arqueiro.fbx", pt, upperChest, "KIT_Arq_Mochila", matMochila,
                playerOffset: new Vector3(0f, 0.02f, -0.22f),
                worldEulerRelativeToPlayer: new Vector3(0f, 180f, 0f),
                scale: 0.80f);
            if (mochila != null) { arqList.Add(mochila); log.AppendLine("Arqueiro: Mochila-aljava alinhada nas costas."); }

            GameObject arco = SpawnAligned("arco-arqueiro.fbx", pt, leftHand, "KIT_Arq_Arco", matArco,
                playerOffset: new Vector3(-0.04f, 0.02f, 0.04f),
                worldEulerRelativeToPlayer: new Vector3(0f, 90f, 0f),
                scale: 0.90f);
            if (arco != null) { arqList.Add(arco); log.AppendLine("Arqueiro: Arco alinhado em LeftHand."); }

            SaveKitPrefab($"{PrefabsOutDir}/PF_Kit_Mago.prefab", "PF_Kit_Mago", magoList);
            SaveKitPrefab($"{PrefabsOutDir}/PF_Kit_Guerreiro.prefab", "PF_Kit_Guerreiro", guerList);
            SaveKitPrefab($"{PrefabsOutDir}/PF_Kit_Arqueiro.prefab", "PF_Kit_Arqueiro", arqList);

            ClassKitSwitcher switcher = player.GetComponent<ClassKitSwitcher>();
            if (switcher == null) switcher = player.AddComponent<ClassKitSwitcher>();
            switcher.SetReferences(magoList.ToArray(), guerList.ToArray(), arqList.ToArray(), ClassKitSwitcher.KitType.Mago);
            switcher.SetKit(1);

            EditorSceneManager.MarkSceneDirty(player.scene);
            EditorSceneManager.SaveScene(player.scene);
            AssetDatabase.SaveAssets();

            return "[ClassKitsSetup] OK\n" + log.ToString();
        }

        private static GameObject SpawnAligned(string fileName, Transform playerT, Transform bone, string name, Material mat, Vector3 playerOffset, Vector3 worldEulerRelativeToPlayer, float scale)
        {
            if (bone == null) return null;
            GameObject src = AssetDatabase.LoadAssetAtPath<GameObject>($"{LimposDir}/{fileName}");
            if (src == null) return null;

            var wrapper = new GameObject(name);
            wrapper.transform.position = bone.position + playerT.TransformVector(playerOffset);
            wrapper.transform.rotation = playerT.rotation * Quaternion.Euler(worldEulerRelativeToPlayer);
            wrapper.transform.localScale = Vector3.one;

            var inst = (GameObject)PrefabUtility.InstantiatePrefab(src);
            inst.name = "Mesh";
            inst.transform.SetParent(wrapper.transform, false);
            inst.transform.localPosition = Vector3.zero;
            inst.transform.localRotation = src.transform.localRotation;
            inst.transform.localScale = Vector3.one * scale;

            foreach (var r in inst.GetComponentsInChildren<Renderer>(true))
            {
                r.sharedMaterial = mat;
            }

            wrapper.transform.SetParent(bone, true);
            return wrapper;
        }

        private static void AddArmorAligned(GameObject armorFbx, string subName, Transform playerT, Transform bone, string objName, Material mat, Vector3 playerOffset, Vector3 worldEulerRelativeToPlayer, float scale, List<GameObject> list)
        {
            if (bone == null) return;
            Transform found = null;
            foreach (var t in armorFbx.GetComponentsInChildren<Transform>(true))
            {
                if (t.name == subName) { found = t; break; }
            }
            if (found == null) return;
            var mfSrc = found.GetComponent<MeshFilter>();
            if (mfSrc == null) return;

            var wrapper = new GameObject(objName);
            wrapper.transform.position = bone.position + playerT.TransformVector(playerOffset);
            wrapper.transform.rotation = playerT.rotation * Quaternion.Euler(worldEulerRelativeToPlayer);

            var meshGo = new GameObject("Mesh");
            meshGo.transform.SetParent(wrapper.transform, false);
            meshGo.transform.localPosition = Vector3.zero;
            meshGo.transform.localEulerAngles = new Vector3(-90f, 0f, 0f);
            meshGo.transform.localScale = Vector3.one * scale;
            meshGo.AddComponent<MeshFilter>().sharedMesh = mfSrc.sharedMesh;
            meshGo.AddComponent<MeshRenderer>().sharedMaterial = mat;

            wrapper.transform.SetParent(bone, true);
            list.Add(wrapper);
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

        private static Material GetOrCreateKitMaterial(string kitName)
        {
            string matPath = $"{MaterialsDir}/M_{kitName}.mat";
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null)
            {
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, matPath);
            }
            else if (mat.shader != shader)
            {
                mat.shader = shader;
            }

            string texPath = $"{TexturesDir}/{kitName}.png";
            Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
            if (tex != null)
            {
                mat.SetTexture("_BaseMap", tex);
                mat.SetColor("_BaseColor", Color.white);
            }

            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.22f);
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", 0.05f);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static void ConfigureFbxImporter(string fileName, bool isReadable)
        {
            string path = $"{LimposDir}/{fileName}";
            var imp = AssetImporter.GetAtPath(path) as ModelImporter;
            if (imp == null) return;
            if (imp.isReadable != isReadable)
            {
                imp.isReadable = isReadable;
                imp.SaveAndReimport();
            }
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

        private static CapsuleCollider[] BuildClothLegColliders(Transform hips, Transform lUp, Transform rUp, Transform lLow, Transform rLow)
        {
            var list = new List<CapsuleCollider>();
            void AddCap(Transform bone, string name, float radius, float height, Vector3 center)
            {
                if (bone == null) return;
                var go = new GameObject(name);
                go.transform.SetParent(bone, false);
                var cap = go.AddComponent<CapsuleCollider>();
                cap.radius = radius;
                cap.height = height;
                cap.center = center;
                list.Add(cap);
            }
            AddCap(hips, "ClothCol_Hips", 0.16f, 0.36f, new Vector3(0f, 0.04f, -0.02f));
            AddCap(lUp, "ClothCol_LUpperLeg", 0.10f, 0.42f, new Vector3(0f, 0.18f, 0f));
            AddCap(rUp, "ClothCol_RUpperLeg", 0.10f, 0.42f, new Vector3(0f, 0.18f, 0f));
            AddCap(lLow, "ClothCol_LLowerLeg", 0.085f, 0.40f, new Vector3(0f, 0.18f, 0f));
            AddCap(rLow, "ClothCol_RLowerLeg", 0.085f, 0.40f, new Vector3(0f, 0.18f, 0f));
            return list.ToArray();
        }

        private static void SetupHybridClothOnCape(GameObject capeWrapper, Transform anchorBone, CapsuleCollider[] legColliders)
        {
            MeshFilter mf = capeWrapper.GetComponentInChildren<MeshFilter>(true);
            MeshRenderer mr = capeWrapper.GetComponentInChildren<MeshRenderer>(true);
            if (mf == null || mr == null || mf.sharedMesh == null) return;

            GameObject meshGo = mf.gameObject;
            Mesh mesh = Object.Instantiate(mf.sharedMesh);
            Material[] mats = mr.sharedMaterials;
            Transform meshT = meshGo.transform;

            // Define boneWeights e bindpose corretos para o SkinnedMeshRenderer antes do Cloth
            // (sem bindposes, o Cloth deforma/infla para fora da posição real do osso!).
            int vCount = mesh.vertexCount;
            var weights = new BoneWeight[vCount];
            for (int i = 0; i < vCount; i++)
            {
                weights[i].boneIndex0 = 0;
                weights[i].weight0 = 1f;
            }
            mesh.boneWeights = weights;
            mesh.bindposes = new[] { Matrix4x4.identity };
            mesh.RecalculateBounds();

            Object.DestroyImmediate(mr);
            Object.DestroyImmediate(mf);

            var smr = meshGo.AddComponent<SkinnedMeshRenderer>();
            smr.sharedMesh = mesh;
            smr.sharedMaterials = mats;
            smr.bones = new[] { meshT };
            smr.rootBone = meshT;
            smr.updateWhenOffscreen = true;

            var cloth = meshGo.AddComponent<Cloth>();
            cloth.stretchingStiffness = 0.92f;
            cloth.bendingStiffness = 0.72f;
            cloth.damping = 0.50f;
            cloth.useGravity = true;
            cloth.worldVelocityScale = 0.20f;
            cloth.worldAccelerationScale = 0.28f;
            cloth.clothSolverFrequency = 120f;
            cloth.capsuleColliders = legColliders;

            Vector3[] verts = mesh.vertices;
            float minY = float.MaxValue;
            float maxY = float.MinValue;
            float[] worldYs = new float[verts.Length];
            for (int i = 0; i < verts.Length; i++)
            {
                float wy = meshT.TransformPoint(verts[i]).y;
                worldYs[i] = wy;
                if (wy < minY) minY = wy;
                if (wy > maxY) maxY = wy;
            }
            float h = Mathf.Max(0.01f, maxY - minY);
            float pinnedCutoff = maxY - h * 0.42f;

            ClothSkinningCoefficient[] coeffs = new ClothSkinningCoefficient[verts.Length];
            for (int i = 0; i < verts.Length; i++)
            {
                float wy = worldYs[i];
                if (wy >= pinnedCutoff)
                {
                    coeffs[i].maxDistance = 0f;
                    coeffs[i].collisionSphereDistance = 0f;
                }
                else
                {
                    float t = Mathf.Clamp01((pinnedCutoff - wy) / (pinnedCutoff - minY));
                    coeffs[i].maxDistance = Mathf.Lerp(0.01f, 0.22f, t * t);
                    coeffs[i].collisionSphereDistance = 0.02f;
                }
            }
            cloth.coefficients = coeffs;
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
