// Web app with both houses: menu Indiramma > Build web app. Writes WebApp/public, ready for Firebase Hosting (WebApp/firebase.json).
// Needs Web Build Support in Unity Hub. The start page is Assets/WebGLTemplates/Indiramma/index.html.
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace IndirammaHouse
{
    public static partial class HouseBuilder
    {
        const string WEB = "WebApp/public";

        [MenuItem("Indiramma/Build web app")]
        public static void BuildWeb()
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, BuildTarget.WebGL)) { Debug.LogError("[Indiramma] add Web Build Support in Unity Hub first: Installs > 6000.6.5f1 > Add modules"); return; }
            var platform = EditorUserBuildSettings.activeBuildTarget; WebSettings(); WebPictures(); AssetDatabase.SaveAssets();
            if (Directory.Exists(WEB + "/Build")) Directory.Delete(WEB + "/Build", true);      // file names change with their contents, so old ones would pile up
            bool logo = PlayerSettings.SplashScreen.show; PlayerSettings.SplashScreen.show = false;      // the start page already covers the loading; the phone app keeps its own setting
            var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = AppScenes(), target = BuildTarget.WebGL, targetGroup = BuildTargetGroup.WebGL, locationPathName = WEB });
            PlayerSettings.SplashScreen.show = logo; AssetDatabase.SaveAssets();
            float mb = Directory.Exists(WEB) ? Directory.GetFiles(WEB, "*", SearchOption.AllDirectories).Sum(f => new FileInfo(f).Length) / 1048576f : 0;
            Debug.Log($"[Indiramma] web build {r.summary.result}, {r.summary.totalErrors} errors, {mb:0.0} MB, {r.summary.totalTime.TotalMinutes:0.0} min");
            if (!Application.isBatchMode && EditorUserBuildSettings.activeBuildTarget != platform) EditorUserBuildSettings.SwitchActiveBuildTargetAsync(BuildPipeline.GetBuildTargetGroup(platform), platform);     // back to Android, or whatever was chosen
            if (Application.isBatchMode && r.summary.result != BuildResult.Succeeded) EditorApplication.Exit(2);
        }

        // smaller pictures, so the page opens quickly on mobile internet; the phone app and the editor keep the full ones
        static void WebPictures()
        {
            int n = 0; AssetDatabase.StartAssetEditing();
            try
            {
                foreach (var g in AssetDatabase.FindAssets("t:Texture", new[] { DIR }).Distinct())
                {
                    string p = AssetDatabase.GUIDToAssetPath(g), name = Path.GetFileNameWithoutExtension(p); if (!(AssetImporter.GetAtPath(p) is TextureImporter ti)) continue; bool sky = name.StartsWith("sky"), mirror = name.StartsWith("ReflectionProbe"); if (ti.textureShape != TextureImporterShape.Texture2D && !sky && !mirror) continue;
                    bool bumps = ti.textureType == TextureImporterType.NormalMap, dull = name.Contains("rough") || name.Contains("metal"), polished = name.StartsWith("Marble") || name.StartsWith("Granite") || name.StartsWith("Travertine");
                    // the eye sees colours sharply, bumps and shine hardly at all, so only the colours stay large
                    var (size, format) = p.Contains("/Resources/Telugu/") ? (2048, TextureImporterFormat.ASTC_5x5) : name.StartsWith("Lightmap") ? (2048, TextureImporterFormat.ASTC_6x6) : mirror ? (2048, TextureImporterFormat.ASTC_6x6) : sky ? (1024, TextureImporterFormat.Automatic)
                        : p.Contains("/Models/") ? (bumps || dull ? 256 : 512, bumps ? TextureImporterFormat.ASTC_5x5 : dull ? TextureImporterFormat.ASTC_8x8 : TextureImporterFormat.ASTC_6x6)
                        : (bumps || dull ? (polished ? 256 : 512) : 1024, bumps ? TextureImporterFormat.ASTC_5x5 : TextureImporterFormat.ASTC_8x8);
                    var s = ti.GetPlatformTextureSettings("WebGL"); if (s.overridden && s.maxTextureSize == size && s.format == format) continue;
                    s.overridden = true; s.maxTextureSize = size; s.format = format; ti.SetPlatformTextureSettings(s); ti.SaveAndReimport(); n++;
                }
            }
            finally { AssetDatabase.StopAssetEditing(); }
            Debug.Log($"[Indiramma] web pictures set: {n}");
        }

        static void WebSettings()
        {
            PlayerSettings.productName = PlayerSettings.companyName = HOUSE_NAME;
            PlayerSettings.WebGL.template = "PROJECT:Indiramma"; PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled; /* Firebase compresses by itself and ignores files that already are */ PlayerSettings.WebGL.decompressionFallback = false;
            PlayerSettings.WebGL.nameFilesAsHashes = true; PlayerSettings.WebGL.dataCaching = true; PlayerSettings.WebGL.powerPreference = WebGLPowerPreference.HighPerformance;
            PlayerSettings.SetIl2CppCodeGeneration(NamedBuildTarget.WebGL, Il2CppCodeGeneration.OptimizeSize);
            EditorUserBuildSettings.webGLBuildSubtarget = WebGLTextureSubtarget.ASTC;           // the format phones read directly
            LookSettings(NamedBuildTarget.WebGL, BuildTarget.WebGL, "Normal"); LightModels();
        }
    }
}
