// Import settings for the CC0 assets (Poly Haven, ambientCG): normal maps, linear roughness, sizes. Applied automatically on import.
using System.IO;
using UnityEditor;
using UnityEngine;

namespace IndirammaHouse
{
    public class FinishImport : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/House/Textures/PBR/") && !assetPath.StartsWith("Assets/House/Models/")) return;
            var t = (TextureImporter)assetImporter; var n = Path.GetFileNameWithoutExtension(assetPath);
            bool model = assetPath.StartsWith("Assets/House/Models/");
            t.anisoLevel = 8; t.mipmapEnabled = true; t.maxTextureSize = model ? 1024 : 2048;
            if (n.Contains("normal") || n.Contains("nor_gl")) t.textureType = TextureImporterType.NormalMap;
            else if (n.Contains("rough") || n.Contains("metal") || n.Contains("alpha") || n.Contains("opacity")) t.sRGBTexture = false;
            if (n.StartsWith("sky_source")) { t.isReadable = true; t.mipmapEnabled = false; t.npotScale = TextureImporterNPOTScale.None; t.textureCompression = TextureImporterCompression.Uncompressed; }
        }
        void OnPreprocessModel()
        {
            if (!assetPath.StartsWith("Assets/House/Models/")) return;
            var m = (ModelImporter)assetImporter;
            m.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
            m.generateSecondaryUV = false; m.importAnimation = false; m.importCameras = false; m.importLights = false;
        }
        public static void Inspect()
        {
            PlayerSettings.colorSpace = ColorSpace.Linear;
            foreach (var g in AssetDatabase.FindAssets("t:Model", new[] { "Assets/House/Models" }))
            {
                var p = AssetDatabase.GUIDToAssetPath(g); var go = (GameObject)Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(p));
                foreach (var r in go.GetComponentsInChildren<Renderer>())
                {
                    var mf = r.GetComponent<MeshFilter>(); var names = ""; foreach (var m in r.sharedMaterials) names += (m ? m.name : "null") + ",";
                    Debug.Log($"[MODEL] {Path.GetFileName(p)} | {r.name} | tris {(mf ? mf.sharedMesh.triangles.Length / 3 : 0)} | size {r.bounds.size.ToString("F2")} centre {r.bounds.center.ToString("F2")} | {names} | rot {r.transform.eulerAngles}");
                }
                Object.DestroyImmediate(go);
            }
            var c = GameObject.CreatePrimitive(PrimitiveType.Cube).GetComponent<MeshFilter>().sharedMesh; Debug.Log("[MODEL] cube uv2 count " + c.uv2.Length + " gpu " + SystemInfo.graphicsDeviceName);
        }
    }
}
