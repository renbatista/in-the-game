using System;
using System.Collections.Generic;
using System.Linq;
using InTheGame.Editor.Kits;
using InTheGame.Player;
using InTheGame.RPG;
using InTheGame.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace InTheGame.EditorTools.Prototipo
{
    /// <summary>
    /// Constrói as 3 cenas jogáveis do protótipo reutilizando os assets aprovados
    /// (Vila, Kits de classe, Inimigos CC0, TerrainLayers e materiais existentes).
    /// </summary>
    public static class PrototypeWorldBuilder
    {
        private const string ScenesDir = "Assets/Cenas";
        private const string TerrainOutDir = "Assets/Terrain/Prototipo";
        private const string PlayerInTheGamePath = "Assets/Prefabs/Player_InTheGame.prefab";
        private const string PlayerProtoPath = "Assets/Prefabs/Player_Prototipo.prefab";

        private const string VilaDir = "Assets/Prefabs/Vila";
        private const string EnemyDir = "Assets/Prefabs/Inimigos";
        private const string ShoreLineWaterMatPath = "Assets/HardArtcore/ShoreLine/Materials/Presets/Water_Toon.mat";
        private const string WindGrassPrefabPath = "Assets/Nyxis_GrassInteractionSystem/Prefab/Grass_Patch.prefab";
        private const string PotionRedMatPath = "Assets/Assets/ToonTastic - Potion Pack/Materials/MaterialPresets/Potion_Red.mat";
        private const string PotionBlueMatPath = "Assets/Assets/ToonTastic - Potion Pack/Materials/MaterialPresets/Potion_Blue.mat";
        private const string PotionBottlesDir = "Assets/Assets/ToonTastic - Potion Pack/Prefabs/Bottles";

        [MenuItem("InTheGame/Prototipo/Construir 3 Cenas Jogaveis")]
        public static void BuildAllMenu()
        {
            Debug.Log(BuildAllPlayableScenes());
        }

        public static string BuildAllPlayableScenes()
        {
            EnsureFolder(ScenesDir);
            EnsureFolder(TerrainOutDir);

            var log = new System.Text.StringBuilder();
            log.AppendLine("[PrototypeWorldBuilder] Iniciando construção das 3 cenas...");

            // 1. Vila Cercada (também monta e salva Player_Prototipo.prefab com os 3 kits reais).
            log.AppendLine(BuildVillageScene());

            // 2. Vale do Córrego (Área de farm com Slime, Goblin, Demônio Voador e boca da caverna).
            log.AppendLine(BuildFarmScene());

            // 3. Covil do Troll (Arena fechada com Troll nível 10 fixo).
            log.AppendLine(BuildBossArenaScene());

            // Atualiza EditorBuildSettings mantendo SampleScene.
            RegisterBuildScenes();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            return log.ToString();
        }

        private static void RegisterBuildScenes()
        {
            var desired = new List<string>
            {
                "Assets/Scenes/SampleScene.unity",
                $"{ScenesDir}/Fase1_Vila.unity",
                $"{ScenesDir}/Fase2_ValeDoCorrego.unity",
                $"{ScenesDir}/Fase3_CovilDoTroll.unity"
            };

            var existing = EditorBuildSettings.scenes
                .Select(s => s.path)
                .Where(p => !desired.Contains(p))
                .ToList();

            var finalScenes = new List<EditorBuildSettingsScene>();
            foreach (string p in existing)
                finalScenes.Add(new EditorBuildSettingsScene(p, true));
            foreach (string p in desired)
            {
                if (System.IO.File.Exists(p))
                    finalScenes.Add(new EditorBuildSettingsScene(p, true));
            }

            EditorBuildSettings.scenes = finalScenes.ToArray();
        }

        // =====================================================================
        // FASE 1 — VILA CERCADA (Hub com NPCs, 3 missões, loja, pousada, barreira)
        // =====================================================================
        private static string BuildVillageScene()
        {
            string scenePath = $"{ScenesDir}/Fase1_Vila.unity";
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene, scenePath);

            SetupLightingAndSky(
                sunRotation: Quaternion.Euler(42f, -35f, 0f),
                sunColor: new Color(1f, 0.96f, 0.88f),
                sunIntensity: 1.25f,
                ambientColor: new Color(0.58f, 0.65f, 0.72f),
                enableFog: true,
                fogColor: new Color(0.76f, 0.84f, 0.92f),
                fogDensity: 0.0055f,
                skyMatPath: "Assets/Terrain/Materials/VillageAfternoonSky.mat");

            Terrain terrain = CreateOrganicTerrain(
                name: "Terrain_Vila",
                assetPath: $"{TerrainOutDir}/TD_Fase1_Vila.asset",
                size: 120f,
                heightScale: 16f,
                flatRadius: 34f,
                hillStartRadius: 38f,
                pathControlPoints: new[]
                {
                    new Vector2(0f, 11f),
                    new Vector2(0f, 0f),
                    new Vector2(0f, -12f),
                    new Vector2(2f, -22f),
                    new Vector2(0f, -32f),
                    new Vector2(0f, -44f)
                });

            // Cria Player completo e reutiliza ClassKitsSetup para equipar os 3 kits reais.
            GameObject player = CreateInitialPlayerWithKits(terrain, new Vector3(0f, 0f, -12f), 0f);
            Camera cam = CreateFollowCamera(player.transform);

            var worldRoot = new GameObject("Vila_Cenario").transform;

            // Fonte de cristal no centro + espelho d'água toon (ShoreLine).
            PlaceOnTerrain(worldRoot, $"{VilaDir}/praca/05-fonte-cristal.prefab", terrain, 0f, 0f, 0f, 1.0f);
            AddWaterSurface(worldRoot, "Agua_Fonte", isDisc: true,
                new Vector3(0f, terrain.SampleHeight(Vector3.zero) + terrain.transform.position.y + 0.78f, 0f),
                new Vector3(3.15f, 0.04f, 3.15f));

            // Prédios ao redor da praça.
            PlaceOnTerrain(worldRoot, $"{VilaDir}/praca/01-padaria.prefab", terrain, 0f, 15.5f, 180f, 1.0f);
            PlaceOnTerrain(worldRoot, $"{VilaDir}/praca/02-casa-rosa.prefab", terrain, -16f, 8f, 110f, 1.0f, "Pousada_CasaRosa");
            PlaceOnTerrain(worldRoot, $"{VilaDir}/praca/03-casa-azul.prefab", terrain, 16f, 10f, -115f, 1.0f);
            PlaceOnTerrain(worldRoot, $"{VilaDir}/praca/04-casa-amarela.prefab", terrain, -15.5f, -10f, 65f, 1.0f);
            PlaceOnTerrain(worldRoot, $"{VilaDir}/praca/10-torre-vigia.prefab", terrain, 18f, -14f, -45f, 1.0f);

            // Barracas (Loja = barraca azul com poções ToonTastic; evitamos 06-barraca-vermelha defeituosa).
            PlaceOnTerrain(worldRoot, $"{VilaDir}/praca/07-barraca-azul.prefab", terrain, 11.5f, -2.5f, -90f, 1.05f, "Loja_BarracaAzul");
            PlaceOnTerrain(worldRoot, $"{VilaDir}/praca/08-barraca-amarela.prefab", terrain, -10.5f, 1.5f, 90f, 1.0f);
            AddShopPotionDisplay(worldRoot, terrain, new Vector2(10.2f, -2.5f));

            // Detalhes da praça.
            PlaceOnTerrain(worldRoot, $"{VilaDir}/praca/14-banco-praca.prefab", terrain, -4.5f, -4.5f, 45f, 1.0f);
            PlaceOnTerrain(worldRoot, $"{VilaDir}/praca/14-banco-praca.prefab", terrain, 4.5f, -4.5f, -45f, 1.0f);
            PlaceOnTerrain(worldRoot, $"{VilaDir}/praca/13-lampiao-led.prefab", terrain, -5.5f, 5.5f, 0f, 1.0f);
            PlaceOnTerrain(worldRoot, $"{VilaDir}/praca/13-lampiao-led.prefab", terrain, 5.5f, 5.5f, 0f, 1.0f);
            PlaceOnTerrain(worldRoot, $"{VilaDir}/praca/13-lampiao-led.prefab", terrain, -4.2f, -23.5f, 0f, 1.0f);
            PlaceOnTerrain(worldRoot, $"{VilaDir}/praca/13-lampiao-led.prefab", terrain, 4.2f, -23.5f, 0f, 1.0f);
            PlaceOnTerrain(worldRoot, $"{VilaDir}/praca/18-arbusto-flores.prefab", terrain, -9.5f, 12.5f, 20f, 1.0f);
            PlaceOnTerrain(worldRoot, $"{VilaDir}/praca/18-arbusto-flores.prefab", terrain, 9.5f, 12.5f, -25f, 1.0f);
            PlaceOnTerrain(worldRoot, $"{VilaDir}/praca/20-barril.prefab", terrain, 13.8f, -5.2f, 0f, 0.9f);
            PlaceOnTerrain(worldRoot, $"{VilaDir}/praca/21-caixa-frutas.prefab", terrain, 13.0f, -0.2f, 18f, 1.0f);

            // Cerca fechando todo o perímetro da Vila (raio ~26 m) com abertura só no portão Sul (0, -26).
            BuildVillagePerimeterFence(worldRoot, terrain, radius: 26f, gateAngleDeg: -90f);

            // Portão Sul + Barreira seletiva (Player passa, inimigos ficam bloqueados).
            PlaceOnTerrain(worldRoot, $"{VilaDir}/praca/16-portao.prefab", terrain, 0f, -26f, 0f, 1.25f, "Portao_Sul");
            var gateObj = GameObject.Find("Portao_Sul");
            if (gateObj != null)
            {
                // Remove BoxCollider sólido do próprio portão para não impedir o Player de passar!
                foreach (var c in gateObj.GetComponentsInChildren<Collider>(true))
                    c.enabled = false;
            }

            // Colisor de barreira só para monstros no portão.
            var monsterGate = new GameObject("Barreira_SomenteMonstros");
            monsterGate.transform.SetParent(worldRoot, false);
            monsterGate.transform.position = SamplePos(terrain, 0f, -26f, 2.0f);
            var gateCol = monsterGate.AddComponent<BoxCollider>();
            gateCol.size = new Vector3(5.5f, 4.5f, 1.2f);
            monsterGate.AddComponent<MonsterBlocker>();

            // Volume de zona segura cobrindo toda a vila.
            var safeZone = new GameObject("ZonaSegura_Vila");
            safeZone.transform.SetParent(worldRoot, false);
            safeZone.transform.position = SamplePos(terrain, 0f, 0f, 3.0f);
            var safeCol = safeZone.AddComponent<BoxCollider>();
            safeCol.size = new Vector3(50f, 12f, 50f);
            var mb = safeZone.AddComponent<MonsterBlocker>();
            mb.SetSafeZoneVolume(true);

            // NPCs interativos (modelos estilizados coloridos).
            var npcRoot = new GameObject("NPCs").transform;
            CreateNpc(npcRoot, terrain, "NPC_MestreDaVila", "Mestre da Vila", NpcRole.QuestGiver,
                new Vector2(0f, -4.5f), 180f, new Color(0.22f, 0.42f, 0.85f), new Color(1f, 0.82f, 0.25f));
            CreateNpc(npcRoot, terrain, "NPC_Mercadora", "Mercadora", NpcRole.Shop,
                new Vector2(9.2f, -2.5f), -90f, new Color(0.18f, 0.68f, 0.42f), new Color(0.95f, 0.9f, 0.55f));
            CreateNpc(npcRoot, terrain, "NPC_Estalajadeiro", "Estalajadeiro", NpcRole.Inn,
                new Vector2(-12.2f, 7.2f), 110f, new Color(0.78f, 0.34f, 0.46f), new Color(0.95f, 0.85f, 0.65f));

            CreateNpc(npcRoot, terrain, "NPC_Aldeao_1", "Padeiro", NpcRole.Villager,
                new Vector2(0f, 10.2f), 180f, new Color(0.88f, 0.62f, 0.28f), new Color(0.96f, 0.96f, 0.96f),
                new[]
                {
                    "Os pães daqui são quentinhos! Dizem que lá fora há Slimes pulando pelo vale.",
                    "Se estiver ferido, a Pousada da casa rosa restaura toda sua energia por 20 de ouro."
                });
            CreateNpc(npcRoot, terrain, "NPC_Aldeao_2", "Guarda Lucas", NpcRole.Villager,
                new Vector2(-4.0f, -21.5f), 45f, new Color(0.42f, 0.48f, 0.56f), new Color(0.85f, 0.88f, 0.92f),
                new[]
                {
                    "A barreira rúnica deste portão deixa só humanos passarem. Nenhum monstro entra na vila!",
                    "Siga pelo portão Sul para chegar ao Vale do Córrego."
                });
            CreateNpc(npcRoot, terrain, "NPC_Aldeao_3", "Moradora Clara", NpcRole.Villager,
                new Vector2(-7.8f, 0.5f), 100f, new Color(0.58f, 0.38f, 0.78f), new Color(0.95f, 0.8f, 0.95f),
                new[]
                {
                    "Você apareceu do nada na fonte! Que roupas diferentes...",
                    "Fale com o Mestre da Vila perto da fonte, ele precisa de ajuda urgente."
                });

            // Portal de saída para o Vale do Córrego (logo após o portão Sul).
            CreatePortal(worldRoot, terrain, "Portal_ParaVale", new Vector2(0f, -31.5f),
                targetScene: "Fase2_ValeDoCorrego", targetSpawnId: "FromVila",
                label: "Vale do Córrego", glowColor: new Color(0.25f, 0.85f, 1f));

            // Grama interativa Wind Grass nas áreas gramadas da Vila (fora do caminho central e prédios).
            ScatterWindGrass(worldRoot, terrain, count: 28, minR: 6.5f, maxR: 23.5f, seed: 101,
                exclude: (x, z) => (Mathf.Abs(x) < 4.0f && z < 4f) || (z > 10.5f && Mathf.Abs(x) < 5.5f)
                                   || (x > 7.5f && Mathf.Abs(z + 2.5f) < 4.0f));

            // Spawn points.
            var spawnRoot = new GameObject("Spawns").transform;
            var receiver = spawnRoot.gameObject.AddComponent<PortalSpawnReceiver>();
            receiver.SetReferences(player.transform, cam.GetComponent<ThirdPersonFollowCamera>());
            receiver.RegisterSpawnPoint("Default", CreateSpawnPoint(spawnRoot, terrain, "Spawn_Default", new Vector2(0f, -12f), 0f));
            receiver.RegisterSpawnPoint("FromVale", CreateSpawnPoint(spawnRoot, terrain, "Spawn_FromVale", new Vector2(0f, -22.5f), 0f));

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, scenePath);
            return $"  OK {scenePath} (Player_Prototipo.prefab salvo com 3 kits + NPCs + barreira + portal).";
        }

        // =====================================================================
        // FASE 2 — VALE DO CÓRREGO (Área de farm + boca da caverna do chefe)
        // =====================================================================
        private static string BuildFarmScene()
        {
            string scenePath = $"{ScenesDir}/Fase2_ValeDoCorrego.unity";
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            SetupLightingAndSky(
                sunRotation: Quaternion.Euler(36f, 45f, 0f),
                sunColor: new Color(1f, 0.95f, 0.84f),
                sunIntensity: 1.18f,
                ambientColor: new Color(0.54f, 0.62f, 0.66f),
                enableFog: true,
                fogColor: new Color(0.70f, 0.82f, 0.80f),
                fogDensity: 0.0065f,
                skyMatPath: "Assets/Terrain/Materials/VillageAfternoonSky.mat");

            Terrain terrain = CreateOrganicTerrain(
                name: "Terrain_Vale",
                assetPath: $"{TerrainOutDir}/TD_Fase2_ValeDoCorrego.asset",
                size: 140f,
                heightScale: 18f,
                flatRadius: 42f,
                hillStartRadius: 46f,
                pathControlPoints: new[]
                {
                    new Vector2(0f, -38f),
                    new Vector2(0f, -20f),
                    new Vector2(-4f, -6f),
                    new Vector2(4f, 10f),
                    new Vector2(0f, 26f),
                    new Vector2(0f, 38f)
                });

            GameObject player = InstantiateProtoPlayer(terrain, new Vector2(0f, -30f), 0f);
            Camera cam = CreateFollowCamera(player.transform);

            var worldRoot = new GameObject("Vale_Cenario").transform;

            // Estrada/cenário (evitando vale/11-arvore-redonda defeituosa) + córrego toon (ShoreLine).
            AddWaterSurface(worldRoot, "Corrego_ShoreLine", isDisc: false,
                new Vector3(0f, terrain.SampleHeight(new Vector3(0f, 0f, -18f)) + terrain.transform.position.y + 0.14f, -18f),
                new Vector3(92f, 1f, 7.6f));
            PlaceOnTerrain(worldRoot, $"{VilaDir}/vale/03-ponte.prefab", terrain, 0f, -18f, 90f, 1.0f, "Ponte_Entrada");
            ScatterWindGrass(worldRoot, terrain, count: 40, minR: 5.5f, maxR: 35f, seed: 202,
                exclude: (x, z) => (z > -22.8f && z < -13.2f) || (z > 28f && Mathf.Abs(x) < 7.5f));
            PlaceOnTerrain(worldRoot, $"{VilaDir}/vale/20-placa.prefab", terrain, 4.0f, -24f, 180f, 1.0f);
            PlaceOnTerrain(worldRoot, $"{VilaDir}/vale/01-moinho.prefab", terrain, -18f, 6f, 110f, 1.0f);
            PlaceOnTerrain(worldRoot, $"{VilaDir}/vale/23-roda-dagua.prefab", terrain, -13.5f, 4f, 110f, 1.0f);
            PlaceOnTerrain(worldRoot, $"{VilaDir}/vale/02-casa-fazenda.prefab", terrain, 18f, -4f, -110f, 1.0f);
            PlaceOnTerrain(worldRoot, $"{VilaDir}/vale/06-espantalho-robo.prefab", terrain, 10f, 2f, -150f, 1.0f);
            PlaceOnTerrain(worldRoot, $"{VilaDir}/vale/09-plantacao-milho.prefab", terrain, 12f, 8f, 0f, 1.0f);
            PlaceOnTerrain(worldRoot, $"{VilaDir}/vale/10-plantacao-flores.prefab", terrain, -10f, -8f, 25f, 1.0f);
            PlaceOnTerrain(worldRoot, $"{VilaDir}/vale/24-poco.prefab", terrain, 13f, -10f, 0f, 1.0f);
            PlaceOnTerrain(worldRoot, $"{VilaDir}/vale/25-barco.prefab", terrain, -8f, -18f, 35f, 1.0f);
            PlaceOnTerrain(worldRoot, $"{VilaDir}/vale/15-pedras-rio.prefab", terrain, 7f, -18f, 20f, 1.2f);
            PlaceOnTerrain(worldRoot, $"{VilaDir}/vale/16-tronco.prefab", terrain, -13f, 18f, 40f, 1.0f);
            PlaceOnTerrain(worldRoot, $"{VilaDir}/vale/17-lampiao-verde.prefab", terrain, -4.5f, -25f, 0f, 1.0f);
            PlaceOnTerrain(worldRoot, $"{VilaDir}/vale/17-lampiao-verde.prefab", terrain, 4.5f, 28f, 0f, 1.0f);

            // Anel de pedras grandes reforçando o limite do vale.
            for (int i = 0; i < 20; i++)
            {
                float ang = i * (360f / 20f) * Mathf.Deg2Rad;
                float r = 45f;
                PlaceOnTerrain(worldRoot, $"{VilaDir}/vale/14-pedra-grande.prefab", terrain,
                    Mathf.Cos(ang) * r, Mathf.Sin(ang) * r, i * 37f, 1.8f);
            }

            // Boca da caverna no Norte (portal para o covil do Troll fica à frente do BoxCollider).
            PlaceOnTerrain(worldRoot, $"{VilaDir}/vale/05-caverna-portal.prefab", terrain, 0f, 40f, 180f, 1.15f, "Caverna_CovilTroll");

            // Inimigos reais dos prefabs CC0.
            var enemyRoot = new GameObject("Inimigos").transform;
            // 4 Slimes na primeira clareira após a ponte.
            SpawnEnemy(enemyRoot, terrain, $"{EnemyDir}/PF_Inimigo_Slime.prefab", EnemyKind.Slime, new Vector2(-6f, -9f), 1.0f);
            SpawnEnemy(enemyRoot, terrain, $"{EnemyDir}/PF_Inimigo_Slime.prefab", EnemyKind.Slime, new Vector2(5f, -10f), 1.0f);
            SpawnEnemy(enemyRoot, terrain, $"{EnemyDir}/PF_Inimigo_Slime.prefab", EnemyKind.Slime, new Vector2(-2f, -3f), 1.0f);
            SpawnEnemy(enemyRoot, terrain, $"{EnemyDir}/PF_Inimigo_Slime.prefab", EnemyKind.Slime, new Vector2(7f, -2f), 1.0f);

            // 3 Goblins perto do moinho e plantação.
            SpawnEnemy(enemyRoot, terrain, $"{EnemyDir}/PF_Inimigo_Goblin.prefab", EnemyKind.Goblin, new Vector2(-9f, 8f), 1.0f);
            SpawnEnemy(enemyRoot, terrain, $"{EnemyDir}/PF_Inimigo_Goblin.prefab", EnemyKind.Goblin, new Vector2(4f, 11f), 1.0f);
            SpawnEnemy(enemyRoot, terrain, $"{EnemyDir}/PF_Inimigo_Goblin.prefab", EnemyKind.Goblin, new Vector2(9f, 15f), 1.0f);

            // 3 Demônios Voadores perto da subida para a caverna.
            SpawnEnemy(enemyRoot, terrain, $"{EnemyDir}/PF_Inimigo_DemonioVoador.prefab", EnemyKind.DemonioVoador, new Vector2(-7f, 22f), 1.0f);
            SpawnEnemy(enemyRoot, terrain, $"{EnemyDir}/PF_Inimigo_DemonioVoador.prefab", EnemyKind.DemonioVoador, new Vector2(6f, 24f), 1.0f);
            SpawnEnemy(enemyRoot, terrain, $"{EnemyDir}/PF_Inimigo_DemonioVoador.prefab", EnemyKind.DemonioVoador, new Vector2(0f, 27f), 1.0f);

            // Portais.
            CreatePortal(worldRoot, terrain, "Portal_VoltarVila", new Vector2(0f, -36.5f),
                targetScene: "Fase1_Vila", targetSpawnId: "FromVale",
                label: "Voltar à Vila", glowColor: new Color(0.25f, 0.9f, 0.55f));
            CreatePortal(worldRoot, terrain, "Portal_CovilTroll", new Vector2(0f, 32.2f),
                targetScene: "Fase3_CovilDoTroll", targetSpawnId: "FromVale",
                label: "Covil do Troll (Chefe)", glowColor: new Color(0.88f, 0.25f, 0.95f));

            // Spawn points.
            var spawnRoot = new GameObject("Spawns").transform;
            var receiver = spawnRoot.gameObject.AddComponent<PortalSpawnReceiver>();
            receiver.SetReferences(player.transform, cam.GetComponent<ThirdPersonFollowCamera>());
            receiver.RegisterSpawnPoint("FromVila", CreateSpawnPoint(spawnRoot, terrain, "Spawn_FromVila", new Vector2(0f, -30f), 0f));
            receiver.RegisterSpawnPoint("FromBoss", CreateSpawnPoint(spawnRoot, terrain, "Spawn_FromBoss", new Vector2(0f, 26f), 180f));

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, scenePath);
            return $"  OK {scenePath} (4 Slimes, 3 Goblins, 3 Demônios Voadores + caverna/portais).";
        }

        // =====================================================================
        // FASE 3 — COVIL DO TROLL (Arena fechada, chefe fixo nível 10)
        // =====================================================================
        private static string BuildBossArenaScene()
        {
            string scenePath = $"{ScenesDir}/Fase3_CovilDoTroll.unity";
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            SetupLightingAndSky(
                sunRotation: Quaternion.Euler(28f, -120f, 0f),
                sunColor: new Color(0.88f, 0.86f, 1.0f),
                sunIntensity: 1.25f,
                ambientColor: new Color(0.46f, 0.44f, 0.58f),
                enableFog: true,
                fogColor: new Color(0.18f, 0.16f, 0.28f),
                fogDensity: 0.008f,
                skyMatPath: null);

            Terrain terrain = CreateOrganicTerrain(
                name: "Terrain_Covil",
                assetPath: $"{TerrainOutDir}/TD_Fase3_CovilDoTroll.asset",
                size: 90f,
                heightScale: 14f,
                flatRadius: 19f,
                hillStartRadius: 21f,
                pathControlPoints: new[]
                {
                    new Vector2(0f, -14f),
                    new Vector2(0f, 0f),
                    new Vector2(0f, 10f)
                });

            GameObject player = InstantiateProtoPlayer(terrain, new Vector2(0f, -10.5f), 0f);
            Camera cam = CreateFollowCamera(player.transform);

            var worldRoot = new GameObject("Covil_Arena").transform;

            // Arena de runa: remove o BoxCollider sólido único para permitir andar dentro.
            GameObject arena = PlaceOnTerrain(worldRoot, $"{VilaDir}/morro/10-arena-runa.prefab", terrain, 0f, 0f, 180f, 1.8f, "Arena_Runa");
            if (arena != null)
            {
                foreach (var c in arena.GetComponentsInChildren<Collider>(true))
                    c.enabled = false;
                // Afunda a base da arena para que o disco rúnico central fique rente ao terreno (Y = +0.02m).
                float deckSum = 0f;
                int deckCount = 0;
                foreach (var mf in arena.GetComponentsInChildren<MeshFilter>(true))
                {
                    if (mf.sharedMesh == null) continue;
                    var verts = mf.sharedMesh.vertices;
                    for (int vi = 0; vi < verts.Length; vi++)
                    {
                        Vector3 w = mf.transform.TransformPoint(verts[vi]);
                        if (w.x * w.x + w.z * w.z < 25f) { deckSum += w.y; deckCount++; }
                    }
                }
                float deckY = deckCount > 0 ? deckSum / deckCount : 4.08f;
                float groundY = terrain.SampleHeight(arena.transform.position) + terrain.transform.position.y;
                Vector3 ap = arena.transform.position;
                arena.transform.position = new Vector3(ap.x, ap.y + (groundY + 0.02f - deckY), ap.z);
            }

            // Anel invisível + pedras ao redor para fechar a arena (raio 16 m).
            var wallRoot = new GameObject("Arena_Paredes").transform;
            wallRoot.SetParent(worldRoot, false);
            int segments = 16;
            for (int i = 0; i < segments; i++)
            {
                float ang = i * (360f / segments) * Mathf.Deg2Rad;
                float r = 16.5f;
                var w = new GameObject($"Wall_{i}");
                w.transform.SetParent(wallRoot, false);
                w.transform.position = SamplePos(terrain, Mathf.Cos(ang) * r, Mathf.Sin(ang) * r, 3.0f);
                w.transform.LookAt(SamplePos(terrain, 0f, 0f, 3.0f));
                var bc = w.AddComponent<BoxCollider>();
                bc.size = new Vector3(7.2f, 6.0f, 1.2f);

                PlaceOnTerrain(worldRoot, $"{VilaDir}/vale/14-pedra-grande.prefab", terrain,
                    Mathf.Cos(ang) * (r + 1.5f), Mathf.Sin(ang) * (r + 1.5f), i * 43f, 1.5f);
            }

            // Lampiões rúnicos marcando a entrada e os cantos.
            PlaceOnTerrain(worldRoot, $"{VilaDir}/vale/17-lampiao-verde.prefab", terrain, -5f, -11f, 0f, 1.1f);
            PlaceOnTerrain(worldRoot, $"{VilaDir}/vale/17-lampiao-verde.prefab", terrain, 5f, -11f, 0f, 1.1f);

            // Chefe Troll fixo no nível 10 (sem respawn).
            var enemyRoot = new GameObject("Chefe").transform;
            GameObject troll = SpawnEnemy(enemyRoot, terrain, $"{EnemyDir}/PF_Chefe_Troll.prefab", EnemyKind.Troll, new Vector2(0f, 8.5f), 1.0f);
            if (troll != null)
            {
                troll.transform.rotation = Quaternion.Euler(0f, 180f, 0f); // Olhando para o jogador
                var ec = troll.GetComponent<EnemyController>();
                ec?.Configure(EnemyKind.Troll, respawn: false, customAggro: 12.5f, customAttackRange: 3.1f, customSpeed: 3.5f);
            }

            // Portal de retorno atrás do jogador (sobre o disco da arena).
            CreatePortal(worldRoot, terrain, "Portal_VoltarVale", new Vector2(0f, -11.5f),
                targetScene: "Fase2_ValeDoCorrego", targetSpawnId: "FromBoss",
                label: "Voltar ao Vale", glowColor: new Color(0.25f, 0.9f, 0.55f));

            // Spawn points.
            var spawnRoot = new GameObject("Spawns").transform;
            var receiver = spawnRoot.gameObject.AddComponent<PortalSpawnReceiver>();
            receiver.SetReferences(player.transform, cam.GetComponent<ThirdPersonFollowCamera>());
            receiver.RegisterSpawnPoint("FromVale", CreateSpawnPoint(spawnRoot, terrain, "Spawn_FromVale", new Vector2(0f, -10.5f), 0f));

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, scenePath);
            return $"  OK {scenePath} (Arena de runa + Troll Nv 10 fixo + portal retorno).";
        }

        // =====================================================================
        // HELPERS
        // =====================================================================
        private static GameObject CreateInitialPlayerWithKits(Terrain terrain, Vector3 posXZ, float yaw)
        {
            var src = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerInTheGamePath);
            if (src == null) throw new InvalidOperationException($"Prefab não encontrado: {PlayerInTheGamePath}");

            var player = (GameObject)PrefabUtility.InstantiatePrefab(src);
            player.name = "Player";
            player.tag = "Player";
            PrefabUtility.UnpackPrefabInstance(player, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);

            float y = terrain.SampleHeight(posXZ) + terrain.transform.position.y;
            player.transform.position = new Vector3(posXZ.x, y + 0.05f, posXZ.z);
            player.transform.rotation = Quaternion.Euler(0f, yaw, 0f);

            // Equipa os 3 kits reais (Mago, Guerreiro, Arqueiro) via ClassKitsSetup.
            string kitResult = ClassKitsSetup.SetupAllKits();
            Debug.Log("[PrototypeWorldBuilder] ClassKitsSetup: " + kitResult);

            // Adiciona componentes do protótipo RPG.
            if (player.GetComponent<PlayerStats>() == null) player.AddComponent<PlayerStats>();
            if (player.GetComponent<PlayerCombat>() == null) player.AddComponent<PlayerCombat>();
            if (player.GetComponent<PrototypeHUD>() == null) player.AddComponent<PrototypeHUD>();
            if (player.GetComponent<GrassInteractor>() == null) player.AddComponent<GrassInteractor>();

            // Salva como prefab reutilizável separado (sem sobrescrever Player_InTheGame.prefab).
            PrefabUtility.SaveAsPrefabAssetAndConnect(player, PlayerProtoPath, InteractionMode.AutomatedAction);
            return player;
        }

        private static GameObject InstantiateProtoPlayer(Terrain terrain, Vector2 xz, float yaw)
        {
            var src = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerProtoPath);
            if (src == null) src = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerInTheGamePath);

            var player = (GameObject)PrefabUtility.InstantiatePrefab(src);
            player.name = "Player";
            player.tag = "Player";
            float y = terrain.SampleHeight(new Vector3(xz.x, 0f, xz.y)) + terrain.transform.position.y;
            player.transform.position = new Vector3(xz.x, y + 0.05f, xz.y);
            player.transform.rotation = Quaternion.Euler(0f, yaw, 0f);

            if (player.GetComponent<PlayerStats>() == null) player.AddComponent<PlayerStats>();
            if (player.GetComponent<PlayerCombat>() == null) player.AddComponent<PlayerCombat>();
            if (player.GetComponent<PrototypeHUD>() == null) player.AddComponent<PrototypeHUD>();
            if (player.GetComponent<GrassInteractor>() == null) player.AddComponent<GrassInteractor>();
            return player;
        }

        private static Camera CreateFollowCamera(Transform target)
        {
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 400f;
            cam.fieldOfView = 55f;
            camGo.AddComponent<AudioListener>();

            var follow = camGo.AddComponent<ThirdPersonFollowCamera>();
            follow.SetTarget(target);
            return cam;
        }

        private static void SetupLightingAndSky(
            Quaternion sunRotation, Color sunColor, float sunIntensity,
            Color ambientColor, bool enableFog, Color fogColor, float fogDensity,
            string skyMatPath)
        {
            var sunGo = new GameObject("Directional Light");
            sunGo.transform.rotation = sunRotation;
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = sunColor;
            sun.intensity = sunIntensity;
            sun.shadows = LightShadows.Soft;

            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = ambientColor;
            RenderSettings.fog = enableFog;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = fogColor;
            RenderSettings.fogDensity = fogDensity;

            if (!string.IsNullOrEmpty(skyMatPath))
            {
                var skyMat = AssetDatabase.LoadAssetAtPath<Material>(skyMatPath);
                if (skyMat != null) RenderSettings.skybox = skyMat;
            }
        }

        private static Terrain CreateOrganicTerrain(
            string name, string assetPath, float size, float heightScale,
            float flatRadius, float hillStartRadius, Vector2[] pathControlPoints)
        {
            if (AssetDatabase.LoadAssetAtPath<TerrainData>(assetPath) != null)
                AssetDatabase.DeleteAsset(assetPath);

            var td = new TerrainData();
            td.heightmapResolution = 129;
            td.alphamapResolution = 128;
            td.size = new Vector3(size, heightScale, size);

            // Heightmap: plano jogável no centro e colinas orgânicas nas bordas.
            int res = td.heightmapResolution;
            float[,] heights = new float[res, res];
            float half = size * 0.5f;

            for (int z = 0; z < res; z++)
            {
                for (int x = 0; x < res; x++)
                {
                    float wx = (x / (float)(res - 1)) * size - half;
                    float wz = (z / (float)(res - 1)) * size - half;
                    float dist = Mathf.Sqrt(wx * wx + wz * wz);

                    float hillT = Mathf.Clamp01((dist - flatRadius) / Mathf.Max(1f, half - flatRadius));
                    float noise = Mathf.PerlinNoise((wx + 200f) * 0.055f, (wz + 200f) * 0.055f);
                    float edgeHeight = Mathf.SmoothStep(0f, 1f, hillT) * (0.45f + 0.55f * noise);
                    heights[z, x] = edgeHeight;
                }
            }
            td.SetHeights(0, 0, heights);

            // Camadas reutilizadas do projeto.
            var layers = new List<TerrainLayer>();
            var lGrassBase = AssetDatabase.LoadAssetAtPath<TerrainLayer>("Assets/Terrain/Layers/TL_GrassBase.terrainlayer");
            var lGrassLight = AssetDatabase.LoadAssetAtPath<TerrainLayer>("Assets/Terrain/Layers/TL_GrassLight.terrainlayer");
            var lDirt = AssetDatabase.LoadAssetAtPath<TerrainLayer>("Assets/Terrain/Layers/TL_DirtPath.terrainlayer");
            var lRock = AssetDatabase.LoadAssetAtPath<TerrainLayer>("Assets/Terrain/Layers/TL_SlopeRock.terrainlayer");

            if (lGrassBase != null) layers.Add(lGrassBase);
            if (lGrassLight != null) layers.Add(lGrassLight);
            if (lDirt != null) layers.Add(lDirt);
            if (lRock != null) layers.Add(lRock);
            td.terrainLayers = layers.ToArray();

            if (layers.Count >= 4)
            {
                int aRes = td.alphamapResolution;
                float[,,] alpha = new float[aRes, aRes, layers.Count];

                for (int z = 0; z < aRes; z++)
                {
                    for (int x = 0; x < aRes; x++)
                    {
                        float wx = (x / (float)(aRes - 1)) * size - half;
                        float wz = (z / (float)(aRes - 1)) * size - half;
                        float dist = Mathf.Sqrt(wx * wx + wz * wz);

                        float pathWeight = ComputePathWeight(new Vector2(wx, wz), pathControlPoints, 3.6f);
                        float rockWeight = Mathf.Clamp01((dist - hillStartRadius) / 10f);
                        float grassVar = Mathf.PerlinNoise((wx + 50f) * 0.08f, (wz + 50f) * 0.08f);

                        float gBase = (1f - grassVar * 0.45f) * (1f - pathWeight) * (1f - rockWeight);
                        float gLight = (grassVar * 0.45f) * (1f - pathWeight) * (1f - rockWeight);
                        float dirt = pathWeight * (1f - rockWeight * 0.6f);
                        float rock = rockWeight;

                        float sum = Mathf.Max(0.0001f, gBase + gLight + dirt + rock);
                        alpha[z, x, 0] = gBase / sum;
                        alpha[z, x, 1] = gLight / sum;
                        alpha[z, x, 2] = dirt / sum;
                        alpha[z, x, 3] = rock / sum;
                    }
                }
                td.SetAlphamaps(0, 0, alpha);
            }

            AssetDatabase.CreateAsset(td, assetPath);

            GameObject tGo = Terrain.CreateTerrainGameObject(td);
            tGo.name = name;
            tGo.transform.position = new Vector3(-half, 0f, -half);
            var terrain = tGo.GetComponent<Terrain>();

            var mat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Terrain/Materials/VillageTerrain.mat");
            if (mat != null) terrain.materialTemplate = mat;

            return terrain;
        }

        private static float ComputePathWeight(Vector2 p, Vector2[] pts, float halfWidth)
        {
            if (pts == null || pts.Length < 2) return 0f;
            float minD = float.MaxValue;
            for (int i = 0; i < pts.Length - 1; i++)
            {
                Vector2 a = pts[i];
                Vector2 b = pts[i + 1];
                Vector2 ab = b - a;
                float t = ab.sqrMagnitude > 0.0001f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude) : 0f;
                float d = Vector2.Distance(p, a + ab * t);
                if (d < minD) minD = d;
            }
            // Corrige SmoothStep: Unity SmoothStep(from, to, t) espera t em [0, 1].
            float edgeT = Mathf.InverseLerp(halfWidth * 0.45f, halfWidth, minD);
            return 1f - Mathf.SmoothStep(0f, 1f, edgeT);
        }

        private static void BuildVillagePerimeterFence(Transform parent, Terrain terrain, float radius, float gateAngleDeg)
        {
            string fencePath = $"{VilaDir}/praca/15-cerca.prefab";
            int count = 44;
            for (int i = 0; i < count; i++)
            {
                float angleDeg = i * (360f / count) - 180f;
                // Deixa uma abertura limpa no portão Sul (~5.2 m).
                if (Mathf.Abs(Mathf.DeltaAngle(angleDeg, gateAngleDeg)) < 7.5f) continue;

                float rad = angleDeg * Mathf.Deg2Rad;
                float x = Mathf.Cos(rad) * radius;
                float z = Mathf.Sin(rad) * radius;
                float yaw = -angleDeg + 90f;
                PlaceOnTerrain(parent, fencePath, terrain, x, z, yaw, 1.25f);
            }
        }

        private static GameObject PlaceOnTerrain(Transform parent, string prefabPath, Terrain terrain, float x, float z, float yaw, float scale, string customName = null)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab == null)
            {
                // Aceita caminhos curtos sem o prefixo PF_ usado pelos prefabs da Vila.
                string dir = System.IO.Path.GetDirectoryName(prefabPath)?.Replace('\\', '/');
                string file = System.IO.Path.GetFileName(prefabPath);
                if (!string.IsNullOrEmpty(dir) && !file.StartsWith("PF_", StringComparison.Ordinal))
                {
                    prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{dir}/PF_{file}");
                }
            }
            if (prefab == null)
            {
                Debug.LogWarning($"[PrototypeWorldBuilder] Prefab não encontrado: {prefabPath}");
                return null;
            }

            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            if (!string.IsNullOrEmpty(customName)) go.name = customName;
            go.transform.SetParent(parent, false);
            float y = terrain.SampleHeight(new Vector3(x, 0f, z)) + terrain.transform.position.y;
            go.transform.position = new Vector3(x, y, z);
            go.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            go.transform.localScale = go.transform.localScale * scale;
            return go;
        }

        private static GameObject SpawnEnemy(Transform parent, Terrain terrain, string prefabPath, EnemyKind kind, Vector2 xz, float scale)
        {
            GameObject go = PlaceOnTerrain(parent, prefabPath, terrain, xz.x, xz.y, 180f, scale);
            if (go == null) return null;

            EnemyController ec = go.GetComponent<EnemyController>();
            if (ec == null) ec = go.AddComponent<EnemyController>();

            bool respawn = kind != EnemyKind.Troll;
            float speed = kind == EnemyKind.Slime ? 2.4f : (kind == EnemyKind.DemonioVoador ? 3.8f : 3.2f);
            ec.Configure(kind, respawn, customAggro: 11f, customAttackRange: 2.1f, customSpeed: speed);
            return go;
        }

        private static void CreateNpc(
            Transform parent, Terrain terrain, string objName, string displayName, NpcRole role,
            Vector2 xz, float yaw, Color bodyColor, Color accentColor, string[] lines = null)
        {
            var root = new GameObject(objName);
            root.transform.SetParent(parent, false);
            float y = terrain.SampleHeight(new Vector3(xz.x, 0f, xz.y)) + terrain.transform.position.y;
            root.transform.position = new Vector3(xz.x, y, xz.y);
            root.transform.rotation = Quaternion.Euler(0f, yaw, 0f);

            Material bodyMat = MakeLitMat($"Mat_Npc_{objName}_Body", bodyColor);
            Material skinMat = MakeLitMat("Mat_Npc_Skin", new Color(0.95f, 0.78f, 0.64f));
            Material accentMat = MakeLitMat($"Mat_Npc_{objName}_Accent", accentColor);

            // Corpo estilizado simples (distinto do Player para nunca confundir).
            var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "Body";
            body.transform.SetParent(root.transform, false);
            body.transform.localPosition = new Vector3(0f, 0.65f, 0f);
            body.transform.localScale = new Vector3(0.55f, 0.65f, 0.45f);
            body.GetComponent<Renderer>().sharedMaterial = bodyMat;

            var head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            head.name = "Head";
            head.transform.SetParent(root.transform, false);
            head.transform.localPosition = new Vector3(0f, 1.50f, 0f);
            head.transform.localScale = new Vector3(0.42f, 0.42f, 0.42f);
            head.GetComponent<Renderer>().sharedMaterial = skinMat;
            UnityEngine.Object.DestroyImmediate(head.GetComponent<Collider>());

            var badge = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            badge.name = "HatOrBadge";
            badge.transform.SetParent(root.transform, false);
            badge.transform.localPosition = new Vector3(0f, 1.76f, 0f);
            badge.transform.localScale = new Vector3(0.46f, 0.08f, 0.46f);
            badge.GetComponent<Renderer>().sharedMaterial = accentMat;
            UnityEngine.Object.DestroyImmediate(badge.GetComponent<Collider>());

            var npc = root.AddComponent<NpcInteractable>();
            npc.Configure(displayName, role, lines, 3.4f);
        }

        private static void CreatePortal(
            Transform parent, Terrain terrain, string name, Vector2 xz,
            string targetScene, string targetSpawnId, string label, Color glowColor)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            float y = terrain.SampleHeight(new Vector3(xz.x, 0f, xz.y)) + terrain.transform.position.y;
            go.transform.position = new Vector3(xz.x, y, xz.y);

            var box = go.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(3.6f, 3.4f, 3.2f);
            box.center = new Vector3(0f, 1.7f, 0f);

            var portal = go.AddComponent<ScenePortal>();
            portal.Configure(targetScene, targetSpawnId, label);

            // Marco visual luminoso simples salvo como asset para persistir na cena.
            var mat = MakeUnlitMat($"Mat_Portal_{name}", glowColor);

            var pad = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pad.name = "Visual_Pad";
            pad.transform.SetParent(go.transform, false);
            pad.transform.localPosition = new Vector3(0f, 0.06f, 0f);
            pad.transform.localScale = new Vector3(3.0f, 0.08f, 3.0f);
            pad.GetComponent<Renderer>().sharedMaterial = mat;
            UnityEngine.Object.DestroyImmediate(pad.GetComponent<Collider>());

            for (int side = -1; side <= 1; side += 2)
            {
                var pillar = GameObject.CreatePrimitive(PrimitiveType.Cube);
                pillar.name = side < 0 ? "Pillar_L" : "Pillar_R";
                pillar.transform.SetParent(go.transform, false);
                pillar.transform.localPosition = new Vector3(side * 1.55f, 1.5f, 0f);
                pillar.transform.localScale = new Vector3(0.22f, 3.0f, 0.22f);
                pillar.GetComponent<Renderer>().sharedMaterial = mat;
                UnityEngine.Object.DestroyImmediate(pillar.GetComponent<Collider>());
            }
        }

        private static Transform CreateSpawnPoint(Transform parent, Terrain terrain, string name, Vector2 xz, float yaw)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            float y = terrain.SampleHeight(new Vector3(xz.x, 0f, xz.y)) + terrain.transform.position.y;
            go.transform.position = new Vector3(xz.x, y + 0.08f, xz.y);
            go.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            return go.transform;
        }

        private static Vector3 SamplePos(Terrain terrain, float x, float z, float yOffset = 0f)
        {
            float y = terrain.SampleHeight(new Vector3(x, 0f, z)) + terrain.transform.position.y;
            return new Vector3(x, y + yOffset, z);
        }

        private static Material MakeLitMat(string assetName, Color color)
        {
            string dir = $"{TerrainOutDir}/Materials";
            EnsureFolder(dir);
            string path = $"{dir}/{assetName}.mat";
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null)
            {
                existing.color = color;
                if (existing.HasProperty("_BaseColor")) existing.SetColor("_BaseColor", color);
                EditorUtility.SetDirty(existing);
                return existing;
            }
            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
            mat.color = color;
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.25f);
            AssetDatabase.CreateAsset(mat, path);
            return mat;
        }

        private static Material MakeUnlitMat(string assetName, Color color)
        {
            string dir = $"{TerrainOutDir}/Materials";
            EnsureFolder(dir);
            string path = $"{dir}/{assetName}.mat";
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null)
            {
                existing.color = color;
                if (existing.HasProperty("_BaseColor")) existing.SetColor("_BaseColor", color);
                EditorUtility.SetDirty(existing);
                return existing;
            }
            var mat = new Material(Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color") ?? Shader.Find("Standard"));
            mat.color = color;
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            AssetDatabase.CreateAsset(mat, path);
            return mat;
        }

        private static void AddWaterSurface(Transform parent, string name, bool isDisc, Vector3 position, Vector3 scale)
        {
            var waterMat = AssetDatabase.LoadAssetAtPath<Material>(ShoreLineWaterMatPath);
            if (waterMat == null)
            {
                Debug.LogWarning($"[PrototypeWorldBuilder] Material ShoreLine não encontrado: {ShoreLineWaterMatPath}");
                return;
            }

            var water = GameObject.CreatePrimitive(isDisc ? PrimitiveType.Cylinder : PrimitiveType.Plane);
            water.name = name;
            water.transform.SetParent(parent, false);
            water.transform.position = position;
            // Plane padrão da Unity mede 10x10m; dividimos por 10 para bater em metros exatos.
            water.transform.localScale = isDisc ? scale : new Vector3(scale.x / 10f, 1f, scale.z / 10f);
            var col = water.GetComponent<Collider>();
            if (col != null) UnityEngine.Object.DestroyImmediate(col);
            var r = water.GetComponent<Renderer>();
            if (r != null)
            {
                r.sharedMaterial = waterMat;
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
        }

        private static void AddShopPotionDisplay(Transform parent, Terrain terrain, Vector2 centerXZ)
        {
            string[] bottles = {
                "potion_spherical.prefab", "potion_heart.prefab", "potion_hexagon.prefab",
                "potion_cone.prefab", "potion_cube.prefab", "potion_tube.prefab"
            };
            var redMat = MakeLitMat("Mat_Potion_Red_URP", new Color(0.92f, 0.16f, 0.24f));
            if (redMat.HasProperty("_Smoothness")) redMat.SetFloat("_Smoothness", 0.88f);
            var blueMat = MakeLitMat("Mat_Potion_Blue_URP", new Color(0.16f, 0.56f, 0.98f));
            if (blueMat.HasProperty("_Smoothness")) blueMat.SetFloat("_Smoothness", 0.88f);

            var group = new GameObject("Pocoes_Loja_ToonTastic").transform;
            group.SetParent(parent, false);
            float baseY = terrain.SampleHeight(new Vector3(centerXZ.x, 0f, centerXZ.y)) + terrain.transform.position.y;

            // Prateleira/mesa rústica discreta ao lado da Mercadora para exibir as poções bem visíveis.
            var table = GameObject.CreatePrimitive(PrimitiveType.Cube);
            table.name = "Bancada_Pocoes";
            table.transform.SetParent(group, false);
            table.transform.position = new Vector3(centerXZ.x, baseY + 0.45f, centerXZ.y - 1.85f);
            table.transform.localScale = new Vector3(2.2f, 0.9f, 0.65f);
            table.GetComponent<Renderer>().sharedMaterial = MakeLitMat("Mat_ShopTableWood", new Color(0.46f, 0.28f, 0.16f));

            for (int i = 0; i < bottles.Length; i++)
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{PotionBottlesDir}/{bottles[i]}");
                if (prefab == null) continue;
                var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                go.transform.SetParent(group, false);
                float offsetX = -0.85f + i * 0.34f;
                go.transform.position = new Vector3(centerXZ.x + offsetX, baseY + 0.91f, centerXZ.y - 1.85f);
                go.transform.localScale = Vector3.one * 0.42f;
                foreach (var c in go.GetComponentsInChildren<Collider>(true)) c.enabled = false;
                var targetMat = (i % 2 == 0) ? redMat : blueMat;
                if (targetMat != null)
                {
                    foreach (var r in go.GetComponentsInChildren<Renderer>(true))
                    {
                        r.sharedMaterial = targetMat;
                    }
                }
            }
        }

        private static void ScatterWindGrass(Transform parent, Terrain terrain, int count, float minR, float maxR, int seed, Func<float, float, bool> exclude)
        {
            var grassPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(WindGrassPrefabPath);
            if (grassPrefab == null)
            {
                Debug.LogWarning($"[PrototypeWorldBuilder] Grass_Patch não encontrado: {WindGrassPrefabPath}");
                return;
            }

            var grassMatCopy = EnsureLushGrassMaterial();
            var group = new GameObject("Grama_WindGrass").transform;
            group.SetParent(parent, false);
            var rng = new System.Random(seed);
            int placed = 0;
            int guard = 0;
            while (placed < count && guard < count * 8)
            {
                guard++;
                float ang = (float)(rng.NextDouble() * Math.PI * 2.0);
                float r = minR + (float)Math.Sqrt(rng.NextDouble()) * (maxR - minR);
                float x = Mathf.Cos(ang) * r;
                float z = Mathf.Sin(ang) * r;
                if (exclude != null && exclude(x, z)) continue;

                var go = (GameObject)PrefabUtility.InstantiatePrefab(grassPrefab);
                go.transform.SetParent(group, false);
                float y = terrain.SampleHeight(new Vector3(x, 0f, z)) + terrain.transform.position.y;
                go.transform.position = new Vector3(x, y, z);
                go.transform.rotation = Quaternion.Euler(0f, (float)(rng.NextDouble() * 360.0), 0f);
                foreach (var c in go.GetComponentsInChildren<Collider>(true)) c.enabled = false;
                if (grassMatCopy != null)
                {
                    foreach (var ren in go.GetComponentsInChildren<Renderer>(true))
                        ren.sharedMaterial = grassMatCopy;
                }
                placed++;
            }
        }

        private static Material EnsureLushGrassMaterial()
        {
            string dir = $"{TerrainOutDir}/Materials";
            EnsureFolder(dir);
            string dstPath = $"{dir}/Mat_WindGrass_URP.mat";
            var existing = AssetDatabase.LoadAssetAtPath<Material>(dstPath);
            if (existing == null)
            {
                var src = AssetDatabase.LoadAssetAtPath<Material>("Assets/Nyxis_GrassInteractionSystem/Mat/Custom_URP_Genshin_Grass_Unity6.mat");
                if (src == null) return null;
                existing = new Material(src);
                AssetDatabase.CreateAsset(existing, dstPath);
            }
            if (existing.HasProperty("_BottomColor")) existing.SetColor("_BottomColor", new Color(0.14f, 0.42f, 0.14f, 1f));
            if (existing.HasProperty("_TopColor")) existing.SetColor("_TopColor", new Color(0.50f, 0.88f, 0.30f, 1f));
            if (existing.HasProperty("_ShadowTint")) existing.SetColor("_ShadowTint", new Color(0.10f, 0.28f, 0.18f, 1f));
            EditorUtility.SetDirty(existing);
            return existing;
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
