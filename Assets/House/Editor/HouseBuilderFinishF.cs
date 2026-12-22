// Scene F inside: cupboards, kitchen with puja, bathroom, lights. Cupboard styles follow the same three reference photos as Scene E. Units: feet; wall positions are in HouseBuilderF.cs.
using UnityEngine;

namespace IndirammaHouse
{
    public static partial class HouseBuilder
    {
        static void FinishMaterialsF()
        {
            W("fl_bath", "Concrete031", 4, 0.35f, "#B9BCC0", 1.1f, false, 0, 1, 1, "#77797C", 2.75f, 19.625f);          // 1' x 1' anti-skid
            W("tile_bath", "Marble012", 5, 0.9f, "#F3F1EC", 0.3f, false, 1, 2, 1, "#D5D6D8", 2.75f, 19.625f); W("tile_bath_warm", "Travertine009", 5, 0.7f, "#E3D3BD", 0.5f, false, 0, 2, 1, "#B9A88F", 2.75f, 19.625f);
            W("fl_puja", "Marble012", 5, 0.93f, "#FBF9F4", 0.3f, false, 1, 2, 2, "#C9A04A", 19.3f, 27.775f, 0, 0.03f);
            Plain("bottle_green", "#3F7D5A", 0.8f); Plain("bottle_blue", "#2E6C9E", 0.8f); Plain("bottle_cream", "#EFE3C8", 0.7f); Plain("soap_pink", "#E6A9A4", 0.6f); Plain("bucket_blue", "#2B66A8", 0.55f);
        }

