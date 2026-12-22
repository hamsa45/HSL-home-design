// Telugu on the plan and on signs. Flat labels are pictures (see Te.cs); signs are raised 3D letters made by Tools/name_letters.swift.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace IndirammaHouse
{
    public static partial class HouseBuilder
    {
        const string TE_PICS = DIR + "/Resources/Telugu/", TE_LIST = "IndirammaPlan/telugu_sentences.txt";
        static readonly SortedSet<string> teUsed = new SortedSet<string>(System.StringComparer.Ordinal);

        // longer names first, so "Kitchen, puja" is not taken for "Kitchen"
        static readonly (string te, string en)[] planWords =
        {
            ("వంటగది, పూజ", "Kitchen and puja"), ("పెద్ద పడకగది", "Master bedroom"), ("స్నానాల గది", "Bathroom"), ("పూజ గది", "Puja room"), ("అమ్మ గది", "Mother's room"), ("వంటగది", "Kitchen"), ("హాలు", "Hall"),
            ("ముఖద్వారం", "Main door"), ("కిటికీ", "Window"), ("తలుపు", "Door"), ("పైన స్లాబ్", "Slab above"), ("స్లాబ్", "Slab"), ("మెట్లు", "Stairs"), ("ఉత్తరం", "North"), ("దారి", "Path"), ("చ.అ.", "sq ft"),
        };

        [MenuItem("Indiramma/Telugu/Write the list of sentences")]
        static void TeluguList()
        {
            Directory.CreateDirectory("IndirammaPlan");
            var all = new SortedDictionary<string, string>(System.StringComparer.Ordinal);
            if (File.Exists(TE_LIST)) foreach (var l in File.ReadAllLines(TE_LIST)) { var c = l.Split(new[] { '\t' }, 2); if (c.Length == 2) all[c[0]] = c[1]; }
            foreach (var s in Te.words.Values.Concat(teUsed).Concat(Te.words.Keys.Select(Te.EnglishOf))) all[Te.Id(s)] = s.Replace("\n", "\\n");
            // plan labels ("హాలు / 10'5" x 17'5" / 181 చ.అ.") get an English picture too; those with numbers only are the same in both
            var ui = new HashSet<string>(Te.words.Values.Select(Te.Id)); var plan = new List<string>();
            foreach (var k in all.Where(k => !ui.Contains(k.Key)).ToList())
            {
                string en = planWords.Aggregate(k.Value, (s, w) => s.Replace(w.te, w.en)); if (en == k.Value) continue;
                string id = Te.Id(en.Replace("\\n", "\n")); all[id] = en; plan.Add(k.Key + "\t" + id);
            }
            File.WriteAllLines(TE_PICS + "plan_english.txt", plan);
            File.WriteAllLines(TE_LIST, all.Select(k => k.Key + "\t" + k.Value));
            int missing = all.Keys.Count(k => !File.Exists(TE_PICS + k + ".png"));
            Debug.Log($"[Indiramma] {all.Count} Telugu sentences, {missing} pictures missing" + (missing > 0 ? ": run  swift Tools/telugu_text.swift" : ""));
        }

        // flat Telugu label lying on the plan, seen from above. Same sizes as Label().
        static void TeLabel(Transform p, string telugu, float x, float y, float scale, float h, float yaw = 0, string hex = "#1A1F2E")
        {
            teUsed.Add(telugu);
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(TE_PICS + Te.Id(telugu) + ".png"); if (!tex) return;
            var go = GameObject.CreatePrimitive(PrimitiveType.Quad); Object.DestroyImmediate(go.GetComponent<Collider>()); go.name = "Label " + telugu.Split('\n')[0]; go.transform.SetParent(p, false);
            go.transform.position = P(x, y, PLINTH + h + 0.05f); go.transform.rotation = Quaternion.Euler(90, yaw, 0);
            float line = 0.150f * scale; go.transform.localScale = new Vector3(line * tex.width / Te.LINE, line * tex.height / Te.LINE, 1);
            Directory.CreateDirectory(MAT_DIR + "/Telugu"); string path = $"{MAT_DIR}/Telugu/{Te.Id(telugu)}_{hex.Substring(1)}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path); if (!m) { m = new Material(Shader.Find("Sprites/Default")); AssetDatabase.CreateAsset(m, path); }
            ColorUtility.TryParseHtmlString(hex, out var c); m.mainTexture = tex; m.color = c; EditorUtility.SetDirty(m);
            var r = go.GetComponent<MeshRenderer>(); r.sharedMaterial = m; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false;
        }

        const string TE_RED = "#C01818";
        static void TeDimH(Transform p, float x1, float x2, float y, float scale, string hex = TE_RED)
        {
            DimLine(p, x1, y - 0.03f, x2, y + 0.03f); DimLine(p, x1, y - 0.25f, x1 + 0.06f, y + 0.25f); DimLine(p, x2 - 0.06f, y - 0.25f, x2, y + 0.25f);
            TeLabel(p, FtIn(x2 - x1), (x1 + x2) / 2, y + 0.3f * scale + 0.1f, scale, WALL_H + 0.2f, 0, hex);
        }
        static void TeDimV(Transform p, float x, float y1, float y2, float scale, string before = "", string hex = TE_RED)
        {
            DimLine(p, x - 0.03f, y1, x + 0.03f, y2); DimLine(p, x - 0.25f, y1, x + 0.25f, y1 + 0.06f); DimLine(p, x - 0.25f, y2 - 0.06f, x + 0.25f, y2);
            TeLabel(p, before + FtIn(y2 - y1), x + 0.3f * scale + 0.1f, (y1 + y2) / 2, scale, WALL_H + 0.2f, -90, hex);
        }
        static void TeRoom(Transform p, string name, float x1, float y1, float x2, float y2, float scale, string ink = "#1A1F2E", string red = TE_RED)
        {
            TeDimH(p, x1, x2, y1 + 0.35f, scale * 0.8f, red); TeDimV(p, x1 + 0.35f, y1, y2, scale * 0.8f, "", red);
            string size = $"{FtIn(x2 - x1)} x {FtIn(y2 - y1)}"; int area = Mathf.RoundToInt((x2 - x1) * (y2 - y1));
            TeLabel(p, $"{name}\n{size}\n{area} చ.అ.", (x1 + x2) / 2 + 0.3f, (y1 + y2) / 2, scale, WALL_H, 0, ink);
            Debug.Log($"[ROOM] {name}: {size} = {(x2 - x1) * (y2 - y1):0.0} sq ft");
        }

        // raised 3D letters, w feet wide, centred at plan (x, y), height h. yaw 90 = facing east, -90 = facing west
        static GameObject Letters(Transform p, string mesh, string name, float x, float y, float h, float w, float yaw, string mat, float pitch = 0, float depth = 1)
        {
            var m = AssetDatabase.LoadAssetAtPath<Mesh>($"{DIR}/Meshes/{mesh}.obj"); if (!m) { Debug.LogError("[Indiramma] letters not found: " + mesh); return null; }
            var go = MeshObj(p, name, m, P(x, y, h), mat); float s = w * FT / m.bounds.size.x;
            go.transform.rotation = Quaternion.Euler(pitch, yaw, 0); go.transform.localScale = new Vector3(s, s, s * depth);
            var r = go.GetComponent<MeshRenderer>(); r.lightProbeUsage = LightProbeUsage.BlendProbes; r.reflectionProbeUsage = ReflectionProbeUsage.Simple; return go;
        }
    }

    // import settings for the Telugu pictures
    class TeluguImport : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if (assetPath.StartsWith("Assets/House/Resources/Menu/"))
            {
                var m = (TextureImporter)assetImporter; m.npotScale = TextureImporterNPOTScale.None; m.wrapMode = TextureWrapMode.Clamp; m.mipmapEnabled = m.alphaIsTransparency = assetPath.EndsWith(".png"); m.textureCompression = TextureImporterCompression.CompressedHQ; return;
            }
            if (!assetPath.StartsWith("Assets/House/Resources/Telugu/")) return;
            var t = (TextureImporter)assetImporter; t.alphaIsTransparency = true; t.mipmapEnabled = true; t.npotScale = TextureImporterNPOTScale.None; t.wrapMode = TextureWrapMode.Clamp;
            t.maxTextureSize = 2048; t.textureCompression = TextureImporterCompression.CompressedHQ; t.anisoLevel = 4;
        }
    }
}
