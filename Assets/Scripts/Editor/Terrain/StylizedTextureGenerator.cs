using System.IO;
using UnityEditor;
using UnityEngine;

namespace InTheGame.Editor.Terrain
{
    /// <summary>
    /// Gera texturas estilizadas 512x512 sem emenda (seamless/tileable) para o terreno toon.
    /// Usa ruído de valor periódico 2D com interpolação quíntica em poucas oitavas,
    /// preservando cor chapada suave e evitando aspecto fotorrealista ou granulado.
    /// </summary>
    public static class StylizedTextureGenerator
    {
        public struct TerrainTextureSet
        {
            public Texture2D grassBase;
            public Texture2D grassLight;
            public Texture2D dirtPath;
            public Texture2D slopeRock;
        }

        public static TerrainTextureSet GenerateAll(VillageTerrainConfig config, string outputFolder)
        {
            EnsureFolder(outputFolder);
            int size = Mathf.Clamp(config.textureSize, 256, 1024);

            var result = new TerrainTextureSet
            {
                grassBase = GenerateGrassTexture(
                    $"{outputFolder}/T_GrassBase_512.png",
                    size,
                    config.grassBaseColor,
                    config.seed + 11,
                    0.075f,
                    0.05f),
                grassLight = GenerateGrassTexture(
                    $"{outputFolder}/T_GrassLight_512.png",
                    size,
                    config.grassLightColor,
                    config.seed + 29,
                    0.070f,
                    0.045f),
                dirtPath = GenerateDirtTexture(
                    $"{outputFolder}/T_DirtPath_512.png",
                    size,
                    config.dirtPathColor,
                    config.seed + 53),
                slopeRock = GenerateRockTexture(
                    $"{outputFolder}/T_SlopeRock_512.png",
                    size,
                    config.slopeRockColor,
                    config.seed + 97)
            };

            return result;
        }

        private static Texture2D GenerateGrassTexture(
            string assetPath,
            int size,
            Color baseColor,
            int seed,
            float macroVariation,
            float microVariation)
        {
            var pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                float v = (float)y / size;
                for (int x = 0; x < size; x++)
                {
                    float u = (float)x / size;

                    // Manchas grandes e macias + leve pincelada estilizada sem ruído fino excessivo.
                    float macro = PeriodicFbm(u, v, 4, 3, 0.5f, seed);
                    float tuft = PeriodicValueNoise(u, v, 16, seed + 7);
                    float gentle = (macro - 0.5f) * 2f * macroVariation + (tuft - 0.5f) * 2f * microVariation;

                    Color c = ShiftColor(baseColor, gentle, gentle * 0.14f, -gentle * 0.12f);

                    // Suave clareamento em pequenos bolsões para leitura toon.
                    if (macro > 0.66f)
                    {
                        float t = Mathf.InverseLerp(0.66f, 0.90f, macro);
                        c = Color.Lerp(c, ShiftColor(baseColor, 0.085f, 0.025f, -0.02f), t * 0.55f);
                    }
                    else if (macro < 0.34f)
                    {
                        float t = Mathf.InverseLerp(0.34f, 0.10f, macro);
                        c = Color.Lerp(c, ShiftColor(baseColor, -0.075f, -0.02f, 0.015f), t * 0.45f);
                    }

                    c.a = 1f;
                    pixels[y * size + x] = c;
                }
            }

            return SaveAndImportTexture(assetPath, size, pixels);
        }

        private static Texture2D GenerateDirtTexture(string assetPath, int size, Color baseColor, int seed)
        {
            var pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                float v = (float)y / size;
                for (int x = 0; x < size; x++)
                {
                    float u = (float)x / size;

                    float macro = PeriodicFbm(u, v, 4, 3, 0.48f, seed);
                    float pebbles = PeriodicValueNoise(u, v, 16, seed + 13);
                    float fine = PeriodicValueNoise(u, v, 32, seed + 41);

                    float lumShift = (macro - 0.5f) * 0.14f + (fine - 0.5f) * 0.03f;
                    Color c = ShiftColor(baseColor, lumShift, lumShift * 0.18f, -lumShift * 0.06f);

                    // Pontos suaves representando pedriscos/manchas achatadas de terra batida.
                    if (pebbles > 0.77f)
                    {
                        float t = Mathf.InverseLerp(0.77f, 0.93f, pebbles);
                        c = Color.Lerp(c, ShiftColor(baseColor, 0.09f, 0.02f, 0.01f), t * 0.50f);
                    }
                    else if (pebbles < 0.24f)
                    {
                        float t = Mathf.InverseLerp(0.24f, 0.08f, pebbles);
                        c = Color.Lerp(c, ShiftColor(baseColor, -0.08f, -0.01f, -0.02f), t * 0.40f);
                    }

                    c.a = 1f;
                    pixels[y * size + x] = c;
                }
            }