        static void FurnishF(Transform w, Transform f)
        {
            const float F = PLINTH, o = 0.375f, t = 0.1875f, HW = 13.7875f, BW = 13.4125f;    // HW = hall face, BW = bedroom face of the wall between them
            // ---------------- door frames, skirting ----------------
            Architrave(w, false, 23.875f, 11.2f, 14.2f, o, stop: 1); Architrave(w, true, 9.625f, 18.15f, 21, o, stop: -1); Architrave(w, true, 35.625f, 14.3f, 17.1f, o, stop: 1);
            Architrave(w, true, 27.5875f, 16.4f, 19.4f, t); Architrave(w, true, 19.4375f, 10.65f, 13.15f, t, stop: 1); Architrave(w, true, 25.3125f, 10.65f, 13.15f, t, stop: -1); Architrave(w, false, 10.225f, 20.0f, 22.5f, t, stop: -1);
            Skirt(w, 'E', HW, 10, 20.3f); Skirt(w, 'E', HW, 25.125f, 27.4f); Skirt(w, 'W', 23.5f, 10, 27.4f, 10.95f, 14.45f); Skirt(w, 'S', 10, HW, 23.5f, 17.9f, 21.25f); Skirt(w, 'N', 27.4f, HW, 23.5f, 16.15f, 19.65f);
            Skirt(w, 'E', 2.75f, 10, 19.25f); Skirt(w, 'S', 10, 2.75f, 11.4f); Skirt(w, 'W', BW, 16.35f, 19.25f); Skirt(w, 'N', 19.25f, 2.75f, BW, 10.4f, 13.4f);
            Skirt(w, 'E', 2.75f, 25.5f, 35.25f); Skirt(w, 'W', BW, 25.5f, 27.95f); Skirt(w, 'S', 25.5f, 2.75f, BW, 10.4f, 13.4f); Skirt(w, 'N', 35.25f, 2.75f, 11.4f);

            // ---------------- living hall ----------------
            RB(f, "Sofa base", 20.75f, 17.5f, 23.15f, 23.2f, F + 0.3f, F + 0.95f, 0.08f, "fab_sofa", true);
            foreach (var x in new[] { 20.95f, 22.85f }) foreach (var y in new[] { 17.7f, 22.9f }) Cyl(f, "Sofa leg", x, y, F + 0.15f, 0.05f, 0.3f, "handle_black");
            RB(f, "Sofa back", 22.55f, 17.5f, 23.15f, 23.2f, F + 0.9f, F + 2.55f, 0.18f, "fab_sofa", true);
            RB(f, "Sofa arm N", 20.75f, 17.5f, 23.15f, 18.05f, F + 0.4f, F + 2.0f, 0.16f, "fab_sofa", true); RB(f, "Sofa arm S", 20.75f, 22.65f, 23.15f, 23.2f, F + 0.4f, F + 2.0f, 0.16f, "fab_sofa", true);
            for (int i = 0; i < 3; i++)
            {
                float a = 18.07f + i * 1.525f; RB(f, "Sofa seat cushion", 20.72f, a, 22.6f, a + 1.5f, F + 0.93f, F + 1.5f, 0.15f, "fab_sofa", i == 1);
                RB(f, "Sofa back cushion", 22.15f, a + 0.03f, 22.65f, a + 1.47f, F + 1.45f, F + 2.75f, 0.2f, "fab_sofa").transform.rotation = Quaternion.Euler(0, 0, -9);
            }
            RB(f, "Cushion", 21.8f, 18.2f, 22.15f, 19.4f, F + 1.5f, F + 2.65f, 0.16f, "fab_mustard").transform.rotation = Quaternion.Euler(0, 12, -18); RB(f, "Cushion", 21.8f, 21.3f, 22.15f, 22.5f, F + 1.5f, F + 2.65f, 0.16f, "fab_navy").transform.rotation = Quaternion.Euler(0, -12, -18);
            RB(f, "Rug", 17.3f, 17.4f, 21.2f, 23.3f, F, F + 0.045f, 0.02f, "rug"); Model(f, "modern_coffee_table_01", 19.1f, 20.35f, F + 0.045f, 90, 1, null, false, true);
            Model(f, "ceramic_vase_01", 19.1f, 19.6f, F + 1.32f, 0, 0.7f); Model(f, "potted_plant_04", 19.1f, 21.0f, F + 1.32f);
            Curtains(f, false, 23.33f, 16.25f, 20.1f, F + 0.08f, F + 8.0f, "fab_curtain", 0.9f);
            // TV wall
            const float tf = HW + 1.25f;
            Fb(f, "TV marble panel", 'E', HW, 14.0f, 19.0f, 0, 0.07f, F + 0.35f, F + 9.4f, "marble_white");
            foreach (var s in new[] { 12.6f, 19.0f })
            {
                float len = s < 15 ? 1.4f : 1.2f; Fb(f, "Flute backing", 'E', HW, s, s + len, 0, 0.04f, F + 0.35f, F + 9.4f, "steel_dark");
                for (float y = s + 0.03f; y < s + len - 0.05f; y += 0.17f) Fb(f, "Walnut flute", 'E', HW, y, y + 0.115f, 0.04f, 0.13f, F + 0.35f, F + 9.4f, "walnut");
            }
            Drawers(f, "TV unit", 'E', tf, 1.2f, 13.0f, 19.8f, F + 0.75f, F + 1.65f, 4, 1, "white_gloss", "walnut", "handle_black"); Fb(f, "TV unit top", 'E', tf, 12.97f, 19.83f, -1.25f, 0.09f, F + 1.65f, F + 1.72f, "walnut");
            Fb(f, "LED under TV unit", 'E', HW, 13.2f, 19.6f, 0.25f, 0.33f, F + 0.7f, F + 0.745f, "led_warm");
            var glow = BakedLight(f, "TV unit glow", P(HW + 0.5f, 16.4f, F + 0.66f), LightType.Rectangle, 2.0f, 3); glow.areaSize = new Vector2(0.3f, 6f) * FT; glow.transform.rotation = Quaternion.Euler(90, 0, 0);
            Fb(f, "TV (50\")", 'E', HW, 14.68f, 18.32f, 0.12f, 0.24f, F + 3.0f, F + 5.05f, "tv"); Fb(f, "TV LED halo", 'E', HW, 14.8f, 18.2f, 0.075f, 0.11f, F + 3.1f, F + 4.95f, "led_warm");
            Model(f, "brass_vase_01", HW + 0.65f, 19.35f, F + 1.72f, 0, 0.75f); Model(f, "ceramic_vase_01", HW + 0.65f, 13.45f, F + 1.72f, 30, 0.9f);
            // hand wash beside the passage and the kitchen, instead of the basin inside the bathroom
            HandWash(f, HW, 25.6f, 27.05f);

            // ---------------- mother's room: oak lofts, white shutters, gold handles (photos 1 and 2), wardrobe along the hall-side wall ----------------
            const float cf = 11.5f, cd = 1.87f;
            Fb(f, "Wardrobe plinth", 'W', cf, 10.05f, 16.2f, -cd, -0.08f, F, F + 0.32f, "oak", true);
            Shutters(f, "Mother wardrobe", 'W', cf, cd, 10.05f, 16.2f, F + 0.32f, F + 7.3f, 5, "white_gloss", "carcass", "handle_gold", Grip.Tall); Fb(f, "Wardrobe side", 'W', cf, 16.2f, 16.28f, -cd, 0.065f, F, F + 7.38f, "oak", true);
            Shutters(f, "Mother loft", 'W', cf, cd, 10.05f, 19.2f, F + 7.38f, F + 9.42f, 7, "oak", "oak", "handle_gold", Grip.Low);
            foreach (var y in new[] { 17.0f, 18.4f }) Down(f, 12.4f, y, F + 7.38f, 0.4f);
            Drawers(f, "Dresser drawers", 'N', 17.95f, 1.25f, 6.9f, 9.0f, F + 0.32f, F + 2.3f, 1, 3, "white_gloss", "oak", "handle_gold"); Fb(f, "Dresser top", 'N', 17.95f, 6.86f, 9.04f, -1.27f, 0.08f, F + 2.3f, F + 2.38f, "oak");
            Fb(f, "Dresser back", 'N', 19.25f, 6.86f, 9.04f, 0, 0.05f, F + 2.38f, F + 7.3f, "oak"); LedMirror(f, 'N', 19.2f, 7.25f, 8.65f, F + 2.95f, F + 6.8f); BakedLight(f, "Mirror light", P(7.95f, 18.6f, F + 5), LightType.Point, 0.45f, 4);
            BedF(f, "Mother bed", 10.7f, "fab_sage", "fab_mustard", "fab_sofa"); Nightstand(f, 2.8f, 15.95f); Blind(f, 'E', 2.75f, 11.3f, 14.05f, F + 7.05f, F + 4.9f);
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
            Blind(f, 'E', 2.75f, 27.65f, 31.15f, F + 7.05f, F + 4.9f); Fb(f, "Headboard wall", 'E', 2.75f, 25.52f, 35.22f, 0, 0.02f, F + 0.33f, F + 2.98f, "wall_warm");

            KitchenF(f); PujaF(f); BathF(w, f);
        }

