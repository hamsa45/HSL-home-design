// Finishes shared by any layout: real-size PBR materials, cupboards, false ceilings with cove light, soft furniture, curtains,
// downloaded models, sky, baked lighting and post-processing. All plan units are feet, like the other builders.
// Assets: Poly Haven and ambientCG, both CC0 (free, also commercially). See Assets/House/ASSET_CREDITS.md
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;

namespace IndirammaHouse
{
    public static partial class HouseBuilder
    {
        const string FIN = MAT_DIR + "/Finish", PBR = DIR + "/Textures/PBR/";
        static string sceneTag = "";                          // every scene keeps its own meshes and look, so building one never disturbs another
        static string MESHES => $"{DIR}/Meshes/finish_meshes{sceneTag}.asset";
        static bool finish;                                   // true while a finished (textured) scene is being built
        static readonly Dictionary<string, Mesh> meshes = new Dictionary<string, Mesh>();
        static readonly Dictionary<string, float> means = new Dictionary<string, float>();

        // ======================================================================= materials
        static Texture2D Tex(string n) => AssetDatabase.LoadAssetAtPath<Texture2D>(PBR + n + ".jpg");

        static float Mean(string tex)
        {
            if (means.TryGetValue(tex, out var v)) return v;
            var t = new Texture2D(2, 2); t.LoadImage(File.ReadAllBytes(PBR + tex + "_color.jpg"));
            var px = t.GetPixels32(); double s = 0; int n = 0;
            for (int i = 0; i < px.Length; i += 97) { Color c = ((Color)px[i]).linear; s += c.r * 0.3 + c.g * 0.59 + c.b * 0.11; n++; }
            Object.DestroyImmediate(t); return means[tex] = (float)(s / n);
        }

        static Material FinAsset(string key, string shader)
        {
            Directory.CreateDirectory(FIN);
            string path = $"{FIN}/{key}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null) { m = new Material(Shader.Find(shader)); AssetDatabase.CreateAsset(m, path); }
            m.shader = Shader.Find(shader); EditorUtility.SetDirty(m);
            mats[key] = m; return m;
        }

        // texture laid at real size (feet per repeat). tileX/tileY > 0 cuts it into tiles with grout.
        static Material W(string key, string tex, float sizeFt, float smooth, string tint = "#FFFFFF", float bump = 1, bool rot = false, float paint = 0,
                          float tileX = 0, float tileY = 0, string grout = "#B9B2A6", float ox = 0, float oy = 0, float stagger = 0, float groutFt = 0.008f)
        {
            var m = FinAsset(key, "Indiramma/World PBR");
            ColorUtility.TryParseHtmlString(tint, out var c); ColorUtility.TryParseHtmlString(grout, out var g);
            m.SetColor("_Color", c); m.SetColor("_Grout", g);
            m.SetTexture("_MainTex", Tex(tex + "_color")); m.SetTexture("_BumpMap", Tex(tex + "_normal")); m.SetTexture("_RoughTex", Tex(tex + "_rough"));
            m.SetFloat("_Size", sizeFt * FT); m.SetFloat("_Rot", rot ? 1 : 0); m.SetFloat("_Bump", bump); m.SetFloat("_Smooth", smooth);
            m.SetFloat("_RoughAmt", 1); m.SetFloat("_Paint", paint); m.SetFloat("_Mean", Mean(tex));
            m.SetVector("_Tile", new Vector4(tileX * FT, tileY * FT, groutFt * FT, stagger)); m.SetVector("_Origin", P(ox, oy, PLINTH));
            return m;
        }

        static Material Plain(string key, string hex, float smooth, float metal = 0)
        {
            var m = FinAsset(key, "Standard"); ColorUtility.TryParseHtmlString(hex, out var c);
            m.color = c; m.SetFloat("_Glossiness", smooth); m.SetFloat("_Metallic", metal); return m;
        }

        static void Glow(string key, string hex, float power)
        {
            var m = Plain(key, "#FFFFFF", 0.2f); ColorUtility.TryParseHtmlString(hex, out var c);
            m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", c.linear * power); m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;   // (EmissiveIsBlack would make Unity switch the glow off)
        }

        // wood on moving door leaves: texture follows the leaf
        static void DoorWood(string key, string tex, string tint, float smooth)
        {
            var m = Plain(key, tint, smooth); m.mainTexture = Tex(tex + "_color"); m.SetTexture("_BumpMap", Tex(tex + "_normal")); m.EnableKeyword("_NORMALMAP");
            m.mainTextureScale = new Vector2(0.55f, 1.4f);
        }

        // ======================================================================= meshes: rounded box and curtain
        static Mesh SaveMesh(string key, Mesh m)
        {
            m.name = key; Unwrapping.GenerateSecondaryUVSet(m);
            if (meshes.Count == 0) { Directory.CreateDirectory(DIR + "/Meshes"); AssetDatabase.DeleteAsset(MESHES); AssetDatabase.CreateAsset(m, MESHES); }
            else AssetDatabase.AddObjectToAsset(m, MESHES);
            meshes[key] = m; return m;
        }

