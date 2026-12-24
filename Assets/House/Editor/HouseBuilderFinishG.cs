// Design-3 (scene G) inside and in front: hall with dining place, open kitchen with an L-shaped platform, puja room, porch and stair front.
// Bedrooms, sofa and bathroom fittings are the ones of Design-1, moved (Placed); the mandir is the one of Design-2, wider. Units: feet; wall positions are in HouseBuilderG.cs.
using UnityEngine;

namespace IndirammaHouse
{
    public static partial class HouseBuilder
    {
        const float TV_WALL_G = 13.125f, TV_MID_G = 11.65f, SOFA_G = 8.8f, MANDIR_G = 19.7f;      // wall the TV hangs on, middle of the TV, north end of the sofa, front of the mandir

        static void FinishMaterialsG()
        {
            // the same tiles as in the other designs, laid from the corners of these rooms
            W("fl_hall_g", "Marble014", 5.5f, 0.93f, "#FFFAF2", 0.3f, false, 0.25f, 2, 2, "#CFC6B4", 21.25f, 8.625f); W("fl_bed_g", "Marble020", 5.5f, 0.9f, "#FFF1E2", 0.3f, false, 0.5f, 2, 2, "#BFB2A2", 2.75f, 4.75f);
            W("fl_kitchen_g", "Travertine009", 4, 0.62f, "#EFE7DA", 0.6f, false, 0, 2, 2, "#B5AA98", 21.25f, 25.25f); W("fl_puja_g", "Marble012", 5, 0.93f, "#FBF9F4", 0.3f, false, 1, 2, 2, "#C9A04A", 13.125f, 4.75f, 0, 0.03f);
            W("fl_toilet_g", "Concrete031", 4, 0.35f, "#C7B6A3", 0.9f, false, 0.35f, 2, 1, "#A39382", 2.75f, 15.125f); mats["tile_wall"] = W("tile_wall_g", "Concrete031", 5, 0.5f, "#DDCDBB", 0.5f, false, 0.45f, 2, 2, "#B9A996", 2.75f, 15.125f);
            mats["tile_dado"] = W("tile_dado_g", "Marble012", 4, 0.92f, "#F1EEE8", 0.3f, false, 1, 1, 0.5f, "#C9C7C2", 21.25f, 25.25f, 0.5f);
        }

