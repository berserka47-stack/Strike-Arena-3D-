using Unity.Netcode.Components;
using UnityEngine;

/// <summary>
/// Lets each peaceful village explorer synchronize their own movement.
/// No gameplay or combat state is replicated.
/// </summary>
[DisallowMultipleComponent]
public sealed class ClientNetworkTransform : NetworkTransform
{
    protected override bool OnIsServerAuthoritative()
    {
        return false;
    }
}
