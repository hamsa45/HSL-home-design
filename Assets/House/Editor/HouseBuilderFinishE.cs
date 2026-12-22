// Scene E finishes: materials, cupboards, furniture, false ceilings, lights and the front (east) elevation.
// Cupboards follow the three reference photos:
//   Mother's room  - photo 2 layout (loft running over the door, mirror + drawers beside the door, tall wardrobes) in photo 1 colours (oak loft, white shutters, gold handles)
//   Master bedroom - photo 3 (wardrobes either side of a window seat with drawers, loft above, greige gloss, black handles)
//   Kitchen        - same family: oak below, ivory above
using UnityEngine;

namespace IndirammaHouse
{
    public static partial class HouseBuilder
    {
        static void FinishMaterialsE()
        {
            // floors & tiles (2' x 2' vitrified unless noted)
            W("fl_hall", "Marble014", 5.5f, 0.93f, "#FFFAF2", 0.3f, false, 0.25f, 2, 2, "#CFC6B4", 23.5f, 10);
            W("fl_bed", "Marble020", 5.5f, 0.9f, "#FFF1E2", 0.3f, false, 0.5f, 2, 2, "#BFB2A2", 2.75f, 10);
            W("fl_kitchen", "Travertine009", 4, 0.62f, "#EFE7DA", 0.6f, false, 0, 2, 2, "#B5AA98", 23.5f, 27.775f);
            W("fl_toilet", "Concrete031", 4, 0.5f, "#C9CCD0", 0.8f, false, 0, 1, 1, "#77797C", 2.75f, 20.375f);
            W("tile_wall", "Marble012", 5, 0.92f, "#EFEEEC", 0.3f, false, 1, 2, 1, "#D5D6D8", 2.75f, 20.375f);
            W("tile_accent", "Marble016", 5, 0.92f, "#FFFFFF", 0.3f, false, 0, 2, 1, "#3A3A3C", 2.75f, 20.375f);
            W("tile_dado", "Marble012", 4, 0.92f, "#F1EEE8", 0.3f, false, 1, 1, 0.5f, "#C9C7C2", 23.5f, 27.775f, 0.5f);
            W("marble_white", "Marble012", 7, 0.93f, "#F2F0EC", 0.3f, false, 1);
            W("granite_black", "Marble016", 4, 0.93f, "#B9B9BB", 0.2f);
            W("granite_grey", "Granite003A", 3, 0.72f, "#A9A6A3", 0.6f);
            W("skirting", "Marble020", 5, 0.85f, "#D9CCBC", 0.3f);
            // paint & plaster
            W("int_paint", "beige_wall_001", 7, 0.25f, "#F3EFE7", 0.35f, false, 1);
            W("wall_warm", "beige_wall_001", 7, 0.25f, "#CBBBA6", 0.35f, false, 1);
            W("wall_green", "beige_wall_001", 7, 0.25f, "#A3AF98", 0.35f, false, 1);
            W("gypsum", "beige_wall_001", 7, 0.15f, "#F6F4EF", 0.1f, false, 1); mats["ceiling_white"] = mats["gypsum"];
            W("ext_paint", "beige_wall_001", 8, 0.2f, "#EDE7DB", 0.9f, false, 0.8f);
            W("accent", "beige_wall_001", 8, 0.25f, "#6E6A66", 0.9f, false, 0.8f);
            W("clad_stone", "exterior_wall_cladding", 6, 0.35f, "#F2ECE4", 1.3f);
            W("clad_wood", "teak_veneer", 4, 0.5f, "#E3CDB8", 0.8f, false, 0, 40, 0.5f, "#3B2718", 0, 0, 0, 0.03f);
            mats["redoxide"] = W("plinth_stone", "Granite003A", 3, 0.6f, "#6F6B69", 0.8f, false, 0, 2, 1, "#4E4B49");
            // woods & shutters
            W("oak", "oak_veneer_01", 6, 0.6f, "#FFF6EA", 0.6f);
            W("walnut", "walnut_veneer", 3.5f, 0.6f, "#EADBCF", 0.6f);
            mats["frame_wood"] = mats["walnut"]; mats["teak"] = mats["walnut"]; mats["laminate"] = mats["oak"];
            DoorWood("door_teak", "walnut_veneer", "#F0DCC8", 0.35f); DoorWood("door_laminate", "oak_veneer_01", "#FFF3E4", 0.35f); Plain("door_pvc", "#E9E6E0", 0.55f);
            Plain("white_gloss", "#F1F0ED", 0.9f); Plain("greige_gloss", "#A39B91", 0.9f); Plain("carcass", "#D9D4CB", 0.4f); Plain("ivory_gloss", "#EBE4D6", 0.88f);
            Plain("handle_gold", "#C9A04A", 0.8f, 1); Plain("handle_black", "#17171A", 0.6f, 0.4f);
            // fabrics
            W("fab_sofa", "poly_wool_herringbone", 0.9f, 0.15f, "#B5A895", 1, false, 1); W("fab_navy", "poly_wool_herringbone", 0.9f, 0.15f, "#2F4A5C", 1, false, 1);
            W("fab_mustard", "rough_linen", 0.9f, 0.12f, "#C08A2E", 1, false, 1); W("fab_grey", "rough_linen", 0.9f, 0.12f, "#6F6C6D", 1, false, 1);
            W("fab_white", "rough_linen", 0.9f, 0.12f, "#F2EFE9", 0.7f, false, 1); W("fab_curtain", "rough_linen", 0.9f, 0.12f, "#D8CBB6", 0.8f, false, 1);
            W("fab_sage", "floral_jacquard", 1.6f, 0.3f, "#8FA38A", 1, false, 1); W("fab_rose", "floral_jacquard", 1.6f, 0.3f, "#A9626A", 1, false, 1); W("rug", "poly_wool_herringbone", 1.4f, 0.05f, "#7D7F84", 1.5f, false, 1);
            Plain("blind_a", "#ECE9E3", 0.2f); Plain("blind_b", "#A39C93", 0.2f);
            // metal, glass, light
            Plain("steel", "#C9CBCE", 0.82f, 1); Plain("steel_dark", "#2A2B2E", 0.6f, 0.7f); Plain("chrome", "#E6E7E8", 0.94f, 1); Plain("mirror_fin", "#F4F6F7", 0.985f, 1);
            Plain("ceramic", "#F7F7F5", 0.93f); Plain("hob_glass", "#0B0B0D", 0.95f); Plain("tv", "#08090B", 0.95f); Plain("frame", "#26272A", 0.5f, 0.3f); Plain("fitting", "#EDEDED", 0.5f);
            Plain("soil", "#4A3527", 0.1f); Plain("planter", "#D8D4CC", 0.4f);
            mats["pooja"] = Plain("brass", "#C59A3F", 0.8f, 1);
            Glow("led_warm", "#FFD9A0", 5); Glow("led_white", "#FFF1DC", 4); Glow("led_down", "#FFE9CC", 6);
            Transparent("glass_clear", "#D9E8EC", 0.18f);
            // ground
            mats["plot"] = W("grass", "leafy_grass", 6, 0.15f, "#7C9154", 1.2f, false, 0.6f); mats["path"] = W("pavers", "concrete_pavers_03", 6, 0.35f, "#D8CFC2", 1.2f);
            mats["redsoil"] = W("soil_red", "red_laterite_soil_stones", 9, 0.1f, "#D9AE8C", 1, false, 0.55f); mats["redsoil_dry"] = W("soil_dry", "red_laterite_soil_stones", 9, 0.1f, "#CFA586", 1, false, 0.55f);
        }

