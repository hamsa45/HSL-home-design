// Dimension lines, room-size labels and the dimensioned floor plan picture.
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace IndirammaHouse
{
    public static partial class HouseBuilder
    {
        // ======================================================================= dimension helpers (any layout can use them)
        static string FtIn(float ft)
        {
            int inches = Mathf.RoundToInt(ft * 12);
            return $"{inches / 12}'{inches % 12}\"";
        }

        // name + clear size (wall face to wall face) and two dimension lines for one room
        static void RoomDims(Transform p, string name, float x1, float y1, float x2, float y2, float scale)
        {
            DimH(p, x1, x2, y1 + 0.35f, scale * 0.8f);
            DimV(p, x1 + 0.35f, y1, y2, scale * 0.8f);
            Label(p, $"{name}\n{FtIn(x2 - x1)} x {FtIn(y2 - y1)}\n{Mathf.RoundToInt((x2 - x1) * (y2 - y1))} sq ft", (x1 + x2) / 2 + 0.3f, (y1 + y2) / 2, scale, WALL_H);
        }

        static void DimH(Transform p, float x1, float x2, float y, float scale)
        {
            DimLine(p, x1, y - 0.03f, x2, y + 0.03f);
            DimLine(p, x1, y - 0.25f, x1 + 0.06f, y + 0.25f); DimLine(p, x2 - 0.06f, y - 0.25f, x2, y + 0.25f);
            DimText(p, FtIn(x2 - x1), (x1 + x2) / 2, y + 0.3f * scale + 0.1f, scale, 0);
        }

        static void DimV(Transform p, float x, float y1, float y2, float scale)
        {
            DimLine(p, x - 0.03f, y1, x + 0.03f, y2);
            DimLine(p, x - 0.25f, y1, x + 0.25f, y1 + 0.06f); DimLine(p, x - 0.25f, y2 - 0.06f, x + 0.25f, y2);
            DimText(p, FtIn(y2 - y1), x + 0.3f * scale + 0.1f, (y1 + y2) / 2, scale, -90);
        }

        static void DimLine(Transform p, float x1, float y1, float x2, float y2)
            => Box(p, "Dimension line", x1, y1, x2, y2, TOP + 0.1f, TOP + 0.14f, "dim", false).GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;

        static void DimText(Transform p, string text, float x, float y, float scale, float yaw)
        {
            Label(p, text, x, y, scale, WALL_H + 0.2f, yaw);
            p.GetChild(p.childCount - 1).GetComponent<TextMesh>().color = new Color(0.75f, 0.09f, 0.09f);
        }

        // square, close-up, shadow-free plan with all dimensions
        static void RenderDimensionPlan(string path, float halfSize = 17f, float centreY = 20.5f)
        {
            var director = Object.FindFirstObjectByType<CameraDirector>();
            var house = director.transform.parent;
            var sun = RenderSettings.sun; var tree = house.Find("Site/Neem canopy").gameObject; var fans = house.Find("Lights & fans").gameObject;
            float intensity = sun.intensity; var shadows = sun.shadows;
            sun.shadows = LightShadows.None; sun.intensity = 0.35f; tree.SetActive(false); fans.SetActive(false);
            director.roof.SetActive(false); director.labels.SetActive(true);
            var cam = NewCamera(house, "_dimension_plan_cam", 60);
            cam.orthographic = true; cam.orthographicSize = halfSize * FT;
            cam.transform.position = P(15.8f, centreY, 60); cam.transform.rotation = Quaternion.Euler(90, 0, 0);
            const int R = 1800;
            var rt = new RenderTexture(R, R, 24) { antiAliasing = 8 };
            cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(R, R, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, R, R), 0, 0); tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            cam.targetTexture = null; RenderTexture.active = null;
            Object.DestroyImmediate(rt); Object.DestroyImmediate(tex); Object.DestroyImmediate(cam.gameObject);
            sun.shadows = shadows; sun.intensity = intensity; tree.SetActive(true); fans.SetActive(true);
            director.roof.SetActive(true); director.labels.SetActive(false);
        }
    }
}
