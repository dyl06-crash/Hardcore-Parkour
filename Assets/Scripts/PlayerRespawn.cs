// Dylan Meyer, Fletcher Johnson
// 10/26/2026
using UnityEngine;

/// <summary>
/// Put on the player. Remembers the last checkpoint and moves the player back to it.
/// The spot the player starts the scene at counts as the first checkpoint.
/// Checkpoint triggers call SetCheckpoint; DeathPlane calls Respawn.
/// </summary>
[RequireComponent (typeof(PlayerMovement))]
public class PlayerRespawn : MonoBehaviour
{
    PlayerMovement player;
    Vector3 respawnPosition;
    Quaternion respawnRotation;
    Checkpoint currentCheckpoint;

    void Awake()
    {
        player = GetComponent<PlayerMovement>();

        //Default checkpoint = where the player starts
        respawnPosition = transform.position;
        respawnRotation = transform.rotation;
    }

    public void SetCheckpoint(Checkpoint checkpoint)
    {
        if (checkpoint == currentCheckpoint) return; //already the active one

        //Switch the old flag off and the new one on
        if (currentCheckpoint != null) currentCheckpoint.SetActive(false);
        currentCheckpoint = checkpoint;
        currentCheckpoint.SetActive(true);

        respawnPosition = checkpoint.RespawnTransform.position;
        respawnRotation = checkpoint.RespawnTransform.rotation;
    }

    public void Respawn()
    {
        player.TeleportTo(respawnPosition,respawnRotation);

        //Face the way the checkpoint points (the camera owns the player's yaw, so tell it too)
        PlayerCamera cam = GetComponentInChildren<PlayerCamera>();
        if (cam != null) cam.SnapTo(respawnRotation.eulerAngles.y);
    }
}
