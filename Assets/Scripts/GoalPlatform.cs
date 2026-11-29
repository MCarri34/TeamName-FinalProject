using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GoalPlatform : MonoBehaviour
{
    [Header("Destination")]
    [Tooltip("Exact scene name or path from the build scene list. Use the win scene for the final level.")]
    [SerializeField] private string nextSceneName;
    [SerializeField, Min(0f)] private float transitionDelay = 0.5f;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip goalSound;
    [Range(0f, 1f)] public float goalVolume = 1f;
    private bool hasReached;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (IsPlayer(collision.collider)) ReachGoal();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (IsPlayer(other)) ReachGoal();
    }

    private bool IsPlayer(Collider2D other)
    {
        return other.CompareTag("Player") || other.GetComponentInParent<PlayerMovement>() != null
            || other.GetComponentInParent<PlayerController>() != null;
    }

    public void ReachGoal()
    {
        if (hasReached) return;
        if (string.IsNullOrWhiteSpace(nextSceneName) || !Application.CanStreamedLevelBeLoaded(nextSceneName))
        {
            Debug.LogError("Set GoalPlatform's Next Scene Name to an enabled scene in the build scene list.", this);
            return;
        }
        hasReached = true;
        if (audioSource != null && goalSound != null)
            audioSource.PlayOneShot(goalSound, goalVolume);
        StartCoroutine(LoadNextScene());
    }

    private IEnumerator LoadNextScene()
    {
        yield return new WaitForSecondsRealtime(transitionDelay);
        Time.timeScale = 1f;
        SceneManager.LoadScene(nextSceneName);
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        hasReached = false;
    }
}