        static void FurnishG(Transform w, Transform f)
        {
            const float F = PLINTH, o = 0.375f, t = 0.1875f, HW = TV_WALL_G, BW = 12.75f, EW = 21.25f;      // hall face and bedroom face of the wall between them, east wall
            // ---------------- door frames, skirting ----------------
            Architrave(w, false, 21.625f, 15.3f, 18.3f, o, stop: 1); Architrave(w, true, 33.625f, 13.4f, 15.85f, o, w: 0.17f, stop: 1);
            Architrave(w, true, 8.4375f, 14.85f, 17.65f, t, w: 0.17f, stop: 1); Architrave(w, true, 25.0625f, 15.5f, 19.05f, t, w: 0.14f);
            Architrave(w, true, 14.9375f, 10.11f, 12.61f, t, w: 0.14f, stop: 1); Architrave(w, true, 23.0625f, 10.11f, 12.61f, t, w: 0.14f, stop: -1); Architrave(w, false, 7.4375f, 20.25f, 22.6f, t, w: 0.17f, stop: -1);
            Skirt(w, 'E', HW, 8.625f, 15.125f); Skirt(w, 'E', HW, 22.875f, 24.875f); Skirt(w, 'W', EW, 8.625f, 24.875f, 15.06f, 18.54f); Skirt(w, 'S', 8.625f, HW, EW, 14.68f, 17.82f); Skirt(w, 'N', 24.875f, HW, EW, 15.36f, 19.19f);
            Skirt(w, 'E', 7.625f, 15.125f, 22.875f, 20.08f, 22.77f); foreach (var (side, y) in new[] { ('S', 15.125f), ('N', 22.875f) }) { Skirt(w, side, y, 7.625f, 9.97f); Skirt(w, side, y, BW, HW); }
            Skirt(w, 'S', 4.75f, HW, MANDIR_G); Skirt(w, 'E', HW, 4.75f, 8.25f); Skirt(w, 'N', 8.25f, HW, MANDIR_G, 14.68f, 17.82f);
            Skirt(w, 'E', 2.75f, 4.75f, 12.85f); Skirt(w, 'S', 4.75f, 2.75f, BW); Skirt(w, 'W', BW, 4.75f, 12.85f);
            Skirt(w, 'E', 2.75f, 23.25f, 31.25f); Skirt(w, 'W', BW, 23.25f, 31.25f); Skirt(w, 'S', 23.25f, 2.75f, BW, 9.96f, BW);

            // ---------------- the furniture of Design-1 in these rooms ----------------
            Placed(0, 4.75f - 10, false, () => MotherSet(f, 0.6625f)); Placed(0, 23.25f - 25.25f, false, () => MasterSet(f, 0.6625f));
            Placed(EW - 23.5f, SOFA_G - SOFA_N, false, () => SofaSet(f));
            Placed(27.625f, 12.375f, true, () => { BathTilesG(w); BathSet(f, 7.6f); });      // turned a quarter: the shower lies at the north end, WC and basin stand on the outer wall

            TvWallG(f); DiningG(f); WelcomeG(f); KitchenG(f);
            Mandir(f, MANDIR_G, EW, 4.87f, 8.13f); RB(f, "Prayer mat", 16.9f, 5.1f, 19.3f, 7.9f, F, F + 0.05f, 0.02f, "fab_rose");
            Fb(f, "Puja wall marble", 'W', EW, 4.77f, 8.23f, 0, 0.04f, F + 4.85f, F + 9.9f, "marble_white");
            // a tall brass lamp on each side, in front of the mandir
            foreach (var y in new[] { 5.15f, 7.85f }) { Cyl(f, "Samai foot", 19.35f, y, F + 0.05f, 0.24f, 0.1f, "brass"); Cyl(f, "Samai stem", 19.35f, y, F + 1.0f, 0.05f, 1.8f, "brass"); Cyl(f, "Samai knot", 19.35f, y, F + 1.0f, 0.09f, 0.12f, "brass"); Cyl(f, "Samai bowl", 19.35f, y, F + 1.93f, 0.2f, 0.08f, "brass"); Prim(f, PrimitiveType.Sphere, "Samai flame", 19.35f, y, F + 2.08f, 0.07f, 0.17f, 0.07f, "led_warm", false); }
        }

        // tiles of the bathroom, written in the directions of Design-1 (see Placed): "south" is the outer wall with WC and basin, "north" the wall with the door, "west" the shower end
        static void BathTilesG(Transform w)
        {
            const float F = PLINTH, lo = F - 0.13f, hi = F + 7, a = 2.75f, b = 10.5f, d1 = 7.705f, d2 = 10.395f, w1 = 6.1f, w2 = 8.3f, sill = F + 5.2f;      // room from a to b; door frame; window
            void T(float x1, float y1, float x2, float y2, float h1, float h2) => Box(w, "Bath tiles", x1, y1, x2, y2, h1, h2, "tile_wall", false);
            T(a, 20.375f, d1, 20.42f, lo, hi); T(d2, 20.375f, b, 20.42f, lo, hi);
            T(a, 24.83f, b, 24.875f, lo, sill); T(a, 24.83f, w1, 24.875f, sill, hi); T(w2, 24.83f, b, 24.875f, sill, hi);
            T(a, 20.42f, 2.795f, 24.83f, lo, hi); T(b - 0.045f, 20.42f, b, 24.83f, lo, hi);
        }

