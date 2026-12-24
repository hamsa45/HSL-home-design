// Design-2 (scene F) inside: cupboards, puja room, bathroom, lights. Hall and kitchen are the same as in Design-1 (HallSet, KitchenSet). Units: feet; wall positions are in HouseBuilderF.cs.
using UnityEngine;

namespace IndirammaHouse
{
    public static partial class HouseBuilder
    {
        static void FinishMaterialsF()
        {
            W("fl_bath", "Concrete031", 4, 0.35f, "#B9BCC0", 1.1f, false, 0, 1, 1, "#77797C", 2.75f, 19.625f);          // 1' x 1' anti-skid
            W("tile_bath", "Marble012", 5, 0.9f, "#F3F1EC", 0.3f, false, 1, 2, 1, "#D5D6D8", 2.75f, 19.625f); W("tile_bath_warm", "Travertine009", 5, 0.7f, "#E3D3BD", 0.5f, false, 0, 2, 1, "#B9A88F", 2.75f, 19.625f);
            W("fl_puja", "Marble012", 5, 0.93f, "#FBF9F4", 0.3f, false, 1, 2, 2, "#C9A04A", 13.7875f, 27.775f, 0, 0.03f);
        }

        static void FurnishF(Transform w, Transform f)
        {
            const float F = PLINTH, o = 0.375f, t = 0.1875f, HW = 13.7875f, BW = 13.4125f;    // HW = hall face, BW = bedroom face of the wall between them
            // ---------------- door frames, skirting ----------------
            Architrave(w, false, 23.875f, 11.2f, 14.2f, o, stop: 1); Architrave(w, true, 9.625f, 18.15f, 21, o, stop: -1); Architrave(w, true, 35.625f, 18.8f, 21.25f, o, w: 0.17f, stop: 1);
            Architrave(w, true, 27.5875f, 14.8f, 17.1f, t, w: 0.17f, stop: -1); Architrave(w, true, 27.5875f, 18.66f, 21.25f, t); Architrave(w, true, 19.4375f, 10.65f, 13.15f, t, stop: 1); Architrave(w, true, 25.3125f, 10.65f, 13.15f, t, stop: -1); Architrave(w, false, 10.225f, 20.0f, 22.5f, t, stop: -1);
            Skirt(w, 'E', HW, 10, 20.3f); Skirt(w, 'E', HW, 25.125f, 27.4f); Skirt(w, 'W', 23.5f, 10, 27.4f, 10.95f, 14.45f); Skirt(w, 'S', 10, HW, 23.5f, 17.9f, 21.25f); Skirt(w, 'N', 27.4f, HW, 23.5f, 14.62f, 17.28f, 18.41f, 21.5f);
            Skirt(w, 'E', 2.75f, 10, 19.25f); Skirt(w, 'S', 10, 2.75f, 11.4f); Skirt(w, 'W', BW, 16.35f, 19.25f); Skirt(w, 'N', 19.25f, 2.75f, BW, 10.4f, 13.4f);
            Skirt(w, 'E', 2.75f, 25.5f, 35.25f); Skirt(w, 'W', BW, 25.5f, 27.95f); Skirt(w, 'S', 25.5f, 2.75f, BW, 10.4f, 13.4f); Skirt(w, 'N', 35.25f, 2.75f, 11.4f);

            HallSet(f);
            // hand wash beside the passage and the kitchen, instead of the basin inside the bathroom
            HandWash(f, HW, 25.4f, 26.85f);

            // ---------------- mother's room: oak lofts, white shutters, gold handles (photos 1 and 2), wardrobe along the hall-side wall ----------------
            const float cf = 11.5f, cd = 1.87f;
            Fb(f, "Wardrobe plinth", 'W', cf, 10.05f, 16.2f, -cd, -0.08f, F, F + 0.32f, "oak", true);
            Shutters(f, "Mother wardrobe", 'W', cf, cd, 10.05f, 16.2f, F + 0.32f, F + 7.3f, 5, "white_gloss", "carcass", "handle_gold", Grip.Tall); Fb(f, "Wardrobe side", 'W', cf, 16.2f, 16.28f, -cd, 0.065f, F, F + 7.38f, "oak", true);
            Shutters(f, "Mother loft", 'W', cf, cd, 10.05f, 19.2f, F + 7.38f, F + 9.42f, 7, "oak", "oak", "handle_gold", Grip.Low);
            foreach (var y in new[] { 17.0f, 18.4f }) Down(f, 12.4f, y, F + 7.38f, 0.4f);
            Drawers(f, "Dresser drawers", 'N', 17.95f, 1.25f, 6.9f, 9.0f, F + 0.32f, F + 2.3f, 1, 3, "white_gloss", "oak", "handle_gold"); Fb(f, "Dresser top", 'N', 17.95f, 6.86f, 9.04f, -1.27f, 0.08f, F + 2.3f, F + 2.38f, "oak");
            Fb(f, "Dresser back", 'N', 19.25f, 6.86f, 9.04f, 0, 0.05f, F + 2.38f, F + 7.3f, "oak"); LedMirror(f, 'N', 19.2f, 7.25f, 8.65f, F + 2.95f, F + 6.8f); BakedLight(f, "Mirror light", P(7.95f, 18.6f, F + 5), LightType.Point, 0.45f, 4);
            BedF(f, "Mother bed", 10.2f, "fab_sage", "fab_mustard", "fab_sofa"); Nightstand(f, 2.8f, 15.5f); Pictures(f, 12.7f, "fab_mustard", "fab_sage"); Blind(f, 'E', 2.75f, 15.35f, 18.02f, F + 7.05f, F + 5.4f);
            Fb(f, "Headboard wall", 'E', 2.75f, 10.02f, 19.22f, 0, 0.02f, F + 0.33f, F + 2.98f, "wall_green");

            // ---------------- master: greige wardrobes with a mirror niche, window seat with drawers (photo 3) ----------------
            const float mf = 11.44f, md = 1.93f;
            Fb(f, "Wardrobe plinth", 'W', mf, 28.05f, 35.2f, -md, -0.08f, F, F + 0.28f, "greige_gloss", true);
            Shutters(f, "Master wardrobe N", 'W', mf, md, 28.05f, 30.6f, F + 0.28f, F + 7.3f, 2, "greige_gloss", "carcass", "handle_black", Grip.Tall); Shutters(f, "Master wardrobe S", 'W', mf, md, 32.6f, 35.2f, F + 0.28f, F + 7.3f, 2, "greige_gloss", "carcass", "handle_black", Grip.Tall);
            Drawers(f, "Master dresser", 'W', mf, md, 30.6f, 32.6f, F + 0.28f, F + 2.3f, 1, 3, "white_gloss", "carcass", "handle_black"); Fb(f, "Master dresser top", 'W', mf, 30.6f, 32.6f, -md, 0.06f, F + 2.3f, F + 2.38f, "walnut");
            Fb(f, "Master dresser back", 'W', mf, 30.6f, 32.6f, -md, -md + 0.06f, F + 2.38f, F + 7.35f, "walnut"); LedMirror(f, 'W', mf + md - 0.06f, 30.95f, 32.25f, F + 2.95f, F + 6.7f); Down(f, 12.3f, 31.6f, F + 7.35f, 0.5f);
            Shutters(f, "Master loft", 'W', mf, md, 25.55f, 35.2f, F + 7.35f, F + 9.42f, 8, "greige_gloss", "carcass", "handle_black", Grip.Low); foreach (var y in new[] { 26.1f, 27.4f }) Down(f, 12.4f, y, F + 7.35f, 0.4f);
            Drawers(f, "Window seat drawers", 'N', 33.85f, 1.36f, 5.9f, 9.6f, F + 0.1f, F + 1.4f, 3, 1, "white_gloss", "white_gloss", "handle_black"); RB(f, "Window seat cushion", 5.92f, 33.82f, 9.58f, 35.18f, F + 1.4f, F + 1.72f, 0.1f, "fab_grey", true);
            foreach (var s in new[] { -1f, 1f }) RB(f, "Seat pillow", 7.75f + s * 1.5f - 0.18f, 34.1f, 7.75f + s * 1.5f + 0.18f, 35.1f, F + 1.72f, F + 2.75f, 0.16f, "fab_navy").transform.rotation = Quaternion.Euler(0, 0, s * -16);
            Blind(f, 'N', 35.25f, 6.2f, 9.3f, F + 7.0f, F + 5.2f); BedF(f, "Master bed", 27.0f, "fab_white", "fab_grey", "fab_navy"); Nightstand(f, 2.8f, 25.75f); Nightstand(f, 2.8f, 32.2f);
            Pictures(f, 29.5f, "fab_navy", "fab_grey"); Fb(f, "Headboard wall", 'E', 2.75f, 25.52f, 35.22f, 0, 0.02f, F + 0.33f, F + 2.98f, "wall_warm");

            KitchenSet(f, 32.25f); PujaF(f); BathF(w, f);
        }