        static Mesh RoundMesh(Vector3 s, float r)
        {
            string key = $"round {s.x:0.000} {s.y:0.000} {s.z:0.000} {r:0.000}";
            if (meshes.TryGetValue(key, out var old)) return old;
            const int K = 4; r = Mathf.Min(r, Mathf.Min(s.x, Mathf.Min(s.y, s.z)) / 2 - 0.0005f);
            var v = new List<Vector3>(); var n = new List<Vector3>(); var uv = new List<Vector2>(); var tri = new List<int>();
            Vector3[] axes = { Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back };
            foreach (var f in axes)
            {
                var u = Mathf.Abs(f.y) > 0.5f ? Vector3.right : Vector3.up; var w = Vector3.Cross(f, u);
                float hu = Mathf.Abs(Vector3.Dot(s, u)) / 2, hw = 0, hf = 0;
                for (int i = 0; i < 3; i++) { hw += Mathf.Abs(w[i]) * s[i] / 2; hf += Mathf.Abs(f[i]) * s[i] / 2; }
                int N = 2 * (K + 1), b = v.Count;
                float Pt(int i, float h) => i <= K ? -h + r * i / K : h - r * (N - 1 - i) / K;
                for (int i = 0; i < N; i++) for (int j = 0; j < N; j++)
                    {
                        var q = f * hf + u * Pt(i, hu) + w * Pt(j, hw);
                        var inner = new Vector3(Mathf.Clamp(q.x, -s.x / 2 + r, s.x / 2 - r), Mathf.Clamp(q.y, -s.y / 2 + r, s.y / 2 - r), Mathf.Clamp(q.z, -s.z / 2 + r, s.z / 2 - r));
                        var d = (q - inner).normalized; v.Add(inner + d * r); n.Add(d); uv.Add(new Vector2(Pt(i, hu), Pt(j, hw)));
                    }
                for (int i = 0; i < N - 1; i++) for (int j = 0; j < N - 1; j++)
                    {
                        int a = b + i * N + j; int[] t = { a, a + N, a + N + 1, a, a + N + 1, a + 1 };
                        if (Vector3.Dot(Vector3.Cross(v[t[1]] - v[t[0]], v[t[2]] - v[t[0]]) + Vector3.Cross(v[t[4]] - v[t[3]], v[t[5]] - v[t[3]]), f) < 0) System.Array.Reverse(t);
                        tri.AddRange(t);
                    }
            }
            var m = new Mesh(); m.SetVertices(v); m.SetNormals(n); m.SetUVs(0, uv); m.SetTriangles(tri, 0); m.RecalculateTangents(); m.RecalculateBounds();
            return SaveMesh(key, m);
        }

        // rounded shape built from rings, one above the other: h = height, w = half width, back / front = distance from the wall, rb / rf = corner radius (all in feet).
        // The rings may go up outside, over a rim and down again inside: that is how a basin gets its bowl.
        struct Ring { public float h, w, back, front, rb, rf; public Ring(float h, float w, float back, float front, float rb, float rf) { this.h = h; this.w = w; this.back = back; this.front = front; this.rb = rb; this.rf = rf; } }
        static GameObject Loft(Transform p, string name, Vector3 at, float yaw, string mat, bool collider, params Ring[] rings)
        {
            string key = "loft"; foreach (var r in rings) key += $" {r.h:0.00} {r.w:0.00} {r.back:0.00} {r.front:0.00} {r.rb:0.00} {r.rf:0.00}";
            if (!meshes.TryGetValue(key, out var m))
            {
                const int K = 7; int n = 4 * (K + 1); var v = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>();
                Vector3[] Outline(Ring r)      // counter-clockwise seen from above, starting at the front right corner
                {
                    var o = new Vector3[n]; int k = 0;
                    foreach (var (sx, sz, from) in new[] { (1f, 1f, 0f), (-1f, 1f, 90f), (-1f, -1f, 180f), (1f, -1f, 270f) })
                    {
                        float q = Mathf.Min(sz > 0 ? r.rf : r.rb, Mathf.Min(r.w, (r.front - r.back) / 2)); var c = new Vector2(sx * (r.w - q), sz > 0 ? r.front - q : r.back + q);
                        for (int i = 0; i <= K; i++) { float a = (from + 90f * i / K) * Mathf.Deg2Rad; o[k++] = new Vector3(c.x + q * Mathf.Cos(a), r.h, c.y + q * Mathf.Sin(a)) * FT; }
                    }
                    return o;
                }
                void Add(Vector3 q) { v.Add(q); uv.Add(new Vector2(q.x + q.y, q.z + q.y)); }
                for (int i = 0; i + 1 < rings.Length; i++)
                {
                    int b = v.Count; foreach (var q in Outline(rings[i])) Add(q); foreach (var q in Outline(rings[i + 1])) Add(q);
                    for (int j = 0; j < n; j++) { int j2 = (j + 1) % n; t.AddRange(new[] { b + j, b + n + j, b + j2, b + n + j, b + n + j2, b + j2 }); }
                }
                void Cap(Ring r, bool up) { int b = v.Count; var o = Outline(r); var c = Vector3.zero; foreach (var q in o) c += q / n; Add(c); foreach (var q in o) Add(q); for (int j = 0; j < n; j++) { int x = b + 1 + j, y = b + 1 + (j + 1) % n; t.AddRange(up ? new[] { b, y, x } : new[] { b, x, y }); } }
                Cap(rings[0], false); Cap(rings[rings.Length - 1], true);
                m = new Mesh(); m.SetVertices(v); m.SetUVs(0, uv); m.SetTriangles(t, 0); m.RecalculateNormals(); m.RecalculateTangents(); m.RecalculateBounds(); SaveMesh(key, m);
            }
            var go = MeshObj(p, name, m, at, mat); go.transform.rotation = Turned * Quaternion.Euler(0, yaw, 0); if (collider) go.AddComponent<BoxCollider>(); return go;
        }