        static void HandWash(Transform f, float wall, float a, float b)
        {
            const float F = PLINTH; float m = (a + b) / 2, c = wall + 0.62f;
            Shutters(f, "Hand wash cabinet", 'E', wall + 1.1f, 1.08f, a + 0.05f, b - 0.05f, F + 1.2f, F + 2.45f, 1, "oak", "oak", "handle_black", Grip.High); Box(f, "Hand wash top", wall, a, wall + 1.2f, b, F + 2.45f, F + 2.55f, "granite_black", false);
            Box(f, "Hand wash bowl", c - 0.35f, m - 0.5f, c + 0.38f, m + 0.5f, F + 2.55f, F + 2.62f, "ceramic", false);
            foreach (var s in new[] { -1f, 1f }) RB(f, "Hand wash rim", c - 0.4f, m + s * 0.52f - 0.05f, c + 0.43f, m + s * 0.52f + 0.05f, F + 2.55f, F + 2.95f, 0.045f, "ceramic");
            RB(f, "Hand wash rim", c - 0.42f, m - 0.57f, c - 0.32f, m + 0.57f, F + 2.55f, F + 2.95f, 0.045f, "ceramic"); RB(f, "Hand wash rim", c + 0.35f, m - 0.57f, c + 0.45f, m + 0.57f, F + 2.55f, F + 2.95f, 0.045f, "ceramic");
            Cyl(f, "Hand wash tap", wall + 0.1f, m, F + 3.0f, 0.04f, 0.9f, "chrome"); Box(f, "Tap spout", wall + 0.1f, m - 0.03f, wall + 0.5f, m + 0.03f, F + 3.38f, F + 3.43f, "chrome", false);
            Fb(f, "Hand wash splash", 'E', wall, a, b, 0, 0.03f, F + 2.55f, F + 3.55f, "tile_dado"); LedMirror(f, 'E', wall, a + 0.15f, b - 0.15f, F + 3.75f, F + 6.2f);
        }