        // TV wall of the hall: white marble in the middle, walnut flutes on both sides, floating unit with light under it
        static void TvWallG(Transform f)
        {
            const float F = PLINTH, HW = TV_WALL_G, tf = HW + 1.1f, m = TV_MID_G, face = HW + 0.32f;
            Fb(f, "TV marble panel", 'E', HW, m - 2.3f, m + 2.3f, 0, 0.07f, F + 0.35f, F + 9.4f, "marble_white");
            foreach (var s in new[] { 8.66f, m + 2.3f })
            {
                float len = m + 2.3f == s ? 0.8f : m - 2.3f - s; Fb(f, "Flute backing", 'E', HW, s, s + len, 0, 0.04f, F + 0.35f, F + 9.4f, "steel_dark");
                for (float y = s + 0.03f; y < s + len - 0.1f; y += 0.17f) Fb(f, "Walnut flute", 'E', HW, y, y + 0.115f, 0.04f, 0.13f, F + 0.35f, F + 9.4f, "walnut");
            }
            Drawers(f, "TV unit", 'E', tf, 1.05f, m - 2.75f, m + 2.75f, F + 0.75f, F + 1.65f, 4, 1, "white_gloss", "walnut", "handle_black"); Fb(f, "TV unit top", 'E', tf, m - 2.78f, m + 2.78f, -1.1f, 0.09f, F + 1.65f, F + 1.72f, "walnut");
            Fb(f, "LED under TV unit", 'E', HW, m - 2.6f, m + 2.6f, 0.25f, 0.33f, F + 0.7f, F + 0.745f, "led_warm");
            var glow = BakedLight(f, "TV unit glow", P(HW + 0.5f, m, F + 0.66f), LightType.Rectangle, 2.0f, 3); glow.areaSize = new Vector2(0.3f, 5f) * FT; glow.transform.rotation = Quaternion.Euler(90, 0, 0);
            Fb(f, TV, 'E', HW, m - TV_W / 2, m + TV_W / 2, face - HW - 0.197f, face - HW, F + TV_LOW, F + TV_LOW + TV_H, "tv"); Fb(f, "TV LED halo", 'E', HW, m - TV_W / 2 + 0.12f, m + TV_W / 2 - 0.12f, 0.075f, 0.11f, F + TV_LOW + 0.1f, F + TV_LOW + TV_H - 0.1f, "led_warm");
            Model(f, "brass_vase_01", HW + 0.6f, m + 2.35f, F + 1.72f, 0, 0.75f); Model(f, "ceramic_vase_01", HW + 0.6f, m - 2.35f, F + 1.72f, 30, 0.9f);
            // rug and a slim table close to the sofa: 2 ft stay free to walk to the puja room
            RB(f, "Rug", 15.3f, 8.95f, 18.9f, 14.4f, F, F + 0.045f, 0.02f, "rug"); RB(f, "Coffee table", 16.65f, 10.85f, 18.05f, 13.05f, F + 1.2f, F + 1.33f, 0.05f, "walnut", true); RB(f, "Coffee table shelf", 16.75f, 10.95f, 17.95f, 12.95f, F + 0.42f, F + 0.5f, 0.03f, "oak");
            foreach (var x in new[] { 16.8f, 17.9f }) foreach (var y in new[] { 11.0f, 12.9f }) Cyl(f, "Coffee table leg", x, y, F + 0.625f, 0.05f, 1.16f, "handle_black");
            Model(f, "ceramic_vase_01", 17.35f, 11.4f, F + 1.33f, 0, 0.7f); Model(f, "potted_plant_04", 17.35f, 12.45f, F + 1.33f);
        }

