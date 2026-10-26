using UnityEngine;

[RequireComponent (typeof(PlayerMovement))]
public class PlayerRespawn : MonoBehaviour
{
    PlayerMovement player;
    Vector3 respawnPosition;
    Quaternion respawnRotation;

    void Awake()
    {
        player = GetComponent<PlayerMovement>();

        //Default checkpoint
        respawnPosition = transform.position;
        respawnRotation = transform.rotation;
    }

    public void SetCheckpoint(Transform point)
    {
        respawnPosition = transform.position;
        respawnRotation = transform.rotation;
    }

    public void Respawn()
    {
        player.TeleportTo(respawnPosition,respawnRotation);
    }
}