        static void HandWash(Transform f, float wall, float a, float b)
        {
            const float F = PLINTH; float m = (a + b) / 2, c = wall + 0.5f;
            Shutters(f, "Hand wash cabinet", 'E', wall + 0.88f, 0.86f, a + 0.05f, b - 0.05f, F + 1.2f, F + 2.45f, 1, "oak", "oak", "handle_black", Grip.High); Box(f, "Hand wash top", wall, a, wall + 0.95f, b, F + 2.45f, F + 2.55f, "granite_black", false);
            Box(f, "Hand wash bowl", c - 0.27f, m - 0.5f, c + 0.32f, m + 0.5f, F + 2.55f, F + 2.62f, "ceramic", false);
            foreach (var s in new[] { -1f, 1f }) RB(f, "Hand wash rim", c - 0.32f, m + s * 0.52f - 0.05f, c + 0.38f, m + s * 0.52f + 0.05f, F + 2.55f, F + 2.95f, 0.045f, "ceramic");
            RB(f, "Hand wash rim", c - 0.34f, m - 0.57f, c - 0.24f, m + 0.57f, F + 2.55f, F + 2.95f, 0.045f, "ceramic"); RB(f, "Hand wash rim", c + 0.3f, m - 0.57f, c + 0.4f, m + 0.57f, F + 2.55f, F + 2.95f, 0.045f, "ceramic");
            Cyl(f, "Hand wash tap", wall + 0.1f, m, F + 3.0f, 0.04f, 0.9f, "chrome"); Box(f, "Tap spout", wall + 0.1f, m - 0.03f, wall + 0.5f, m + 0.03f, F + 3.38f, F + 3.43f, "chrome", false);
            Fb(f, "Hand wash splash", 'E', wall, a, b, 0, 0.03f, F + 2.55f, F + 3.55f, "tile_dado"); LedMirror(f, 'E', wall, a + 0.15f, b - 0.15f, F + 3.75f, F + 6.2f);
        }