        // flat rounded plate on a wall that faces north (yaw 0) or another side; at = middle of its top edge
        static GameObject Plate(Transform p, string name, Vector3 at, float yaw, float w, float high, float thick, float r, string mat)
        {
            var go = Loft(p, name, at, 0, mat, false, new Ring(0, w / 2, 0, high, r, r), new Ring(thick, w / 2, 0, high, r, r)); go.transform.rotation = Turned * Quaternion.Euler(0, yaw, 0) * Quaternion.Euler(90, 0, 0); return go;
        }

        static GameObject MeshObj(Transform p, string name, Mesh m, Vector3 pos, string mat)
        {
            var go = new GameObject(name); go.transform.SetParent(p, false); go.transform.position = pos;
            go.AddComponent<MeshFilter>().sharedMesh = m; go.AddComponent<MeshRenderer>().sharedMaterial = mats[mat]; return go;
        }

        // soft box (cushion, mattress, sofa): r = edge radius in feet
        static GameObject RB(Transform p, string name, float x1, float y1, float x2, float y2, float h1, float h2, float r, string mat, bool collider = false)
        {
            var go = MeshObj(p, name, RoundMesh((planTurn ? new Vector3(y2 - y1, h2 - h1, x2 - x1) : new Vector3(x2 - x1, h2 - h1, y2 - y1)) * FT, r * FT), P((x1 + x2) / 2, (y1 + y2) / 2, (h1 + h2) / 2), mat);
            if (collider) go.AddComponent<BoxCollider>(); return go;
        }

        // pleated curtain hanging along a wall. alongX: runs east-west at plan y = at, else north-south at plan x = at
        static void Curtain(Transform p, bool alongX, float at, float a, float b, float h1, float h2, string mat)
        {
            float len = (b - a) * FT, H = (h2 - h1) * FT; int N = Mathf.CeilToInt((b - a) * 40), folds = Mathf.Max(3, Mathf.RoundToInt((b - a) * 3.2f));
            string key = $"curtain {len:0.000} {H:0.000}";
            if (!meshes.TryGetValue(key, out var m))
            {
                var v = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>();
                for (int side = 0; side < 2; side++)
                {
                    int o = v.Count;
                    for (int i = 0; i <= N; i++) for (int j = 0; j < 2; j++)
                        {
                            float f = (float)i / N; v.Add(new Vector3((f - 0.5f) * len, (j - 0.5f) * H, Mathf.Sin(f * folds * 2 * Mathf.PI) * 0.028f)); uv.Add(new Vector2(f * len, j * H));
                        }
                    for (int i = 0; i < N; i++) { int k = o + i * 2; int[] q = { k, k + 1, k + 3, k, k + 3, k + 2 }; if (side == 1) System.Array.Reverse(q); t.AddRange(q); }
                }
                m = new Mesh(); m.SetVertices(v); m.SetUVs(0, uv); m.SetTriangles(t, 0); m.RecalculateNormals(); m.RecalculateTangents(); m.RecalculateBounds(); SaveMesh(key, m);
            }
            float c = (a + b) / 2, h = (h1 + h2) / 2;
            MeshObj(p, "Curtain", m, alongX ? P(c, at, h) : P(at, c, h), mat).transform.rotation = Quaternion.Euler(0, alongX ? 0 : 90, 0);
        }

        // curtain pair + rod for a window from a to b
        static void Curtains(Transform p, bool alongX, float at, float a, float b, float h1, float h2, string mat, float w = 0.75f)
        {
            Curtain(p, alongX, at, a - w * 0.6f, a + w * 0.4f, h1, h2, mat); Curtain(p, alongX, at, b - w * 0.4f, b + w * 0.6f, h1, h2, mat);
            if (alongX) Box(p, "Curtain rod", a - 0.7f, at - 0.03f, b + 0.7f, at + 0.03f, h2, h2 + 0.07f, "handle_black", false);
            else Box(p, "Curtain rod", at - 0.03f, a - 0.7f, at + 0.03f, b + 0.7f, h2, h2 + 0.07f, "handle_black", false);
        }

