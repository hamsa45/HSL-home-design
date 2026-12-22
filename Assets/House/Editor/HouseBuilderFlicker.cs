// Two surfaces at exactly the same place flicker when you walk around, because the graphics chip cannot decide which one is in front.
// This finds every visible pair in the open house (closer than 1 mm, looking the same way) and lets the smaller part stand out by 3 mm. Runs at the end of each build.
// Parts that already stand out a little on purpose, such as the gold lines on the doors, are left alone.
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace IndirammaHouse
{
    public static partial class HouseBuilder
    {
        const float SAME = 0.001f, APART = 0.003f;
        struct Face { public Vector2 a, b, c; public Rect r; public float d; public int o; }
        class FlickerPair { public MeshRenderer a, b; public Vector3 normal, at; public float area, behindA, behindB; public override string ToString() => $"{a.name} [{a.sharedMaterial?.name}] | {b.name} [{b.sharedMaterial?.name}] | {area * 1e4f:0} cm2 at x {at.x / FT:0.0} y {-at.z / FT:0.0} h {at.y / FT:0.0}"; }

        [MenuItem("Indiramma/Remove flickering surfaces")]
        static void FlickerMenu() { Debug.Log($"[Indiramma] flickering pairs left: {NoFlicker()}"); EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene()); }

        // once with the doors shut and once with them open, because an open door shows its edges
        static int NoFlicker()
        {
            int left = Separate(); var doors = Object.FindObjectsByType<Door>(FindObjectsInactive.Include); var shut = doors.Select(d => d.transform.localRotation).ToArray();
            foreach (var d in doors) d.transform.localRotation = Quaternion.Euler(0, d.openAngle, 0);
            left += Separate(); for (int i = 0; i < doors.Length; i++) doors[i].transform.localRotation = shut[i];
            return left;
        }

        static int Separate()
        {
            for (int round = 0; ; round++)
            {
                var pairs = FlickerPairs(); if (round == 0) Debug.Log($"[Indiramma] flickering pairs found: {pairs.Count}"); if (pairs.Count == 0 || round == 8) return pairs.Count;
                var moved = new HashSet<MeshRenderer>();
                foreach (var p in pairs)
                {
                    if (moved.Contains(p.a) || moved.Contains(p.b)) continue;           // seen again in the next round
                    var front = Front(p.a) != Front(p.b) ? (Front(p.a) ? p.a : p.b) : Volume(p.a) < Volume(p.b) ? p.a : p.b; moved.Add(front); var t = front.transform; float step = APART + (front == p.a ? p.behindA : p.behindB);
                    // a box grows on this one side only, so its other sides stay where they are and no gap opens behind it; anything else is moved
                    var n = t.InverseTransformDirection(p.normal); int k = Mathf.Abs(n.x) > 0.999f ? 0 : Mathf.Abs(n.y) > 0.999f ? 1 : Mathf.Abs(n.z) > 0.999f ? 2 : -1; var mesh = front.GetComponent<MeshFilter>().sharedMesh;
                    if (k >= 0 && t.childCount == 0 && t.parent.lossyScale == Vector3.one && IsBox(mesh))
                    {
                        var s = t.localScale; var far = mesh.bounds.center; far[k] -= Mathf.Sign(n[k]) * mesh.bounds.extents[k]; var keep = t.TransformPoint(far);
                        s[k] *= 1 + step / (mesh.bounds.size[k] * Mathf.Abs(s[k])); t.localScale = s; t.position += keep - t.TransformPoint(far);
                    }
                    else t.position += p.normal * step;
                }
            }
        }

        static bool Front(Renderer r) => r.name.Contains("clad");       // stone cladding covers the wall, never the other way round
        static float Volume(Renderer r) { var s = r.bounds.size; return (s.x + 0.001f) * (s.y + 0.001f) * (s.z + 0.001f); }

        static bool IsBox(Mesh m)
        {
            if (m.vertexCount > 36) return false; var b = m.bounds; if (b.size.x <= 0 || b.size.y <= 0 || b.size.z <= 0) return false;
            foreach (var v in m.vertices) { var e = v - b.center; for (int i = 0; i < 3; i++) if (Mathf.Abs(Mathf.Abs(e[i]) - b.extents[i]) > 1e-4f) return false; }
            return true;
        }

        static List<FlickerPair> FlickerPairs()
        {
            var rs = Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Exclude).Where(r => r.enabled && r.bounds.size.magnitude < 60 && r.GetComponent<MeshFilter>() && r.GetComponent<MeshFilter>().sharedMesh).ToArray();
            var planes = new Dictionary<(Vector3Int, int), List<Face>>(); var axes = new Dictionary<Vector3Int, (Vector3 n, Vector3 u, Vector3 v)>(); var solids = new List<(Transform t, Bounds b)>();
            for (int o = 0; o < rs.Length; o++)
            {
                var m = rs[o].GetComponent<MeshFilter>().sharedMesh; var M = rs[o].transform.localToWorldMatrix; var v = m.vertices.Select(M.MultiplyPoint3x4).ToArray(); var t = m.triangles; float side = M.determinant < 0 ? -1 : 1;
                if (rs[o].sharedMaterial && rs[o].sharedMaterial.renderQueue < 3000 && IsBox(m)) solids.Add((rs[o].transform, m.bounds));
                for (int i = 0; i < t.Length; i += 3)
                {
                    Vector3 a = v[t[i]], b = v[t[i + 1]], c = v[t[i + 2]]; var n = Vector3.Cross(b - a, c - a); if (n.magnitude < 0.0001f) continue; n = n.normalized * side;
                    var k = Vector3Int.RoundToInt(n * 100); if (!axes.TryGetValue(k, out var ax)) { var u = Vector3.Cross(n, Mathf.Abs(n.y) > 0.9f ? Vector3.right : Vector3.up).normalized; axes[k] = ax = (n, u, Vector3.Cross(n, u)); }
                    Vector2 On(Vector3 p) => new Vector2(Vector3.Dot(p, ax.u), Vector3.Dot(p, ax.v));
                    var f = new Face { a = On(a), b = On(b), c = On(c), d = Vector3.Dot(a, ax.n), o = o }; var lo = Vector2.Min(f.a, Vector2.Min(f.b, f.c)); var hi = Vector2.Max(f.a, Vector2.Max(f.b, f.c)); f.r = Rect.MinMaxRect(lo.x, lo.y, hi.x, hi.y);
                    var key = (k, Mathf.FloorToInt(f.d / SAME)); if (!planes.TryGetValue(key, out var l)) planes[key] = l = new List<Face>(); l.Add(f);
                }
            }
            var found = new Dictionary<(int, int, Vector3Int), FlickerPair>();
            foreach (var plane in planes)
            {
                var ax = axes[plane.Key.Item1]; int own = plane.Value.Count; var all = plane.Value.Select(f => (f, here: true)).ToList(); if (planes.TryGetValue((plane.Key.Item1, plane.Key.Item2 + 1), out var next)) all.AddRange(next.Select(f => (f, here: false)));
                all.Sort((x, y) => x.f.r.xMin.CompareTo(y.f.r.xMin));
                for (int i = 0; i < all.Count; i++) for (int j = i + 1; j < all.Count && all[j].f.r.xMin < all[i].f.r.xMax; j++)
                {
                    Face A = all[i].f, B = all[j].f; if (A.o == B.o || !(all[i].here || all[j].here) || Mathf.Abs(A.d - B.d) > SAME || !A.r.Overlaps(B.r)) continue;
                    var p = Overlap(A, B); if (p.Count < 3) continue; float area = 0; var mid = Vector2.zero; for (int k = 0; k < p.Count; k++) { area += Turn(p[k], p[(k + 1) % p.Count]) / 2; mid += p[k] / p.Count; }
                    area = Mathf.Abs(area); if (area < 0.00005f) continue;
                    var at = ax.n * Mathf.Max(A.d, B.d) + ax.u * mid.x + ax.v * mid.y; var above = at + ax.n * 0.004f; if (solids.Any(s => s.b.Contains(s.t.InverseTransformPoint(above)))) continue;      // buried in something solid: never seen
                    var id = (Mathf.Min(A.o, B.o), Mathf.Max(A.o, B.o), plane.Key.Item1); if (!found.TryGetValue(id, out var q)) found[id] = q = new FlickerPair { a = rs[id.Item1], b = rs[id.Item2], normal = ax.n, at = at, behindA = Mathf.Max(0, (A.o < B.o ? B.d - A.d : A.d - B.d)), behindB = Mathf.Max(0, (A.o < B.o ? A.d - B.d : B.d - A.d)) }; q.area += area;
                }
            }
            return found.Values.OrderByDescending(p => p.area).ToList();
        }

        static float Turn(Vector2 a, Vector2 b) => a.x * b.y - a.y * b.x;

        // the part two triangles share
        static List<Vector2> Overlap(Face A, Face B)
        {
            var p = new List<Vector2> { A.a, A.b, A.c }; var q = Turn(B.b - B.a, B.c - B.a) < 0 ? new[] { B.a, B.c, B.b } : new[] { B.a, B.b, B.c };
            for (int i = 0; i < 3 && p.Count > 0; i++)
            {
                Vector2 s = q[i], e = q[(i + 1) % 3]; var o = new List<Vector2>();
                for (int k = 0; k < p.Count; k++) { Vector2 x = p[k], y = p[(k + 1) % p.Count]; float dx = Turn(e - s, x - s), dy = Turn(e - s, y - s); if (dx >= 0) o.Add(x); if (dx > 0 && dy < 0 || dx < 0 && dy > 0) o.Add(Vector2.Lerp(x, y, dx / (dx - dy))); }
                p = o;
            }
            return p;
        }
    }
}