        // dining place for four between the main door and the kitchen, under the window
        static void DiningG(Transform f)
        {
            const float F = PLINTH, x1 = 18.75f, x2 = 21.15f, y1 = 19.75f, y2 = 23.65f, m = (y1 + y2) / 2;
            void Seat(float x, float y, float yaw)      // middle of the seat; yaw 0: looks north, 90: looks east
            {
                var g = new GameObject("Dining chair").transform; g.SetParent(f, false); RB(g, "Dining chair seat", x - 0.7f, y - 0.7f, x + 0.7f, y + 0.7f, F + 1.42f, F + 1.62f, 0.08f, "fab_sofa", true); RB(g, "Dining chair back", x - 0.68f, y + 0.6f, x + 0.68f, y + 0.72f, F + 1.75f, F + 2.95f, 0.05f, "fab_sofa", true);
                foreach (var a in new[] { -0.62f, 0.62f }) { Cyl(g, "Dining chair leg", x + a, y - 0.62f, F + 0.71f, 0.045f, 1.42f, "walnut"); Cyl(g, "Dining chair leg", x + a, y + 0.64f, F + 1.4f, 0.045f, 2.8f, "walnut"); }
                foreach (Transform c in g) c.RotateAround(P(x, y, F), Vector3.up, yaw);
            }
            foreach (var y in new[] { m - 0.95f, m + 0.95f }) Seat(18.55f, y, 90);
            Seat(20.0f, 19.55f, 180); Seat(20.0f, 23.9f, 0);
            RB(f, "Dining table top", x1, y1, x2, y2, F + 2.38f, F + 2.5f, 0.05f, "walnut", true); foreach (var x in new[] { x1 + 0.2f, x2 - 0.2f }) foreach (var y in new[] { y1 + 0.2f, y2 - 0.2f }) Box(f, "Dining table leg", x - 0.09f, y - 0.09f, x + 0.09f, y + 0.09f, F, F + 2.38f, "walnut", false);
            RB(f, "Table runner", x1 + 0.75f, y1 + 0.3f, x2 - 0.75f, y2 - 0.3f, F + 2.5f, F + 2.515f, 0.006f, "fab_sage"); Model(f, "potted_plant_04", 19.95f, m, F + 2.515f);
            foreach (var y in new[] { m - 0.95f, m + 0.95f }) { Cyl(f, "Plate", 19.15f, y, F + 2.515f, 0.36f, 0.03f, "ceramic"); Cyl(f, "Steel glass", 19.5f, y - 0.5f, F + 2.66f, 0.11f, 0.32f, "steel"); }
            foreach (var y in new[] { m - 0.85f, m + 0.85f })      // two hanging lamps
            {
                Cyl(f, "Hanging lamp wire", 20.0f, y, F + 8.0f, 0.012f, 2.9f, "handle_black"); Cyl(f, "Hanging lamp", 20.0f, y, F + 6.3f, 0.34f, 0.5f, "handle_black"); Cyl(f, "Hanging lamp glow", 20.0f, y, F + 6.05f, 0.3f, 0.03f, "led_warm");
                var l = BakedLight(f, "Hanging lamp light", P(20.0f, y, F + 6.0f), LightType.Spot, 0.4f, 5); l.spotAngle = 120; l.innerSpotAngle = 50; l.transform.rotation = Quaternion.Euler(90, 0, 0);
            }
            Blind(f, 'W', 21.25f, 19.3f, 21.9f, F + 7.05f, F + 5.6f);
            Fb(f, "Dining picture frame", 'W', 21.25f, 22.55f, 24.35f, 0, 0.08f, F + 4.0f, F + 6.4f, "walnut"); Fb(f, "Dining picture mount", 'W', 21.25f, 22.63f, 24.27f, 0.08f, 0.09f, F + 4.08f, F + 6.32f, "fab_white"); Fb(f, "Dining picture", 'W', 21.25f, 22.95f, 23.95f, 0.09f, 0.1f, F + 4.45f, F + 5.95f, "fab_rose");
        }

        // what you see first from the main door: a quiet wall with a console, not the bathroom door
        static void WelcomeG(Transform f)
        {
            const float F = PLINTH, wall = 7.625f, a = 15.45f, b = 19.75f, m = (a + b) / 2;
            Fb(f, "Welcome marble", 'E', wall, m - 1.05f, m + 1.05f, 0, 0.07f, F + 0.35f, F + 9.4f, "marble_white");
            foreach (var s in new[] { a, m + 1.05f }) { Fb(f, "Flute backing", 'E', wall, s, s + 1.1f, 0, 0.04f, F + 0.35f, F + 9.4f, "steel_dark"); for (float y = s + 0.03f; y < s + 1.0f; y += 0.17f) Fb(f, "Walnut flute", 'E', wall, y, y + 0.115f, 0.04f, 0.13f, F + 0.35f, F + 9.4f, "walnut"); }
            Drawers(f, "Welcome console", 'E', wall + 1.05f, 1.0f, m - 1.7f, m + 1.7f, F + 1.75f, F + 2.45f, 2, 1, "white_gloss", "walnut", "handle_gold"); Fb(f, "Welcome console top", 'E', wall + 1.05f, m - 1.73f, m + 1.73f, -1.05f, 0.09f, F + 2.45f, F + 2.53f, "walnut");
            Fb(f, "Welcome picture frame", 'E', wall, m - 0.85f, m + 0.85f, 0.07f, 0.15f, F + 3.9f, F + 6.5f, "brass"); Fb(f, "Welcome picture mount", 'E', wall, m - 0.79f, m + 0.79f, 0.15f, 0.16f, F + 3.96f, F + 6.44f, "fab_white"); Fb(f, "Welcome picture", 'E', wall, m - 0.5f, m + 0.5f, 0.16f, 0.17f, F + 4.3f, F + 6.1f, "fab_sage");
            Model(f, "brass_diya_lantern", wall + 0.55f, m - 1.2f, F + 2.53f, 90, 1.3f); Model(f, "brass_vase_01", wall + 0.55f, m + 1.2f, F + 2.53f, 0, 0.8f); Model(f, "potted_plant_04", wall + 0.55f, m, F + 2.53f, 40);
        }

