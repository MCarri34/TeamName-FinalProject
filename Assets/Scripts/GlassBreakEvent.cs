
using UnityEngine;

public class GlassBreakEvent : MonoBehaviour
{
    [Header("Glass Particle System")]
    public ParticleSystem glassShards;

    [Header("Trail")]
    public ParticleSystem fallingTrail;
    [Tooltip("World-space height offset of the speed-line emission area above the player.")]
    public float fallingTrailWorldOffsetY = 0.45f;

    [Header("Audio")]
    public AudioSource sfxSource;
    public AudioClip glassBreakSound;


    public AudioSource windSource;
    public AudioClip fallingWindSound;

    [Range(0f, 1f)] public float glassVolume = 1f;
    [Range(0f, 1f)] public float windVolume = 1f;

    [Header("Simulation Speeds")]
    public float burstSpeed = 1.8f;
    public float slowSpeed = 0.15f;
    public float normalSpeed = 1.0f;

    private void LateUpdate()
    {
        UpdateFallingTrailPosition();
    }

    private void UpdateFallingTrailPosition()
    {
        if (fallingTrail != null && fallingTrail.transform != transform)
        {
            fallingTrail.transform.position =
                transform.position + Vector3.up * fallingTrailWorldOffsetY;
        }
    }

    public void BreakGlass()
    {
        if (sfxSource != null && glassBreakSound != null)
            sfxSource.PlayOneShot(glassBreakSound, glassVolume);

        if (glassShards == null) return;

        glassShards.Stop(
            true,
            ParticleSystemStopBehavior.StopEmittingAndClear
        );

        SetSpeed(burstSpeed);
        glassShards.Play();
    }

    public void SlowGlass()
    {
        SetSpeed(slowSpeed);
    }

    public void ResumeGlass()
    {
        SetSpeed(normalSpeed);
    }

    public void StartFallingTrail()
    {
        UpdateFallingTrailPosition();
        if (fallingTrail != null && !fallingTrail.isPlaying)
            fallingTrail.Play();

        if (windSource == null || fallingWindSound == null)
            return;

        if (windSource.isPlaying) return;

        windSource.clip = fallingWindSound;
        windSource.volume = windVolume;
        windSource.loop = true;
        windSource.Play();
    }

    public void StopFallingSound()
    {
        // The impact ends the simulated fall as well as its wind sound.
        if (fallingTrail != null)
            fallingTrail.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        if (windSource != null)
            windSource.Stop();
    }

    private void OnDisable()
    {
        StopFallingSound();
    }

    private void SetSpeed(float speed)
    {
        if (glassShards == null) return;

        var main = glassShards.main;
        main.simulationSpeed = speed;
    }
}