            return SaveAndImportTexture(assetPath, size, pixels);
        }

        private static Texture2D GenerateRockTexture(string assetPath, int size, Color baseColor, int seed)
        {
            var pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                float v = (float)y / size;
                for (int x = 0; x < size; x++)
                {
                    float u = (float)x / size;

                    float broad = PeriodicFbm(u, v, 4, 3, 0.5f, seed);
                    // Bandas suaves e levemente onduladas para sugerir estratos estilizados de pedra.
                    float warp = (broad - 0.5f) * 0.22f;
                    float strata = PeriodicValueNoise(u + warp * 0.35f, v + warp, 8, seed + 19);
                    float facet = QuantizeSoft(strata, 4f, 0.55f);
                    float chip = PeriodicValueNoise(u, v, 16, seed + 37);

                    float lumShift = (broad - 0.5f) * 0.12f + (facet - 0.5f) * 0.12f + (chip - 0.5f) * 0.035f;
                    Color c = ShiftColor(baseColor, lumShift, lumShift * 0.05f, -lumShift * 0.04f);

                    c.a = 1f;
                    pixels[y * size + x] = c;
                }
            }

            return SaveAndImportTexture(assetPath, size, pixels);
        }

        private static float QuantizeSoft(float value, float steps, float blend)
        {
            float stepped = Mathf.Floor(value * steps) / Mathf.Max(1f, steps - 1f);
            return Mathf.Lerp(value, Mathf.Clamp01(stepped), blend);
        }

        private static Color ShiftColor(Color color, float deltaValue, float deltaR, float deltaB)
        {
            return new Color(
                Mathf.Clamp01(color.r + deltaValue + deltaR),
                Mathf.Clamp01(color.g + deltaValue),
                Mathf.Clamp01(color.b + deltaValue + deltaB),
                1f);
        }

        private static float PeriodicFbm(float u, float v, int basePeriod, int octaves, float persistence, int seed)
        {
            float sum = 0f;
            float amplitude = 1f;
            float norm = 0f;
            int period = basePeriod;

            for (int i = 0; i < octaves; i++)
            {
                sum += PeriodicValueNoise(u, v, period, seed + i * 101) * amplitude;
                norm += amplitude;
                amplitude *= persistence;
                period *= 2;
            }

            return sum / Mathf.Max(0.0001f, norm);
        }

        private static float PeriodicValueNoise(float u, float v, int period, int seed)
        {
            float x = Mathf.Repeat(u, 1f) * period;
            float y = Mathf.Repeat(v, 1f) * period;

            int x0 = Mathf.FloorToInt(x) % period;
            int y0 = Mathf.FloorToInt(y) % period;
            int x1 = (x0 + 1) % period;
            int y1 = (y0 + 1) % period;

            float tx = Quintic(x - Mathf.Floor(x));
            float ty = Quintic(y - Mathf.Floor(y));

            float n00 = Hash01(x0, y0, seed);
            float n10 = Hash01(x1, y0, seed);
            float n01 = Hash01(x0, y1, seed);
            float n11 = Hash01(x1, y1, seed);

            float nx0 = Mathf.Lerp(n00, n10, tx);
            float nx1 = Mathf.Lerp(n01, n11, tx);
            return Mathf.Lerp(nx0, nx1, ty);
        }

        private static float Quintic(float t)
        {
            return t * t * t * (t * (t * 6f - 15f) + 10f);
        }

        private static float Hash01(int x, int y, int seed)
        {
            unchecked
            {
                int h = seed;
                h ^= x * 374761393;
                h = (h << 13) ^ h;
                h ^= y * 668265263;
                h = h * (h * h * 15731 + 789221) + 1376312589;
                return (h & 0x7FFFFFFF) / 2147483647f;
            }
        }

        private static Texture2D SaveAndImportTexture(string assetPath, int size, Color[] pixels)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false, false);
            tex.SetPixels(pixels);
            tex.Apply(false, false);

            byte[] png = tex.EncodeToPNG();
            Object.DestroyImmediate(tex);

            File.WriteAllBytes(assetPath, png);
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);

            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Default;
                importer.sRGBTexture = true;
                importer.wrapMode = TextureWrapMode.Repeat;
                importer.filterMode = FilterMode.Bilinear;
                importer.mipmapEnabled = true;
                importer.maxTextureSize = size;
                importer.textureCompression = TextureImporterCompression.CompressedHQ;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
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