        // L-shaped: gas stove on the east (cook faces east), sink under the south window, fridge and store cupboard on the west
        static void KitchenF(Transform f)
        {
            const float F = PLINTH;
            Fb(f, "Kitchen plinth E", 'W', 21.6f, 30.5f, 35.22f, -1.87f, -0.1f, F, F + 0.3f, "steel_dark", true); Fb(f, "Kitchen plinth S", 'N', 33.35f, 18.0f, 21.6f, -1.87f, -0.1f, F, F + 0.3f, "steel_dark", true);
            Drawers(f, "Kitchen drawers", 'W', 21.6f, 1.87f, 30.5f, 33.3f, F + 0.3f, F + 2.6f, 2, 3, "oak", "carcass", "handle_black"); Fb(f, "Kitchen corner", 'W', 21.6f, 33.3f, 35.22f, -1.87f, 0, F + 0.3f, F + 2.6f, "carcass", true);
            Shutters(f, "Kitchen base S", 'N', 33.35f, 1.87f, 18.0f, 21.55f, F + 0.3f, F + 2.6f, 3, "oak", "carcass", "handle_black", Grip.High);
            Box(f, "Kitchen granite top", 21.45f, 30.46f, 23.48f, 35.23f, F + 2.6f, F + 2.73f, "granite_black"); Box(f, "Kitchen granite top", 17.95f, 33.2f, 21.45f, 35.23f, F + 2.6f, F + 2.73f, "granite_black");
            Box(f, "Kitchen dado E", 23.45f, 30.46f, 23.5f, 35.24f, F + 2.73f, F + 7.3f, "tile_dado", false); Box(f, "Kitchen dado S", 17.95f, 35.2f, 23.45f, 35.25f, F + 2.73f, F + 3.6f, "tile_dado", false);
            Box(f, "Kitchen dado S", 21.7f, 35.2f, 23.45f, 35.25f, F + 3.6f, F + 7.3f, "tile_dado", false); Box(f, "Kitchen dado S", 17.95f, 35.2f, 18.7f, 35.25f, F + 3.6f, F + 7.3f, "tile_dado", false);
            Shutters(f, "Kitchen loft E", 'W', 22.25f, 1.2f, 30.5f, 35.22f, F + 7.3f, F + 9.9f, 4, "ivory_gloss", "carcass", "handle_black", Grip.Low); Shutters(f, "Kitchen loft S", 'N', 34.02f, 1.2f, 18.0f, 22.2f, F + 7.3f, F + 9.9f, 4, "ivory_gloss", "carcass", "handle_black", Grip.Low);
            // stove + chimney
            Box(f, "Gas hob (cook faces east)", 21.8f, 31.05f, 23.1f, 33.15f, F + 2.73f, F + 2.79f, "hob_glass", false);
            foreach (var y in new[] { 31.55f, 32.65f }) { Cyl(f, "Burner", 22.5f, y, F + 2.82f, 0.28f, 0.07f, "steel_dark"); Cyl(f, "Burner cap", 22.5f, y, F + 2.87f, 0.13f, 0.06f, "chrome"); }
            Box(f, "Chimney hood", 21.95f, 31.05f, 23.45f, 33.15f, F + 5.3f, F + 5.55f, "steel", false); Box(f, "Chimney duct", 22.75f, 31.7f, 23.45f, 32.5f, F + 5.55f, F + 7.3f, "steel", false);
            Box(f, "Spice shelf", 22.95f, 33.5f, 23.45f, 35.15f, F + 4.6f, F + 4.68f, "oak", false); for (int i = 0; i < 5; i++) Cyl(f, "Spice jar", 23.2f, 33.75f + i * 0.3f, F + 4.88f, 0.1f, 0.4f, i % 2 == 0 ? "fab_mustard" : "ceramic");
            // sink
            Box(f, "Sink", 18.6f, 33.6f, 20.4f, 34.8f, F + 2.70f, F + 2.745f, "chrome", false); Box(f, "Sink bowl", 18.72f, 33.72f, 20.28f, 34.68f, F + 2.74f, F + 2.75f, "steel_dark", false);
            Cyl(f, "Tap", 19.5f, 34.98f, F + 3.2f, 0.045f, 0.95f, "chrome"); Box(f, "Tap spout", 19.46f, 34.35f, 19.54f, 34.98f, F + 3.62f, F + 3.7f, "chrome", false);
            // fridge + store cupboard
            Fb(f, "Fridge", 'E', 15.9f, 27.95f, 30.1f, -2.08f, 0, F + 0.08f, F + 5.9f, "steel", true); Fb(f, "Fridge gap", 'E', 15.9f, 27.97f, 30.08f, 0, 0.004f, F + 4.05f, F + 4.09f, "steel_dark");
            Fb(f, "Fridge handle", 'E', 15.9f, 29.8f, 29.86f, 0.03f, 0.1f, F + 2.6f, F + 3.9f, "handle_black"); Fb(f, "Fridge handle", 'E', 15.9f, 29.8f, 29.86f, 0.03f, 0.1f, F + 4.25f, F + 5.0f, "handle_black");
            Shutters(f, "Store cupboard", 'E', 15.15f, 1.34f, 30.2f, 32.6f, F + 0.3f, F + 7.25f, 2, "ivory_gloss", "carcass", "handle_black", Grip.Tall); Fb(f, "Store plinth", 'E', 15.15f, 30.2f, 32.6f, -1.34f, -0.08f, F, F + 0.3f, "steel_dark", true);
            Shutters(f, "Store loft", 'E', 15.15f, 1.34f, 27.85f, 32.6f, F + 7.3f, F + 9.9f, 4, "oak", "oak", "handle_black", Grip.Low);
        }

