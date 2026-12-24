using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace InTheGame.Editor.Terrain
{
    /// <summary>
    /// Orquestra a construção completa do chão orgânico da vila na cena ativa:
    /// texturas seamless, TerrainData (heightmap, splatmap e detalhes instanciados),
    /// Terrain object, luz de fim de tarde e skybox claro.
    /// </summary>
    public static class VillageTerrainBuilder
    {
        private const string TerrainRootFolder = "Assets/Terrain";
        private const string ConfigAssetPath = TerrainRootFolder + "/VillageTerrainConfig.asset";
        private const string TerrainDataAssetPath = TerrainRootFolder + "/VillageTerrainData.asset";
        private const string TerrainMaterialAssetPath = TerrainRootFolder + "/Materials/VillageTerrain.mat";
        private const string SkyMaterialAssetPath = TerrainRootFolder + "/Materials/VillageAfternoonSky.mat";
        private const string LayersFolder = TerrainRootFolder + "/Layers";
        private const string TexturesFolder = TerrainRootFolder + "/Textures";
        private const string MaterialsFolder = TerrainRootFolder + "/Materials";
        private const string TerrainObjectName = "VillageTerrain";

        [MenuItem("InTheGame/Terrain/Rebuild Village Terrain")]
        public static void BuildDefaultVillageTerrain()
        {
            EnsureFolder(TerrainRootFolder);
            EnsureFolder(LayersFolder);
            EnsureFolder(TexturesFolder);
            EnsureFolder(MaterialsFolder);

            VillageTerrainConfig config = LoadOrCreateConfig();
            StylizedTextureGenerator.TerrainTextureSet textures = StylizedTextureGenerator.GenerateAll(config, TexturesFolder);
            VillageDetailMeshGenerator.DetailPrefabSet detailPrefabs = VillageDetailMeshGenerator.GenerateAll(TerrainRootFolder);

            TerrainLayer[] layers = CreateOrUpdateTerrainLayers(config, textures);
            Material terrainMat = CreateOrUpdateTerrainMaterial();
            TerrainData terrainData = CreateOrUpdateTerrainData(config, layers, detailPrefabs);

            UnityEngine.Terrain terrain = EnsureTerrainGameObject(config, terrainData, terrainMat);
            ApplyAfternoonLightingAndSky(config);

            terrain.Flush();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());

            Debug.Log("[VillageTerrainBuilder] Terreno orgânico da vila gerado com sucesso (120x120 m).");
        }

        private static VillageTerrainConfig LoadOrCreateConfig()
        {
            VillageTerrainConfig config = AssetDatabase.LoadAssetAtPath<VillageTerrainConfig>(ConfigAssetPath);
            if (config == null)
            {
                config = ScriptableObject.CreateInstance<VillageTerrainConfig>();
                AssetDatabase.CreateAsset(config, ConfigAssetPath);
                EditorUtility.SetDirty(config);
            }
            return config;
        }

        public static void RecreateConfigAndRebuild()
        {
            if (AssetDatabase.LoadAssetAtPath<VillageTerrainConfig>(ConfigAssetPath) != null)
            {
                AssetDatabase.DeleteAsset(ConfigAssetPath);
            }
            BuildDefaultVillageTerrain();
        }

        private static TerrainLayer[] CreateOrUpdateTerrainLayers(
            VillageTerrainConfig config,
            StylizedTextureGenerator.TerrainTextureSet textures)
        {
            return new[]
            {
                SaveOrUpdateLayer($"{LayersFolder}/TL_GrassBase.terrainlayer", textures.grassBase, config.grassTileSize),
                SaveOrUpdateLayer($"{LayersFolder}/TL_GrassLight.terrainlayer", textures.grassLight, config.grassTileSize * 1.15f),
                SaveOrUpdateLayer($"{LayersFolder}/TL_DirtPath.terrainlayer", textures.dirtPath, config.dirtTileSize),
                SaveOrUpdateLayer($"{LayersFolder}/TL_SlopeRock.terrainlayer", textures.slopeRock, config.rockTileSize)
            };
        }

        private static TerrainLayer SaveOrUpdateLayer(string assetPath, Texture2D diffuse, float tileSize)
        {
            TerrainLayer layer = AssetDatabase.LoadAssetAtPath<TerrainLayer>(assetPath);
            if (layer == null)
            {
                layer = new TerrainLayer();
                AssetDatabase.CreateAsset(layer, assetPath);
            }

            layer.diffuseTexture = diffuse;
            layer.tileSize = new Vector2(tileSize, tileSize);
            layer.tileOffset = Vector2.zero;
            layer.smoothness = 0f;
            layer.metallic = 0f;
            layer.specular = Color.black;
            layer.diffuseRemapMin = Vector4.zero;
            layer.diffuseRemapMax = Vector4.one;
            layer.maskMapRemapMin = Vector4.zero;
            layer.maskMapRemapMax = Vector4.zero;
            EditorUtility.SetDirty(layer);
            return layer;
        }

        private static Material CreateOrUpdateTerrainMaterial()
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Terrain/Lit");
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(TerrainMaterialAssetPath);
            if (mat == null)
            {
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, TerrainMaterialAssetPath);
            }
            else if (mat.shader != shader)
            {
                mat.shader = shader;
            }

            if (mat.HasProperty("_SpecularHighlights"))
            {
                mat.SetFloat("_SpecularHighlights", 0f);
            }
            if (mat.HasProperty("_EnvironmentReflections"))
            {
                mat.SetFloat("_EnvironmentReflections", 0f);
            }

            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static TerrainData CreateOrUpdateTerrainData(
            VillageTerrainConfig config,
            TerrainLayer[] layers,
            VillageDetailMeshGenerator.DetailPrefabSet detailPrefabs)
        {
            TerrainData data = AssetDatabase.LoadAssetAtPath<TerrainData>(TerrainDataAssetPath);
            if (data == null)
            {
                data = new TerrainData();
                AssetDatabase.CreateAsset(data, TerrainDataAssetPath);
            }

            data.heightmapResolution = config.heightmapResolution;
            data.size = new Vector3(config.terrainWidth, config.terrainMaxHeight, config.terrainLength);
            data.alphamapResolution = config.alphamapResolution;
            data.terrainLayers = layers;

            List<Vector2> sampledPath = SampleCatmullRomPath(config.pathControlPoints, 24);
            float seedOffsetX = (config.seed % 997) * 1.37f;
            float seedOffsetZ = (config.seed % 991) * 1.73f;

            PaintHeightmap(data, config, sampledPath, seedOffsetX, seedOffsetZ);
            float[,,] splat = PaintSplatmap(data, config, sampledPath, seedOffsetX, seedOffsetZ);
            PopulateDetails(data, config, detailPrefabs, splat, seedOffsetX, seedOffsetZ);

            EditorUtility.SetDirty(data);
            return data;
        }

        private static void PaintHeightmap(
            TerrainData data,
            VillageTerrainConfig config,
            List<Vector2> sampledPath,
            float offsetX,
            float offsetZ)
        {
            int res = data.heightmapResolution;
            var heights = new float[res, res];

            float halfW = config.terrainWidth * 0.5f;
            float halfL = config.terrainLength * 0.5f;

            for (int iz = 0; iz < res; iz++)
            {
                float v = iz / (float)(res - 1);
                float wz = v * config.terrainLength - halfL;

                for (int ix = 0; ix < res; ix++)
                {
                    float u = ix / (float)(res - 1);
                    float wx = u * config.terrainWidth - halfW;

                    // Distorção radial orgânica para evitar vale circular ou quadrado.
                    float radialWarp = (Mathf.PerlinNoise(wx * 0.026f + offsetX, wz * 0.026f + offsetZ) - 0.5f) * 18f;
                    float distCenter = new Vector2(wx, wz).magnitude + radialWarp;

                    float edgeFactor = SmoothStep01(config.villageFlatRadius, config.villageFlatRadius + config.hillTransitionWidth, distCenter);

                    float hillNoise = FbmPerlin(wx * 0.028f + offsetX + 17f, wz * 0.028f + offsetZ + 31f, 3, 0.5f);
                    float secondaryHill = FbmPerlin(wx * 0.055f + offsetX - 23f, wz * 0.055f + offsetZ + 43f, 2, 0.45f);
                    float edgeHills = (0.28f + hillNoise * 0.72f + secondaryHill * 0.18f) * config.maxEdgeHillHeight * edgeFactor;

                    // Pequena ondulação contínua no centro para que nada pareça um plano artificial.
                    float centerNoise = (FbmPerlin(wx * 0.042f + offsetX + 71f, wz * 0.042f + offsetZ - 19f, 2, 0.5f) - 0.5f) * 2f;
                    float undulation = centerNoise * config.centralUndulation * (1f - 0.35f * edgeFactor);

                    // Suaviza o relevo ao redor do caminho curvo para caminhada confortável e sem fenda abrupta.
                    float pathDist = DistanceToPolyline(new Vector2(wx, wz), sampledPath);
                    float pathFlatten = 1f - SmoothStep01(config.pathHalfWidth + 1.5f, config.pathHalfWidth + 13.5f, pathDist);

                    float heightMeters = config.baseElevation + edgeHills * (1f - pathFlatten * 0.48f) + undulation * (1f - pathFlatten * 0.40f);
                    heights[iz, ix] = Mathf.Clamp01(heightMeters / config.terrainMaxHeight);
                }
            }

            data.SetHeights(0, 0, heights);
        }

        private static float[,,] PaintSplatmap(
            TerrainData data,
            VillageTerrainConfig config,
            List<Vector2> sampledPath,
            float offsetX,
            float offsetZ)
        {
            int res = data.alphamapResolution;
            var splat = new float[res, res, 4];

            float halfW = config.terrainWidth * 0.5f;
            float halfL = config.terrainLength * 0.5f;

            for (int iz = 0; iz < res; iz++)
            {
                float v = (iz + 0.5f) / res;
                float wz = v * config.terrainLength - halfL;

                for (int ix = 0; ix < res; ix++)
                {
                    float u = (ix + 0.5f) / res;
                    float wx = u * config.terrainWidth - halfW;
                    Vector2 p = new Vector2(wx, wz);

                    // Ruído macio para bordas orgânicas do caminho e da praça.
                    float edgeNoise = (FbmPerlin(wx * 0.14f + offsetX + 11f, wz * 0.14f + offsetZ + 5f, 2, 0.5f) - 0.5f) * 2.1f;
                    float pathDist = DistanceToPolyline(p, sampledPath) + edgeNoise * 0.65f;
                    float pathMask = 1f - SmoothStep01(config.pathHalfWidth, config.pathHalfWidth + config.pathEdgeBlendWidth, pathDist);

                    float plazaDist = Vector2.Distance(p, config.plazaCenter) + edgeNoise * 1.15f;
                    float plazaMask = 1f - SmoothStep01(config.plazaRadius, config.plazaRadius + config.plazaBlendWidth, plazaDist);
                    float dirtWeight = Mathf.Max(pathMask, plazaMask);

                    // Pedra nas encostas mais íngremes, com transição suave e orgânica.
                    float steepness = data.GetSteepness(u, v);
                    float rockNoise = (Mathf.PerlinNoise(wx * 0.08f + offsetX - 37f, wz * 0.08f + offsetZ + 29f) - 0.5f) * 5.5f;
                    float rockMask = SmoothStep01(config.rockStartSlopeDegrees, config.rockFullSlopeDegrees, steepness + rockNoise);
                    float rockWeight = rockMask * (1f - dirtWeight * 0.85f);

                    // Manchas de grama clara distribuídas organicamente sobre a grama base.
                    float remaining = Mathf.Clamp01(1f - dirtWeight - rockWeight);
                    float patchNoise = FbmPerlin(wx * 0.052f + offsetX + 101f, wz * 0.052f + offsetZ + 67f, 3, 0.5f);
                    float lightRatio = SmoothStep01(0.46f, 0.72f, patchNoise);

                    float grassLightWeight = remaining * lightRatio;
                    float grassBaseWeight = remaining - grassLightWeight;

                    float total = grassBaseWeight + grassLightWeight + dirtWeight + rockWeight;
                    if (total > 0.0001f)
                    {
                        float inv = 1f / total;
                        grassBaseWeight *= inv;
                        grassLightWeight *= inv;
                        dirtWeight *= inv;
                        rockWeight *= inv;
                    }
                    else
                    {
                        grassBaseWeight = 1f;
                    }

                    // Ordem obrigatória na Unity: splat[z, x, layer].
                    splat[iz, ix, 0] = grassBaseWeight;
                    splat[iz, ix, 1] = grassLightWeight;
                    splat[iz, ix, 2] = dirtWeight;
                    splat[iz, ix, 3] = rockWeight;
                }
            }

            data.SetAlphamaps(0, 0, splat);
            return splat;
        }

        private static void PopulateDetails(
            TerrainData data,
            VillageTerrainConfig config,
            VillageDetailMeshGenerator.DetailPrefabSet prefabs,
            float[,,] splat,
            float offsetX,
            float offsetZ)
        {
            data.SetDetailScatterMode(DetailScatterMode.InstanceCountMode);
            data.SetDetailResolution(config.detailResolution, config.detailResolutionPerPatch);

            var grassProto = new DetailPrototype
            {
                prototype = prefabs.grassTuft,
                usePrototypeMesh = true,
                useInstancing = true,
                renderMode = DetailRenderMode.VertexLit,
                minWidth = 0.85f,
                maxWidth = 1.35f,
                minHeight = 0.8f,
                maxHeight = 1.45f,
                noiseSpread = 0.35f,
                healthyColor = Color.white,
                dryColor = new Color(0.92f, 0.96f, 0.78f, 1f)
            };

            var pebbleProto = new DetailPrototype
            {
                prototype = prefabs.smallPebble,
                usePrototypeMesh = true,
                useInstancing = true,
                renderMode = DetailRenderMode.VertexLit,
                minWidth = 0.75f,
                maxWidth = 1.55f,
                minHeight = 0.7f,
                maxHeight = 1.25f,
                noiseSpread = 0.4f,
                healthyColor = Color.white,
                dryColor = new Color(0.90f, 0.88f, 0.84f, 1f)
            };

            var flowerProto = new DetailPrototype
            {
                prototype = prefabs.wildflower,
                usePrototypeMesh = true,
                useInstancing = true,
                renderMode = DetailRenderMode.VertexLit,
                minWidth = 0.85f,
                maxWidth = 1.25f,
                minHeight = 0.85f,
                maxHeight = 1.2f,
                noiseSpread = 0.3f,
                healthyColor = Color.white,
                dryColor = new Color(1f, 0.95f, 0.82f, 1f)
            };

            data.detailPrototypes = new[] { grassProto, pebbleProto, flowerProto };

            int dRes = config.detailResolution;
            int aRes = config.alphamapResolution;

            var grassMap = new int[dRes, dRes];
            var pebbleMap = new int[dRes, dRes];
            var flowerMap = new int[dRes, dRes];

            var rng = new System.Random(config.seed + 404);

            for (int iz = 0; iz < dRes; iz++)
            {
                float v = (iz + 0.5f) / dRes;
                int az = Mathf.Clamp(Mathf.FloorToInt(v * aRes), 0, aRes - 1);
                bool nearBorderZ = v < 0.03f || v > 0.97f;

                for (int ix = 0; ix < dRes; ix++)
                {
                    float u = (ix + 0.5f) / dRes;
                    int ax = Mathf.Clamp(Mathf.FloorToInt(u * aRes), 0, aRes - 1);
                    bool nearBorderX = u < 0.03f || u > 0.97f;

                    if (nearBorderX || nearBorderZ)
                    {
                        continue;
                    }

                    float grassLight = splat[az, ax, 1];
                    float dirt = splat[az, ax, 2];
                    float rock = splat[az, ax, 3];

                    // Nunca nasce no caminho ou em encostas de pedra.
                    if (dirt > config.maxDirtWeightForDetails || rock > config.maxRockWeightForDetails)
                    {
                        continue;
                    }

                    float cluster = Mathf.PerlinNoise(u * 10f + offsetX, v * 10f + offsetZ);
                    float roll = (float)rng.NextDouble();

                    // Grama em densidade moderada (InstanceCountMode: 0..1 por célula já rende bastante em 256x256).
                    if (cluster > 0.42f && roll < 0.14f)
                    {
                        grassMap[iz, ix] = (cluster > 0.70f && roll < 0.05f) ? 2 : 1;
                    }

                    // Pedrinhas esparsas próximas a transição/encosta suave.
                    float pebbleRoll = (float)rng.NextDouble();
                    float pebbleChance = config.pebbleSpawnChance * (rock > 0.1f ? 0.55f : 0.12f);
                    if (pebbleRoll < pebbleChance)
                    {
                        pebbleMap[iz, ix] = 1;
                    }

                    // Flores em pequenos agrupamentos preferencialmente na grama clara.
                    float flowerNoise = Mathf.PerlinNoise(u * 14f + offsetX + 55f, v * 14f + offsetZ - 33f);
                    float flowerRoll = (float)rng.NextDouble();
                    float flowerBonus = Mathf.Lerp(0.25f, 0.85f, grassLight);
                    if (flowerNoise > 0.62f && flowerRoll < config.flowerSpawnChance * flowerBonus * 0.45f)
                    {
                        flowerMap[iz, ix] = 1;
                    }
                }
            }

            data.SetDetailLayer(0, 0, 0, grassMap);
            data.SetDetailLayer(0, 0, 1, pebbleMap);
            data.SetDetailLayer(0, 0, 2, flowerMap);
            data.RefreshPrototypes();
        }

        private static UnityEngine.Terrain EnsureTerrainGameObject(
            VillageTerrainConfig config,
            TerrainData data,
            Material material)
        {
            GameObject go = GameObject.Find(TerrainObjectName);
            if (go == null)
            {
                go = new GameObject(TerrainObjectName);
            }

            go.transform.position = new Vector3(-config.terrainWidth * 0.5f, 0f, -config.terrainLength * 0.5f);
            go.transform.rotation = Quaternion.identity;
            go.transform.localScale = Vector3.one;

            UnityEngine.Terrain terrain = go.GetComponent<UnityEngine.Terrain>();
            if (terrain == null)
            {
                terrain = go.AddComponent<UnityEngine.Terrain>();
            }

            TerrainCollider collider = go.GetComponent<TerrainCollider>();
            if (collider == null)
            {
                collider = go.AddComponent<TerrainCollider>();
            }

            terrain.terrainData = data;
            collider.terrainData = data;
            terrain.materialTemplate = material;
            terrain.detailObjectDistance = config.detailObjectDistance;
            terrain.detailObjectDensity = 1f;
            terrain.drawInstanced = true;
            terrain.shadowCastingMode = ShadowCastingMode.On;
            terrain.basemapDistance = 200f;
            terrain.heightmapPixelError = 4f;

            return terrain;
        }

        private static void ApplyAfternoonLightingAndSky(VillageTerrainConfig config)
        {
            Light sun = GameObject.Find("Directional Light")?.GetComponent<Light>();
            if (sun == null)
            {
                var sunGo = new GameObject("Directional Light");
                sun = sunGo.AddComponent<Light>();
                sun.type = LightType.Directional;
            }

            sun.transform.rotation = Quaternion.Euler(config.sunEulerAngles);
            sun.color = config.sunColor;
            sun.intensity = config.sunIntensity;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = config.shadowStrength;

            Shader skyShader = Shader.Find("Skybox/Procedural");
            if (skyShader != null)
            {
                Material skyMat = AssetDatabase.LoadAssetAtPath<Material>(SkyMaterialAssetPath);
                if (skyMat == null)
                {
                    skyMat = new Material(skyShader);
                    AssetDatabase.CreateAsset(skyMat, SkyMaterialAssetPath);
                }
                else if (skyMat.shader != skyShader)
                {
                    skyMat.shader = skyShader;
                }

                skyMat.SetFloat("_SunDisk", 2f);
                skyMat.SetFloat("_SunSize", 0.045f);
                skyMat.SetFloat("_AtmosphereThickness", config.atmosphereThickness);
                skyMat.SetColor("_SkyTint", config.skyTint);
                skyMat.SetColor("_GroundColor", config.groundColor);
                skyMat.SetFloat("_Exposure", config.skyExposure);
                EditorUtility.SetDirty(skyMat);

                RenderSettings.skybox = skyMat;
            }

            RenderSettings.sun = sun;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.68f, 0.82f, 0.96f, 1f);
            RenderSettings.ambientEquatorColor = new Color(0.84f, 0.80f, 0.70f, 1f);
            RenderSettings.ambientGroundColor = new Color(0.46f, 0.54f, 0.36f, 1f);

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = config.fogColor;
            RenderSettings.fogStartDistance = config.fogStartDistance;
            RenderSettings.fogEndDistance = config.fogEndDistance;
        }

        private static List<Vector2> SampleCatmullRomPath(List<Vector2> controlPoints, int subdivisionsPerSegment)
        {
            var result = new List<Vector2>();
            if (controlPoints == null || controlPoints.Count < 2)
            {
                return result;
            }

            int count = controlPoints.Count;
            for (int i = 0; i < count - 1; i++)
            {
                Vector2 p0 = controlPoints[Mathf.Max(0, i - 1)];
                Vector2 p1 = controlPoints[i];
                Vector2 p2 = controlPoints[i + 1];
                Vector2 p3 = controlPoints[Mathf.Min(count - 1, i + 2)];

                for (int s = 0; s < subdivisionsPerSegment; s++)
                {
                    float t = s / (float)subdivisionsPerSegment;
                    result.Add(CatmullRom(p0, p1, p2, p3, t));
                }
            }

            result.Add(controlPoints[count - 1]);
            return result;
        }

        private static Vector2 CatmullRom(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, float t)
        {
            float t2 = t * t;
            float t3 = t2 * t;
            return 0.5f * (
                (2f * p1) +
                (-p0 + p2) * t +
                (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 +
                (-p0 + 3f * p1 - 3f * p2 + p3) * t3);
        }

        private static float DistanceToPolyline(Vector2 p, List<Vector2> polyline)
        {
            if (polyline == null || polyline.Count == 0)
            {
                return float.MaxValue;
            }

            float minDistSq = float.MaxValue;
            for (int i = 0; i < polyline.Count - 1; i++)
            {
                Vector2 a = polyline[i];
                Vector2 b = polyline[i + 1];
                Vector2 ab = b - a;
                float lenSq = ab.sqrMagnitude;
                float t = lenSq > 0.0001f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / lenSq) : 0f;
                Vector2 proj = a + ab * t;
                float dSq = (p - proj).sqrMagnitude;
                if (dSq < minDistSq)
                {
                    minDistSq = dSq;
                }
            }

            return Mathf.Sqrt(minDistSq);
        }

        private static float FbmPerlin(float x, float z, int octaves, float persistence)
        {
            float sum = 0f;
            float amplitude = 1f;
            float frequency = 1f;
            float norm = 0f;

            for (int i = 0; i < octaves; i++)
            {
                sum += Mathf.PerlinNoise(x * frequency, z * frequency) * amplitude;
                norm += amplitude;
                amplitude *= persistence;
                frequency *= 2f;
            }

            return sum / Mathf.Max(0.0001f, norm);
        }

        private static float SmoothStep01(float edge0, float edge1, float x)
        {
            if (Mathf.Approximately(edge0, edge1))
            {
                return x < edge0 ? 0f : 1f;
            }
            float t = Mathf.Clamp01((x - edge0) / (edge1 - edge0));
            return t * t * (3f - 2f * t);
        }

        private static void EnsureFolder(string assetPath)
        {
            if (AssetDatabase.IsValidFolder(assetPath))
            {
                return;
            }

            string[] parts = assetPath.Split('/');
            string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = $"{current}/{parts[i]}";
                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(current, parts[i]);
                }
                current = next;
            }
        }
    }
}
