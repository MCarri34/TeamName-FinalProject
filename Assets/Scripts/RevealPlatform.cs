using UnityEngine;
using UnityEngine.Serialization;

public class RevealPlatform : MonoBehaviour
{
    // Camera follow script
    public CameraFollow cameraFollow;
    [SerializeField] ParticleSystem revealParticleSystem;

    // Existing scene assignments are preserved; discover platforms if the list is empty.
    public InvisiblePlatforms[] hiddenPlatforms;

    [Header("Audio")]
    public AudioSource audioSource;

    [FormerlySerializedAs("revealSound")]
    public AudioClip enterSound;
    public AudioClip exitSound;

    [FormerlySerializedAs("revealVolume")]
    [Range(0f, 1f)] public float enterVolume = 1f;
    [Range(0f, 1f)] public float exitVolume = 1f;

    private bool isRevealing = false;

    public void BeginReveal()
    {
        if (isRevealing)
            return;

        isRevealing = true;

        // Automatically find all active invisible platforms
        if (hiddenPlatforms == null || hiddenPlatforms.Length == 0)
            hiddenPlatforms = FindObjectsByType<InvisiblePlatforms>(FindObjectsSortMode.None);

        // Tell the camera to zoom out
        if (cameraFollow != null)
        {
            cameraFollow.showingOverview = true;
        }

        // Reveal all invisible platforms
        foreach (InvisiblePlatforms platform in hiddenPlatforms)
        {
            if (platform != null)
                platform.SetOverview(true);
        }
        if (revealParticleSystem != null)
        {
            revealParticleSystem.Play(true);
        }

        // Show how many platforms were found
        Debug.Log("Found " + hiddenPlatforms.Length + " invisible platforms");

        // Play the reveal sound
        if (audioSource != null && enterSound != null)
        {
            audioSource.PlayOneShot(enterSound, enterVolume);
        }
    }

    public void EndReveal()
    {
        if (!isRevealing)
            return;

        isRevealing = false;

        // Tell the camera to zoom back in
        if (cameraFollow != null)
        {
            cameraFollow.showingOverview = false;
        }

        // Hide the platforms again
        if (hiddenPlatforms != null)
        {
            foreach (InvisiblePlatforms platform in hiddenPlatforms)
            {
                if (platform != null)
                    platform.SetOverview(false);
            }
        }
        // Trigger exits can occur while scene objects are being destroyed.
        if (revealParticleSystem != null)
        {
            revealParticleSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        // Play the exit sound
        if (audioSource != null && exitSound != null)
        {
            audioSource.PlayOneShot(exitSound, exitVolume);
        }
    }

    // Support older Cliff scenes that use solid colliders as well as newer trigger areas.
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player")) BeginReveal();
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player")) EndReveal();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Reveal the level when the player enters
        if (other.CompareTag("Player"))
        {
            BeginReveal();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        // Hide the level when the player leaves
        if (other.CompareTag("Player"))
        {
            EndReveal();
        }
    }
}
