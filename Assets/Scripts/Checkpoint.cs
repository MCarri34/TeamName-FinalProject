using UnityEngine;
using UnityEngine.Events;

public class Checkpoint : MonoBehaviour
{
    [Tooltip("Place this above the platform, where the player's center should respawn.")]
    [SerializeField] private Transform respawnPoint;
    [Tooltip("Optional child visual hidden when this checkpoint is activated.")]
    [SerializeField] private GameObject inactiveVisual;
    [SerializeField] private GameObject activeVisual;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip activationSound;
    [SerializeField] private UnityEvent onActivated = new UnityEvent();

    private void Awake() => SetActiveVisual(false);

    private void OnTriggerEnter2D(Collider2D other)
    {
        var manager = SpawnScript.Instance;
        if (manager == null || !manager.IsPlayer(other)) return;
        if (respawnPoint == null)
        {
            Debug.LogWarning("Assign a safe Respawn Point to this checkpoint.", this);
            return;
        }
        if (!manager.SetCheckpoint(this, respawnPoint.position)) return;
        if (audioSource != null && activationSound != null)
            audioSource.PlayOneShot(activationSound);
        onActivated.Invoke();
    }

    public void SetActiveVisual(bool active)
    {
        if (inactiveVisual != null && activeVisual != null &&
            (inactiveVisual.transform.IsChildOf(activeVisual.transform) ||
             activeVisual.transform.IsChildOf(inactiveVisual.transform)))
        {
            Debug.LogWarning("Checkpoint visuals must be separate objects, not the same object or nested inside each other.", this);
            return;
        }
        // The indicator must not disable this checkpoint or one of its ancestors.
        if (activeVisual != null && !transform.IsChildOf(activeVisual.transform))
            activeVisual.SetActive(active);
        if (inactiveVisual != null && !transform.IsChildOf(inactiveVisual.transform))
            inactiveVisual.SetActive(!active);
    }
}
