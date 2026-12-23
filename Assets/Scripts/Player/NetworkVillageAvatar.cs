using Unity.Netcode;
using UnityEngine;

/// <summary>
/// Network identity for a shared village explorer.
/// The capsule is a temporary visible placeholder until final character art is added.
/// </summary>
[RequireComponent(typeof(NetworkObject))]
[RequireComponent(typeof(CharacterController))]
public sealed class NetworkVillageAvatar : NetworkBehaviour
{
    private Renderer bodyRenderer;

    private void Awake()
    {
        bodyRenderer = GetComponent<Renderer>();
        if (GetComponent<ClientNetworkTransform>() == null)
            gameObject.AddComponent<ClientNetworkTransform>();
    }

    public override void OnNetworkSpawn()
    {
        if (bodyRenderer != null)
            bodyRenderer.enabled = !IsOwner;

        if (IsOwner)
            transform.SetPositionAndRotation(new Vector3(0f, 0f, -18f), Quaternion.identity);
    }
}
