using UnityEngine;
using UnityEngine.Events;

public class Checkpoint : MonoBehaviour
{
    [Tooltip("Place this above the platform, where the player's center should respawn.")]
    [SerializeField] private Transform respawnPoint;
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
        // The indicator must not disable this checkpoint or one of its ancestors.
        if (activeVisual != null && !transform.IsChildOf(activeVisual.transform))
            activeVisual.SetActive(active);
    }
}
