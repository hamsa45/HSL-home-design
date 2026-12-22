// Roof helpers: RCC slab, light sheet roof over a sit-out, light sheet shades over the openings, and the slab area measurement.
using UnityEditor;
using UnityEngine;

namespace IndirammaHouse
{
    public static partial class HouseBuilder
    {
        const float MAX_PLINTH = 600f, MAX_SLAB = 750f;   // sq ft (scheme rule as understood; housing AE to confirm)

        // x1..y2 = outer wall faces. sitY1..sitY2 = sit-out along the east wall, sitX = outer edge of its sheet roof.
        static Transform RoofAndShades(float x1, float y1, float x2, float y2, float sitY1, float sitY2, float sitX, bool posts,
                                       Opening[] nOps, Opening[] sOps, Opening[] wOps, Opening[] eOps)
        {
            Mat("sheet", "#7F8F99", 0.4f, 0.2f);
            var roof = Group("Roof");
            Box(roof, $"RCC slab ({(x2 - x1) * (y2 - y1):0} sq ft, flush with walls)", x1, y1, x2, y2, TOP, TOP + SLAB, "concrete");
            Box(roof, "Ceiling plaster (white)", x1 + 0.375f, y1 + 0.375f, x2 - 0.375f, y2 - 0.375f, TOP - 0.04f, TOP, "ceiling_white", false);

            // sit-out: light sheet on a steel frame, not part of the slab
            Sheet(roof, "Sit-out sheet roof (light, not RCC)", 'E', x2, sitY1 - 0.2f, sitY2 + 0.2f, sitX - x2, 11.4f, 10.6f);
            if (posts)
            {
                float px = sitX - 0.75f;
                Box(roof, "Sit-out steel beam", px, sitY1, px + 0.25f, sitY2, 10.4f, 10.6f, "frame", false);
                Box(roof, "Portico column N (steel post)", px, sitY1 + 0.2f, px + 0.25f, sitY1 + 0.45f, PLINTH - 0.5f, 10.4f, "frame");
                Box(roof, "Portico column S (steel post)", px, sitY2 - 0.45f, px + 0.25f, sitY2 - 0.2f, PLINTH - 0.5f, 10.4f, "frame");
            }
            foreach (var o in nOps) Shade(roof, 'N', y1, o);
            foreach (var o in sOps) Shade(roof, 'S', y2, o);
            foreach (var o in wOps) Shade(roof, 'W', x1, o);
            foreach (var o in eOps) if (o.a < sitY1 || o.b > sitY2) Shade(roof, 'E', x2, o);   // the rest are under the sit-out roof
            return roof;
        }

        static void Shade(Transform p, char side, float face, Opening o)
            => Sheet(p, "Window/door shade (light sheet) " + side, side, face, o.a - 0.35f, o.b + 0.35f, 1.4f, PLINTH + o.head + 0.6f, PLINTH + o.head + 0.15f);

        // thin sheet fixed to a wall face, from a to b along the wall, falling from hHigh at the wall to hLow at its outer edge
        static void Sheet(Transform p, string name, char side, float face, float a, float b, float depth, float hHigh, float hLow)
        {
            float mid = (a + b) / 2, len = Mathf.Sqrt(depth * depth + (hHigh - hLow) * (hHigh - hLow));
            float ang = Mathf.Atan2(hHigh - hLow, depth) * Mathf.Rad2Deg, h = (hHigh + hLow) / 2;
            bool ew = side == 'E' || side == 'W';
            float outward = side == 'E' || side == 'S' ? depth / 2 : -depth / 2;
            var go = Prim(p, PrimitiveType.Cube, name, ew ? face + outward : mid, ew ? mid : face + outward, h,
                          ew ? len : b - a, 0.06f, ew ? b - a : len, "sheet", false);
            go.transform.rotation = side == 'E' ? Quaternion.Euler(0, 0, -ang) : side == 'W' ? Quaternion.Euler(0, 0, ang)
                                  : side == 'N' ? Quaternion.Euler(ang, 0, 0) : Quaternion.Euler(-ang, 0, 0);
        }

        // future stair on the south side, 1'6" clear of the wall so windows and shades stay free
        static void FutureStair(float southFace)
        {
            var stair = Group("Future staircase (after final instalment)");
            const int risers = 20; float rise = (TOP + SLAB) / risers; const float tread = 10f / 12f; // 7.45" x 10"
            float y1 = southFace + 1.5f, y2 = southFace + 4.5f;
            for (int i = 0; i < risers - 1; i++)
                Box(stair, $"Step {i + 1}", 24 - tread * (i + 1), y1, 24 - tread * i, y2, 0, (i + 1) * rise, "ghost");
            float landX = 24 - tread * (risers - 1);
            Box(stair, "Top landing (onto roof)", landX - 3, southFace, landX, y2, TOP, TOP + SLAB, "ghost");
        }

        // overall outside size + window and door widths around the plan
        static void OuterDims(Transform lab, float x1, float y1, float x2, float y2, Opening[] nOps, Opening[] sOps, Opening[] wOps, Opening[] eOps)
        {
            DimH(lab, x1, x2, 5.7f, 1.8f); DimV(lab, x1 - 1.9f, y1, y2, 1.6f);
            foreach (var o in nOps) DimText(lab, (o.glass ? "W " : "D ") + FtIn(o.b - o.a), (o.a + o.b) / 2, y1 - 0.7f, 1.1f, 0);
            foreach (var o in sOps) DimText(lab, (o.glass ? "W " : "D ") + FtIn(o.b - o.a), (o.a + o.b) / 2, y2 + 0.6f, 1.1f, 0);
            foreach (var o in wOps) DimText(lab, "W " + FtIn(o.b - o.a), x1 - 0.6f, (o.a + o.b) / 2, 1.1f, -90);
            foreach (var o in eOps) DimText(lab, (o.glass ? "W " : "D ") + FtIn(o.b - o.a), x2 + 0.7f, (o.a + o.b) / 2, 1.1f, -90);
        }

        // measured from the built model, not from the design numbers
        static float MeasuredSlab(Transform house)
        {
            float area = 0;
            var st = house.Find("Staircase");      // scene E: the stair rises through the slab outline, so its footprint counts
            if (st) { var b = new Bounds(); bool first = true; foreach (var r in st.GetComponentsInChildren<Renderer>()) { if (first) { b = r.bounds; first = false; } else b.Encapsulate(r.bounds); } area += Footprint(b); }
            foreach (var r in house.Find("Roof").GetComponentsInChildren<Renderer>(true))
                if (r.sharedMaterial == AssetDatabase.LoadAssetAtPath<Material>(MAT_DIR + "/concrete.mat"))
                    area += r.bounds.size.x * r.bounds.size.z / (FT * FT);
            return area;
        }

        static float Footprint(Bounds b) => b.size.x * b.size.z / (FT * FT);
    }
}
