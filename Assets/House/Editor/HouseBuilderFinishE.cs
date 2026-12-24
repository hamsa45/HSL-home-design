// Design-1 (scene E) finishes, and what both designs share (hall, beds, front of the house): materials, cupboards, furniture, false ceilings, lights and the front (east) elevation.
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
            W("fl_toilet", "Concrete031", 4, 0.35f, "#C7B6A3", 0.9f, false, 0.35f, 2, 1, "#A39382", 2.75f, 20.375f);       // bathroom of Design-1: warm greige stone look, anti-skid
            W("tile_wall", "Concrete031", 5, 0.5f, "#DDCDBB", 0.5f, false, 0.45f, 2, 2, "#B9A996", 2.75f, 20.375f);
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
            Plain("bottle_green", "#3F7D5A", 0.8f); Plain("bottle_blue", "#2E6C9E", 0.8f); Plain("bottle_cream", "#EFE3C8", 0.7f); Plain("soap_pink", "#E6A9A4", 0.6f); Plain("bucket_blue", "#2B66A8", 0.55f);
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

        // two framed pictures on the wall above a bed (there is no window there)
        static void Pictures(Transform f, float mid, string a, string b)
        {
            foreach (var s in new[] { -1f, 1f })
            {
                Fb(f, "Picture frame", 'E', 2.75f, mid + s * 0.95f - 0.75f, mid + s * 0.95f + 0.75f, 0, 0.08f, PLINTH + 4.2f, PLINTH + 6.3f, "walnut"); Fb(f, "Picture mount", 'E', 2.75f, mid + s * 0.95f - 0.67f, mid + s * 0.95f + 0.67f, 0.08f, 0.09f, PLINTH + 4.28f, PLINTH + 6.22f, "white_gloss");
                Fb(f, "Picture", 'E', 2.75f, mid + s * 0.95f - 0.42f, mid + s * 0.95f + 0.42f, 0.09f, 0.1f, PLINTH + 4.6f, PLINTH + 5.9f, s < 0 ? a : b);
            }
        }

        // the hall of Design-1 and Design-2: sofa on the east wall, TV on the west wall, one window beside the north door.
        // TV: Samsung 55" = 123.0 x 70.7 x 6.0 cm without its feet. Nothing bright is opposite it: CheckTv() proves it for every seat.
        const string TV = "TV (55\")"; const float HALL_W = 13.7875f, TV_MID = 16.5f, TV_W = 4.037f, TV_H = 2.32f, TV_LOW = 2.86f, TV_FACE = HALL_W + 0.32f, SOFA_N = 14.95f, SOFA_S = SOFA_N + 5.7f;
        static void HallSet(Transform f)
        {
            const float F = PLINTH, HW = HALL_W, tf = HW + 1.25f, S = SOFA_N, m = S + 2.85f;
            SofaSet(f);
            RB(f, "Rug", 17.3f, S - 0.1f, 21.2f, SOFA_S + 0.1f, F, F + 0.045f, 0.02f, "rug"); Model(f, "modern_coffee_table_01", 19.1f, m, F + 0.045f, 90, 1, null, false, true);
            Model(f, "ceramic_vase_01", 19.1f, m - 0.75f, F + 1.32f, 0, 0.7f); Model(f, "potted_plant_04", 19.1f, m + 0.65f, F + 1.32f);
            Curtains(f, true, 10.17f, 14.4f, 17.4f, F + 0.08f, F + 8.0f, "fab_curtain", 0.8f);
            // TV wall: white marble in the middle, walnut flutes on both sides, floating unit with light under it
            Fb(f, "TV marble panel", 'E', HW, 14.0f, 19.0f, 0, 0.07f, F + 0.35f, F + 9.4f, "marble_white");
            foreach (var s in new[] { 12.6f, 19.0f })
            {
                float len = s < 15 ? 1.4f : 1.2f; Fb(f, "Flute backing", 'E', HW, s, s + len, 0, 0.04f, F + 0.35f, F + 9.4f, "steel_dark");
                for (float y = s + 0.03f; y < s + len - 0.05f; y += 0.17f) Fb(f, "Walnut flute", 'E', HW, y, y + 0.115f, 0.04f, 0.13f, F + 0.35f, F + 9.4f, "walnut");
            }
            Drawers(f, "TV unit", 'E', tf, 1.2f, 13.0f, 19.8f, F + 0.75f, F + 1.65f, 4, 1, "white_gloss", "walnut", "handle_black"); Fb(f, "TV unit top", 'E', tf, 12.97f, 19.83f, -1.25f, 0.09f, F + 1.65f, F + 1.72f, "walnut");
            Fb(f, "LED under TV unit", 'E', HW, 13.2f, 19.6f, 0.25f, 0.33f, F + 0.7f, F + 0.745f, "led_warm");
            var glow = BakedLight(f, "TV unit glow", P(HW + 0.5f, 16.4f, F + 0.66f), LightType.Rectangle, 2.0f, 3); glow.areaSize = new Vector2(0.3f, 6f) * FT; glow.transform.rotation = Quaternion.Euler(90, 0, 0);
            Fb(f, TV, 'E', HW, TV_MID - TV_W / 2, TV_MID + TV_W / 2, TV_FACE - HW - 0.197f, TV_FACE - HW, F + TV_LOW, F + TV_LOW + TV_H, "tv"); Fb(f, "TV LED halo", 'E', HW, TV_MID - TV_W / 2 + 0.12f, TV_MID + TV_W / 2 - 0.12f, 0.075f, 0.11f, F + TV_LOW + 0.1f, F + TV_LOW + TV_H - 0.1f, "led_warm");
            Model(f, "brass_vase_01", HW + 0.65f, 19.35f, F + 1.72f, 0, 0.75f); Model(f, "ceramic_vase_01", HW + 0.65f, 13.45f, F + 1.72f, 30, 0.9f);
            // fridge beside the way into the kitchen
            Fb(f, "Fridge", 'W', 21.4f, 25.15f, 27.3f, -2.08f, 0, F + 0.08f, F + 5.9f, "steel", true); Fb(f, "Fridge gap", 'W', 21.4f, 25.17f, 27.28f, 0, 0.004f, F + 4.05f, F + 4.09f, "steel_dark");
            Fb(f, "Fridge handle", 'W', 21.4f, 25.36f, 25.42f, 0.03f, 0.1f, F + 2.6f, F + 3.9f, "handle_black"); Fb(f, "Fridge handle", 'W', 21.4f, 25.36f, 25.42f, 0.03f, 0.1f, F + 4.25f, F + 5.0f, "handle_black");
        }

        // the sofa at the east wall with three pictures above it
        static void SofaSet(Transform f)
        {
            const float F = PLINTH, S = SOFA_N, m = S + 2.85f;
            RB(f, "Sofa base", 20.75f, S, 23.15f, SOFA_S, F + 0.3f, F + 0.95f, 0.08f, "fab_sofa", true);
            foreach (var x in new[] { 20.95f, 22.85f }) foreach (var y in new[] { S + 0.2f, S + 5.4f }) Cyl(f, "Sofa leg", x, y, F + 0.15f, 0.05f, 0.3f, "handle_black");
            RB(f, "Sofa back", 22.55f, S, 23.15f, SOFA_S, F + 0.9f, F + 2.55f, 0.18f, "fab_sofa", true);
            RB(f, "Sofa arm N", 20.75f, S, 23.15f, S + 0.55f, F + 0.4f, F + 2.0f, 0.16f, "fab_sofa", true); RB(f, "Sofa arm S", 20.75f, S + 5.15f, 23.15f, SOFA_S, F + 0.4f, F + 2.0f, 0.16f, "fab_sofa", true);
            for (int i = 0; i < 3; i++)
            {
                float a = S + 0.57f + i * 1.525f; RB(f, "Sofa seat cushion", 20.72f, a, 22.6f, a + 1.5f, F + 0.93f, F + 1.5f, 0.15f, "fab_sofa", i == 1);
                RB(f, "Sofa back cushion", 22.15f, a + 0.03f, 22.65f, a + 1.47f, F + 1.45f, F + 2.75f, 0.2f, "fab_sofa").transform.rotation = Quaternion.Euler(0, 0, -9);
            }
            RB(f, "Cushion", 21.8f, S + 0.7f, 22.15f, S + 1.9f, F + 1.5f, F + 2.65f, 0.16f, "fab_mustard").transform.rotation = Quaternion.Euler(0, 12, -18); RB(f, "Cushion", 21.8f, S + 3.8f, 22.15f, S + 5.0f, F + 1.5f, F + 2.65f, 0.16f, "fab_navy").transform.rotation = Quaternion.Euler(0, -12, -18);
            // three pictures above the sofa: cloth, not glass, so the TV has nothing shiny opposite it
            for (int i = 0; i < 3; i++) { float y = m + (i - 1) * 1.75f; Fb(f, "Wall picture frame", 'W', 23.5f, y - 0.7f, y + 0.7f, 0, 0.08f, F + 4.4f, F + 6.4f, "walnut"); Fb(f, "Wall picture mount", 'W', 23.5f, y - 0.62f, y + 0.62f, 0.08f, 0.09f, F + 4.48f, F + 6.32f, "fab_white"); Fb(f, "Wall picture", 'W', 23.5f, y - 0.38f, y + 0.38f, 0.09f, 0.1f, F + 4.8f, F + 6.0f, new[] { "fab_mustard", "fab_navy", "fab_sage" }[i]); }
        }

        // the kitchen of Design-1 and Design-2: one straight platform under the east window (the cook faces east), store cupboard opposite; end = where the store cupboard stops in the south
        static void KitchenSet(Transform f, float end)
        {
            const float F = PLINTH; int n = Mathf.RoundToInt((end - 27.82f) / 1.48f);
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
            Shutters(f, "Pantry", 'E', 18.45f, 0.77f, 27.82f, end, F + 0.3f, F + 7.25f, n, "ivory_gloss", "carcass", "handle_black", Grip.Tall); Fb(f, "Pantry plinth", 'E', 18.45f, 27.82f, end, -0.77f, -0.08f, F, F + 0.3f, "steel_dark", true);
            Shutters(f, "Pantry loft", 'E', 18.45f, 0.77f, 27.82f, end, F + 7.3f, F + 9.9f, n, "oak", "oak", "handle_black", Grip.Low);
        }

        // Does any window show up in the TV? For every seat of the sofa the picture of each window in the screen is worked out like in a mirror.
        // wall, mid: where the TV hangs; sofa: north end of the sofa; eye: where the eyes are when sitting; south: end of the hall
        static void CheckTv(float wall = HALL_W, float mid = TV_MID, float sofa = SOFA_N, float eye = 22, float south = 25)
        {
            int bad = 0, windows = 0; float y1 = mid - TV_W / 2, y2 = mid + TV_W / 2, face = wall + 0.32f;
            foreach (var r in GameObject.Find("IndirammaHouse/Walls").GetComponentsInChildren<Renderer>()) if (r.name.EndsWith(" glass"))
                {
                    var b = r.bounds; float wx = b.center.x / FT, wy = -b.center.z / FT; if (wx < wall || wy > south) continue; windows++; bool seen = false;
                    foreach (var x in new[] { b.min.x / FT, b.max.x / FT }) foreach (var y in new[] { -b.max.z / FT, -b.min.z / FT }) for (float s = sofa + 0.6f; s <= sofa + 5.2f; s += 0.2f) { float k = (eye - face) / (eye - (2 * face - x)), at = Mathf.Lerp(s, y, k); seen |= at > y1 && at < y2; }
                    if (seen) { bad++; Debug.LogWarning($"[REACH] BLOCKED window at {wx:0.0}, {wy:0.0} is reflected in the TV"); }
                }
            if (bad == 0) Debug.Log($"[REACH] ok TV: {windows} hall window, not reflected in the screen from any seat");
        }

        // sizes come from HouseBuilderE: xM, yC, yM, xT, yK, xK wall centre-lines
        static void FurnishE(Transform w, Transform f)
        {
            float F = PLINTH;
            // ---------------- joinery trims, skirting, toilet and kitchen tiles ----------------
            const float o = 0.375f, t = 0.1875f, BW = 13.4125f;       // BW = bedroom face of the wall between bedrooms and hall
            Architrave(w, false, 23.875f, 11.2f, 14.2f, o, stop: 1); Architrave(w, true, 9.625f, 18.15f, 21, o, stop: -1); Architrave(w, true, 35.625f, 18.66f, 21.25f, o, stop: 1);
            Architrave(w, true, 27.5875f, 14.29f, 16.79f, t, stop: -1); Architrave(w, true, 27.5875f, 18.66f, 21.25f, t); Architrave(w, true, 20.1875f, 10.77f, 13.27f, t, w: 0.14f, stop: 1); Architrave(w, true, 25.0625f, 10.77f, 13.27f, t, w: 0.14f, stop: -1);
            Architrave(w, false, 10.4375f, 20.55f, 22.9f, t, w: 0.17f, stop: 1);
            Skirt(w, 'E', HALL_W, 10, 20.375f); Skirt(w, 'E', HALL_W, 24.875f, 27.4f); Skirt(w, 'W', 23.5f, 10, 27.4f, 10.95f, 14.45f); Skirt(w, 'S', 10, HALL_W, 23.5f, 17.9f, 21.25f); Skirt(w, 'N', 27.4f, HALL_W, 23.5f, 14.04f, 17.04f, 18.41f, 21.5f);
            Skirt(w, 'E', 2.75f, 10, 18.1f); Skirt(w, 'S', 10, 2.75f, BW); Skirt(w, 'W', BW, 10, 18.1f);
            Skirt(w, 'E', 2.75f, 25.25f, 33.25f); Skirt(w, 'W', BW, 25.25f, 33.25f); Skirt(w, 'S', 25.25f, 2.75f, BW, 10.62f, 13.42f);

            HallSet(f);

            MotherSet(f, 0); MasterSet(f, 0);

            KitchenSet(f, 35.2f);

            // ---------------- puja ----------------
            const float px = 15.5375f;      // middle of the room
            Shutters(f, "Puja cabinet", 'N', 33.9f, 1.3f, px - 1.71f, px + 1.71f, F + 0.15f, F + 2.4f, 2, "oak", "oak", "handle_gold", Grip.High);
            Fb(f, "Puja marble top", 'N', 33.9f, px - 1.74f, px + 1.74f, -1.33f, 0.1f, F + 2.4f, F + 2.5f, "marble_white");
            Fb(f, "Puja back panel", 'N', 35.25f, px - 1.74f, px + 1.74f, 0, 0.05f, F + 2.5f, F + 4.95f, "marble_white"); Fb(f, "Puja brass frame", 'N', 35.2f, px - 0.87f, px + 0.87f, 0, 0.05f, F + 2.6f, F + 4.75f, "brass"); Fb(f, "Puja glow", 'N', 35.15f, px - 0.77f, px + 0.77f, 0, 0.02f, F + 2.7f, F + 4.65f, "led_warm");
            for (float x = px - 0.74f; x < px + 0.73f; x += 0.17f) Fb(f, "Puja jali", 'N', 35.13f, x, x + 0.06f, 0, 0.05f, F + 2.7f, F + 4.65f, "walnut");
            Model(f, "brass_diya_lantern", px - 0.75f, 34.3f, F + 2.5f, 0, 1.4f); Model(f, "brass_diya_lantern", px + 0.75f, 34.3f, F + 2.5f, 0, 1.4f); Model(f, "brass_vase_01", px, 34.5f, F + 2.5f, 0, 0.45f);
            BakedLight(f, "Puja light", P(px, 34, F + 4), LightType.Point, 0.6f, 4);

            BathE(w, f);
        }

        // both bedrooms of Design-1; cut = how much narrower the room is (Design-3)
        static void MotherSet(Transform f, float cut)
        {
            const float F = PLINTH;
            // ---------------- mother's room: cupboard wall around the door (photo 2 layout, photo 1 colours) ----------------
            const float cf = 18.1f, cd = 1.87f;
            Fb(f, "Wardrobe plinth", 'N', cf, 2.8f, 10.4f - cut, -cd, -0.08f, F, F + 0.32f, "oak", true);
            Shutters(f, "Mother wardrobe", 'N', cf, cd, 2.8f, 8.4f - cut, F + 0.32f, F + 7.3f, 4, "white_gloss", "carcass", "handle_gold", Grip.Tall);
            Shutters(f, "Mother loft", 'N', cf, cd, 2.8f, 13.37f - cut, F + 7.38f, F + 9.42f, 8, "oak", "oak", "handle_gold", Grip.Low);
            Drawers(f, "Dresser drawers", 'N', cf, cd, 8.42f - cut, 10.35f - cut, F + 0.32f, F + 2.3f, 1, 2, "oak", "oak", "handle_gold");
            Fb(f, "Dresser top", 'N', cf, 8.42f - cut, 10.35f - cut, -cd, 0.08f, F + 2.3f, F + 2.38f, "oak");
            Fb(f, "Dresser back", 'N', cf, 8.42f - cut, 10.35f - cut, -cd, -cd + 0.06f, F + 2.38f, F + 7.38f, "oak"); Fb(f, "Dresser side", 'N', cf, 10.35f - cut, 10.45f - cut, -cd, 0, F + 0.32f, F + 7.38f, "oak", true);
            LedMirror(f, 'N', cf + cd - 0.06f, 8.75f - cut, 10.02f - cut, F + 2.95f, F + 6.9f);
            BakedLight(f, "Mirror light", P(9.4f - cut, 19.3f, F + 5), LightType.Point, 0.5f, 4); Down(f, 9.4f - cut, 18.8f, F + 7.38f, 0.5f); Down(f, 12 - cut, 18.8f, F + 7.38f, 0.5f);
            // the bed stands at the north wall; the window is beside it, over the bedside table, not above the bed
            BedF(f, "Mother bed", 10.2f, "fab_sage", "fab_mustard", "fab_sofa"); Nightstand(f, 2.8f, 15.5f); Pictures(f, 12.7f, "fab_mustard", "fab_sage");
            Blind(f, 'E', 2.75f, 15.35f, 18.02f, F + 7.05f, F + 5.4f);
            Fb(f, "Headboard wall", 'E', 2.75f, 10.02f, 18.08f, 0, 0.02f, F + 0.33f, F + 2.98f, "wall_green");
        }
        static void MasterSet(Transform f, float cut)
        {
            const float F = PLINTH;
            // ---------------- master bedroom: window seat between wardrobes (photo 3) ----------------
            const float mf = 33.25f, md = 1.97f;
            Fb(f, "Wardrobe plinth", 'N', mf, 2.8f, 13.37f - cut, -md, -0.08f, F, F + 0.28f, "greige_gloss", true);
            Shutters(f, "Master wardrobe L", 'N', mf, md, 2.8f, 5.75f, F + 0.28f, F + 7.3f, 2, "greige_gloss", "carcass", "handle_black", Grip.Tall);
            Shutters(f, "Master wardrobe R", 'N', mf, md, 9.73f, 13.37f - cut, F + 0.28f, F + 7.3f, 3, "greige_gloss", "carcass", "handle_black", Grip.Tall);
            Shutters(f, "Master loft", 'N', mf, md, 2.8f, 13.37f - cut, F + 7.35f, F + 9.42f, 8, "greige_gloss", "carcass", "handle_black", Grip.Low);
            Drawers(f, "Window seat drawers", 'N', mf, md, 5.85f, 9.63f, F + 0.28f, F + 1.4f, 3, 1, "white_gloss", "white_gloss", "handle_black");
            foreach (var x in new[] { 5.75f, 9.63f }) Fb(f, "Window seat side", 'N', mf, x, x + 0.1f, -md, 0.04f, F + 0.28f, F + 7.35f, "white_gloss");
            RB(f, "Window seat cushion", 5.88f, 33.22f, 9.6f, 35.15f, F + 1.4f, F + 1.75f, 0.1f, "fab_grey", true);
            foreach (var s in new[] { -1f, 1f }) { var c = RB(f, "Seat pillow", 7.74f + s * 1.5f - 0.18f, 33.8f, 7.74f + s * 1.5f + 0.18f, 35.0f, F + 1.75f, F + 2.9f, 0.16f, "fab_grey"); c.transform.rotation = Quaternion.Euler(0, 0, s * -16); }
            Blind(f, 'N', 35.25f, 6.2f, 9.3f, F + 7.0f, F + 5.2f); Down(f, 6.8f, 34.2f, F + 7.35f, 0.5f); Down(f, 8.7f, 34.2f, F + 7.35f, 0.5f);
            BedF(f, "Master bed", 26.38f, "fab_white", "fab_grey", "fab_navy"); Nightstand(f, 2.8f, 25.26f); Nightstand(f, 2.8f, 31.55f); Pictures(f, 28.88f, "fab_navy", "fab_grey");
            Fb(f, "Headboard wall", 'E', 2.75f, 25.27f, 33.2f, 0, 0.02f, F + 0.33f, F + 2.98f, "wall_warm");
        }

        // Bathroom of Design-1, 7'6" x 4'6", after the reference pictures: shower 4'6" x 3'0" behind sliding glass under the window; WC and basin on one long wall; door at the other end.
        // Basin rim 33" high. WC middle 15" from the glass and 15" from the basin, 2'2" free in front of it.
        static void BathE(Transform w, Transform f)
        {
            const float F = PLINTH, n = 20.42f, s = 24.83f, W0 = 2.795f, e = 10.205f;     // tile faces north, south, west, east
            foreach (var y in new[] { 20.375f, s }) Box(w, "Bath tiles", 2.75f, y, 10.25f, y + 0.045f, F - 0.13f, F + 7, "tile_wall", false);
            void TW(float a, float b, float h1, float h2) => Box(w, "Bath tiles W", 2.75f, a, W0, b, h1, h2, "tile_wall", false); TW(n, s, F - 0.13f, F + 5.5f); TW(n, 21.4f, F + 5.5f, F + 7); TW(23.85f, s, F + 5.5f, F + 7);
            Box(w, "Bath tiles E", e, 23.07f, 10.25f, s, F - 0.13f, F + 7, "tile_wall", false);

            BathSet(f, 7.8f);
        }

        // shower, WC, basin and clothes hooks. Written for Design-1; Design-3 turns the same set a quarter. hooks = where the hook board and the towel shelf end
        static void BathSet(Transform f, float hooks)
        {
            const float F = PLINTH, n = 20.42f, s = 24.83f, W0 = 2.795f, G = 5.82f, c = 7.13f, L = s - 0.45f, bx = 9.3f;     // tile faces north, south, west; glass; middle of the WC; front of the ledge; middle of the basin
            // ---------------- shower: rain shower, hand shower, tap with bucket, shelf, grab rail ----------------
            Box(f, "Shower arm", 4.27f, s - 1.35f, 4.33f, s, F + 6.72f, F + 6.78f, "chrome", false); Box(f, "Rain shower", 3.9f, s - 1.75f, 4.7f, s - 0.95f, F + 6.6f, F + 6.66f, "chrome", false); Cyl(f, "Shower joint", 4.3f, s - 1.35f, F + 6.69f, 0.05f, 0.1f, "chrome");
            Box(f, "Shower valve", 3.72f, s - 0.05f, 4.06f, s, F + 3.35f, F + 4.05f, "chrome", false); foreach (var h in new[] { F + 3.53f, F + 3.87f }) Rod(f, "Shower knob", new Vector3(3.89f, s - 0.2f, h), new Vector3(3.89f, s, h), 0.09f, "chrome");
            Rod(f, "Hand shower rail", new Vector3(4.95f, s - 0.12f, F + 3.6f), new Vector3(4.95f, s - 0.12f, F + 5.9f), 0.03f, "chrome"); foreach (var h in new[] { F + 3.7f, F + 5.8f }) Rod(f, "Rail holder", new Vector3(4.95f, s - 0.12f, h), new Vector3(4.95f, s, h), 0.035f, "chrome");
            Rod(f, "Hand shower", new Vector3(4.95f, s - 0.16f, F + 4.95f), new Vector3(4.95f, s - 0.5f, F + 5.55f), 0.05f, "chrome"); Rod(f, "Hand shower head", new Vector3(4.95f, s - 0.5f, F + 5.56f), new Vector3(4.95f, s - 0.58f, F + 5.49f), 0.15f, "chrome");
            var hose = new Vector3(4.95f, s - 0.17f, F + 4.93f); for (int i = 1; i <= 12; i++) { float u = i / 12f; var q = new Vector3(Mathf.Lerp(4.95f, 4.12f, u), s - 0.1f - 0.07f * (1 - u), F + Mathf.Lerp(4.93f, 3.45f, u) - 1.9f * Mathf.Sin(u * Mathf.PI) * (1 - 0.25f * u)); Rod(f, "Shower hose", hose, q, 0.022f, "chrome"); hose = q; }
            Rod(f, "Bucket tap", new Vector3(3.89f, s, F + 1.95f), new Vector3(3.89f, s - 0.55f, F + 1.95f), 0.05f, "chrome"); Cyl(f, "Bucket", 3.89f, s - 0.55f, F + 0.38f, 0.42f, 1.0f, "bucket_blue"); Cyl(f, "Bucket water", 3.89f, s - 0.55f, F + 0.885f, 0.37f, 0.01f, "glass_clear");
            Box(f, "Shampoo shelf", W0, 23.2f, W0 + 0.42f, 24.6f, F + 3.72f, F + 3.78f, "chrome", false); float k = 23.4f;
            foreach (var (mat, r, h) in new[] { ("white_gloss", 0.11f, 0.5f), ("white_gloss", 0.11f, 0.5f), ("bottle_green", 0.09f, 0.42f) }) { Cyl(f, "Shampoo", W0 + 0.21f, k, F + 3.78f + h / 2, r, h, mat); Cyl(f, "Shampoo pump", W0 + 0.21f, k, F + 3.85f + h, 0.03f, 0.14f, "handle_black"); Box(f, "Shampoo pump", W0 + 0.18f, k - 0.03f, W0 + 0.36f, k + 0.03f, F + 3.9f + h, F + 3.94f + h, "handle_black", false); k += 0.3f; }
            RB(f, "Soap", W0 + 0.08f, 24.2f, W0 + 0.34f, 24.5f, F + 3.78f, F + 3.88f, 0.04f, "soap_pink");
            Box(f, "Grab rail", W0 + 0.13f, 20.8f, W0 + 0.19f, 22.6f, F + 2.7f, F + 2.77f, "chrome", false); foreach (var y in new[] { 20.85f, 22.48f }) Box(f, "Grab rail bracket", W0, y, W0 + 0.18f, y + 0.07f, F + 2.7f, F + 2.77f, "chrome", false);
            Box(f, "Floor drain", 3.1f, 23.95f, 3.5f, 24.35f, F - 0.12f, F - 0.11f, "steel", false);
            // sliding glass: one half fixed beside the WC, the other pushed behind it, so the way in stays open (2'0")
            Box(f, "Shower kerb", G - 0.08f, n, G + 0.08f, s, F - 0.12f, F - 0.02f, "marble_white", false);
            Box(f, "Shower glass", G - 0.05f, 22.6f, G - 0.02f, s, F - 0.02f, F + 6.5f, "glass_clear"); Box(f, "Shower glass door", G + 0.02f, 22.45f, G + 0.05f, 24.55f, F, F + 6.45f, "glass_clear");
            Box(f, "Glass rail", G - 0.07f, n, G + 0.07f, s, F + 6.5f, F + 6.62f, "chrome", false); Box(f, "Glass channel", G - 0.06f, 22.45f, G + 0.06f, s, F - 0.02f, F + 0.02f, "chrome", false);
            foreach (var y in new[] { 22.44f, 24.53f }) Box(f, "Glass edge", G + 0.01f, y, G + 0.06f, y + 0.04f, F, F + 6.5f, "chrome", false); Box(f, "Glass post", G - 0.05f, n, G + 0.05f, n + 0.06f, F - 0.02f, F + 6.5f, "chrome", false);
            foreach (var h in new[] { F + 3.05f, F + 3.85f }) Box(f, "Glass handle", G + 0.05f, 22.62f, G + 0.17f, 22.67f, h, h + 0.05f, "chrome", false); Box(f, "Glass handle", G + 0.14f, 22.62f, G + 0.18f, 22.67f, F + 3.05f, F + 3.9f, "chrome", false);

            // ---------------- WC on the wall, water tank hidden in a half-high ledge ----------------
            Box(f, "WC ledge", G + 0.09f, L, 8.42f, s, F - 0.06f, F + 3.5f, "tile_wall"); Box(f, "WC ledge top", G + 0.07f, L - 0.04f, 8.45f, s, F + 3.5f, F + 3.57f, "marble_white", false);
            var wc = P(c, L, F); Loft(f, "WC bowl", wc, 0, "ceramic", true, new Ring(0.42f, 0.3f, 0, 0.95f, 0.05f, 0.28f), new Ring(0.55f, 0.42f, 0, 1.3f, 0.05f, 0.4f), new Ring(0.85f, 0.53f, 0, 1.6f, 0.05f, 0.5f), new Ring(1.15f, 0.58f, 0, 1.73f, 0.05f, 0.55f), new Ring(1.28f, 0.58f, 0, 1.74f, 0.05f, 0.55f));
            Loft(f, "WC seat", wc, 0, "white_gloss", false, new Ring(1.29f, 0.59f, 0.1f, 1.76f, 0.1f, 0.56f), new Ring(1.38f, 0.59f, 0.1f, 1.76f, 0.1f, 0.56f), new Ring(1.42f, 0.55f, 0.14f, 1.72f, 0.1f, 0.53f));
            Box(f, "Flush plate", c - 0.4f, L - 0.03f, c + 0.4f, L, F + 2.75f, F + 3.25f, "chrome", false); Box(f, "Flush button", c - 0.35f, L - 0.045f, c - 0.02f, L - 0.03f, F + 2.8f, F + 3.2f, "steel", false); Box(f, "Flush button", c + 0.02f, L - 0.045f, c + 0.35f, L - 0.03f, F + 2.8f, F + 3.2f, "steel", false);
            Rod(f, "Health faucet", new Vector3(c + 0.95f, L - 0.12f, F + 1.75f), new Vector3(c + 0.95f, L - 0.12f, F + 2.15f), 0.05f, "chrome"); Box(f, "Health faucet holder", c + 0.88f, L - 0.13f, c + 1.02f, L, F + 1.85f, F + 1.93f, "chrome", false);
            Model(f, "potted_plant_04", 6.45f, s - 0.22f, F + 3.57f); Model(f, "potted_plant_04", 7.95f, s - 0.22f, F + 3.57f, 120, 0.8f);

            // ---------------- wall basin, rim 33" above the floor, rounded mirror with light ----------------
            var wb = P(bx, s, F); Loft(f, "Basin", wb, 0, "ceramic", true, new Ring(2.3f, 0.55f, 0, 0.9f, 0.04f, 0.14f), new Ring(2.42f, 0.8f, 0, 1.3f, 0.04f, 0.14f), new Ring(2.75f, 0.84f, 0, 1.4f, 0.04f, 0.14f), new Ring(2.75f, 0.74f, 0.36f, 1.3f, 0.1f, 0.12f), new Ring(2.5f, 0.68f, 0.42f, 1.24f, 0.12f, 0.14f), new Ring(2.43f, 0.55f, 0.52f, 1.12f, 0.12f, 0.14f));
            Cyl(f, "Basin waste", bx, s - 0.82f, F + 2.44f, 0.07f, 0.02f, "chrome"); Cyl(f, "Bottle trap", bx, s - 0.4f, F + 1.95f, 0.1f, 0.4f, "chrome"); Rod(f, "Trap pipe", new Vector3(bx, s - 0.4f, F + 1.9f), new Vector3(bx, s, F + 1.9f), 0.05f, "chrome"); Cyl(f, "Trap pipe", bx, s - 0.4f, F + 2.22f, 0.05f, 0.2f, "chrome");
            Cyl(f, "Basin tap", bx, s - 0.2f, F + 3.0f, 0.055f, 0.5f, "chrome"); Box(f, "Tap spout", bx - 0.05f, s - 0.72f, bx + 0.05f, s - 0.18f, F + 3.17f, F + 3.23f, "chrome", false); Box(f, "Tap lever", bx - 0.03f, s - 0.32f, bx + 0.03f, s - 0.12f, F + 3.27f, F + 3.3f, "chrome", false);
            Cyl(f, "Hand soap", bx - 0.62f, s - 0.18f, F + 2.94f, 0.09f, 0.38f, "bottle_cream"); Cyl(f, "Brush cup", bx + 0.62f, s - 0.18f, F + 2.9f, 0.09f, 0.3f, "ceramic");
            Plate(f, "Mirror LED frame", P(bx, s, F + 6.35f), 0, 1.5f, 2.6f, 0.05f, 0.3f, "led_white"); Plate(f, "Mirror", P(bx, s, F + 6.27f), 0, 1.34f, 2.44f, 0.07f, 0.24f, "mirror_fin"); BakedLight(f, "Mirror light", P(bx, s - 0.8f, F + 5.2f), LightType.Point, 0.45f, 4);

            // ---------------- clothes: hooks and a shelf on the north wall, between the shower and the open door ----------------
            Fb(f, "Hook board", 'S', n, 6.05f, hooks - 0.05f, 0, 0.06f, F + 5.2f, F + 5.5f, "walnut"); for (int i = 0; i < 5; i++) Fb(f, "Clothes hook", 'S', n, 6.17f + i * (hooks - 6.4f) / 4, 6.22f + i * (hooks - 6.4f) / 4, 0.06f, 0.22f, F + 5.3f, F + 5.35f, "handle_gold");
            RB(f, "Hanging towel", 6.05f, n + 0.1f, 6.65f, n + 0.22f, F + 3.2f, F + 5.35f, 0.05f, "fab_white"); RB(f, "Hanging clothes", 7.0f, n + 0.1f, 7.55f, n + 0.22f, F + 3.6f, F + 5.35f, 0.05f, "fab_navy");
            Fb(f, "Towel shelf", 'S', n, 6.0f, hooks, 0, 0.75f, F + 6.4f, F + 6.47f, "walnut"); RB(f, "Towels", 6.1f, n + 0.06f, 6.85f, n + 0.68f, F + 6.47f, F + 6.85f, 0.07f, "fab_white"); RB(f, "Fresh clothes", 6.98f, n + 0.06f, hooks - 0.1f, n + 0.68f, F + 6.47f, F + 6.75f, 0.06f, "fab_mustard");
            Cyl(f, "Water heater", 9.2f, n + 0.6f, F + 8.6f, 0.55f, 1.9f, "white_gloss"); Cyl(f, "Water heater ring", 9.2f, n + 0.6f, F + 7.72f, 0.56f, 0.12f, "steel");
        }

        static void LightsE(Transform roof, Transform lt)
        {
            FalseCeiling(roof, HALL_W, 10, 23.5f, 27.4f, 1.8f); FalseCeiling(roof, 2.75f, 10, 13.4125f, 18.05f, 1.5f); FalseCeiling(roof, 2.75f, 25.25f, 13.4125f, 33.2f, 1.5f);
            foreach (var r in new[] { new Vector4(2.75f, 18.05f, 13.4125f, 20), new Vector4(2.75f, 33.2f, 13.4125f, 35.25f) }) Box(roof, "Loft bulkhead", r.x, r.y, r.z, r.w, TOP - 0.58f, TOP - 0.04f, "gypsum", false);
            Panel(roof, "Kitchen lamp", 20, 29.6f, 1); Panel(roof, "Kitchen lamp", 20, 33.2f, 1); Panel(roof, "Puja lamp", 15.54f, 30.5f, 0.6f); Panel(roof, "Bath lamp", 4.3f, 22.4f, 0.75f); Panel(roof, "Bath lamp", 7.9f, 22.2f, 0.8f); Panel(roof, "Passage lamp", 12, 22.6f, 0.7f);
            Down(roof, 19.6f, 6.3f, TOP - 0.04f); Down(roof, 23, 6.3f, TOP - 0.04f);
            foreach (var q in new[] { new Vector2(18.65f, 18.7f), new Vector2(8.0f, 14), new Vector2(8.0f, 29.2f) })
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

        static void Gate(Transform e)
        {
            // gate, standing open
            foreach (var y in new[] { 1.32f, 5.48f })
            {
                for (float x = 29.75f; x <= 31.5f; x += 0.29f) Rod(e, "Gate bar", new Vector3(x, y, 0.25f), new Vector3(x, y, 4.4f), 0.035f, "steel_dark");
                foreach (var h in new[] { 0.3f, 1.7f, 4.35f }) Box(e, "Gate frame", 29.7f, y - 0.05f, 31.5f, y + 0.05f, h - 0.06f, h + 0.06f, "steel_dark", false);
            }
            foreach (var y in new[] { 0.7f, 6.1f }) { Box(e, "Pillar cap", 31.4f, y - 0.6f, 32.6f, y + 0.6f, 5, 5.15f, "granite_grey", false); Prim(e, PrimitiveType.Sphere, "Pillar lamp", 32, y, 5.42f, 0.6f, 0.6f, 0.6f, "ceramic", false); Box(e, "Pillar cladding", 32.5f, y - 0.5f, 32.55f, y + 0.5f, 0, 5, "clad_stone", false); }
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
            var k = win2 ?? new Vector4(28.4f, 32.35f, 3.5f, 7);        // front window: from, to, sill, head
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
            WindowBox(e, X2, k.x, k.y, F + k.z, F + k.w, "accent");
            Fb(e, "Teak panel", 'E', X2, 16.0f, k.x - 0.28f, 0, 0.07f, F + 3.4f, F + 6.6f, "clad_wood");
            if (win2 != null) { Fb(e, "Teak panel below window", 'E', X2, k.x - 0.28f, k.y + 0.28f, 0, 0.07f, F + 3.4f, F + k.z - 0.28f, "clad_wood"); Fb(e, "Teak panel to the corner", 'E', X2, k.y + 0.28f, 35.4f, 0, 0.07f, F + 3.4f, F + 6.6f, "clad_wood"); }
            foreach (var h in new[] { F + 1.2f, F + 8.6f }) Fb(e, "Groove band", 'E', X2, 16.0f, Y2, 0, 0.05f, h, h + 0.22f, "accent");
            // light steel + glass canopy over the main door
            Box(roof, "Canopy glass", X2, 10.9f, 27.9f, 14.7f, F + 7.75f, F + 7.8f, "glass_clear", false);
            foreach (var y in new[] { 10.9f, 12.76f, 14.62f }) Box(roof, "Canopy steel", X2, y, 27.9f, y + 0.08f, F + 7.6f, F + 7.75f, "steel_dark", false);
            Box(roof, "Canopy steel", 27.82f, 10.9f, 27.9f, 14.7f, F + 7.6f, F + 7.75f, "steel_dark", false);
            foreach (var y in new[] { 10.94f, 14.66f }) Rod(roof, "Canopy tie", new Vector3(X2, y, TOP - 0.3f), new Vector3(27.4f, y, F + 7.75f), 0.03f, "steel_dark");
            // up-down wall lights
            foreach (var y in new[] { 21.2f, k.x - 1.1f, k.y + 1.85f }) { Cyl(e, "Wall light", X2 + 0.25f, y, F + 5.6f, 0.13f, 0.7f, "steel_dark"); Cyl(e, "Wall light glow", X2 + 0.25f, y, F + 5.6f, 0.11f, 0.72f, "led_warm"); }
            // stair railing
            void Rail(Vector3 a, Vector3 b, int posts)
            {
                foreach (var k in new[] { 1.5f, 2.2f, 2.9f }) Rod(e, "Stair rail", a + Vector3.forward * k, b + Vector3.forward * k, k > 2.5f ? 0.07f : 0.03f, "steel_dark");
                for (int i = 0; i < posts; i++) { var q = Vector3.Lerp(a, b, i / (posts - 1f)); Rod(e, "Stair post", q, q + Vector3.forward * 2.9f, 0.045f, "steel_dark"); }
            }
            float half = R / 2; Rail(new Vector3(SX - 0.4f, yn + 0.1f, 0.5f), new Vector3(5.05f, yn + 0.1f, half), 5); Rail(new Vector3(5.05f, yn + 0.1f, half), new Vector3(X1 + 0.1f, yn + 0.1f, half), 2); Rail(new Vector3(X1 + 0.1f, yn + 0.1f, half), new Vector3(X1 + 0.1f, Y1 - 0.1f, half), 3);
            Rail(new Vector3(5.05f, Y1 - 2.95f, half), new Vector3(SX, Y1 - 2.95f, R), 5);
            Gate(e);
            // garden
            Model(e, "pachira_aquatica_01", 29, 19.5f, 2.6f, 30, 0.9f, "_b");      // stands in for the tulsi
            Model(e, "pachira_aquatica_01", 28.6f, 33.4f, 0, 0, 2.1f, "_d"); Model(e, "pachira_aquatica_01", 29.6f, 17.6f, 0, 80, 1.1f, "_c"); Model(e, "pachira_aquatica_01", 29.7f, 27.8f, 0, 200, 1.3f, "_c"); Model(e, "pachira_aquatica_01", 1.0f, 1.6f, 0, 140, 1.2f, "_d");
            foreach (var q in new[] { new Vector2(27.2f, 14.0f), new Vector2(17.78f, 8.8f) }) { RB(e, "Planter", q.x - 0.36f, q.y - 0.36f, q.x + 0.36f, q.y + 0.36f, 1.5f, 2.7f, 0.06f, "planter", true); Box(e, "Planter soil", q.x - 0.31f, q.y - 0.31f, q.x + 0.31f, q.y + 0.31f, 2.6f, 2.71f, "soil", false); Model(e, "pachira_aquatica_01", q.x, q.y, 2.7f, 60, 0.75f, "_a"); }
        }
    }
}