        // ======================================================================= cupboards
        // Box in cupboard space: face = side the shutters look at; front = plan line of the carcass front; u = along the wall; d = out of the front (+) or into the carcass (-)
        static GameObject Fb(Transform p, string name, char face, float front, float u1, float u2, float d1, float d2, float h1, float h2, string mat, bool collider = false)
        {
            switch (face)
            {
                case 'N': return Box(p, name, u1, front - d2, u2, front - d1, h1, h2, mat, collider);
                case 'S': return Box(p, name, u1, front + d1, u2, front + d2, h1, h2, mat, collider);
                case 'W': return Box(p, name, front - d2, u1, front - d1, u2, h1, h2, mat, collider);
                default: return Box(p, name, front + d1, u1, front + d2, u2, h1, h2, mat, collider);
            }
        }

        enum Grip { Tall, Low, High }   // long handle at hand height; short at the bottom (loft); short at the top (base unit)

        // carcass with n hinged shutters, 3 mm gaps, handles in pairs
        static void Shutters(Transform p, string name, char face, float front, float depth, float u1, float u2, float h1, float h2, int n, string mat, string body, string handle, Grip g)
        {
            Fb(p, name, face, front, u1, u2, -depth, 0, h1, h2, body, true);
            float w = (u2 - u1) / n;
            for (int i = 0; i < n; i++)
            {
                float a = u1 + i * w, b = a + w;
                Fb(p, name + " shutter", face, front, a + 0.006f, b - 0.006f, 0, 0.065f, h1 + 0.006f, h2 - 0.006f, mat);
                float hx = n == 1 || i % 2 == 0 ? b - 0.13f : a + 0.13f;
                float lo = g == Grip.Tall ? PLINTH + 2.9f : g == Grip.Low ? h1 + 0.15f : h2 - 0.75f, hi = lo + (g == Grip.Tall ? 1.25f : 0.55f);
                Fb(p, "Handle", face, front, hx - 0.025f, hx + 0.025f, 0.12f, 0.17f, lo, hi, handle);
                Fb(p, "Handle", face, front, hx - 0.02f, hx + 0.02f, 0.06f, 0.13f, lo + 0.08f, lo + 0.13f, handle);
                Fb(p, "Handle", face, front, hx - 0.02f, hx + 0.02f, 0.06f, 0.13f, hi - 0.13f, hi - 0.08f, handle);
            }
        }

        static void Drawers(Transform p, string name, char face, float front, float depth, float u1, float u2, float h1, float h2, int cols, int rows, string mat, string body, string handle)
        {
            Fb(p, name, face, front, u1, u2, -depth, 0, h1, h2, body, true);
            float w = (u2 - u1) / cols, h = (h2 - h1) / rows;
            for (int i = 0; i < cols; i++) for (int j = 0; j < rows; j++)
                {
                    float a = u1 + i * w, k = h1 + j * h, c = a + w / 2, m = k + h * 0.62f;
                    Fb(p, name + " front", face, front, a + 0.006f, a + w - 0.006f, 0, 0.065f, k + 0.006f, k + h - 0.006f, mat);
                    Fb(p, "Handle", face, front, c - 0.3f, c + 0.3f, 0.1f, 0.15f, m, m + 0.045f, handle);
                }
        }

        // mirror with an LED frame, on a wall or panel at 'front'
        static void LedMirror(Transform p, char face, float front, float u1, float u2, float h1, float h2)
        {
            Fb(p, "Mirror LED frame", face, front, u1 - 0.09f, u2 + 0.09f, 0.0f, 0.04f, h1 - 0.09f, h2 + 0.09f, "led_white");
            Fb(p, "Mirror", face, front, u1, u2, 0.04f, 0.06f, h1, h2, "mirror_fin");
        }

        // ======================================================================= joinery trims
        static void Architrave(Transform p, bool alongX, float at, float a, float b, float half, float head = PLINTH + DOOR_H, string mat = "frame_wood", float w = 0.24f, float stop = 0)
        {
            foreach (var s in new[] { -1f, 1f })
            {
                float n1 = at + s * half, n2 = at + s * (half + 0.045f);
                void T(float u1, float u2, float h1, float h2) { if (alongX) Box(p, "Door frame", u1, n1, u2, n2, h1, h2, mat, false); else Box(p, "Door frame", n1, u1, n2, u2, h1, h2, mat, false); }
                T(a - w, a, PLINTH, head + w); T(b, b + w, PLINTH, head + w); T(a, b, head, head + w);
            }
            void L(float u1, float u2, float h1, float h2) { if (alongX) Box(p, "Door lining", u1, at - half, u2, at + half, h1, h2, mat, false); else Box(p, "Door lining", at - half, u1, at + half, u2, h1, h2, mat, false); }
            if (stop != 0)   // rebate behind the closed leaf, on the side away from the swing, so no light shows through
            {
                float s1 = at + stop * 0.075f, s2 = at + stop * 0.13f;
                void K(float u1, float u2, float h1, float h2) { if (alongX) Box(p, "Door stop", u1, s1, u2, s2, h1, h2, mat, false); else Box(p, "Door stop", s1, u1, s2, u2, h1, h2, mat, false); }
                K(a, a + 0.14f, PLINTH, head); K(b - 0.14f, b, PLINTH, head); K(a, b, head - 0.12f, head);
            }
            L(a, a + 0.03f, PLINTH, head); L(b - 0.03f, b, PLINTH, head); L(a, b, head - 0.03f, head);
        }