        static void Blind(Transform p, char face, float front, float a, float b, float hTop, float hLow)
        {
            Fb(p, "Blind head", face, front, a - 0.1f, b + 0.1f, 0.02f, 0.2f, hTop, hTop + 0.22f, "blind_b");
            int i = 0; for (float h = hTop; h > hLow + 0.01f; h -= 0.24f, i++) Fb(p, "Blind", face, front, a - 0.08f, b + 0.08f, i % 2 == 0 ? 0.07f : 0.05f, i % 2 == 0 ? 0.085f : 0.065f, Mathf.Max(hLow, h - 0.25f), h, i % 2 == 0 ? "blind_a" : "blind_b");
        }

        static void BedF(Transform f, string name, float y, string cover, string throwMat, string head)
        {
            float F = PLINTH;
            RB(f, name + " base", 3.05f, y + 0.05f, 9.45f, y + 4.95f, F + 0.25f, F + 1.0f, 0.06f, "oak", true);
            for (int i = 0; i < 5; i++) RB(f, name + " headboard", 2.78f, y + i, 3.12f, y + i + 1, F + 0.25f, F + 3.0f, 0.1f, head);
            RB(f, name + " mattress", 3.12f, y + 0.08f, 9.4f, y + 4.92f, F + 0.98f, F + 1.72f, 0.16f, "fab_white", true);
            RB(f, name + " quilt", 4.9f, y - 0.02f, 9.5f, y + 5.02f, F + 1.05f, F + 1.86f, 0.16f, cover);
            RB(f, name + " throw", 7.6f, y - 0.05f, 9.0f, y + 5.05f, F + 1.02f, F + 1.92f, 0.16f, throwMat);
            for (int i = 0; i < 2; i++)
            {
                RB(f, name + " pillow", 3.2f, y + 0.25f + i * 2.35f, 4.45f, y + 2.4f + i * 2.35f, F + 1.7f, F + 2.15f, 0.2f, "fab_white");
                var c = RB(f, name + " cushion", 4.15f, y + 0.75f + i * 2.1f, 4.55f, y + 2.05f + i * 2.1f, F + 1.75f, F + 2.95f, 0.18f, throwMat); c.transform.rotation = Quaternion.Euler(0, 0, 22);
            }
        }

        static void Nightstand(Transform f, float x, float y)
        {
            float F = PLINTH;
            Drawers(f, "Bedside table", 'E', x + 1.3f, 1.25f, y, y + 1.1f, F + 0.35f, F + 1.6f, 1, 2, "oak", "oak", "handle_black");
            Cyl(f, "Lamp base", x + 0.6f, y + 0.55f, F + 1.63f, 0.2f, 0.06f, "handle_gold"); Cyl(f, "Lamp stem", x + 0.6f, y + 0.55f, F + 1.95f, 0.03f, 0.6f, "handle_gold"); Cyl(f, "Lamp shade", x + 0.6f, y + 0.55f, F + 2.45f, 0.3f, 0.55f, "led_white");
            BakedLight(f, "Bedside light", P(x + 0.95f, y + 0.55f, F + 2.6f), LightType.Point, 0.35f, 3);
        }

