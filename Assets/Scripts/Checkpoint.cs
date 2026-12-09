// Dylan Meyer, Fletcher Johnson
// 11/2/2026
using UnityEngine;
/// <summary>
/// Put on the root of the flag prefab, next to a trigger collider
/// Walking into it saves the respawn point and turns the flag into the active color
/// PlayerRespawn remembers which checkpoint is current and switches the previous flag back off
/// </summary>
public class Checkpoint : MonoBehaviour
{
    [Tooltip("Where the player reappears. Leave empty to use this object's own position")]
    public Transform respawnPoint;

    [Header("Flag")]
    [Tooltip("The renderer of the part that should change color (the flag cube/cylinder).")]
    public Renderer flagRenderer;
    public Color inactiveColor = Color.red;
    public Color activeColor = Color.green;

    [Header("Sound")]
    // Played when this becomes the active checkpoint (set by LevelPolish; empty = silent)
    public AudioClip reachedSound;
    bool isActive;

    // Read by PlayerRespawn: its position and facing are where the player comes back
    public Transform RespawnTransform => respawnPoint != null ? respawnPoint : transform;

    private void Awake()
    {
        SetActive(false);
    }

    // Only recolors the flag (this is not GameObject.SetActive). Called by PlayerRespawn when the checkpoint changes.
    public void SetActive(bool active)
    {
        // Ring only when it switches on (not on Awake, and not when you respawn at the flag that's already active)
        if (active && !isActive) SoundFx.Play(reachedSound, 0.8f);
        isActive = active;

        if (flagRenderer == null) return;

        // .material gives this flag its own copy, so other checkpoints aren't affected
        flagRenderer.material.color = active ? activeColor : inactiveColor;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out PlayerRespawn respawn)) return;

        respawn.SetCheckpoint(this);
    }
}