        // 4" skirting on one wall face, broken at doors. side = direction the skirting projects
        static void Skirt(Transform p, char side, float at, float a, float b, params float[] gaps)
        {
            float cur = a;
            for (int i = 0; i <= gaps.Length; i += 2)
            {
                float end = i < gaps.Length ? gaps[i] : b;
                if (end > cur + 0.02f) Fb(p, "Skirting", side, at, cur, end, 0, 0.035f, PLINTH, PLINTH + 0.33f, "skirting");
                if (i < gaps.Length) cur = gaps[i + 1];
            }
        }

        // ======================================================================= false ceiling with cove light + downlights
        static void FalseCeiling(Transform p, float x1, float y1, float x2, float y2, float band = 1.5f)
        {
            float lo = TOP - 0.55f, hi = TOP - 0.45f, i1 = x1 + band, i2 = x2 - band, j1 = y1 + band, j2 = y2 - band;
            Box(p, "False ceiling", x1, y1, x2, j1, lo, hi, "gypsum", false); Box(p, "False ceiling", x1, j2, x2, y2, lo, hi, "gypsum", false);
            Box(p, "False ceiling", x1, j1, i1, j2, lo, hi, "gypsum", false); Box(p, "False ceiling", i2, j1, x2, j2, lo, hi, "gypsum", false);
            // LED strip hidden behind the lip
            Box(p, "Cove LED", i1 - 0.22f, j1 - 0.22f, i2 + 0.22f, j1 - 0.14f, hi, hi + 0.05f, "led_warm", false); Box(p, "Cove LED", i1 - 0.22f, j2 + 0.14f, i2 + 0.22f, j2 + 0.22f, hi, hi + 0.05f, "led_warm", false);
            Box(p, "Cove LED", i1 - 0.22f, j1, i1 - 0.14f, j2, hi, hi + 0.05f, "led_warm", false); Box(p, "Cove LED", i2 + 0.14f, j1, i2 + 0.22f, j2, hi, hi + 0.05f, "led_warm", false);
            float cx = (x1 + x2) / 2, cy = (y1 + y2) / 2;
            Area(p, cx, j1 - 0.12f, hi + 0.03f, i2 - i1, 0.2f); Area(p, cx, j2 + 0.12f, hi + 0.03f, i2 - i1, 0.2f);
            Area(p, i1 - 0.12f, cy, hi + 0.03f, 0.2f, j2 - j1); Area(p, i2 + 0.12f, cy, hi + 0.03f, 0.2f, j2 - j1);
            int nx = Mathf.Max(2, Mathf.RoundToInt((x2 - x1) / 4.5f)), ny = Mathf.Max(2, Mathf.RoundToInt((y2 - y1) / 4.5f));
            for (int i = 0; i < nx; i++) for (int j = 0; j < ny; j++)
                    if (i == 0 || j == 0 || i == nx - 1 || j == ny - 1)
                        Down(p, Mathf.Lerp(x1 + band / 2, x2 - band / 2, i / (nx - 1f)), Mathf.Lerp(y1 + band / 2, y2 - band / 2, j / (ny - 1f)), lo);
        }

        static float lampScale = 1.2f;
        static Light BakedLight(Transform p, string name, Vector3 pos, LightType type, float intensity, float range)
        {
            var go = new GameObject(name); go.transform.SetParent(p, false); go.transform.position = pos;
            var l = go.AddComponent<Light>(); l.type = type; l.intensity = intensity * lampScale; l.range = range; l.color = new Color(1f, 0.92f, 0.82f);   // about 4000 K
            l.shadows = LightShadows.Soft; l.lightmapBakeType = LightmapBakeType.Baked; return l;
        }

        static void Area(Transform p, float x, float y, float h, float sx, float sy)
        {
            var l = BakedLight(p, "Cove light", P(x, y, h), LightType.Rectangle, 3.2f, 5);
            l.areaSize = new Vector2(sx, sy) * FT; l.transform.rotation = Quaternion.Euler(-90, 0, 0);
        }

        // recessed downlight under a ceiling, loft or canopy at height h
        static void Down(Transform p, float x, float y, float h, float power = 1, float angle = 110, float r = 0.16f)
        {
            Cyl(p, "Downlight ring", x, y, h - 0.012f, r * 1.25f, 0.03f, "fitting"); Cyl(p, "Downlight", x, y, h - 0.03f, r, 0.02f, "led_down");
            var l = BakedLight(p, "Downlight beam", P(x, y, h - 0.06f), LightType.Spot, 1.6f * power, 6);
            l.spotAngle = angle; l.innerSpotAngle = angle * 0.35f; l.transform.rotation = Quaternion.Euler(90, 0, 0);
        }