        // sizes come from HouseBuilderE: xM, yC, yM, xT, yK, xK wall centre-lines
        static void FurnishE(Transform w, Transform f)
        {
            float F = PLINTH;
            // ---------------- joinery trims, skirting, toilet and kitchen tiles ----------------
            const float o = 0.375f, t = 0.1875f;
            Architrave(w, false, 23.875f, 11.2f, 14.2f, o, stop: 1); Architrave(w, true, 9.625f, 18.15f, 21, o, stop: -1); Architrave(w, true, 35.625f, 18.4f, 21.25f, o, stop: 1);
            Architrave(w, true, 27.5875f, 13.45f, 15.95f, t, stop: -1); Architrave(w, true, 27.5875f, 18.35f, 21.25f, t); Architrave(w, true, 20.1875f, 9.75f, 12.25f, t, stop: 1); Architrave(w, true, 24.5625f, 9.75f, 12.25f, t, stop: -1);
            Architrave(w, false, 8.9375f, 21.05f, 23.3f, t, stop: 1);
            Skirt(w, 'E', 13.1f, 10, 20.375f); Skirt(w, 'E', 13.1f, 24.375f, 27.4f); Skirt(w, 'W', 23.5f, 10, 27.4f, 10.95f, 14.45f); Skirt(w, 'S', 10, 13.1f, 23.5f, 17.9f, 21.25f); Skirt(w, 'N', 27.4f, 13.1f, 23.5f, 13.2f, 16.2f, 18.1f, 21.5f);
            Skirt(w, 'E', 2.75f, 10, 18.1f); Skirt(w, 'S', 10, 2.75f, 12.725f); Skirt(w, 'W', 12.725f, 10, 18.1f);
            Skirt(w, 'E', 2.75f, 24.75f, 33.25f); Skirt(w, 'W', 12.725f, 24.75f, 33.25f); Skirt(w, 'S', 24.75f, 2.75f, 12.725f, 9.5f, 12.5f);
            // toilet: marble tiles to 7 ft, dark accent band behind WC and basin
            foreach (var y in new[] { 20.375f, 24.33f }) { Box(w, "Toilet tiles", 2.75f, y, 8.75f, y + 0.045f, F, F + 7, "tile_wall", false); }
            Box(w, "Toilet tiles W", 2.75f, 20.42f, 2.795f, 24.33f, F, F + 4.3f, "tile_accent", false); Box(w, "Toilet tiles W", 2.75f, 20.42f, 2.795f, 24.33f, F + 4.3f, F + 5.5f, "tile_wall", false);
            Box(w, "Toilet tiles E", 8.705f, 20.42f, 8.75f, 20.8f, F, F + 7, "tile_wall", false); Box(w, "Toilet tiles E", 8.705f, 23.55f, 8.75f, 24.33f, F, F + 7, "tile_wall", false);

            // ---------------- living hall ----------------
            // 3-seater sofa on the east wall
            RB(f, "Sofa base", 20.75f, 17.5f, 23.15f, 23.2f, F + 0.3f, F + 0.95f, 0.08f, "fab_sofa", true);
            foreach (var x in new[] { 20.95f, 22.85f }) foreach (var y in new[] { 17.7f, 22.9f }) Cyl(f, "Sofa leg", x, y, F + 0.15f, 0.05f, 0.3f, "handle_black");
            RB(f, "Sofa back", 22.55f, 17.5f, 23.15f, 23.2f, F + 0.9f, F + 2.55f, 0.18f, "fab_sofa", true);
            RB(f, "Sofa arm N", 20.75f, 17.5f, 23.15f, 18.05f, F + 0.4f, F + 2.0f, 0.16f, "fab_sofa", true); RB(f, "Sofa arm S", 20.75f, 22.65f, 23.15f, 23.2f, F + 0.4f, F + 2.0f, 0.16f, "fab_sofa", true);
            for (int i = 0; i < 3; i++)
            {
                float a = 18.07f + i * 1.525f;
                RB(f, "Sofa seat cushion", 20.72f, a, 22.6f, a + 1.5f, F + 0.93f, F + 1.5f, 0.15f, "fab_sofa", i == 1);
                var c = RB(f, "Sofa back cushion", 22.15f, a + 0.03f, 22.65f, a + 1.47f, F + 1.45f, F + 2.75f, 0.2f, "fab_sofa"); c.transform.rotation = Quaternion.Euler(0, 0, -9);
            }
            var c1 = RB(f, "Cushion", 21.8f, 18.2f, 22.15f, 19.4f, F + 1.5f, F + 2.65f, 0.16f, "fab_mustard"); c1.transform.rotation = Quaternion.Euler(0, 12, -18);
            var c2 = RB(f, "Cushion", 21.8f, 21.3f, 22.15f, 22.5f, F + 1.5f, F + 2.65f, 0.16f, "fab_navy"); c2.transform.rotation = Quaternion.Euler(0, -12, -18);
            RB(f, "Rug", 17.0f, 17.4f, 21.2f, 23.3f, F, F + 0.045f, 0.02f, "rug");
            Model(f, "modern_coffee_table_01", 18.9f, 20.35f, F + 0.045f, 90, 1, null, false, true);
            Model(f, "ceramic_vase_01", 18.9f, 19.6f, F + 1.32f, 0, 0.7f); Model(f, "potted_plant_04", 18.9f, 21.0f, F + 1.32f);
            Curtains(f, false, 23.33f, 16.25f, 20.1f, F + 0.08f, F + 8.0f, "fab_curtain", 0.9f);
            // TV wall: white marble centre, walnut flutes either side, floating unit with LED under it
            Fb(f, "TV marble panel", 'E', 13.1f, 14.0f, 19.0f, 0, 0.07f, F + 0.35f, F + 9.4f, "marble_white");
            foreach (var s in new[] { 12.6f, 19.0f })
            {
                Fb(f, "Flute backing", 'E', 13.1f, s, s + (s < 15 ? 1.4f : 1.2f), 0, 0.04f, F + 0.35f, F + 9.4f, "steel_dark");
                for (float y = s + 0.03f; y < s + (s < 15 ? 1.35f : 1.15f); y += 0.17f) Fb(f, "Walnut flute", 'E', 13.1f, y, y + 0.115f, 0.04f, 0.13f, F + 0.35f, F + 9.4f, "walnut");
            }
            Drawers(f, "TV unit", 'E', 14.4f, 1.2f, 13.0f, 19.8f, F + 0.75f, F + 1.65f, 4, 1, "white_gloss", "walnut", "handle_black");
            Fb(f, "TV unit top", 'E', 14.4f, 12.97f, 19.83f, -1.25f, 0.09f, F + 1.65f, F + 1.72f, "walnut");
            Fb(f, "LED under TV unit", 'E', 13.1f, 13.2f, 19.6f, 0.25f, 0.33f, F + 0.7f, F + 0.745f, "led_warm");
            var tvGlow = BakedLight(f, "TV unit glow", P(13.6f, 16.4f, F + 0.66f), LightType.Rectangle, 2.0f, 3); tvGlow.areaSize = new Vector2(0.3f, 6f) * FT; tvGlow.transform.rotation = Quaternion.Euler(90, 0, 0);
            Fb(f, "TV (50\")", 'E', 13.1f, 14.68f, 18.32f, 0.12f, 0.24f, F + 3.0f, F + 5.05f, "tv"); Fb(f, "TV LED halo", 'E', 13.1f, 14.8f, 18.2f, 0.075f, 0.11f, F + 3.1f, F + 4.95f, "led_warm");
            Model(f, "brass_vase_01", 13.75f, 19.35f, F + 1.72f, 0, 0.75f); Model(f, "ceramic_vase_01", 13.75f, 13.45f, F + 1.72f, 30, 0.9f);

            // ---------------- mother's room: cupboard wall around the door (photo 2 layout, photo 1 colours) ----------------
            const float cf = 18.1f, cd = 1.87f;
            Fb(f, "Wardrobe plinth", 'N', cf, 2.8f, 9.4f, -cd, -0.08f, F, F + 0.32f, "oak", true);
            Shutters(f, "Mother wardrobe", 'N', cf, cd, 2.8f, 7.4f, F + 0.32f, F + 7.3f, 4, "white_gloss", "carcass", "handle_gold", Grip.Tall);
            Shutters(f, "Mother loft", 'N', cf, cd, 2.8f, 12.68f, F + 7.38f, F + 9.42f, 8, "oak", "oak", "handle_gold", Grip.Low);
            Drawers(f, "Dresser drawers", 'N', cf, cd, 7.42f, 9.35f, F + 0.32f, F + 2.3f, 1, 2, "oak", "oak", "handle_gold");
            Fb(f, "Dresser top", 'N', cf, 7.42f, 9.35f, -cd, 0.08f, F + 2.3f, F + 2.38f, "oak");
            Fb(f, "Dresser back", 'N', cf, 7.42f, 9.35f, -cd, -cd + 0.06f, F + 2.38f, F + 7.38f, "oak"); Fb(f, "Dresser side", 'N', cf, 9.35f, 9.45f, -cd, 0, F + 0.32f, F + 7.38f, "oak", true);
            LedMirror(f, 'N', cf + cd - 0.06f, 7.75f, 9.02f, F + 2.95f, F + 6.9f);
            BakedLight(f, "Mirror light", P(8.4f, 19.3f, F + 5), LightType.Point, 0.5f, 4); Down(f, 8.4f, 18.8f, F + 7.38f, 0.5f); Down(f, 11, 18.8f, F + 7.38f, 0.5f);
            BedF(f, "Mother bed", 10.9f, "fab_sage", "fab_mustard", "fab_sofa"); Nightstand(f, 2.8f, 16.15f);
            Blind(f, 'E', 2.75f, 11.05f, 13.8f, F + 7.05f, F + 4.9f);
            Fb(f, "Headboard wall", 'E', 2.75f, 10.02f, 18.08f, 0, 0.02f, F + 0.33f, F + 2.98f, "wall_green");

            // ---------------- master bedroom: window seat between wardrobes (photo 3) ----------------
            const float mf = 33.25f, md = 1.97f;
            Fb(f, "Wardrobe plinth", 'N', mf, 2.8f, 12.68f, -md, -0.08f, F, F + 0.28f, "greige_gloss", true);
            Shutters(f, "Master wardrobe L", 'N', mf, md, 2.8f, 5.75f, F + 0.28f, F + 7.3f, 2, "greige_gloss", "carcass", "handle_black", Grip.Tall);
            Shutters(f, "Master wardrobe R", 'N', mf, md, 9.73f, 12.68f, F + 0.28f, F + 7.3f, 2, "greige_gloss", "carcass", "handle_black", Grip.Tall);
            Shutters(f, "Master loft", 'N', mf, md, 2.8f, 12.68f, F + 7.35f, F + 9.42f, 8, "greige_gloss", "carcass", "handle_black", Grip.Low);
            Drawers(f, "Window seat drawers", 'N', mf, md, 5.85f, 9.63f, F + 0.28f, F + 1.4f, 3, 1, "white_gloss", "white_gloss", "handle_black");
            foreach (var x in new[] { 5.75f, 9.63f }) Fb(f, "Window seat side", 'N', mf, x, x + 0.1f, -md, 0.04f, F + 0.28f, F + 7.35f, "white_gloss");
            RB(f, "Window seat cushion", 5.88f, 33.22f, 9.6f, 35.15f, F + 1.4f, F + 1.75f, 0.1f, "fab_grey", true);
            foreach (var s in new[] { -1f, 1f }) { var c = RB(f, "Seat pillow", 7.74f + s * 1.5f - 0.18f, 33.8f, 7.74f + s * 1.5f + 0.18f, 35.0f, F + 1.75f, F + 2.9f, 0.16f, "fab_grey"); c.transform.rotation = Quaternion.Euler(0, 0, s * -16); }
            Blind(f, 'N', 35.25f, 6.2f, 9.3f, F + 7.0f, F + 5.2f); Down(f, 6.8f, 34.2f, F + 7.35f, 0.5f); Down(f, 8.7f, 34.2f, F + 7.35f, 0.5f);
            BedF(f, "Master bed", 26.4f, "fab_white", "fab_grey", "fab_navy"); Nightstand(f, 2.8f, 25.1f); Nightstand(f, 2.8f, 31.6f);
            Blind(f, 'E', 2.75f, 25.95f, 29.45f, F + 7.05f, F + 4.9f);
            Fb(f, "Headboard wall", 'E', 2.75f, 24.77f, 33.2f, 0, 0.02f, F + 0.33f, F + 2.98f, "wall_warm");

            // ---------------- kitchen: base units, black granite, marble dado, lofts, chimney ----------------
            Fb(f, "Kitchen plinth", 'W', 21.6f, 27.8f, 35.22f, -1.87f, -0.1f, F, F + 0.3f, "steel_dark", true);
            Shutters(f, "Kitchen base", 'W', 21.6f, 1.87f, 30.2f, 35.22f, F + 0.3f, F + 2.6f, 3, "oak", "carcass", "handle_black", Grip.High);
            Drawers(f, "Kitchen drawers", 'W', 21.6f, 1.87f, 27.8f, 30.2f, F + 0.3f, F + 2.6f, 1, 3, "oak", "carcass", "handle_black");
            Box(f, "Kitchen granite top", 21.45f, 27.79f, 23.48f, 35.23f, F + 2.6f, F + 2.73f, "granite_black");
            Box(f, "Kitchen dado", 23.45f, 27.78f, 23.5f, 35.24f, F + 2.73f, F + 3.5f, "tile_dado", false); Box(f, "Kitchen dado", 23.45f, 32.4f, 23.5f, 35.24f, F + 3.5f, F + 7.3f, "tile_dado", false); Box(f, "Kitchen dado", 23.45f, 27.78f, 23.5f, 28.35f, F + 3.5f, F + 7.3f, "tile_dado", false);
            Shutters(f, "Kitchen loft", 'W', 22.25f, 1.2f, 27.8f, 35.22f, F + 7.3f, F + 9.9f, 6, "ivory_gloss", "carcass", "handle_black", Grip.Low);
            Box(f, "Sink", 21.85f, 28.3f, 23.1f, 30.1f, F + 2.70f, F + 2.745f, "chrome", false); Box(f, "Sink bowl", 21.97f, 28.42f, 22.9f, 29.98f, F + 2.74f, F + 2.75f, "steel_dark", false);
            Cyl(f, "Tap", 23.0f, 29.2f, F + 3.2f, 0.045f, 0.95f, "chrome"); Box(f, "Tap spout", 22.45f, 29.16f, 23.0f, 29.24f, F + 3.62f, F + 3.7f, "chrome", false);
            Box(f, "Gas hob (cook faces east)", 21.8f, 32.6f, 23.1f, 34.8f, F + 2.73f, F + 2.79f, "hob_glass", false);
            foreach (var y in new[] { 33.15f, 34.25f }) { Cyl(f, "Burner", 22.5f, y, F + 2.82f, 0.28f, 0.07f, "steel_dark"); Cyl(f, "Burner cap", 22.5f, y, F + 2.87f, 0.13f, 0.06f, "chrome"); }
            Box(f, "Chimney hood", 21.95f, 32.6f, 23.45f, 34.8f, F + 5.3f, F + 5.55f, "steel", false); Box(f, "Chimney duct", 22.75f, 33.3f, 23.45f, 34.1f, F + 5.55f, F + 7.3f, "steel", false);
            Shutters(f, "Pantry", 'E', 18.2f, 1.17f, 27.82f, 35.2f, F + 0.3f, F + 7.25f, 5, "ivory_gloss", "carcass", "handle_black", Grip.Tall); Fb(f, "Pantry plinth", 'E', 18.2f, 27.82f, 35.2f, -1.17f, -0.08f, F, F + 0.3f, "steel_dark", true);
            Shutters(f, "Pantry loft", 'E', 18.2f, 1.17f, 27.82f, 35.2f, F + 7.3f, F + 9.9f, 5, "oak", "oak", "handle_black", Grip.Low);

            // ---------------- puja ----------------
            Shutters(f, "Puja cabinet", 'N', 33.9f, 1.3f, 13.15f, 16.58f, F + 0.15f, F + 2.4f, 2, "oak", "oak", "handle_gold", Grip.High);
            Fb(f, "Puja marble top", 'N', 33.9f, 13.12f, 16.6f, -1.33f, 0.1f, F + 2.4f, F + 2.5f, "marble_white");
            Fb(f, "Puja back panel", 'N', 35.25f, 13.12f, 16.6f, 0, 0.05f, F + 2.5f, F + 4.95f, "marble_white"); Fb(f, "Puja brass frame", 'N', 35.2f, 14.0f, 15.75f, 0, 0.05f, F + 2.6f, F + 4.75f, "brass"); Fb(f, "Puja glow", 'N', 35.15f, 14.1f, 15.65f, 0, 0.02f, F + 2.7f, F + 4.65f, "led_warm");
            for (float x = 14.13f; x < 15.6f; x += 0.17f) Fb(f, "Puja jali", 'N', 35.13f, x, x + 0.06f, 0, 0.05f, F + 2.7f, F + 4.65f, "walnut");
            Model(f, "brass_diya_lantern", 14.1f, 34.3f, F + 2.5f, 0, 1.4f); Model(f, "brass_diya_lantern", 15.6f, 34.3f, F + 2.5f, 0, 1.4f); Model(f, "brass_vase_01", 14.86f, 34.5f, F + 2.5f, 0, 0.45f);
            BakedLight(f, "Puja light", P(14.86f, 34, F + 4), LightType.Point, 0.6f, 4);

            // ---------------- toilet ----------------
            Prim(f, PrimitiveType.Cylinder, "WC bowl", 4.2f, 22.4f, F + 0.62f, 1.45f, 1.3f, 1.05f, "ceramic"); Prim(f, PrimitiveType.Cylinder, "WC rim", 4.25f, 22.4f, F + 1.22f, 1.65f, 0.16f, 1.2f, "ceramic", false);
            Prim(f, PrimitiveType.Cylinder, "WC seat", 4.25f, 22.4f, F + 1.35f, 1.68f, 0.08f, 1.22f, "white_gloss", false); RB(f, "WC cistern", 2.82f, 21.75f, 3.45f, 23.05f, F + 1.25f, F + 2.7f, 0.1f, "ceramic", true); RB(f, "WC foot", 2.82f, 22.05f, 3.9f, 22.75f, F - 0.05f, F + 1.25f, 0.08f, "ceramic");
            Shutters(f, "Vanity", 'N', 23.35f, 0.95f, 6.6f, 8.6f, F + 1.2f, F + 2.45f, 2, "oak", "oak", "handle_black", Grip.High); Box(f, "Vanity top", 6.55f, 23.25f, 8.65f, 24.33f, F + 2.45f, F + 2.55f, "granite_black", false);
            Box(f, "Basin bowl", 7.0f, 23.38f, 8.2f, 24.15f, F + 2.55f, F + 2.62f, "ceramic", false);
            RB(f, "Basin rim", 6.95f, 23.33f, 8.25f, 23.43f, F + 2.55f, F + 2.98f, 0.045f, "ceramic"); RB(f, "Basin rim", 6.95f, 24.1f, 8.25f, 24.2f, F + 2.55f, F + 2.98f, 0.045f, "ceramic"); RB(f, "Basin rim", 6.95f, 23.33f, 7.05f, 24.2f, F + 2.55f, F + 2.98f, 0.045f, "ceramic"); RB(f, "Basin rim", 8.15f, 23.33f, 8.25f, 24.2f, F + 2.55f, F + 2.98f, 0.045f, "ceramic");
            Cyl(f, "Basin waste", 7.6f, 23.76f, F + 2.63f, 0.07f, 0.02f, "chrome"); Box(f, "Tap spout", 7.57f, 23.85f, 7.63f, 24.24f, F + 3.38f, F + 3.43f, "chrome", false); Cyl(f, "Basin tap", 7.6f, 24.22f, F + 3.0f, 0.04f, 0.9f, "chrome"); LedMirror(f, 'N', 24.33f, 6.9f, 8.3f, F + 3.7f, F + 6.3f);
            foreach (var x in new[] { 3.3f, 5.25f }) Box(f, "Grab rail bracket", x, 24.2f, x + 0.08f, 24.34f, F + 2.6f, F + 2.68f, "chrome", false);
            Box(f, "Grab rail", 3.2f, 24.18f, 5.4f, 24.25f, F + 2.6f, F + 2.68f, "chrome", false); Cyl(f, "Rain shower", 5.7f, 20.95f, F + 6.7f, 0.33f, 0.05f, "chrome"); Box(f, "Shower arm", 5.67f, 20.42f, 5.73f, 20.95f, F + 6.72f, F + 6.78f, "chrome", false);
            Box(f, "Shower valve", 5.5f, 20.42f, 5.9f, 20.5f, F + 3.4f, F + 3.9f, "chrome", false);
        }

