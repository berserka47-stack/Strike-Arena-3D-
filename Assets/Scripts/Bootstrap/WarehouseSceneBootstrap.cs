using UnityEngine;
using StrikeArena.Environment;
using StrikeArena.UI;

namespace StrikeArena.Bootstrap
{
    /// <summary>
    /// One-component prototype setup for a new empty Unity scene.
    /// Attach this to an empty GameObject, then press Play.
    /// </summary>
    public sealed class WarehouseSceneBootstrap : MonoBehaviour
    {
        [SerializeField] private bool createVillage = true;
        [SerializeField] private bool createMainMenu = true;
        [SerializeField] private Vector3 cameraPosition = new Vector3(0f, 22f, -62f);
        [SerializeField] private Vector3 cameraRotation = new Vector3(16f, 0f, 0f);

        private void Awake()
        {
            gameObject.AddComponent<MobileRuntimeSettings>();
            SetupCamera();
            gameObject.AddComponent<NetworkVillageNetworkBootstrap>();
            gameObject.AddComponent<VillageExploreSession>();
            gameObject.AddComponent<OnlineVillageSessionController>();

            if (createVillage)
            {
                var arenaRoot = new GameObject("VillageArena");
                arenaRoot.AddComponent<VillageArenaBuilder>();
            }

            if (createMainMenu)
            {
                var menuRoot = new GameObject("MainMenuController");
                menuRoot.AddComponent<MainMenuController>();
            }
        }

        private void SetupCamera()
        {
            var existing = Camera.main;
            if (existing != null)
            {
                existing.transform.SetPositionAndRotation(cameraPosition, Quaternion.Euler(cameraRotation));
                existing.fieldOfView = 68f;
                if (existing.GetComponent<StrikeArena.Environment.ArenaBackdropOrbit>() == null)
                    existing.gameObject.AddComponent<StrikeArena.Environment.ArenaBackdropOrbit>();
                existing.nearClipPlane = 0.1f;
                existing.farClipPlane = 250f;
                if (existing.GetComponent<AudioListener>() == null)
                    existing.gameObject.AddComponent<AudioListener>();
                if (existing.GetComponent<MobileArenaInput>() == null)
                    existing.gameObject.AddComponent<MobileArenaInput>();
                if (existing.GetComponent<MobileTouchHud>() == null)
                    existing.gameObject.AddComponent<MobileTouchHud>();
                return;
            }

            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.SetPositionAndRotation(cameraPosition, Quaternion.Euler(cameraRotation));
            var camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = 68f;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 250f;
            cameraObject.AddComponent<StrikeArena.Environment.ArenaBackdropOrbit>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.015f, 0.025f, 0.045f);
            cameraObject.AddComponent<AudioListener>();
            cameraObject.AddComponent<MobileArenaInput>();
            cameraObject.AddComponent<MobileTouchHud>();
        }
    }
}