        // surface light for small rooms
        static void Panel(Transform p, string name, float x, float y, float power)
        {
            Cyl(p, name + " ring", x, y, TOP - 0.1f, 0.42f, 0.12f, "fitting"); Cyl(p, name, x, y, TOP - 0.17f, 0.37f, 0.03f, "led_down");
            BakedLight(p, name + " light", P(x, y, TOP - 0.45f), LightType.Point, 1.5f * power, 6);
        }

        static GameObject Cyl(Transform p, string name, float x, float y, float h, float radius, float height, string mat)
            => Prim(p, PrimitiveType.Cylinder, name, x, y, h, radius * 2, height, radius * 2, mat, false);

        // ======================================================================= downloaded models
        // centred at plan (x, y), standing on height h (or hanging from it); yaw in degrees; scale 1 = real size; child = pick one object from a set
        static GameObject Model(Transform p, string key, float x, float y, float h, float yaw = 0, float scale = 1, string child = null, bool hang = false, bool collider = false)
        {
            var pivot = new GameObject(key); pivot.transform.SetParent(p, false);
            var go = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>($"{DIR}/Models/{key}/{key}.fbx"));
            if (child != null)
            {
                var kill = new List<GameObject>(); foreach (var q in go.GetComponentsInChildren<Renderer>()) if (!q.name.EndsWith(child)) kill.Add(q.gameObject);
                foreach (var q in kill) if (q) { Object.DestroyImmediate(q.GetComponent<Renderer>()); Object.DestroyImmediate(q.GetComponent<MeshFilter>()); }
            }
            var b = new Bounds(); bool first = true;
            foreach (var r in go.GetComponentsInChildren<Renderer>())
            {
                var ms = r.sharedMaterials; for (int i = 0; i < ms.Length; i++) ms[i] = ModelMat(key, ms[i] ? ms[i].name : key); r.sharedMaterials = ms;
                if (first) { b = r.bounds; first = false; } else b.Encapsulate(r.bounds);
            }
            go.transform.position -= new Vector3(b.center.x, hang ? b.max.y : b.min.y, b.center.z);
            go.transform.SetParent(pivot.transform, true);
            if (collider) { var bc = pivot.AddComponent<BoxCollider>(); bc.size = b.size * 0.94f; bc.center = new Vector3(0, b.size.y / 2, 0); }
            pivot.transform.localScale = Vector3.one * scale; pivot.transform.rotation = Turned * Quaternion.Euler(0, yaw, 0); pivot.transform.position = P(x, y, h);
            return pivot;
        }

        static Material ModelMat(string key, string name)
        {
            string id = "model_" + key + "_" + name.Replace(' ', '_').Replace('/', '_');
            if (mats.TryGetValue(id, out var m)) return m;
            m = FinAsset(id, "Indiramma/Model PBR");
            var files = Directory.GetFiles($"{DIR}/Models/{key}");
            // the longest texture prefix that the material name contains, e.g. potted_plant_01_leaves
            string prefix = key; foreach (var f in files) { var n = Path.GetFileNameWithoutExtension(f); int i = n.IndexOf("_diff_1k"); if (i > 0 && name.Contains(n.Substring(0, i)) && i > prefix.Length) prefix = n.Substring(0, i); }
            Texture2D Get(params string[] kinds)
            {
                foreach (var k in kinds) foreach (var f in files) { var n = Path.GetFileName(f); if (n.StartsWith($"{prefix}_{k}_1k") && !n.EndsWith(".meta")) return AssetDatabase.LoadAssetAtPath<Texture2D>(f); }
                return null;
            }
            m.SetTexture("_MainTex", Get("diff")); m.SetTexture("_BumpMap", Get("nor_gl")); m.SetTexture("_RoughTex", Get("rough")); m.SetTexture("_MetalTex", Get("metal")); m.SetTexture("_AlphaTex", Get("alpha", "opacity"));
            m.color = Color.white; return m;
        }

        // ======================================================================= sky, post-processing, bake
        static void FinishSky(Light sun)
        {
            string outp = PBR + "sky_soft.exr";
            var src = AssetDatabase.LoadAssetAtPath<Texture2D>(PBR + "sky_source.hdr");
            var px = src.GetPixels(); int best = 0; float bl = 0;
            for (int i = 0; i < px.Length; i++) { float l = px[i].r + px[i].g + px[i].b; if (l > bl) { bl = l; best = i; } }
            if (!File.Exists(outp))
            {   // the real sun is a Unity light, so soften it in the photo (else it would be baked twice)
                for (int i = 0; i < px.Length; i++) { float l = Mathf.Max(px[i].r, Mathf.Max(px[i].g, px[i].b)); if (l > 4) px[i] *= 4 / l; px[i].a = 1; }
                var t = new Texture2D(src.width, src.height, TextureFormat.RGBAHalf, false, true); t.SetPixels(px); File.WriteAllBytes(outp, t.EncodeToEXR(Texture2D.EXRFlags.CompressZIP)); Object.DestroyImmediate(t);
                AssetDatabase.ImportAsset(outp);
                var imp = (TextureImporter)AssetImporter.GetAtPath(outp); imp.mipmapEnabled = false; imp.maxTextureSize = 2048; imp.wrapModeV = TextureWrapMode.Clamp; imp.SaveAndReimport();
            }
            float lon = (0.5f - (best % src.width + 0.5f) / src.width) * 360, lat = ((best / src.width + 0.5f) / src.height - 0.5f) * 180;
            var toSun = -sun.transform.forward; float want = Mathf.Atan2(toSun.z, toSun.x) * Mathf.Rad2Deg;
            sun.transform.rotation = Quaternion.Euler(Mathf.Clamp(lat, 30, 55), sun.transform.eulerAngles.y, 0);
            var m = FinAsset("sky", "Skybox/Panoramic"); m.SetTexture("_MainTex", AssetDatabase.LoadAssetAtPath<Texture2D>(outp));
            m.SetFloat("_Rotation", Mathf.Repeat(want - lon, 360)); m.SetFloat("_Exposure", 1.0f); m.SetColor("_Tint", Color.gray);
            RenderSettings.skybox = m; RenderSettings.ambientMode = AmbientMode.Skybox; RenderSettings.ambientIntensity = 1; RenderSettings.defaultReflectionMode = DefaultReflectionMode.Skybox;
            Debug.Log($"[Indiramma] sky sun lon {lon:0} lat {lat:0}");
        }

