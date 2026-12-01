using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class FallingPlatform : MonoBehaviour
{
    [SerializeField, Min(0f)] private float fallDelay = 3f;
    [SerializeField] private float fallingGravity = 2f;
    [SerializeField] private ParticleSystem revealParticle;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [Tooltip("Played once when the delay ends and the platform starts falling.")]
    [SerializeField] private AudioClip fallSound;
    [SerializeField, Range(0f, 1f)] private float fallVolume = 1f;

    private Rigidbody2D rb;
    private SpriteRenderer sprite;

    private Vector3 initialPosition;
    private Quaternion initialRotation;
    private Color initialColor;
    private bool initialActive;
    private bool initialized;
    private bool triggered;

    private void Awake()
    {
        CaptureInitialState();
    }

    public void CaptureInitialState()
    {
        if (initialized) return;

        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();

        initialPosition = transform.position;
        initialRotation = transform.rotation;
        initialActive = gameObject.activeSelf;

        if (sprite != null)
            initialColor = sprite.color;

        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;

        initialized = true;
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (!triggered && collision.gameObject.CompareTag("Player"))
            StartCoroutine(Falling());
    }

    public IEnumerator Falling()
    {
        CaptureInitialState();

        if (triggered) yield break;
        triggered = true;

        if (revealParticle != null)
            revealParticle.Play(true);

        float elapsed = 0f;

        while (elapsed < fallDelay)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / fallDelay);

            if (sprite != null)
            {
                Color color = initialColor;
                color.a = Mathf.Lerp(
                    initialColor.a,
                    initialColor.a * 0.2f,
                    progress
                );
                sprite.color = color;
            }

            yield return null;
        }

        if (revealParticle != null)
        {
            revealParticle.Stop(
                true,
                ParticleSystemStopBehavior.StopEmitting
            );
        }

        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = fallingGravity;
        if (audioSource != null && fallSound != null)
            audioSource.PlayOneShot(fallSound, fallVolume);
    }

    public void ResetPlatform()
    {
        CaptureInitialState();
        StopAllCoroutines();
        triggered = false;

        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;

        transform.SetPositionAndRotation(initialPosition, initialRotation);
        rb.position = initialPosition;
        rb.rotation = initialRotation.eulerAngles.z;

        if (sprite != null)
            sprite.color = initialColor;

        if (revealParticle != null)
        {
            revealParticle.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );
        }

        gameObject.SetActive(initialActive);
    }
}