        // puja mandir in the north-east corner of the kitchen: you face east to pray, morning light comes through the high window behind it
        static void PujaF(Transform f)
        {
            const float F = PLINTH, pf = 22.05f, a = 27.86f, b = 30.2f, m = (a + b) / 2;
            Shutters(f, "Puja cabinet", 'W', pf, 1.4f, a, b, F + 0.15f, F + 2.2f, 2, "oak", "oak", "handle_gold", Grip.High); Fb(f, "Puja marble top", 'W', pf, a - 0.04f, b + 0.03f, -1.43f, 0.1f, F + 2.2f, F + 2.31f, "marble_white");
            Fb(f, "Puja back", 'W', 23.5f, a, b, 0, 0.05f, F + 2.31f, F + 4.85f, "marble_white"); Fb(f, "Puja brass frame", 'W', 23.45f, m - 0.8f, m + 0.8f, 0, 0.05f, F + 2.45f, F + 4.75f, "brass"); Fb(f, "Puja glow", 'W', 23.4f, m - 0.7f, m + 0.7f, 0, 0.02f, F + 2.55f, F + 4.65f, "led_warm");
            for (float y = m - 0.67f; y < m + 0.63f; y += 0.17f) Fb(f, "Puja jali", 'W', 23.38f, y, y + 0.06f, 0, 0.05f, F + 2.55f, F + 4.65f, "walnut");
            // carved top on two posts
            foreach (var y in new[] { a, b - 0.12f }) Fb(f, "Puja post", 'W', pf, y, y + 0.12f, -0.16f, -0.02f, F + 2.31f, F + 6.6f, "walnut");
            Fb(f, "Puja top", 'W', pf, a - 0.03f, b + 0.03f, -1.43f, 0.06f, F + 7.02f, F + 7.12f, "walnut"); Fb(f, "Puja name band", 'W', pf, a - 0.03f, b + 0.03f, -0.18f, 0.04f, F + 6.45f, F + 7.02f, "walnut");
            Fb(f, "Puja gopuram 1", 'W', pf, a + 0.25f, b - 0.25f, -1.1f, -0.05f, F + 7.12f, F + 7.4f, "walnut"); Fb(f, "Puja gopuram 2", 'W', pf, a + 0.55f, b - 0.55f, -0.95f, -0.2f, F + 7.4f, F + 7.68f, "walnut"); Fb(f, "Puja gopuram 3", 'W', pf, a + 0.85f, b - 0.85f, -0.8f, -0.35f, F + 7.68f, F + 7.92f, "walnut");
            Prim(f, PrimitiveType.Sphere, "Puja kalasam", pf + 0.58f, m, F + 8.08f, 0.26f, 0.34f, 0.26f, "brass", false); Cyl(f, "Puja kalasam tip", pf + 0.58f, m, F + 8.3f, 0.03f, 0.22f, "brass");
            foreach (var y in new[] { a + 0.35f, b - 0.35f }) { Cyl(f, "Puja bell chain", pf + 0.05f, y, F + 6.25f, 0.012f, 0.4f, "brass"); Prim(f, PrimitiveType.Sphere, "Puja bell", pf + 0.05f, y, F + 5.98f, 0.2f, 0.24f, 0.2f, "brass", false); }
            Model(f, "brass_diya_lantern", pf + 0.5f, a + 0.4f, F + 2.31f, 90, 1.2f); Model(f, "brass_diya_lantern", pf + 0.5f, b - 0.4f, F + 2.31f, 90, 1.2f); Model(f, "brass_vase_01", pf + 0.75f, m, F + 2.31f, 0, 0.45f);
            BakedLight(f, "Puja light", P(pf + 0.4f, m, F + 5.6f), LightType.Point, 0.6f, 4); Down(f, pf + 0.55f, m, F + 7.02f, 0.4f);
            // screen that keeps kitchen steam and oil away from the puja: glass with teak slats
            Box(f, "Puja screen glass", 21.4f, 30.32f, 23.48f, 30.36f, F + 0.1f, F + 7.0f, "glass_clear", false); Box(f, "Puja screen", 21.4f, 30.27f, 23.48f, 30.41f, F, F + 0.1f, "walnut", true);
            foreach (var h in new[] { F + 3.4f, F + 6.95f }) Box(f, "Puja screen rail", 21.4f, 30.27f, 23.48f, 30.41f, h, h + 0.1f, "walnut", false);
            for (float x = 21.4f; x < 23.45f; x += 0.24f) Box(f, "Puja screen slat", x, 30.28f, x + 0.09f, 30.4f, F + 0.1f, F + 7.0f, "walnut", x < 21.5f);
            RB(f, "Prayer mat", 19.9f, 28.15f, 21.5f, 29.9f, F + 0.01f, F + 0.06f, 0.02f, "fab_rose");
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
            Panel(roof, "Kitchen lamp", 17.6f, 31.2f, 1); Panel(roof, "Kitchen lamp", 20.2f, 32.2f, 1); Panel(roof, "Puja lamp", 19.6f, 28.9f, 0.7f); Panel(roof, "Bath lamp", 4.4f, 22.2f, 0.75f); Panel(roof, "Bath lamp", 7.9f, 22.2f, 0.8f); Panel(roof, "Passage lamp", 11.9f, 22.3f, 0.7f);
            Down(roof, 19.6f, 6.3f, TOP - 0.04f); Down(roof, 23, 6.3f, TOP - 0.04f);
            foreach (var q in new[] { new Vector2(18.65f, 18.7f), new Vector2(7.1f, 14.6f), new Vector2(7.1f, 30.4f) }) { var fan = Model(lt, "ceiling_fan", q.x, q.y, TOP - 0.04f, 20, 0.85f, null, true); fan.AddComponent<Spin>().degreesPerSecond = 300; }
        }

        // raised Telugu letters inside: Om on the puja, welcome mat at the main door
        static void SignsF()
        {
            const float F = PLINTH; var g = Group("Telugu signs");
            Letters(g, "te_om", "ఓం", 22.05f - 0.04f, 29.03f, F + 6.73f, 0.42f, -90, "name_gold");
            Box(g, "Welcome mat", 22.0f, 11.55f, 23.3f, 13.85f, F, F + 0.05f, "fab_rose", false); Letters(g, "te_welcome", "స్వాగతం", 22.65f, 12.7f, F + 0.052f, 1.9f, 90, "fab_white", -90, 0.4f);      // face up, read by someone coming in through the main door
        }
    }
}
