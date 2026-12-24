using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace InTheGame.Editor.Terrain
{
    /// <summary>
    /// Cria meshes, materiais URP instanciados e prefabs leves para detalhes do terreno:
    /// tufos de grama estilizados, pedrinhas low-poly e flores amarelas/creme.
    /// </summary>
    public static class VillageDetailMeshGenerator
    {
        public struct DetailPrefabSet
        {
            public GameObject grassTuft;
            public GameObject smallPebble;
            public GameObject wildflower;
        }

        public static DetailPrefabSet GenerateAll(string rootFolder)
        {
            string meshFolder = $"{rootFolder}/Meshes";
            string matFolder = $"{rootFolder}/Materials";
            string prefabFolder = $"{rootFolder}/Prefabs";

            EnsureFolder(meshFolder);
            EnsureFolder(matFolder);
            EnsureFolder(prefabFolder);

            Mesh grassMesh = SaveOrReplaceMesh(BuildGrassTuftMesh(), $"{meshFolder}/M_GrassTuft.asset");
            Material grassMat = SaveOrReplaceSimpleLitMaterial(
                $"{matFolder}/Mat_GrassTuft.mat",
                new Color(0.412f, 0.678f, 0.271f, 1f), // #69AD45
                0.05f);
            GameObject grassPrefab = SaveOrReplacePrefab(
                $"{prefabFolder}/PF_GrassTuft.prefab",
                "PF_GrassTuft",
                grassMesh,
                grassMat,
                ShadowCastingMode.Off);

            Mesh pebbleMesh = SaveOrReplaceMesh(BuildSmallPebbleMesh(), $"{meshFolder}/M_SmallPebble.asset");
            Material pebbleMat = SaveOrReplaceSimpleLitMaterial(
                $"{matFolder}/Mat_SmallPebble.mat",
                new Color(0.592f, 0.565f, 0.518f, 1f), // #979084
                0.08f);
            GameObject pebblePrefab = SaveOrReplacePrefab(
                $"{prefabFolder}/PF_SmallPebble.prefab",
                "PF_SmallPebble",
                pebbleMesh,
                pebbleMat,
                ShadowCastingMode.Off);

            Mesh flowerMesh = SaveOrReplaceMesh(BuildWildflowerMesh(), $"{meshFolder}/M_Wildflower.asset");
            Texture2D flowerPalette = SaveOrReplaceFlowerPalette($"{rootFolder}/Textures/T_WildflowerPalette.png");
            Material flowerMat = SaveOrReplaceSimpleLitMaterial(
                $"{matFolder}/Mat_Wildflower.mat",
                Color.white,
                0.05f,
                flowerPalette);
            GameObject flowerPrefab = SaveOrReplacePrefab(
                $"{prefabFolder}/PF_Wildflower.prefab",
                "PF_Wildflower",
                flowerMesh,
                flowerMat,
                ShadowCastingMode.Off);

            return new DetailPrefabSet
            {
                grassTuft = grassPrefab,
                smallPebble = pebblePrefab,
                wildflower = flowerPrefab
            };
        }

        private static Mesh BuildGrassTuftMesh()
        {
            var vertices = new List<Vector3>();
            var normals = new List<Vector3>();
            var uvs = new List<Vector2>();
            var triangles = new List<int>();

            const int bladeCount = 6;
            for (int i = 0; i < bladeCount; i++)
            {
                float angle = (i / (float)bladeCount) * Mathf.PI * 2f + 0.25f * (i % 2 == 0 ? 1f : -1f);
                float height = Mathf.Lerp(0.48f, 0.68f, (i % 3) * 0.5f);
                float halfWidth = 0.11f;
                float lean = 0.20f + (i % 2) * 0.08f;

                Vector3 dir = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                Vector3 right = new Vector3(-dir.z, 0f, dir.x);
                Vector3 baseCenter = dir * 0.07f;

                // Frente e verso para visibilidade limpa de qualquer ângulo sem transparência.
                Vector3 v0 = baseCenter - right * halfWidth;
                Vector3 v1 = baseCenter + right * halfWidth;
                Vector3 v2 = baseCenter + dir * lean + Vector3.up * height;

                AddDoubleSidedTriangle(vertices, normals, uvs, triangles, v0, v1, v2);
            }

            var mesh = new Mesh { name = "M_GrassTuft" };
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Mesh BuildSmallPebbleMesh()
        {
            // Icosaedro unitário achatado/deformado de forma orgânica com shading facetado suave.
            float t = (1f + Mathf.Sqrt(5f)) * 0.5f;
            Vector3[] baseVerts =
            {
                new Vector3(-1,  t,  0), new Vector3( 1,  t,  0), new Vector3(-1, -t,  0), new Vector3( 1, -t,  0),
                new Vector3( 0, -1,  t), new Vector3( 0,  1,  t), new Vector3( 0, -1, -t), new Vector3( 0,  1, -t),
                new Vector3( t,  0, -1), new Vector3( t,  0,  1), new Vector3(-t,  0, -1), new Vector3(-t,  0,  1)
            };

            for (int i = 0; i < baseVerts.Length; i++)
            {
                Vector3 p = baseVerts[i].normalized;
                float deform = 0.88f + 0.16f * Mathf.Sin(i * 2.13f + 0.7f);
                p.x *= 0.24f * deform;
                p.y *= 0.13f * (0.9f + 0.15f * Mathf.Cos(i * 1.47f));
                p.z *= 0.22f * (0.9f + 0.12f * Mathf.Sin(i * 3.1f));
                p.y += 0.05f; // Assenta levemente enterrada para não parecer flutuando.
                baseVerts[i] = p;
            }

            int[] faces =
            {
                0,11,5,  0,5,1,   0,1,7,   0,7,10,  0,10,11,
                1,5,9,   5,11,4,  11,10,2, 10,7,6,  7,1,8,
                3,9,4,   3,4,2,   3,2,6,   3,6,8,   3,8,9,
                4,9,5,   2,4,11,  6,2,10,  8,6,7,   9,8,1
            };

            // Duplicar vértices por face para visual low-poly facetado limpo.
            var vertices = new Vector3[faces.Length];
            var uvs = new Vector2[faces.Length];
            var triangles = new int[faces.Length];

            for (int i = 0; i < faces.Length; i++)
            {
                vertices[i] = baseVerts[faces[i]];
                uvs[i] = new Vector2(vertices[i].x * 2f + 0.5f, vertices[i].z * 2f + 0.5f);
                triangles[i] = i;
            }

            var mesh = new Mesh { name = "M_SmallPebble" };
            mesh.vertices = vertices;
            mesh.uv = uvs;
            mesh.triangles = triangles;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Mesh BuildWildflowerMesh()
        {
            var vertices = new List<Vector3>();
            var normals = new List<Vector3>();
            var uvs = new List<Vector2>();
            var triangles = new List<int>();

            // Terrain Detail instanciado usa apenas o submesh 0.
            // Por isso usamos uma paleta UV 2x2: metade inferior verde (folhas), superior amarela (pétalas).
            Vector2 stemUv = new Vector2(0.25f, 0.25f);
            Vector2 petalUv = new Vector2(0.25f, 0.75f);

            // Tufo de 3 folhinhas baixas.
            for (int i = 0; i < 3; i++)
            {
                float angle = (i / 3f) * Mathf.PI * 2f;
                Vector3 dir = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                Vector3 right = new Vector3(-dir.z, 0f, dir.x);
                AddDoubleSidedTriangle(
                    vertices, normals, uvs, triangles,
                    -right * 0.09f,
                    right * 0.09f,
                    dir * 0.18f + Vector3.up * 0.38f,
                    stemUv);
            }

            // Pequena flor em leque de 5 pétalas no topo.
            Vector3 center = new Vector3(0f, 0.44f, 0f);
            const int petals = 5;
            for (int i = 0; i < petals; i++)
            {
                float a0 = (i / (float)petals) * Mathf.PI * 2f;
                float a1 = ((i + 0.80f) / petals) * Mathf.PI * 2f;
                Vector3 p0 = center + new Vector3(Mathf.Cos(a0) * 0.22f, 0.04f, Mathf.Sin(a0) * 0.22f);
                Vector3 p1 = center + new Vector3(Mathf.Cos(a1) * 0.22f, 0.04f, Mathf.Sin(a1) * 0.22f);
                AddDoubleSidedTriangle(vertices, normals, uvs, triangles, center, p0, p1, petalUv);
            }

            var mesh = new Mesh { name = "M_Wildflower" };
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Texture2D SaveOrReplaceFlowerPalette(string assetPath)
        {
            const int size = 4;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false, false);
            Color stem = new Color(0.365f, 0.620f, 0.245f, 1f);
            Color petal = new Color(0.980f, 0.835f, 0.240f, 1f); // amarelo vivo toon
            var pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                Color c = y < size / 2 ? stem : petal;
                for (int x = 0; x < size; x++)
                {
                    pixels[y * size + x] = c;
                }
            }
            tex.SetPixels(pixels);
            tex.Apply(false, false);

            byte[] png = tex.EncodeToPNG();
            Object.DestroyImmediate(tex);

            System.IO.File.WriteAllBytes(assetPath, png);
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);

            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Default;
                importer.sRGBTexture = true;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.filterMode = FilterMode.Point;
                importer.mipmapEnabled = false;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
        }

        private static void AddDoubleSidedTriangle(
            List<Vector3> vertices,
            List<Vector3> normals,
            List<Vector2> uvs,
            List<int> triangles,
            Vector3 a,
            Vector3 b,
            Vector3 c)
        {
            AddDoubleSidedTriangle(vertices, normals, uvs, triangles, a, b, c, new Vector2(0.5f, 0.5f));
        }

        private static void AddDoubleSidedTriangle(
            List<Vector3> vertices,
            List<Vector3> normals,
            List<Vector2> uvs,
            List<int> triangles,
            Vector3 a,
            Vector3 b,
            Vector3 c,
            Vector2 fixedUv)
        {
            Vector3 n = Vector3.Cross(b - a, c - a).normalized;
            if (n.sqrMagnitude < 0.0001f)
            {
                n = Vector3.up;
            }
            // Empurra a normal suavemente para cima para casar com o sombreado suave do terreno toon.
            Vector3 stylizedNormal = Vector3.Lerp(n, Vector3.up, 0.65f).normalized;

            int frontStart = vertices.Count;
            vertices.Add(a);
            vertices.Add(b);
            vertices.Add(c);
            normals.Add(stylizedNormal);
            normals.Add(stylizedNormal);
            normals.Add(stylizedNormal);
            uvs.Add(fixedUv);
            uvs.Add(fixedUv);
            uvs.Add(fixedUv);
            triangles.Add(frontStart);
            triangles.Add(frontStart + 1);
            triangles.Add(frontStart + 2);

            int backStart = vertices.Count;
            vertices.Add(a);
            vertices.Add(c);
            vertices.Add(b);
            normals.Add(stylizedNormal);
            normals.Add(stylizedNormal);
            normals.Add(stylizedNormal);
            uvs.Add(fixedUv);
            uvs.Add(fixedUv);
            uvs.Add(fixedUv);
            triangles.Add(backStart);
            triangles.Add(backStart + 1);
            triangles.Add(backStart + 2);
        }

        private static Mesh SaveOrReplaceMesh(Mesh newMesh, string assetPath)
        {
            Mesh existing = AssetDatabase.LoadAssetAtPath<Mesh>(assetPath);
            if (existing != null)
            {
                EditorUtility.CopySerialized(newMesh, existing);
                Object.DestroyImmediate(newMesh);
                EditorUtility.SetDirty(existing);
                return existing;
            }

            AssetDatabase.CreateAsset(newMesh, assetPath);
            return newMesh;
        }

        private static Material SaveOrReplaceSimpleLitMaterial(string assetPath, Color baseColor, float smoothness, Texture2D baseMap = null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Simple Lit");
            if (shader == null)
            {
                shader = Shader.Find("Universal Render Pipeline/Lit");
            }

            Material mat = AssetDatabase.LoadAssetAtPath<Material>(assetPath);
            if (mat == null)
            {
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, assetPath);
            }
            else if (mat.shader != shader)
            {
                mat.shader = shader;
            }

            mat.SetColor("_BaseColor", baseColor);
            if (baseMap != null)
            {
                mat.SetTexture("_BaseMap", baseMap);
            }
            mat.SetFloat("_Smoothness", smoothness);
            mat.SetFloat("_SpecularHighlights", 0f);
            mat.enableInstancing = true;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static GameObject SaveOrReplacePrefab(
            string prefabPath,
            string name,
            Mesh mesh,
            Material material,
            ShadowCastingMode shadowMode)
        {
            return SaveOrReplaceMultiSubmeshPrefab(prefabPath, name, mesh, new[] { material }, shadowMode);
        }

        private static GameObject SaveOrReplaceMultiSubmeshPrefab(
            string prefabPath,
            string name,
            Mesh mesh,
            Material[] materials,
            ShadowCastingMode shadowMode)
        {
            var go = new GameObject(name);
            var mf = go.AddComponent<MeshFilter>();
            mf.sharedMesh = mesh;
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterials = materials;
            mr.shadowCastingMode = shadowMode;
            mr.receiveShadows = true;

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, prefabPath);
            Object.DestroyImmediate(go);
            return prefab;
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