        // kitchen, open to the hall: platform on the east wall (sink in the north, stove in the south, the cook faces east) and on along the south wall under the window; store cupboard and fridge on the west wall
        static void KitchenG(Transform f)
        {
            const float F = PLINTH, e = 19.35f, s = 31.35f, x0 = 16.8f, EW = 21.25f, SW = 33.25f;      // fronts of both platforms, west end, walls
            Fb(f, "Kitchen plinth", 'W', e, 25.3f, 33.2f, -1.87f, -0.1f, F, F + 0.3f, "steel_dark", true); Fb(f, "Kitchen plinth", 'N', s, x0 + 0.05f, e, -1.87f, -0.1f, F, F + 0.3f, "steel_dark", true);
            Shutters(f, "Kitchen base", 'W', e, 1.87f, 25.3f, 28.5f, F + 0.3f, F + 2.6f, 2, "oak", "carcass", "handle_black", Grip.High); Drawers(f, "Kitchen drawers", 'W', e, 1.87f, 28.5f, 31.28f, F + 0.3f, F + 2.6f, 1, 3, "oak", "carcass", "handle_black");
            Fb(f, "Kitchen corner", 'W', e, 31.28f, 33.2f, -1.87f, 0, F + 0.3f, F + 2.6f, "carcass", true); Shutters(f, "Kitchen base", 'N', s, 1.87f, x0, e - 0.07f, F + 0.3f, F + 2.6f, 2, "oak", "carcass", "handle_black", Grip.High); Fb(f, "Kitchen side", 'N', s, x0 - 0.06f, x0, -1.87f, 0.065f, F, F + 2.6f, "oak");
            Box(f, "Kitchen granite top", e - 0.15f, 25.29f, EW - 0.02f, SW - 0.02f, F + 2.6f, F + 2.73f, "granite_black"); Box(f, "Kitchen granite top", x0 - 0.08f, s - 0.15f, e - 0.15f, SW - 0.02f, F + 2.6f, F + 2.73f, "granite_black");
            Box(f, "Kitchen dado", EW - 0.05f, 25.28f, EW, SW - 0.01f, F + 2.73f, F + 7.3f, "tile_dado", false); Box(f, "Kitchen dado", x0 - 0.08f, SW - 0.05f, EW - 0.05f, SW, F + 2.73f, F + 3.5f, "tile_dado", false);
            Box(f, "Kitchen dado", x0 - 0.08f, SW - 0.05f, 17.0f, SW, F + 3.5f, F + 7.3f, "tile_dado", false); Box(f, "Kitchen dado", 20.0f, SW - 0.05f, EW - 0.05f, SW, F + 3.5f, F + 7.3f, "tile_dado", false);
            Box(f, "Sink", 19.6f, 25.95f, 20.85f, 27.75f, F + 2.70f, F + 2.745f, "chrome", false); Box(f, "Sink bowl", 19.72f, 26.07f, 20.65f, 27.63f, F + 2.74f, F + 2.75f, "steel_dark", false);
            Cyl(f, "Tap", 20.75f, 26.85f, F + 3.2f, 0.045f, 0.95f, "chrome"); Box(f, "Tap spout", 20.2f, 26.81f, 20.75f, 26.89f, F + 3.62f, F + 3.7f, "chrome", false);
            const float h = 29.9f; Box(f, "Gas hob (cook faces east)", 19.55f, h - 1.1f, 20.85f, h + 1.1f, F + 2.73f, F + 2.79f, "hob_glass", false);
            foreach (var y in new[] { h - 0.55f, h + 0.55f }) { Cyl(f, "Burner", 20.25f, y, F + 2.82f, 0.28f, 0.07f, "steel_dark"); Cyl(f, "Burner cap", 20.25f, y, F + 2.87f, 0.13f, 0.06f, "chrome"); }
            Box(f, "Chimney hood", 19.7f, h - 1.1f, 21.2f, h + 1.1f, F + 5.3f, F + 5.55f, "steel", false); Box(f, "Chimney duct", 20.5f, h - 0.4f, 21.2f, h + 0.4f, F + 5.55f, F + 7.3f, "steel", false);
            Shutters(f, "Kitchen wall cupboard", 'W', 20.15f, 1.03f, 25.3f, 28.7f, F + 4.75f, F + 7.25f, 3, "ivory_gloss", "carcass", "handle_black", Grip.Low); Fb(f, "Light under cupboard", 'W', 20.3f, 25.4f, 28.6f, -0.12f, 0, F + 4.7f, F + 4.75f, "led_warm"); var l = BakedLight(f, "Counter light", P(20.45f, 27.0f, F + 4.6f), LightType.Rectangle, 1.6f, 3); l.areaSize = new Vector2(0.3f, 3f) * FT; l.transform.rotation = Quaternion.Euler(90, 0, 0);
            Shutters(f, "Kitchen loft", 'W', 20.0f, 1.2f, 25.3f, 33.2f, F + 7.3f, F + 9.9f, 6, "ivory_gloss", "carcass", "handle_black", Grip.Low);
            // west wall: fridge at the entrance, store cupboard, loft over both
            Shutters(f, "Pantry", 'E', 14.4f, 1.25f, 27.5f, 30.85f, F + 0.3f, F + 7.25f, 2, "ivory_gloss", "carcass", "handle_black", Grip.Tall); Fb(f, "Pantry plinth", 'E', 14.4f, 27.5f, 30.85f, -1.25f, -0.08f, F, F + 0.3f, "steel_dark", true);
            Fb(f, "Fridge", 'E', 15.25f, 25.3f, 27.45f, -2.08f, 0, F + 0.08f, F + 5.9f, "steel", true); Fb(f, "Fridge gap", 'E', 15.25f, 25.32f, 27.43f, 0, 0.004f, F + 4.05f, F + 4.09f, "steel_dark");
            Fb(f, "Fridge handle", 'E', 15.25f, 27.18f, 27.24f, 0.03f, 0.1f, F + 2.6f, F + 3.9f, "handle_black"); Fb(f, "Fridge handle", 'E', 15.25f, 27.18f, 27.24f, 0.03f, 0.1f, F + 4.25f, F + 5.0f, "handle_black");
            Shutters(f, "Pantry loft", 'E', 14.4f, 1.25f, 25.3f, 30.9f, F + 7.3f, F + 9.9f, 4, "oak", "oak", "handle_black", Grip.Low);
            // a few things on the platform
            Model(f, "potted_plant_04", 20.75f, 28.35f, F + 2.73f); float q = 17.35f; foreach (var (mat, r, hi) in new[] { ("steel", 0.2f, 0.62f), ("steel", 0.18f, 0.52f), ("steel", 0.16f, 0.42f) }) { Cyl(f, "Steel box", q, 32.9f, F + 2.73f + hi / 2, r, hi, mat); q += 0.42f; }
        }