        static void LightsE(Transform roof, Transform lt)
        {
            FalseCeiling(roof, 13.1f, 10, 23.5f, 27.4f, 1.8f); FalseCeiling(roof, 2.75f, 10, 12.725f, 18.05f, 1.5f); FalseCeiling(roof, 2.75f, 24.75f, 12.725f, 33.2f, 1.5f);
            foreach (var r in new[] { new Vector4(2.75f, 18.05f, 12.725f, 20), new Vector4(2.75f, 33.2f, 12.725f, 35.25f) }) Box(roof, "Loft bulkhead", r.x, r.y, r.z, r.w, TOP - 0.58f, TOP - 0.04f, "gypsum", false);
            Panel(roof, "Kitchen lamp", 20, 29.6f, 1); Panel(roof, "Kitchen lamp", 20, 33.2f, 1); Panel(roof, "Puja lamp", 14.86f, 30.5f, 0.6f); Panel(roof, "Toilet lamp", 5.7f, 22.4f, 0.9f); Panel(roof, "Passage lamp", 11, 22.4f, 0.7f);
            Down(roof, 19.6f, 6.3f, TOP - 0.04f); Down(roof, 23, 6.3f, TOP - 0.04f);
            foreach (var q in new[] { new Vector2(18.3f, 18.7f), new Vector2(7.7f, 14), new Vector2(7.7f, 29) })
            {
                var fan = Model(lt, "ceiling_fan", q.x, q.y, TOP - 0.04f, 20, 0.85f, null, true); fan.AddComponent<Spin>().degreesPerSecond = 300;
            }
        }

