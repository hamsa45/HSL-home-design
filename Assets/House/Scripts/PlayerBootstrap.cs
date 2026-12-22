// Press Play in ANY scene: if there is no first-person player yet, one is created automatically.
// In the Indiramma house it starts inside the hall (1.75 m tall, eyes at 1.6 m), facing west.
using UnityEngine;

namespace IndirammaHouse
{
    public static class PlayerBootstrap
    {
        const float FT = 0.3048f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void SpawnIfMissing()
        {
            if (Object.FindFirstObjectByType<FirstPersonController>(FindObjectsInactive.Include) != null) return;

            // where to start
            Vector3 pos; float yaw;
            if (GameObject.Find("IndirammaHouse") != null)
            {
                pos = new Vector3(17 * FT, 2.05f * FT, -12 * FT);   // hall, plan (17 ft, 12 ft), on the 2 ft plinth floor
                yaw = -90;                                        // facing west
            }
            else
            {
                var mc = Camera.main;
                pos = mc ? mc.transform.position : Vector3.zero;
                yaw = mc ? mc.transform.eulerAngles.y : 0;
            }

            // turn off any existing cameras so the player's eye is the one you see
            foreach (var c in Object.FindObjectsByType<Camera>(FindObjectsSortMode.None)) c.enabled = false;
            foreach (var l in Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None)) l.enabled = false;

            var player = new GameObject("Player (auto, 1.75 m)");
            player.transform.SetPositionAndRotation(pos, Quaternion.Euler(0, yaw, 0));
            var cc = player.AddComponent<CharacterController>();
            cc.height = 1.75f; cc.radius = 0.25f; cc.center = new Vector3(0, 0.875f, 0);
            cc.stepOffset = 0.3f; cc.slopeLimit = 50; cc.skinWidth = 0.02f;

            var eye = new GameObject("Eye camera");
            eye.transform.SetParent(player.transform, false);
            eye.transform.localPosition = new Vector3(0, 1.6f, 0);
            var cam = eye.AddComponent<Camera>();
            cam.fieldOfView = 72; cam.nearClipPlane = 0.05f; cam.farClipPlane = 500;
            cam.clearFlags = RenderSettings.skybox ? CameraClearFlags.Skybox : CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.74f, 0.84f, 0.93f);
            eye.tag = "MainCamera";
            eye.AddComponent<AudioListener>();

            var fpc = player.AddComponent<FirstPersonController>();
            fpc.cam = eye.transform;
            fpc.spawnPosition = pos; fpc.spawnYaw = yaw;
            fpc.showHud = true;
        }
    }
}
