using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    // Where the player respawns at.
    public Transform respawnPoint;

    void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out PlayerRespawn respawn)) return;

        respawn.SetCheckpoint(respawnPoint != null ? respawnPoint : transform);
    }

}
