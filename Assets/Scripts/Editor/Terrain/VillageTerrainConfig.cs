using System.Collections.Generic;
using UnityEngine;

namespace InTheGame.Editor.Terrain
{
    /// <summary>
    /// Configuração serializável para geração procedural do terreno orgânico da vila.
    /// Mantém parâmetros de dimensão, relevo, caminho, paleta toon, detalhes e luz
    /// centralizados em um ScriptableObject, evitando valores espalhados no código.
    /// </summary>
    [CreateAssetMenu(fileName = "VillageTerrainConfig", menuName = "InTheGame/Terrain/Village Terrain Config")]
    public sealed class VillageTerrainConfig : ScriptableObject
    {
        [Header("Dimensões e resolução")]
        public float terrainWidth = 120f;
        public float terrainLength = 120f;
        public float terrainMaxHeight = 18f;
        public int heightmapResolution = 513;
        public int alphamapResolution = 512;
        public int detailResolution = 256;
        public int detailResolutionPerPatch = 16;

        [Header("Determinismo")]
        public int seed = 20261224;

        [Header("Relevo orgânico")]
        public float villageFlatRadius = 20f;
        public float hillTransitionWidth = 36f;
        public float maxEdgeHillHeight = 5.2f;
        public float centralUndulation = 0.65f;
        public float baseElevation = 1.6f;

        [Header("Caminho curvo e praça central (coordenadas locais X,Z em metros)")]
        public List<Vector2> pathControlPoints = new List<Vector2>
        {
            new Vector2(-38f, -54f),
            new Vector2(-12f, -38f),
            new Vector2(-20f, -16f),
            new Vector2(0f, -2f),
            new Vector2(18f, 12f),
            new Vector2(6f, 34f),
            new Vector2(28f, 54f)
        };

        public float pathHalfWidth = 2.0f;
        public float pathEdgeBlendWidth = 2.3f;
        public Vector2 plazaCenter = new Vector2(1f, -1f);
        public float plazaRadius = 6.8f;
        public float plazaBlendWidth = 2.8f;

        [Header("Encostas e manchas")]
        public float rockStartSlopeDegrees = 19f;
        public float rockFullSlopeDegrees = 33f;

        [Header("Paleta toon ocidental")]
        public Color grassBaseColor = new Color(0.325f, 0.592f, 0.243f, 1f);   // #53973E
        public Color grassLightColor = new Color(0.514f, 0.745f, 0.267f, 1f);  // #83BE44
        public Color dirtPathColor = new Color(0.761f, 0.588f, 0.388f, 1f);    // #C29663
        public Color slopeRockColor = new Color(0.569f, 0.537f, 0.486f, 1f);   // #91897C

        [Header("Texturas estilizadas")]
        public int textureSize = 512;
        public float grassTileSize = 14f;
        public float dirtTileSize = 10f;
        public float rockTileSize = 11f;

        [Header("Detalhes (instâncias leves)")]
        public float detailObjectDistance = 95f;
        public float maxDirtWeightForDetails = 0.20f;
        public float maxRockWeightForDetails = 0.55f;
        [Range(1, 5)] public int grassMaxDensity = 4;
        [Range(0f, 1f)] public float pebbleSpawnChance = 0.14f;
        [Range(0f, 1f)] public float flowerSpawnChance = 0.28f;

        [Header("Iluminação de fim de tarde")]
        public Vector3 sunEulerAngles = new Vector3(24f, -42f, 0f);
        public Color sunColor = new Color(1f, 0.855f, 0.678f, 1f); // #FFDAB0 quente suave
        public float sunIntensity = 1.45f;
        [Range(0f, 1f)] public float shadowStrength = 0.6f;
        public Color skyTint = new Color(0.45f, 0.73f, 0.96f, 1f);
        public Color groundColor = new Color(0.62f, 0.72f, 0.53f, 1f);
        public float atmosphereThickness = 0.65f;
        public float skyExposure = 1.1f;
        public Color fogColor = new Color(0.84f, 0.90f, 0.94f, 1f);
        public float fogStartDistance = 95f;
        public float fogEndDistance = 210f;
    }
}
