using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

/// <summary>
/// Creates the NGO runtime objects needed by Multiplayer Services sessions.
/// The MPS session starts the Relay-backed network; NGO spawns one avatar per player.
/// </summary>
public sealed class NetworkVillageNetworkBootstrap : MonoBehaviour
{
    private static bool configured;

    private void Awake()
    {
        if (configured || NetworkManager.Singleton != null)
            return;

        var networkRoot = new GameObject("VillageNetworkManager");
        DontDestroyOnLoad(networkRoot);

        var transport = networkRoot.AddComponent<UnityTransport>();
        var manager = networkRoot.AddComponent<NetworkManager>();
        manager.NetworkConfig.NetworkTransport = transport;
        manager.NetworkConfig.TickRate = 30;
        manager.NetworkConfig.EnableSceneManagement = false;
        manager.NetworkConfig.PlayerPrefab = BuildAvatarPrefab();
        configured = true;
    }

    private GameObject BuildAvatarPrefab()
    {
        var avatar = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        avatar.name = "NetworkVillageAvatar";
        avatar.transform.position = new Vector3(0f, 0f, -18f);

        var collider = avatar.GetComponent<CapsuleCollider>();
        if (collider != null) Destroy(collider);

        var character = avatar.AddComponent<CharacterController>();
        character.height = 1.8f;
        character.radius = 0.34f;
        character.center = new Vector3(0f, 0.9f, 0f);
        character.stepOffset = 0.3f;
        character.slopeLimit = 45f;

        avatar.AddComponent<NetworkObject>();
        avatar.AddComponent<ClientNetworkTransform>();
        avatar.AddComponent<NetworkVillageAvatar>();
        avatar.AddComponent<FirstPersonExploreController>();
        var bodyRenderer = avatar.GetComponent<Renderer>();
        if (bodyRenderer != null) bodyRenderer.enabled = false;
        DontDestroyOnLoad(avatar);
        return avatar;
    }
}
