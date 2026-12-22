// Orbit view: drag with left or right mouse to rotate · scroll to zoom
using UnityEngine;

namespace IndirammaHouse
{
    public class OrbitCamera : MonoBehaviour
    {
        public Vector3 target;
        public float distance = 20, yaw = 225, pitch = 28;

        public void Apply()
        {
            pitch = Mathf.Clamp(pitch, 3, 89);
            distance = Mathf.Clamp(distance, 2, 80);
            var rot = Quaternion.Euler(pitch, yaw, 0);
            transform.SetPositionAndRotation(target - rot * Vector3.forward * distance, rot);
        }

        void Update()
        {
            if (TouchControls.Active || HouseMenu.Open) return;      // fingers are handled by TouchControls
            if (Input.GetMouseButton(0) || Input.GetMouseButton(1))
            {
                yaw += Input.GetAxis("Mouse X") * 4f;
                pitch -= Input.GetAxis("Mouse Y") * 4f;
            }
            distance *= 1f - Input.mouseScrollDelta.y * 0.1f;
            Apply();
        }
    }
}