        static void LightsG(Transform roof, Transform lt)
        {
            lampScale = 0.9f;      // hall and passage are one room and share their light, so every lamp may be weaker
            FalseCeiling(roof, 13.125f, 8.625f, 21.25f, 24.875f, 1.7f);
            Box(roof, "Passage ceiling", 7.625f, 15.125f, 12.75f, 22.875f, TOP - 0.55f, TOP - 0.45f, "gypsum", false); foreach (var q in new[] { new Vector2(8.6f, 16.3f), new Vector2(8.6f, 18.9f), new Vector2(11.4f, 16.6f), new Vector2(11.4f, 21.4f), new Vector2(8.9f, 21.4f) }) Down(roof, q.x, q.y, TOP - 0.55f, 0.7f);
            lampScale = 1.2f;
            FalseCeiling(roof, 2.75f, 4.75f, 12.75f, 12.8f, 1.5f); FalseCeiling(roof, 2.75f, 23.25f, 12.75f, 31.2f, 1.5f);
            foreach (var r in new[] { new Vector4(2.75f, 12.8f, 12.75f, 14.75f), new Vector4(2.75f, 31.2f, 12.75f, 33.25f) }) Box(roof, "Loft bulkhead", r.x, r.y, r.z, r.w, TOP - 0.58f, TOP - 0.04f, "gypsum", false);
            Panel(roof, "Kitchen lamp", 17.1f, 27.2f, 0.8f); Panel(roof, "Kitchen lamp", 17.1f, 30.8f, 0.8f); Panel(roof, "Puja lamp", 16.3f, 6.5f, 0.7f); Panel(roof, "Bath lamp", 5.0f, 16.7f, 0.75f); Panel(roof, "Bath lamp", 5.0f, 20.6f, 0.8f);
            Down(roof, 25, 13.8f, TOP - 0.04f); Down(roof, 25, 17.8f, TOP - 0.04f);
            foreach (var q in new[] { new Vector2(17.2f, 12.6f), new Vector2(16.6f, 20.9f), new Vector2(7.6f, 8.75f), new Vector2(7.6f, 27.2f) }) { var fan = Model(lt, "ceiling_fan", q.x, q.y, TOP - 0.04f, 20, 0.85f, null, true); fan.AddComponent<Spin>().degreesPerSecond = 300; }
        }

