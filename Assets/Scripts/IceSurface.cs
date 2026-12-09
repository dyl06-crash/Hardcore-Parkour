// Fletcher Johnson
// 11/19/2026
using UnityEngine;

// Put on an ice platform (the object with the Ground-layer collider). Standing on it lowers the
// player's grip so they slide; grip goes back to normal when they step off or jump.
// Doesn't change PlayerMovement, it just adjusts its public groundAcceleration value.
public class IceSurface : MonoBehaviour
{
    [Tooltip("Player grip on this ice (normal ground is 50). Lower = slipperier.")]
    public float iceGrip = 8f;

    // Shared by every ice surface: there is one player and one normal grip to restore
    static PlayerMovement player;   // the player in this scene
    static float normalGrip;        // their grip before we changed it
    static bool onIce;              // are we currently lowering it
    static int lastCheckedFrame = -1;

    // Clears the statics each Play, so they are still reset if domain reload is turned off (Enter Play Mode Options)
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        player = null;
        onIce = false;
        lastCheckedFrame = -1;
    }

    void Update()
    {
        // Only the first ice surface each frame does the check (for all of them)
        if (lastCheckedFrame == Time.frameCount) return;
        lastCheckedFrame = Time.frameCount;

        // Find the player once per scene and remember their normal grip
        if (player == null)
        {
            player = FindAnyObjectByType<PlayerMovement>();
            if (player == null) return;
            normalGrip = player.groundAcceleration;
            onIce = false;
        }

        IceSurface ice = SurfaceUnderPlayer();
        if (ice != null)
        {
            player.groundAcceleration = ice.iceGrip;   // slippery
            onIce = true;
        }
        else if (onIce)
        {
            player.groundAcceleration = normalGrip;    // back to normal
            onIce = false;
        }
    }

    // The ice the player is standing on, or null
    static IceSurface SurfaceUnderPlayer()
    {
        if (!player.IsGrounded) return null;   // in the air = normal air control

        // Like PlayerMovement's ground ray, but 0.3 m past the feet (a bit more than its groundCheckExtra) so it
        // still finds the ice whenever the player counts as grounded
        Bounds b = player.GetComponent<CharacterController>().bounds;
        if (Physics.Raycast(b.center, Vector3.down, out RaycastHit hit, b.extents.y + 0.3f,
                            player.Ground, QueryTriggerInteraction.Ignore))
            return hit.collider.GetComponentInParent<IceSurface>();
        return null;
    }

    void OnDestroy()
    {
        // Never leave the player slippery if the ice goes away
        if (onIce && player != null)
        {
            player.groundAcceleration = normalGrip;
            onIce = false;
        }
    }
}
