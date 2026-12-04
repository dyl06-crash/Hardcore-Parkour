using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// Trigger volume that "kills" the player: the big plane under each level and hazards like spikes (the level
// builders add it). Touching it sends the player back to their last checkpoint through PlayerRespawn.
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