        static void AddPost(Camera c)
        {
            c.allowHDR = true;
            var l = c.gameObject.AddComponent<PostProcessLayer>();
            l.Init(AssetDatabase.LoadAssetAtPath<PostProcessResources>("Packages/com.unity.postprocessing/PostProcessing/PostProcessResources.asset"));
            l.volumeTrigger = c.transform; l.volumeLayer = 1; l.antialiasingMode = PostProcessLayer.Antialiasing.SubpixelMorphologicalAntialiasing;
        }

        static void Look(float exposure)
        {
            string path = $"{FIN}/Look{sceneTag}.asset"; AssetDatabase.DeleteAsset(path);
            var pr = ScriptableObject.CreateInstance<PostProcessProfile>(); AssetDatabase.CreateAsset(pr, path);
            var g = pr.AddSettings<ColorGrading>(); g.tonemapper.Override(Tonemapper.Neutral); g.postExposure.Override(exposure); g.saturation.Override(6); g.contrast.Override(12);
            var b = pr.AddSettings<Bloom>(); b.intensity.Override(1.2f); b.threshold.Override(1.4f); b.diffusion.Override(5);
            var a = pr.AddSettings<AmbientOcclusion>(); a.mode.Override(AmbientOcclusionMode.MultiScaleVolumetricObscurance); a.intensity.Override(0.45f); a.thicknessModifier.Override(1);
            foreach (var s in pr.settings) { s.hideFlags = HideFlags.HideInInspector | HideFlags.HideInHierarchy; AssetDatabase.AddObjectToAsset(s, pr); }
            EditorUtility.SetDirty(pr); AssetDatabase.SaveAssets();
            var go = new GameObject("Look (post-processing)"); go.transform.SetParent(root, false);
            var v = go.AddComponent<PostProcessVolume>(); v.isGlobal = true; v.sharedProfile = pr;
        }

        // glossy floors reflect their own room; probes light doors, plants and small parts
        static void RoomProbes(params Vector4[] rooms)
        {
            Physics.SyncTransforms(); var g = Group("Probes"); var pts = new List<Vector3>();
            foreach (var r in rooms)
            {
                var go = new GameObject("Reflection probe"); go.transform.SetParent(g, false); go.transform.position = P((r.x + r.z) / 2, (r.y + r.w) / 2, PLINTH + 5);
                var rp = go.AddComponent<ReflectionProbe>(); rp.mode = ReflectionProbeMode.Baked; rp.boxProjection = true; rp.hdr = true; rp.resolution = 256; rp.importance = 2; rp.blendDistance = 0;
                rp.size = new Vector3(r.z - r.x + 0.1f, WALL_H + 0.1f, r.w - r.y + 0.1f) * FT;
                int nx = Mathf.Max(3, Mathf.CeilToInt((r.z - r.x) / 2.2f)), ny = Mathf.Max(3, Mathf.CeilToInt((r.w - r.y) / 2.2f));
                for (int i = 0; i < nx; i++) for (int j = 0; j < ny; j++) foreach (var h in new[] { 0.6f, 4.5f, 8.8f })
                        {
                            var q = P(Mathf.Lerp(r.x + 0.4f, r.z - 0.4f, i / (nx - 1f)), Mathf.Lerp(r.y + 0.4f, r.w - 0.4f, j / (ny - 1f)), PLINTH + h);
                            if (!Physics.CheckSphere(q, 0.05f)) pts.Add(q);      // a probe inside a cupboard would be black
                        }
            }
            for (float x = -3; x <= 36; x += 6.5f) for (float y = -3; y <= 41; y += 6.5f) foreach (var h in new[] { 1f, 6f, 17f }) if (h > 15 || x < 1.4f || x > 25.4f || y < 2.6f || y > 36.5f) pts.Add(P(x, y, h));
            var lp = new GameObject("Light probes"); lp.transform.SetParent(g, false); lp.AddComponent<LightProbeGroup>().probePositions = pts.ToArray();
        }

