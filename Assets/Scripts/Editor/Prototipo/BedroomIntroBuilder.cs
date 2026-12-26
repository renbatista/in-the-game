using System.Collections.Generic;
using InTheGame.Intro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace InTheGame.EditorTools.Prototipo
{
    /// <summary>
    /// Constrói a cena Fase0_Quarto (introdução em primeira pessoa no quarto -> café ->
    /// PC -> anúncio R$ 20 -> seleção de classe) e organiza EditorBuildSettings.
    /// </summary>
    public static class BedroomIntroBuilder
    {
        private const string ScenePath = "Assets/Cenas/Fase0_Quarto.unity";
        private const string MatsDir = "Assets/Terrain/Prototipo/Materials/Intro";

        [MenuItem("InTheGame/Prototipo/Construir Fase0 Quarto")]
        public static void BuildMenu()
        {
            Debug.Log(BuildBedroomScene());
        }

        public static string BuildBedroomScene()
        {
            EnsureFolder(MatsDir);

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Iluminação matinal acolhedora.
            var sunGo = new GameObject("Morning_Sun");
            sunGo.transform.rotation = Quaternion.Euler(35f, -40f, 0f);
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1f, 0.93f, 0.80f);
            sun.intensity = 1.05f;
            sun.shadows = LightShadows.Soft;

            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.45f, 0.44f, 0.50f);
            RenderSettings.fog = false;

            var room = new GameObject("Quarto").transform;

            Material matFloor = MakeMat("Mat_FloorWood", new Color(0.48f, 0.34f, 0.22f));
            Material matWall = MakeMat("Mat_WallWarm", new Color(0.84f, 0.82f, 0.78f));
            Material matCeiling = MakeMat("Mat_Ceiling", new Color(0.92f, 0.92f, 0.92f));
            Material matDesk = MakeMat("Mat_DeskWood", new Color(0.32f, 0.22f, 0.14f));
            Material matDark = MakeMat("Mat_PcDark", new Color(0.11f, 0.12f, 0.15f));
            Material matScreen = MakeUnlitMat("Mat_PcScreen", new Color(0.16f, 0.44f, 0.72f));
            Material matWindow = MakeUnlitMat("Mat_WindowMorning", new Color(0.76f, 0.90f, 1f));
            Material matBedFrame = MakeMat("Mat_BedFrame", new Color(0.28f, 0.20f, 0.15f));
            Material matSheet = MakeMat("Mat_BedSheet", new Color(0.25f, 0.38f, 0.56f));
            Material matPillow = MakeMat("Mat_Pillow", new Color(0.95f, 0.95f, 0.96f));
            Material matMug = MakeMat("Mat_CoffeeMug", new Color(0.90f, 0.88f, 0.82f));
            Material matCoffee = MakeMat("Mat_CoffeeLiquid", new Color(0.20f, 0.11f, 0.06f));

            // Piso, teto e paredes (6m x 3m x 5.6m).
            Box(room, "Floor", new Vector3(0f, -0.05f, 0f), new Vector3(6.2f, 0.1f, 5.8f), matFloor);
            Box(room, "Ceiling", new Vector3(0f, 3.05f, 0f), new Vector3(6.2f, 0.1f, 5.8f), matCeiling);
            Box(room, "Wall_Front", new Vector3(0f, 1.5f, 2.85f), new Vector3(6.2f, 3.1f, 0.12f), matWall);
            Box(room, "Wall_Back", new Vector3(0f, 1.5f, -2.85f), new Vector3(6.2f, 3.1f, 0.12f), matWall);
            Box(room, "Wall_Left", new Vector3(-3.05f, 1.5f, 0f), new Vector3(0.12f, 3.1f, 5.8f), matWall);
            Box(room, "Wall_Right", new Vector3(3.05f, 1.5f, 0f), new Vector3(0.12f, 3.1f, 5.8f), matWall);

            // Janela iluminada na parede direita.
            Box(room, "Window_Frame", new Vector3(2.96f, 1.72f, 0.4f), new Vector3(0.08f, 1.35f, 1.7f), matDark);
            Box(room, "Window_Glass", new Vector3(2.92f, 1.72f, 0.4f), new Vector3(0.04f, 1.22f, 1.56f), matWindow);

            // Cama no canto esquerdo.
            Box(room, "Bed_Frame", new Vector3(-2.0f, 0.24f, -1.35f), new Vector3(1.55f, 0.48f, 2.2f), matBedFrame);
            Box(room, "Bed_Sheet", new Vector3(-2.0f, 0.56f, -1.25f), new Vector3(1.48f, 0.20f, 1.95f), matSheet);
            Box(room, "Bed_Pillow", new Vector3(-2.0f, 0.72f, -2.02f), new Vector3(0.95f, 0.16f, 0.42f), matPillow);

            // Escrivaninha e setup PC na parede da frente.
            Box(room, "Desk_Top", new Vector3(0f, 0.78f, 2.15f), new Vector3(2.1f, 0.08f, 0.95f), matDesk);
            Box(room, "Desk_LegL", new Vector3(-0.95f, 0.38f, 2.15f), new Vector3(0.08f, 0.76f, 0.85f), matDesk);
            Box(room, "Desk_LegR", new Vector3(0.95f, 0.38f, 2.15f), new Vector3(0.08f, 0.76f, 0.85f), matDesk);

            // Cadeira gamer simples.
            Box(room, "Chair_Seat", new Vector3(0f, 0.46f, 1.2f), new Vector3(0.56f, 0.08f, 0.56f), matDark);
            Box(room, "Chair_Back", new Vector3(0f, 0.88f, 0.95f), new Vector3(0.54f, 0.80f, 0.08f), matDark);

            // Monitor, base, gabinete e teclado.
            Box(room, "Monitor_Stand", new Vector3(0f, 0.86f, 2.28f), new Vector3(0.32f, 0.08f, 0.22f), matDark);
            Box(room, "Monitor_Neck", new Vector3(0f, 1.02f, 2.34f), new Vector3(0.08f, 0.34f, 0.06f), matDark);
            Box(room, "Monitor_Frame", new Vector3(0f, 1.32f, 2.28f), new Vector3(1.12f, 0.64f, 0.06f), matDark);
            Box(room, "Monitor_Screen", new Vector3(0f, 1.32f, 2.24f), new Vector3(1.04f, 0.56f, 0.02f), matScreen);
            Box(room, "PC_Tower", new Vector3(0.80f, 1.07f, 2.15f), new Vector3(0.24f, 0.50f, 0.46f), matDark);
            Box(room, "Keyboard", new Vector3(0f, 0.84f, 1.88f), new Vector3(0.46f, 0.03f, 0.16f), matDark);

            // Caneca de café na escrivaninha!
            var mug = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            mug.name = "Coffee_Mug";
            mug.transform.SetParent(room, false);
            mug.transform.position = new Vector3(-0.62f, 0.90f, 1.92f);
            mug.transform.localScale = new Vector3(0.11f, 0.08f, 0.11f);
            mug.GetComponent<Renderer>().sharedMaterial = matMug;

            var coffee = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            coffee.name = "Coffee_Liquid";
            coffee.transform.SetParent(mug.transform, false);
            coffee.transform.localPosition = new Vector3(0f, 0.92f, 0f);
            coffee.transform.localScale = new Vector3(0.86f, 0.12f, 0.86f);
            coffee.GetComponent<Renderer>().sharedMaterial = matCoffee;

            // Luz suave azulada saindo do monitor.
            var screenLightGo = new GameObject("Monitor_Light");
            screenLightGo.transform.position = new Vector3(0f, 1.32f, 1.85f);
            var screenLight = screenLightGo.AddComponent<Light>();
            screenLight.type = LightType.Point;
            screenLight.color = new Color(0.45f, 0.78f, 1f);
            screenLight.range = 4.2f;
            screenLight.intensity = 1.4f;

            // Câmera POV principal + controller da introdução.
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = 30f;
            cam.fieldOfView = 60f;
            camGo.AddComponent<AudioListener>();

            var intro = camGo.AddComponent<BedroomIntroController>();
            intro.Configure(
                bedPos: new Vector3(-1.85f, 1.45f, -1.35f),
                deskPos: new Vector3(0.0f, 1.36f, 0.85f),
                monitorPos: new Vector3(0.0f, 1.32f, 2.22f));

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);

            UpdateBuildSettingsOrder();
            AssetDatabase.SaveAssets();
            return $"OK {ScenePath} criada e definida como cena inicial (índice 0) em EditorBuildSettings.";
        }

        private static void UpdateBuildSettingsOrder()
        {
            var ordered = new List<string>
            {
                "Assets/Cenas/Fase0_Quarto.unity",
                "Assets/Cenas/Fase1_Vila.unity",
                "Assets/Cenas/Fase2_ValeDoCorrego.unity",
                "Assets/Cenas/Fase3_CovilDoTroll.unity",
                "Assets/Scenes/SampleScene.unity"
            };

            var list = new List<EditorBuildSettingsScene>();
            foreach (string path in ordered)
            {
                if (System.IO.File.Exists(path))
                    list.Add(new EditorBuildSettingsScene(path, true));
            }
            EditorBuildSettings.scenes = list.ToArray();
        }

        private static GameObject Box(Transform parent, string name, Vector3 pos, Vector3 scale, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        private static Material MakeMat(string name, Color color)
        {
            string path = $"{MatsDir}/{name}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.color = color;
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.25f);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material MakeUnlitMat(string name, Color color)
        {
            string path = $"{MatsDir}/{name}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color") ?? Shader.Find("Standard"));
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.color = color;
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            EditorUtility.SetDirty(mat);
            return mat;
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