        // puja room: the mandir stands in the niche at the south-east, so you face east to pray and the floor (3'6" x 7'6") stays free for sitting; light comes from the high south window
        const float MANDIR_X = 17.1f;       // front of the mandir
        static void PujaF(Transform f)
        {
            const float F = PLINTH, pf = MANDIR_X, a = 32.76f, b = 35.14f, back = 18.25f;
            Mandir(f, pf, back, a, b);
            foreach (var y in new[] { a - 0.09f, b }) Fb(f, "Puja niche side", 'W', pf + 0.19f, y, y + 0.09f, pf + 0.19f - back, 0, F, F + 9.9f, "marble_white");      // marble on both sides of the niche
            RB(f, "Prayer mat", 14.5f, 33.05f, 16.55f, 34.85f, F, F + 0.05f, 0.02f, "fab_rose");
        }

        // cupboard, marble top, lit jali and carved top, looking west: pf = front, back = wall behind it, from a (north) to b (south)
        static void Mandir(Transform f, float pf, float back, float a, float b)
        {
            const float F = PLINTH; float m = (a + b) / 2;
            Shutters(f, "Puja cabinet", 'W', pf, back - pf - 0.02f, a, b, F + 0.15f, F + 2.2f, 2, "oak", "oak", "handle_gold", Grip.High); Fb(f, "Puja marble top", 'W', pf, a - 0.04f, b + 0.03f, pf - back, 0.1f, F + 2.2f, F + 2.31f, "marble_white");
            Fb(f, "Puja back", 'W', back, a, b, 0, 0.05f, F + 2.31f, F + 4.85f, "marble_white"); Fb(f, "Puja brass frame", 'W', back - 0.05f, m - 0.8f, m + 0.8f, 0, 0.05f, F + 2.45f, F + 4.75f, "brass"); Fb(f, "Puja glow", 'W', back - 0.1f, m - 0.7f, m + 0.7f, 0, 0.02f, F + 2.55f, F + 4.65f, "led_warm");
            for (float y = m - 0.67f; y < m + 0.63f; y += 0.17f) Fb(f, "Puja jali", 'W', back - 0.12f, y, y + 0.06f, 0, 0.05f, F + 2.55f, F + 4.65f, "walnut");
            // carved top on two posts
            foreach (var y in new[] { a, b - 0.12f }) Fb(f, "Puja post", 'W', pf, y, y + 0.12f, -0.16f, -0.02f, F + 2.31f, F + 6.6f, "walnut");
            Fb(f, "Puja top", 'W', pf, a - 0.03f, b + 0.03f, pf - back, 0.06f, F + 7.02f, F + 7.12f, "walnut"); Fb(f, "Puja name band", 'W', pf, a - 0.03f, b + 0.03f, -0.18f, 0.04f, F + 6.45f, F + 7.02f, "walnut");
            Fb(f, "Puja gopuram 1", 'W', pf, a + 0.25f, b - 0.25f, -0.98f, -0.05f, F + 7.12f, F + 7.4f, "walnut"); Fb(f, "Puja gopuram 2", 'W', pf, a + 0.55f, b - 0.55f, -0.86f, -0.17f, F + 7.4f, F + 7.68f, "walnut"); Fb(f, "Puja gopuram 3", 'W', pf, a + 0.85f, b - 0.85f, -0.74f, -0.29f, F + 7.68f, F + 7.92f, "walnut");
            Prim(f, PrimitiveType.Sphere, "Puja kalasam", pf + 0.515f, m, F + 8.08f, 0.26f, 0.34f, 0.26f, "brass", false); Cyl(f, "Puja kalasam tip", pf + 0.515f, m, F + 8.3f, 0.03f, 0.22f, "brass");
            foreach (var y in new[] { a + 0.35f, b - 0.35f }) { Cyl(f, "Puja bell chain", pf + 0.05f, y, F + 6.25f, 0.012f, 0.4f, "brass"); Prim(f, PrimitiveType.Sphere, "Puja bell", pf + 0.05f, y, F + 5.98f, 0.2f, 0.24f, 0.2f, "brass", false); }
            Model(f, "brass_diya_lantern", pf + 0.5f, a + 0.4f, F + 2.31f, 90, 1.2f); Model(f, "brass_diya_lantern", pf + 0.5f, b - 0.4f, F + 2.31f, 90, 1.2f); Model(f, "brass_vase_01", pf + 0.7f, m, F + 2.31f, 0, 0.45f);
            BakedLight(f, "Puja light", P(pf + 0.4f, m, F + 5.6f), LightType.Point, 0.6f, 4); Down(f, pf + 0.55f, m, F + 7.02f, 0.4f);
        }

