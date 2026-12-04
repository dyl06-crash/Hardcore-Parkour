using UnityEngine;

/// <summary>
/// Footstep and landing sounds for the player. The level builders put one in every level (LevelPolish) with
/// the Kenney Impact Sounds already filled in, so there is nothing to set up by hand.
///
/// The sound depends on what you are standing on: wood on bridges, planks and boardwalks, otherwise the
/// world's own ground (snow in Ice, grass in Forest, stone in Cliffs). Volume follows the Effects slider.
/// </summary>
public class Footsteps : MonoBehaviour
{
    public enum Surface { Snow, Grass, Stone, Wood }

    public Surface defaultSurface = Surface.Grass;
    public AudioClip[] snow, grass, stone, wood, landing;
    [Range(0f, 1f)] public float volume = 0.45f;
    public float strideWalk = 2.2f;     // metres between steps when walking
    public float strideSprint = 3f;     // ... and when sprinting

    PlayerMovement player;
    AudioSource source;
    Vector3 lastPosition;
    float travelled, airTime;
    bool wasGrounded = true;

    void Start()
    {
        // this sits on its own object in the level (not on the player), so look the player up
        player = FindAnyObjectByType<PlayerMovement>();
        if (player == null) { enabled = false; return; }

        source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;   // 2D sound: same volume wherever this object is
        lastPosition = player.transform.position;
    }

    void Update()
    {
        if (player == null || Time.deltaTime <= 0f) return;   // deltaTime is 0 while paused

        Vector3 position = player.transform.position;
        Vector3 moved = position - lastPosition;
        moved.y = 0f;
        lastPosition = position;

        bool grounded = player.IsGrounded;
        if (grounded)
        {
            if (!wasGrounded && airTime > 0.3f) Play(landing, 0.9f);   // a real jump or fall, not a small step down
            airTime = 0f;

            float distance = moved.magnitude;
            if (distance > 2f) distance = 0f;   // a respawn teleport, not a step
            travelled += distance;
            if (travelled >= (player.IsSprinting ? strideSprint : strideWalk))
            {
                travelled = 0f;
                Play(ClipsFor(SurfaceUnderPlayer()), 1f);
            }
        }
        else airTime += Time.deltaTime;

        wasGrounded = grounded;
    }

    // Wood if the player stands on a bridge, plank or boardwalk piece, otherwise the world's default surface
    Surface SurfaceUnderPlayer()
    {
        if (Physics.Raycast(player.transform.position, Vector3.down, out RaycastHit hit, 3f, ~0, QueryTriggerInteraction.Ignore))
        {
            // the piece's name says what it is (the builders name bridges and planks that way)
            for (Transform t = hit.collider.transform; t != null; t = t.parent)
            {
                string n = t.name;
                if (n.Contains("Bridge") || n.Contains("Plank") || n.Contains("Boardwalk")) return Surface.Wood;
                if (t.parent != null && t.parent.parent == null) break;   // reached the route folder
            }
        }
        return defaultSurface;
    }

    AudioClip[] ClipsFor(Surface s)
    {
        switch (s)
        {
            case Surface.Snow: return snow;
            case Surface.Stone: return stone;
            case Surface.Wood: return wood;
            default: return grass;
        }
    }

    void Play(AudioClip[] clips, float loudness)
    {
        if (clips == null || clips.Length == 0) return;
        source.pitch = Random.Range(0.92f, 1.08f);   // small random pitch so repeated steps don't sound identical
        source.PlayOneShot(clips[Random.Range(0, clips.Length)], volume * loudness * GameSettings.SfxVolume);
    }
}
