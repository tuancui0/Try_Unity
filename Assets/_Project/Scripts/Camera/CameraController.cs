using UnityEngine;

namespace DreamIsland.Camera
{
    /// <summary>
    /// Owns cursor lock state for mouse-look. Orbit rotation, follow distance,
    /// shoulder offset, collision avoidance and recentering are all configured
    /// directly on the CinemachineCamera's CinemachinePanTilt + CinemachineThirdPersonFollow
    /// + CinemachineInputAxisController components (verified against the installed
    /// Cinemachine 6.6.0 package) — this script intentionally does not duplicate that.
    /// </summary>
    public class CameraController : MonoBehaviour
    {
        [SerializeField] private bool lockCursorOnStart = true;

        private void Start()
        {
            if (lockCursorOnStart)
            {
                SetCursorLocked(true);
            }
        }

        public void SetCursorLocked(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
    }
}