        // bathing side west of the glass (x 6.0), dry side with WC, mirror and clothes unit at the door
        static void BathF(Transform w, Transform f)
        {
            const float F = PLINTH, n = 19.625f, s = 25.125f, e = 10.0375f, W0 = 2.75f, G = 6.0f;
            // tiles to 7 ft
            Box(w, "Bath tiles N", W0, n, e, n + 0.045f, F - 0.1f, F + 7, "tile_bath", false); Box(w, "Bath tiles S", W0, s - 0.045f, e, s, F - 0.1f, F + 7, "tile_bath", false);
            Box(w, "Bath tiles E", e - 0.045f, n + 0.045f, e, 19.76f, F - 0.1f, F + 7, "tile_bath", false); Box(w, "Bath tiles E", e - 0.045f, 22.74f, e, s - 0.045f, F - 0.1f, F + 7, "tile_bath", false);
            void TW(float a, float b, float h1, float h2) => Box(w, "Bath tiles W", W0, a, W0 + 0.045f, b, h1, h2, "tile_bath_warm", false);
            TW(n + 0.045f, s - 0.045f, F - 0.1f, F + 3.3f); TW(n + 0.045f, 22.75f, F + 3.3f, F + 4.9f); TW(24.65f, s - 0.045f, F + 3.3f, F + 4.9f); TW(n + 0.045f, s - 0.045f, F + 4.9f, F + 5.5f); TW(n + 0.045f, 19.95f, F + 5.5f, F + 7); TW(22.15f, s - 0.045f, F + 5.5f, F + 7);
            // soap and shampoo niche in the wall: two shelves with a light
            Box(f, "Niche back", 2.15f, 22.75f, 2.2f, 24.65f, F + 3.3f, F + 4.9f, "tile_bath", false); Box(f, "Niche base", 2.15f, 22.75f, 2.82f, 24.65f, F + 3.3f, F + 3.36f, "granite_black", false); Box(f, "Niche shelf", 2.15f, 22.75f, 2.8f, 24.65f, F + 4.1f, F + 4.15f, "granite_black", false);
            Box(f, "Niche light", 2.25f, 22.85f, 2.32f, 24.55f, F + 4.84f, F + 4.88f, "led_warm", false); BakedLight(f, "Niche glow", P(2.7f, 23.7f, F + 4.7f), LightType.Point, 0.18f, 2);
            float q = 22.95f; foreach (var (mat, r, h) in new[] { ("bottle_green", 0.1f, 0.5f), ("bottle_blue", 0.09f, 0.58f), ("bottle_cream", 0.11f, 0.45f), ("bottle_green", 0.08f, 0.4f) }) { Cyl(f, "Shampoo", 2.5f, q + r, F + 4.15f + h / 2, r, h, mat); Cyl(f, "Shampoo cap", 2.5f, q + r, F + 4.19f + h, r * 0.5f, 0.08f, "white_gloss"); q += 2 * r + 0.16f; }
            RB(f, "Soap", 2.42f, 23.0f, 2.68f, 23.4f, F + 3.37f, F + 3.47f, 0.04f, "soap_pink"); RB(f, "Soap", 2.42f, 23.6f, 2.68f, 24.0f, F + 3.37f, F + 3.47f, 0.04f, "bottle_cream"); Cyl(f, "Mug", 2.5f, 24.35f, F + 3.56f, 0.13f, 0.36f, "bucket_blue");
            // shower, low tap with bucket, fold-down teak seat, grab rails
            Box(f, "Shower valve", 4.2f, s - 0.14f, 4.7f, s - 0.045f, F + 3.4f, F + 3.75f, "chrome", false); Cyl(f, "Shower riser", 4.45f, s - 0.12f, F + 5.3f, 0.035f, 3.3f, "chrome"); Box(f, "Shower arm", 4.42f, s - 1.25f, 4.48f, s - 0.1f, F + 6.92f, F + 6.98f, "chrome", false); Cyl(f, "Rain shower", 4.45f, s - 1.25f, F + 6.86f, 0.36f, 0.05f, "chrome");
            Cyl(f, "Hand shower", 4.75f, s - 0.2f, F + 4.7f, 0.09f, 0.3f, "chrome"); Cyl(f, "Bucket tap", 5.4f, s - 0.2f, F + 1.75f, 0.05f, 0.22f, "chrome"); Box(f, "Bucket tap", 5.36f, s - 0.32f, 5.44f, s - 0.045f, F + 1.82f, F + 1.9f, "chrome", false);
            Cyl(f, "Bucket", 5.4f, s - 0.6f, F + 0.4f, 0.42f, 1.0f, "bucket_blue"); Cyl(f, "Bucket water", 5.4f, s - 0.6f, F + 0.905f, 0.37f, 0.01f, "glass_clear");
            Box(f, "Bath seat", W0 + 0.05f, 22.9f, W0 + 1.15f, 24.5f, F + 1.4f, F + 1.5f, "walnut"); foreach (var y in new[] { 23.05f, 24.27f }) Box(f, "Bath seat leg", W0 + 0.95f, y, W0 + 1.03f, y + 0.08f, F - 0.12f, F + 1.4f, "chrome", false);
            Box(f, "Grab rail", W0 + 0.15f, 20.6f, W0 + 0.21f, 22.5f, F + 2.7f, F + 2.77f, "chrome", false); foreach (var y in new[] { 20.65f, 22.4f }) Box(f, "Grab rail bracket", W0 + 0.04f, y, W0 + 0.2f, y + 0.07f, F + 2.7f, F + 2.77f, "chrome", false);
            Box(f, "Floor drain", W0 + 0.15f, s - 0.3f, 4.6f, s - 0.12f, F - 0.12f, F - 0.112f, "steel", false);
            // glass
            Box(f, "Shower glass", G - 0.02f, 22.4f, G + 0.02f, s - 0.045f, F - 0.06f, F + 6.6f, "glass_clear"); Box(f, "Glass channel", G - 0.035f, 22.38f, G + 0.035f, s - 0.045f, F + 6.6f, F + 6.67f, "handle_black", false); Box(f, "Glass channel", G - 0.035f, 22.37f, G + 0.035f, 22.42f, F - 0.06f, F + 6.67f, "handle_black", false);
            // WC on the south wall, 1'3" clear each side, support rail for elders
            const float c = 7.4f;
            Prim(f, PrimitiveType.Cylinder, "WC bowl", c, s - 1.55f, F + 0.58f, 1.05f, 1.28f, 1.45f, "ceramic"); Prim(f, PrimitiveType.Cylinder, "WC rim", c, s - 1.6f, F + 1.2f, 1.2f, 0.16f, 1.65f, "ceramic", false); Prim(f, PrimitiveType.Cylinder, "WC seat", c, s - 1.6f, F + 1.33f, 1.22f, 0.08f, 1.68f, "white_gloss", false);
            RB(f, "WC cistern", c - 0.65f, s - 0.7f, c + 0.65f, s - 0.06f, F + 1.25f, F + 2.7f, 0.1f, "ceramic", true); RB(f, "WC foot", c - 0.35f, s - 1.2f, c + 0.35f, s - 0.06f, F - 0.06f, F + 1.25f, 0.08f, "ceramic");
            Box(f, "Support rail", c - 1.0f, s - 2.1f, c - 0.93f, s - 0.045f, F + 2.45f, F + 2.52f, "chrome", false); Box(f, "Support rail", c - 1.0f, s - 2.1f, c - 0.93f, s - 0.045f, F + 1.95f, F + 2.02f, "chrome", false); Box(f, "Support rail", c - 1.0f, s - 2.14f, c - 0.93f, s - 2.07f, F + 1.95f, F + 2.52f, "chrome", false);
            Cyl(f, "Health faucet", c + 0.85f, s - 0.14f, F + 2.0f, 0.05f, 0.35f, "chrome");
            // mirror with a slim shelf (no basin, no table)
            LedMirror(f, 'S', n + 0.045f, 7.0f, 9.0f, F + 3.75f, F + 6.5f); Fb(f, "Mirror shelf", 'S', n + 0.045f, 6.9f, 9.1f, 0, 0.36f, F + 3.4f, F + 3.47f, "walnut");
            Cyl(f, "Brush cup", 8.75f, n + 0.22f, F + 3.62f, 0.09f, 0.3f, "ceramic"); Cyl(f, "Cream", 7.2f, n + 0.22f, F + 3.55f, 0.1f, 0.16f, "bottle_cream"); BakedLight(f, "Mirror light", P(8, n + 0.7f, F + 5.4f), LightType.Point, 0.35f, 4);
            foreach (var x in new[] { 6.2f, 6.72f }) Box(f, "Towel ring", x, n + 0.045f, x + 0.05f, n + 0.28f, F + 4.4f, F + 4.45f, "chrome", false); Box(f, "Towel ring", 6.2f, n + 0.23f, 6.77f, n + 0.28f, F + 4.4f, F + 4.45f, "chrome", false); RB(f, "Hand towel", 6.26f, n + 0.17f, 6.71f, n + 0.33f, F + 3.2f, F + 4.47f, 0.05f, "fab_sage");
            // clothes unit: closed basket for removed clothes, shelf for fresh clothes, hooks, towel shelf
            const float cf = 8.95f;
            Shutters(f, "Laundry basket", 'W', cf, 1.03f, 23.1f, 25.05f, F + 0.1f, F + 2.3f, 1, "oak", "oak", "handle_black", Grip.High); Fb(f, "Fresh clothes shelf", 'W', cf, 23.08f, 25.07f, -1.04f, 0.04f, F + 2.3f, F + 2.38f, "granite_black");
            RB(f, "Fresh clothes", 9.15f, 23.25f, 9.85f, 24.0f, F + 2.38f, F + 2.55f, 0.05f, "fab_white"); RB(f, "Fresh clothes", 9.18f, 23.28f, 9.83f, 23.97f, F + 2.55f, F + 2.7f, 0.05f, "fab_navy"); RB(f, "Fresh towel", 9.15f, 24.2f, 9.85f, 24.9f, F + 2.38f, F + 2.62f, 0.07f, "fab_mustard");
            Fb(f, "Hook board", 'W', e - 0.045f, 23.05f, 25.0f, 0, 0.06f, F + 5.35f, F + 5.65f, "walnut"); for (int i = 0; i < 5; i++) Fb(f, "Clothes hook", 'W', e - 0.045f, 23.2f + i * 0.4f, 23.25f + i * 0.4f, 0.06f, 0.24f, F + 5.45f, F + 5.5f, "handle_gold");
            RB(f, "Hanging towel", e - 0.27f, 23.12f, e - 0.13f, 23.75f, F + 3.4f, F + 5.5f, 0.06f, "fab_rose"); RB(f, "Hanging shirt", e - 0.27f, 24.2f, e - 0.13f, 24.75f, F + 3.6f, F + 5.5f, 0.06f, "fab_navy");
            foreach (var h in new[] { F + 6.4f }) { Fb(f, "Towel shelf", 'W', cf, 23.08f, 25.07f, -1.04f, 0, h, h + 0.07f, "oak"); RB(f, "Towels", 9.15f, 23.3f, 9.9f, 24.0f, h + 0.07f, h + 0.5f, 0.08f, "fab_white"); RB(f, "Towels", 9.15f, 24.15f, 9.9f, 24.85f, h + 0.07f, h + 0.4f, 0.08f, "fab_sage"); }
            Cyl(f, "Water heater", 9.35f, 24.3f, F + 8.5f, 0.55f, 1.9f, "white_gloss"); Cyl(f, "Water heater ring", 9.35f, 24.3f, F + 7.62f, 0.56f, 0.12f, "steel");
        }