        // straight round bar between two plan points
        static void Rod(Transform p, string name, Vector3 a, Vector3 b, float r, string mat)
        {
            Vector3 A = P(a.x, a.y, a.z), B = P(b.x, b.y, b.z);
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder); Object.DestroyImmediate(go.GetComponent<Collider>()); go.name = name; go.transform.SetParent(p, false);
            go.transform.position = (A + B) / 2; go.transform.up = (B - A).normalized; go.transform.localScale = new Vector3(r * 2 * FT, (B - A).magnitude / 2, r * 2 * FT); go.GetComponent<Renderer>().sharedMaterial = mats[mat];
        }

        static void WindowBox(Transform p, float face, float a, float b, float h1, float h2, string mat)
        {
            const float w = 0.28f, d = 0.45f;
            Fb(p, "Window box", 'E', face, a - w, b + w, 0, d, h2, h2 + w, mat); Fb(p, "Window box", 'E', face, a - w, b + w, 0, d, h1 - w, h1, mat);
            Fb(p, "Window box", 'E', face, a - w, a, 0, d, h1, h2, mat); Fb(p, "Window box", 'E', face, b, b + w, 0, d, h1, h2, mat);
        }

        // front elevation (east, seen from path F) + roof parapet, stair railing, gate and garden. Nothing here is RCC slab.
        static void ElevationE(Transform roof, float X1, float Y1, float X2, float Y2, float SX, Vector4? win2 = null)
        {
            var k = win2 ?? new Vector4(28.4f, 32.35f, 3.5f, 7);        // second front window: from, to, sill, head
            var e = Group("Elevation"); float F = PLINTH, R = TOP + SLAB, xs = X2 + 0.5f, yn = Y1 - 6;
            // parapet, 3 ft, with granite coping; steel rails on the east side
            void Para(float x1, float y1, float x2, float y2, float h) { Box(roof, "Parapet", x1, y1, x2, y2, R, R + h, "ext_paint"); Box(roof, "Parapet coping", x1 - 0.06f, y1 - 0.06f, x2 + 0.06f, y2 + 0.06f, R + h, R + h + 0.12f, "granite_grey", false); }
            Para(X1, Y2 - 0.38f, xs, Y2, 3); Para(X1, Y1, X1 + 0.38f, Y2 - 0.38f, 3); Para(X1 + 0.38f, Y1, SX, Y1 + 0.38f, 3); Para(SX, yn, xs, yn + 0.38f, 3); Para(SX, yn + 0.38f, SX + 0.38f, yn + 2.9f, 3);
            Para(xs - 0.38f, yn + 0.38f, xs, 16.0f, 3); Para(xs - 0.38f, 16.0f, xs, Y2 - 0.38f, 1.1f);
            for (int i = 0; i < 3; i++) Rod(roof, "Parapet rail", new Vector3(xs - 0.19f, 16, R + 1.75f + i * 0.6f), new Vector3(xs - 0.19f, Y2 - 0.38f, R + 1.75f + i * 0.6f), 0.05f, "steel_dark");
            for (float y = 19; y < Y2 - 1; y += 3.2f) Rod(roof, "Parapet rail post", new Vector3(xs - 0.19f, y, R + 1.1f), new Vector3(xs - 0.19f, y, R + 2.98f), 0.06f, "steel_dark");
            Box(roof, "Slab edge band E", xs, yn, xs + 0.05f, Y2, TOP - 0.02f, R + 0.02f, "accent", false); Box(roof, "Slab edge band N", SX, yn - 0.05f, xs + 0.05f, yn, TOP - 0.02f, R + 0.02f, "accent", false);
            // stone tower beside the main door, teak cladding on the other side
            Box(e, "Stone clad tower", X2, 14.75f, xs + 0.35f, 16.0f, 0, R + 4.0f, "clad_stone"); Box(e, "Tower cap", X2 - 0.05f, 14.68f, xs + 0.42f, 16.07f, R + 4.0f, R + 4.15f, "granite_grey", false);
            Fb(e, "Teak cladding", 'E', X2, Y1 + 0.02f, 10.93f, 0, 0.09f, F, TOP, "clad_wood"); Fb(e, "Teak cladding", 'E', X2, 10.93f, 14.75f, 0, 0.09f, F + 7.26f, TOP, "clad_wood");
            WindowBox(e, X2, 16.45f, 20.1f, F + 3, F + 7, "accent"); WindowBox(e, X2, k.x, k.y, F + k.z, F + k.w, "accent");
            Fb(e, "Teak panel between windows", 'E', X2, 20.38f, k.x - 0.28f, 0, 0.07f, F + 3.4f, F + 6.6f, "clad_wood");
            if (win2 != null) { Fb(e, "Teak panel below window", 'E', X2, k.x - 0.28f, k.y + 0.28f, 0, 0.07f, F + 3.4f, F + k.z - 0.28f, "clad_wood"); Fb(e, "Teak panel to the corner", 'E', X2, k.y + 0.28f, 35.4f, 0, 0.07f, F + 3.4f, F + 6.6f, "clad_wood"); }
            foreach (var h in new[] { F + 1.2f, F + 8.6f }) Fb(e, "Groove band", 'E', X2, 16.0f, Y2, 0, 0.05f, h, h + 0.22f, "accent");
            // light steel + glass canopy over the main door
            Box(roof, "Canopy glass", X2, 10.9f, 27.9f, 14.7f, F + 7.75f, F + 7.8f, "glass_clear", false);
            foreach (var y in new[] { 10.9f, 12.76f, 14.62f }) Box(roof, "Canopy steel", X2, y, 27.9f, y + 0.08f, F + 7.6f, F + 7.75f, "steel_dark", false);
            Box(roof, "Canopy steel", 27.82f, 10.9f, 27.9f, 14.7f, F + 7.6f, F + 7.75f, "steel_dark", false);
            foreach (var y in new[] { 10.94f, 14.66f }) Rod(roof, "Canopy tie", new Vector3(X2, y, TOP - 0.3f), new Vector3(27.4f, y, F + 7.75f), 0.03f, "steel_dark");
            // up-down wall lights
            foreach (var y in new[] { 21.2f, 27.3f, 34.2f }) { Cyl(e, "Wall light", X2 + 0.25f, y, F + 5.6f, 0.13f, 0.7f, "steel_dark"); Cyl(e, "Wall light glow", X2 + 0.25f, y, F + 5.6f, 0.11f, 0.72f, "led_warm"); }
            // stair railing
            void Rail(Vector3 a, Vector3 b, int posts)
            {
                foreach (var k in new[] { 1.5f, 2.2f, 2.9f }) Rod(e, "Stair rail", a + Vector3.forward * k, b + Vector3.forward * k, k > 2.5f ? 0.07f : 0.03f, "steel_dark");
                for (int i = 0; i < posts; i++) { var q = Vector3.Lerp(a, b, i / (posts - 1f)); Rod(e, "Stair post", q, q + Vector3.forward * 2.9f, 0.045f, "steel_dark"); }
            }
            float half = R / 2; Rail(new Vector3(SX - 0.4f, yn + 0.1f, 0.5f), new Vector3(5.05f, yn + 0.1f, half), 5); Rail(new Vector3(5.05f, yn + 0.1f, half), new Vector3(X1 + 0.1f, yn + 0.1f, half), 2); Rail(new Vector3(X1 + 0.1f, yn + 0.1f, half), new Vector3(X1 + 0.1f, Y1 - 0.1f, half), 3);
            Rail(new Vector3(5.05f, Y1 - 2.95f, half), new Vector3(SX, Y1 - 2.95f, R), 5);
            // gate, standing open
            foreach (var y in new[] { 1.32f, 5.48f })
            {
                for (float x = 29.75f; x <= 31.5f; x += 0.29f) Rod(e, "Gate bar", new Vector3(x, y, 0.25f), new Vector3(x, y, 4.4f), 0.035f, "steel_dark");
                foreach (var h in new[] { 0.3f, 1.7f, 4.35f }) Box(e, "Gate frame", 29.7f, y - 0.05f, 31.5f, y + 0.05f, h - 0.06f, h + 0.06f, "steel_dark", false);
            }
            foreach (var y in new[] { 0.7f, 6.1f }) { Box(e, "Pillar cap", 31.4f, y - 0.6f, 32.6f, y + 0.6f, 5, 5.15f, "granite_grey", false); Prim(e, PrimitiveType.Sphere, "Pillar lamp", 32, y, 5.42f, 0.6f, 0.6f, 0.6f, "ceramic", false); Box(e, "Pillar cladding", 32.5f, y - 0.5f, 32.55f, y + 0.5f, 0, 5, "clad_stone", false); }
            // garden
            Model(e, "pachira_aquatica_01", 29, 19.5f, 2.6f, 30, 0.9f, "_b");      // stands in for the tulsi
            Model(e, "pachira_aquatica_01", 28.6f, 33.4f, 0, 0, 2.1f, "_d"); Model(e, "pachira_aquatica_01", 29.6f, 17.6f, 0, 80, 1.1f, "_c"); Model(e, "pachira_aquatica_01", 29.7f, 27.8f, 0, 200, 1.3f, "_c"); Model(e, "pachira_aquatica_01", 1.0f, 1.6f, 0, 140, 1.2f, "_d");
            foreach (var q in new[] { new Vector2(27.2f, 14.0f), new Vector2(17.78f, 8.8f) }) { RB(e, "Planter", q.x - 0.36f, q.y - 0.36f, q.x + 0.36f, q.y + 0.36f, 1.5f, 2.7f, 0.06f, "planter", true); Box(e, "Planter soil", q.x - 0.31f, q.y - 0.31f, q.x + 0.31f, q.y + 0.31f, 2.6f, 2.71f, "soil", false); Model(e, "pachira_aquatica_01", q.x, q.y, 2.7f, 60, 0.75f, "_a"); }
        }
    }
}
