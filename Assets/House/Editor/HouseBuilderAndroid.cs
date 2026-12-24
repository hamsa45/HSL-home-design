// Android app with all designs. Two ways to build:
//   File > Build Profiles > Android > Build And Run      (everything needed is added to the scene during the build)
//   menu Indiramma > Build Android app                   (writes Builds/IndirammaHouse.apk)
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Android;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.Rendering;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace IndirammaHouse
{
    public static partial class HouseBuilder
    {
        const string APK = "Builds/IndirammaHouse.apk", ICON = DIR + "/Textures/app_icon.png", APP_ID = "com.indiramma.house";

        [MenuItem("Indiramma/Build Android app")]
        public static void BuildAndroid()
        {
            PhoneSettings(); PlayerSettings.Android.bundleVersionCode++; AssetDatabase.SaveAssets();
            Directory.CreateDirectory("Builds");
            var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = AppScenes(), target = BuildTarget.Android, targetGroup = BuildTargetGroup.Android, locationPathName = APK, options = BuildOptions.CompressWithLz4HC });
            Debug.Log($"[Indiramma] Android build {r.summary.result}, {r.summary.totalErrors} errors, {(File.Exists(APK) ? new FileInfo(APK).Length / 1048576 : 0)} MB, {r.summary.totalTime.TotalMinutes:0.0} min");
            if (Application.isBatchMode && r.summary.result != BuildResult.Succeeded) EditorApplication.Exit(2);
        }

        // Runs by itself after the scripts load: only existing scenes in the build list, Android settings filled in once.
        [InitializeOnLoadMethod]
        static void AutoSetup()
        {
            if (Application.isBatchMode) return;
            EditorApplication.delayCall += () =>
            {
                if (EditorApplication.isPlayingOrWillChangePlaymode) return;
                if (AppScenes().Any(p => !EditorBuildSettings.scenes.Any(s => s.path == p))) { UseAllScenes(); Debug.Log("[Indiramma] build list: all designs"); }
                if (PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android) != APP_ID) { PhoneSettings(); AssetDatabase.SaveAssets(); Debug.Log("[Indiramma] Android settings are ready: File > Build Profiles > Android"); }
                NameSetup();
            };
        }

        static void PhoneSettings()
        {
            PlayerSettings.productName = PlayerSettings.companyName = HOUSE_NAME;
            var t = NamedBuildTarget.Android;
            PlayerSettings.SetApplicationIdentifier(t, APP_ID); PlayerSettings.bundleVersion = "1.0";
            PlayerSettings.SetScriptingBackend(t, ScriptingImplementation.IL2CPP); PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToLandscapeLeft = PlayerSettings.allowedAutorotateToLandscapeRight = true; PlayerSettings.allowedAutorotateToPortrait = PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            EditorUserBuildSettings.androidBuildSubtarget = MobileTextureSubtarget.ASTC; EditorUserBuildSettings.buildAppBundle = false;
            LookSettings(t, BuildTarget.Android, "High"); Icon(); LightModels();
        }

        static void LookSettings(NamedBuildTarget t, BuildTarget platform, string lightMaps)
        {
            foreach (var tier in new[] { GraphicsTier.Tier1, GraphicsTier.Tier2, GraphicsTier.Tier3 })
            {   // phones: keep bright light uncut (HDR) and reflections fitted to each room
                var s = EditorGraphicsSettings.GetTierSettings(t, tier); s.hdr = true; s.hdrMode = CameraHDRMode.R11G11B10; s.reflectionProbeBoxProjection = true; s.reflectionProbeBlending = false; s.standardShaderQuality = ShaderQuality.High; s.cascadedShadowMaps = true;
                EditorGraphicsSettings.SetTierSettings(t, tier, s);
            }
            // light maps: "High" is full range (method is internal in Unity, so called by name)
            foreach (var n in new[] { "SetLightmapEncodingQualityForPlatform", "SetHDRCubemapEncodingQualityForPlatform" })
            {
                var m = typeof(PlayerSettings).GetMethods(System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic).FirstOrDefault(k => k.Name == n && k.GetParameters().Length == 2);
                if (m == null) { Debug.LogWarning("[Indiramma] not found: " + n); continue; }
                var p = m.GetParameters(); object target = p[0].ParameterType == typeof(BuildTarget) ? platform : p[0].ParameterType == typeof(NamedBuildTarget) ? (object)t : BuildPipeline.GetBuildTargetGroup(platform);
                m.Invoke(null, new[] { target, System.Enum.Parse(p[1].ParameterType, lightMaps) });
            }
        }

        static void Icon()
        {
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(ICON); if (tex == null) return;
            var kind = AndroidPlatformIconKind.Adaptive; var icons = PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android, kind);
            foreach (var i in icons) for (int k = 0; k < i.maxLayerCount; k++) i.SetTexture(tex, k);
            PlayerSettings.SetPlatformIcons(NamedBuildTarget.Android, kind, icons);
        }

        // heavy downloaded plants get automatic simpler versions for when they are far away
        static void LightModels()
        {
            foreach (var g in AssetDatabase.FindAssets("t:Model", new[] { DIR + "/Models" }))
            {
                var mi = AssetImporter.GetAtPath(AssetDatabase.GUIDToAssetPath(g)) as ModelImporter;
                if (mi != null && !mi.generateMeshLods) { mi.generateMeshLods = true; mi.SaveAndReimport(); }
            }
        }

        // named start points for the phone menu, fewer draw calls, no shadows from tiny parts
        internal static void PhoneReady()
        {
            root = GameObject.Find("IndirammaHouse").transform;
            if (!root.Find("Places")) PlacesE();
            PhoneParts();
        }

        static void PlacesE()
        {
            var g = Group("Places");
            void Place(string name, float x, float y, float h, float yaw) { var p = new GameObject(name).transform; p.SetParent(g, false); p.SetPositionAndRotation(P(x, y, h), Quaternion.Euler(0, yaw, 0)); }
            Place("Gate", 34.5f, 3.5f, 0.1f, -125); Place("Hall", 16.6f, 12.5f, PLINTH + 0.1f, 140); Place("Kitchen", 19.8f, 28.8f, PLINTH + 0.1f, 162); Place("Mother's room", 12.1f, 11.3f, PLINTH + 0.1f, 235);
            Place("Master bedroom", 12.1f, 26.4f, PLINTH + 0.1f, 218); Place("Puja room", 15.54f, 28.8f, PLINTH + 0.1f, 180); Place("Bathroom", 9.2f, 21.5f, PLINTH + 0.1f, 250); Place("Roof", 18, 12, TOP + SLAB + 0.1f, 150);
        }

        static void PhoneParts()
        {
            int batched = 0, tris = 0;
            foreach (var r in root.GetComponentsInChildren<MeshRenderer>(true))
            {
                var mf = r.GetComponent<MeshFilter>(); if (!mf || !mf.sharedMesh) continue;
                tris += mf.sharedMesh.triangles.Length / 3;
                var s = r.bounds.size; if (2 * (s.x * s.y + s.y * s.z + s.x * s.z) < 0.06f) r.shadowCastingMode = ShadowCastingMode.Off;
                var f = GameObjectUtility.GetStaticEditorFlags(r.gameObject);
                if ((f & StaticEditorFlags.ContributeGI) != 0 && mf.sharedMesh.vertexCount < 5000) { GameObjectUtility.SetStaticEditorFlags(r.gameObject, f | StaticEditorFlags.BatchingStatic); batched++; }
            }
            Debug.Log($"[Indiramma] phone: {batched} parts batched, {tris} triangles in all");
        }
    }

    // adds the phone parts to the scene copy that goes into the app; the scene file itself is not changed
    class PhoneScene : IProcessSceneWithReport
    {
        public int callbackOrder => -100;
        public void OnProcessScene(UnityEngine.SceneManagement.Scene scene, BuildReport report) { if (report != null && (scene.path == HouseBuilder.SCENE_G || scene.path == HouseBuilder.SCENE_F || scene.path == HouseBuilder.SCENE_E)) HouseBuilder.PhoneReady(); }
    }
}