        static void LightsF(Transform roof, Transform lt)
        {
            FalseCeiling(roof, 13.7875f, 10, 23.5f, 27.4f, 1.8f); FalseCeiling(roof, 2.75f, 10, 11.45f, 19.25f, 1.4f); FalseCeiling(roof, 2.75f, 25.5f, 11.4f, 35.25f, 1.4f);
            foreach (var r in new[] { new Vector4(11.45f, 10, 13.4125f, 19.25f), new Vector4(11.4f, 25.5f, 13.4125f, 35.25f) }) Box(roof, "Loft bulkhead", r.x, r.y, r.z, r.w, TOP - 0.58f, TOP - 0.04f, "gypsum", false);
            Panel(roof, "Kitchen lamp", 20, 29.6f, 1); Panel(roof, "Kitchen lamp", 20, 33.2f, 1); Panel(roof, "Puja lamp", 15.54f, 30.5f, 0.6f); Panel(roof, "Bath lamp", 4.4f, 22.2f, 0.75f); Panel(roof, "Bath lamp", 7.9f, 22.2f, 0.8f); Panel(roof, "Passage lamp", 11.9f, 22.3f, 0.7f);
            Down(roof, 19.6f, 6.3f, TOP - 0.04f); Down(roof, 23, 6.3f, TOP - 0.04f);
            foreach (var q in new[] { new Vector2(18.65f, 18.7f), new Vector2(7.1f, 14.6f), new Vector2(7.1f, 30.4f) }) { var fan = Model(lt, "ceiling_fan", q.x, q.y, TOP - 0.04f, 20, 0.85f, null, true); fan.AddComponent<Spin>().degreesPerSecond = 300; }
        }

        // raised Telugu letters inside: Om on the puja, welcome mat at the main door
        static void SignsF()
        {
            const float F = PLINTH; var g = Group("Telugu signs");
            Letters(g, "te_om", "ఓం", MANDIR_X - 0.04f, 33.95f, F + 6.73f, 0.42f, -90, "name_gold");
            Box(g, "Welcome mat", 22.0f, 11.55f, 23.3f, 13.85f, F, F + 0.05f, "fab_rose", false); Letters(g, "te_welcome", "స్వాగతం", 22.65f, 12.7f, F + 0.052f, 1.9f, 90, "fab_white", -90, 0.4f);      // face up, read by someone coming in through the main door
        }
    }
}