        // front (east): porch with the name of the house, stone tower beside it, teak panels, and the stair with its railing on the left. Nothing here is RCC slab.
        static void ElevationG(Transform roof, float X1, float Y1, float X2, float Y2, float XS, float YP, float YS)
        {
            var e = Group("Elevation"); float F = PLINTH, R = TOP + SLAB;
            void Para(float x1, float y1, float x2, float y2, float h) { Box(roof, "Parapet", x1, y1, x2, y2, R, R + h, "ext_paint"); Box(roof, "Parapet coping", x1 - 0.06f, y1 - 0.06f, x2 + 0.06f, y2 + 0.06f, R + h, R + h + 0.12f, "granite_grey", false); }
            Para(X1, Y2 - 0.38f, X2, Y2, 3); Para(X1, Y1, X1 + 0.38f, Y2 - 0.38f, 3); Para(X1 + 0.38f, Y1, X2, Y1 + 0.38f, 3); Para(X2 - 0.38f, Y1 + 0.38f, X2, YP + 0.38f, 3);
            Para(X2, YP, XS, YP + 0.38f, 3); Para(XS - 0.38f, YP + 0.38f, XS, YS, 3); Para(X2 + 3, YS - 0.38f, XS - 0.38f, YS, 3); Para(X2 - 0.38f, YS, X2, Y2 - 0.38f, 1.1f);      // the stair comes up between the porch walls
            for (int i = 0; i < 3; i++) Rod(roof, "Parapet rail", new Vector3(X2 - 0.19f, YS, R + 1.75f + i * 0.6f), new Vector3(X2 - 0.19f, Y2 - 0.38f, R + 1.75f + i * 0.6f), 0.05f, "steel_dark");
            for (float y = YS + 0.1f; y < Y2 - 0.4f; y += 3.0f) Rod(roof, "Parapet rail post", new Vector3(X2 - 0.19f, y, R + 1.1f), new Vector3(X2 - 0.19f, y, R + 2.98f), 0.06f, "steel_dark");
            Box(roof, "Slab edge band E", X2, Y1, X2 + 0.05f, YP - 0.05f, TOP - 0.02f, R + 0.02f, "accent", false); Box(roof, "Slab edge band N", X2, YP - 0.05f, XS + 0.05f, YP, TOP - 0.02f, R + 0.02f, "accent", false); Box(roof, "Slab edge band E", XS, YP, XS + 0.05f, YS, TOP - 0.02f, R + 0.02f, "accent", false);
            // stone tower at the north end of the porch; teak around the door
            Box(e, "Stone clad tower", X2, YP - 1.4f, X2 + 0.6f, YP - 0.06f, 0, R + 4.0f, "clad_stone"); Box(e, "Tower cap", X2 - 0.05f, YP - 1.47f, X2 + 0.67f, YP + 0.01f, R + 4.0f, R + 4.15f, "granite_grey", false);
            Fb(e, "Teak cladding", 'E', X2, YP, 15.03f, 0, 0.09f, F, TOP, "clad_wood"); Fb(e, "Teak cladding", 'E', X2, 15.03f, 18.57f, 0, 0.09f, F + 7.26f, TOP, "clad_wood"); Fb(e, "Teak cladding", 'E', X2, 18.57f, 19.02f, 0, 0.09f, F, TOP, "clad_wood");
            Fb(e, "Teak cladding", 'E', X2, 19.02f, YS, 0, 0.09f, F, F + 2.72f, "clad_wood"); Fb(e, "Teak cladding", 'E', X2, 19.02f, YS, 0, 0.09f, F + 7.28f, TOP, "clad_wood");
            WindowBox(e, X2, 19.3f, 21.9f, F + 3, F + DOOR_H, "accent");
            // the wall north of the tower has no window (puja and TV side): one large teak panel in a dark frame, grooves, two lamps
            Fb(e, "Teak panel frame", 'E', X2, 5.0f, 9.2f, 0, 0.06f, F + 2.3f, F + 7.4f, "accent"); Fb(e, "Teak panel", 'E', X2, 5.2f, 9.0f, 0.06f, 0.13f, F + 2.5f, F + 7.2f, "clad_wood");
            foreach (var h in new[] { F + 1.2f, F + 8.6f }) { Fb(e, "Groove band", 'E', X2, Y1, YP - 1.4f, 0, 0.05f, h, h + 0.22f, "accent"); Fb(e, "Groove band", 'E', X2, 22.2f, Y2, 0, 0.05f, h, h + 0.22f, "accent"); }
            foreach (var y in new[] { 4.5f, 9.7f, 14.7f }) { Cyl(e, "Wall light", X2 + 0.25f, y, F + 5.6f, 0.13f, 0.7f, "steel_dark"); Cyl(e, "Wall light glow", X2 + 0.25f, y, F + 5.6f, 0.11f, 0.72f, "led_warm"); }
            // stair railing: outer side, around the landing, and the middle
            void Rail(Vector3 a, Vector3 b, int posts)
            {
                foreach (var k in new[] { 1.5f, 2.2f, 2.9f }) Rod(e, "Stair rail", a + Vector3.forward * k, b + Vector3.forward * k, k > 2.5f ? 0.07f : 0.03f, "steel_dark");
                for (int i = 0; i < posts; i++) { var q = Vector3.Lerp(a, b, i / (posts - 1f)); Rod(e, "Stair post", q, q + Vector3.forward * 2.9f, 0.045f, "steel_dark"); }
            }
            const float land = 30.95f; float half = R / 2, o = XS - 0.1f; Rail(new Vector3(o, YS + 0.4f, 0.5f), new Vector3(o, land, half), 5); Rail(new Vector3(o, land, half), new Vector3(o, Y2 - 0.1f, half), 2); Rail(new Vector3(o, Y2 - 0.1f, half), new Vector3(X2 + 0.1f, Y2 - 0.1f, half), 3);
            Rail(new Vector3(X2 + 2.95f, land, half), new Vector3(X2 + 2.95f, YS, R), 5);
            Gate(e);
            // garden
            Model(e, "pachira_aquatica_01", 24, 4, 2.6f, 30, 0.9f, "_b");      // stands in for the tulsi
            Model(e, "pachira_aquatica_01", 30.2f, 35.4f, 0, 0, 2.1f, "_d"); Model(e, "pachira_aquatica_01", 30.2f, 30.6f, 0, 80, 1.1f, "_c"); Model(e, "pachira_aquatica_01", 30.3f, 24.6f, 0, 200, 1.3f, "_c"); Model(e, "pachira_aquatica_01", 1.0f, 1.8f, 0, 140, 1.2f, "_d");
            void Pot(float x, float y, float h) { RB(e, "Planter", x - 0.36f, y - 0.36f, x + 0.36f, y + 0.36f, h, h + 1.2f, 0.06f, "planter", true); Box(e, "Planter soil", x - 0.31f, y - 0.31f, x + 0.31f, y + 0.31f, h + 1.1f, h + 1.21f, "soil", false); Model(e, "pachira_aquatica_01", x, y, h + 1.2f, 60, 0.75f, "_a"); }
            Pot(26.75f, 18.35f, 1.5f); Pot(23.3f, 9.6f, 0);
        }

        // raised Telugu letters inside: Om on the puja, welcome mat at the main door
        static void SignsG()
        {
            const float F = PLINTH; var g = Group("Telugu signs");
            Letters(g, "te_om", "ఓం", MANDIR_G - 0.04f, 6.5f, F + 6.73f, 0.42f, -90, "name_gold");
            Box(g, "Welcome mat", 19.75f, 15.65f, 21.05f, 17.95f, F, F + 0.05f, "fab_rose", false); Letters(g, "te_welcome", "స్వాగతం", 20.4f, 16.8f, F + 0.052f, 1.9f, 90, "fab_white", -90, 0.4f);      // face up, read by someone coming in through the main door
        }
    }
}
