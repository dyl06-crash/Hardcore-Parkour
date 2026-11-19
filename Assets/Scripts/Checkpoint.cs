//Written By Dylan Meyer 11/11/2026
using UnityEngine;
/// <summary>
/// Put on the root of the flag prefab, next to a trigger collider
/// Walking into it saves the respawn point and turns the flag into the active color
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

    public Transform RespawnTransform => respawnPoint != null ? respawnPoint : transform;

    private void Awake()
    {
        SetActive(false);
    }

    public void SetActive(bool active)
    {
        if (flagRenderer == null) return;

        // .material give this flag its own copy, so other checkpoints aren't affected
        flagRenderer.material.color = active ? activeColor : inactiveColor;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out PlayerRespawn respawn)) return;

        respawn.SetCheckpoint(this);
    }
}
