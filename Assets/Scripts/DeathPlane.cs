// Dylan Meyer
// 10/12/2026
using UnityEngine;

// Trigger volume that "kills" the player: the big plane under each level and hazards like spikes (already placed
// in each level scene). Touching it sends the player back to their last checkpoint through PlayerRespawn.
public class DeathPlane : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
       if(other.TryGetComponent(out PlayerRespawn respawn))
        {
            respawn.Respawn();
        }
    }
}
