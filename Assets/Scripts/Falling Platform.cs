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

    [Header("Crack Warning Audio")]
    [SerializeField] private AudioClip crackSound;
    [Tooltip("Additional layer in the urgent stage. Normal cracks continue; leave empty to disable this layer.")]
    [SerializeField] private AudioClip urgentCrackSound;
    [Tooltip("Add urgent cracks when this fraction of the countdown remains.")]
    [SerializeField, Range(0f, 1f)] private float urgentRemainingFraction = 0.35f;
    [Tooltip("Minimum and maximum random silence in seconds AFTER a normal crack finishes.")]
    [SerializeField] private Vector2 crackWaitRange = new Vector2(0.15f, 0.5f);
    [Tooltip("Minimum and maximum random silence in seconds AFTER an urgent crack finishes.")]
    [SerializeField] private Vector2 urgentCrackWaitRange = new Vector2(0.03f, 0.15f);
    [SerializeField, Range(0f, 1f)] private float crackVolume = 0.45f;
    [SerializeField, Range(0f, 1f)] private float urgentCrackVolume = 0.7f;

    // Independent layers; stopping warnings never stops the shared final-break source.
    private AudioSource crackAudioSource;
    private AudioSource urgentCrackAudioSource;
    private bool crackAudioPaused;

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
        float crackWait = 0f;
        float urgentCrackWait = 0f;
        bool crackPlaying = false;
        bool urgentCrackPlaying = false;

        while (elapsed < fallDelay)
        {
            // Match the gameplay countdown, including pause. Do not queue missed sounds.
            if (Time.timeScale <= 0f)
            {
                yield return null;
                continue;
            }
            bool urgent = fallDelay - elapsed <= fallDelay * urgentRemainingFraction;
            TickCrack(ref crackAudioSource, crackSound, crackVolume, crackWaitRange,
                ref crackPlaying, ref crackWait);
            if (urgent)
                TickCrack(ref urgentCrackAudioSource, urgentCrackSound, urgentCrackVolume,
                    urgentCrackWaitRange, ref urgentCrackPlaying, ref urgentCrackWait);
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
        StopCracks();
        if (audioSource != null && fallSound != null)
            audioSource.PlayOneShot(fallSound, fallVolume);
    }

    private void TickCrack(ref AudioSource source, AudioClip clip, float volume,
        Vector2 waitRange, ref bool playing, ref float waitRemaining)
    {
        // A paused source reports isPlaying == false; do not mistake that for completion.
        if (clip == null || crackAudioPaused) return;
        if (playing)
        {
            if (source != null && source.isPlaying) return;
            playing = false;
            float minimum = Mathf.Max(0f, Mathf.Min(waitRange.x, waitRange.y));
            float maximum = Mathf.Max(minimum, Mathf.Max(waitRange.x, waitRange.y));
            waitRemaining = Random.Range(minimum, maximum);
            return;
        }

        waitRemaining -= Time.deltaTime;
        if (waitRemaining > 0f) return;
        PlayCrack(ref source, clip, volume);
        playing = true;
    }

    private void PlayCrack(ref AudioSource source, AudioClip clip, float volume)
    {
        if (clip == null) return;
        if (source == null)
        {
            source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            if (audioSource != null)
                source.outputAudioMixerGroup = audioSource.outputAudioMixerGroup;
        }
        // Independent layers overlap, but each waits for its own clip to finish.
        source.clip = clip;
        source.volume = volume;
        source.Play();
    }

    private void Update()
    {
        if (crackAudioSource == null && urgentCrackAudioSource == null) return;
        bool paused = Time.timeScale <= 0f;
        if (paused == crackAudioPaused) return;
        crackAudioPaused = paused;
        SetCrackPaused(crackAudioSource, paused);
        SetCrackPaused(urgentCrackAudioSource, paused);
    }

    private static void SetCrackPaused(AudioSource source, bool paused)
    {
        if (source == null) return;
        if (paused) source.Pause();
        else source.UnPause();
    }

    private void StopCracks()
    {
        if (crackAudioSource != null) crackAudioSource.Stop();
        if (urgentCrackAudioSource != null) urgentCrackAudioSource.Stop();
        crackAudioPaused = false;
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        StopCracks();
    }

    public void ResetPlatform()
    {
        CaptureInitialState();
        StopAllCoroutines();
        StopCracks();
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