        // Unity's cube gives all six faces the same light-map share, which smears light on long thin walls. This gives every box its true proportions.
        static Mesh LitCube(Vector3 s)
        {
            string key = $"cube {s.x:0.00} {s.y:0.00} {s.z:0.00}";
            if (meshes.TryGetValue(key, out var old)) return old;
            var src = Resources.GetBuiltinResource<Mesh>("Cube.fbx"); var v = src.vertices;
            for (int i = 0; i < v.Length; i++) v[i] = Vector3.Scale(v[i], s);
            var m = new Mesh { vertices = v, normals = src.normals, uv = src.uv, triangles = src.triangles }; m.RecalculateTangents(); m.RecalculateBounds(); SaveMesh(key, m);
            v = m.vertices; for (int i = 0; i < v.Length; i++) v[i] = new Vector3(v[i].x / s.x, v[i].y / s.y, v[i].z / s.z);   // back to a unit cube, the transform keeps the size
            m.vertices = v; m.RecalculateBounds(); EditorUtility.SetDirty(m); return m;
        }

        static void BakePrepare()
        {
            // a door leaf sits inside the wall line, where light probes are half dark: light it from the room side instead
            foreach (var d in root.GetComponentsInChildren<Door>(true))
            {
                var rs = d.GetComponentsInChildren<Renderer>(true); var c = rs[0].bounds.center; var to = P(13, 22, 0) - c; to.y = 0;
                var an = new GameObject(d.name + " light anchor").transform; an.SetParent(root.Find("Probes"), false); an.position = c + to.normalized * 0.5f;
                foreach (var r in rs) r.probeAnchor = an;
            }
            foreach (var r in root.GetComponentsInChildren<Renderer>(true))
            {
                if (r is MeshRenderer mr && !r.GetComponent<TextMesh>() && !r.GetComponentInParent<Door>() && !r.GetComponentInParent<Spin>() && r.sharedMaterial != mats["glass"] && r.sharedMaterial != mats["glass_clear"])
                {
                    GameObjectUtility.SetStaticEditorFlags(r.gameObject, StaticEditorFlags.ContributeGI | StaticEditorFlags.ReflectionProbeStatic);
                    var s = r.bounds.size; float area = 2 * (s.x * s.y + s.y * s.z + s.x * s.z);
                    bool model = r.sharedMaterial.shader.name == "Indiramma/Model PBR";
                    var mf = r.GetComponent<MeshFilter>();
                    if (!model && area >= 0.12f && mf.sharedMesh.name == "Cube" && r.transform.rotation == Quaternion.identity) mf.sharedMesh = LitCube(r.transform.localScale);
                    if (model || area < 0.12f || mf.sharedMesh.name == "Cylinder" || mf.sharedMesh.name == "Sphere") mr.receiveGI = ReceiveGI.LightProbes; else mr.scaleInLightmap = area > 1e5f ? 0.004f : area > 400 ? 0.1f : r.transform.parent.name == "Site" ? 0.3f : 1;
                }
                r.lightProbeUsage = LightProbeUsage.BlendProbes; r.reflectionProbeUsage = ReflectionProbeUsage.Simple;
            }
        }

        // light bake in its own run of Unity. The memory peak comes at the end (reflection pictures, writing the files); if a run is stopped there on a small Mac, run it again: finished parts come from Unity's cache
        static void BakeScene(string path, float texelsPerMetre, int samples) { var s = EditorSceneManager.OpenScene(path); BakeLight(texelsPerMetre, samples); EditorSceneManager.SaveScene(s); }

        // needs nothing but the open scene, so it can run in a fresh Unity: baking after building in one go can fill the memory of an 8 GB Mac
        static void BakeLight(float texelsPerMetre, int samples)
        {
            var ls = new LightingSettings { name = "House lighting", bakedGI = true, realtimeGI = false, mixedBakeMode = MixedLightingMode.IndirectOnly, lightmapper = LightingSettings.Lightmapper.ProgressiveGPU,
                lightmapResolution = texelsPerMetre, lightmapPadding = 5, lightmapMaxSize = 2048, directSampleCount = 32, indirectSampleCount = samples, environmentSampleCount = samples / 2, maxBounces = 4,
                directionalityMode = LightmapsMode.NonDirectional, ao = false, filteringMode = LightingSettings.FilterMode.Auto, lightmapCompression = LightmapCompression.None };
            Lightmapping.lightingSettings = ls;
            EditorUserSettings.SetConfigValue("lightmappingBakingProfile", "4");      // Lighting window > GPU Baking Profile > Lowest Memory Usage: works in small tiles, so an 8 GB Mac does not run out of memory
            var t0 = System.DateTime.Now; bool ok = Lightmapping.Bake();
            Debug.Log($"[Indiramma] light bake ok={ok} in {(System.DateTime.Now - t0).TotalSeconds:0} s, {LightmapSettings.lightmaps.Length} lightmaps");
        }
    }
}
