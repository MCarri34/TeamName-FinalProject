using System.Collections;
using UnityEngine;

// One manager per gameplay scene; references must not survive scene changes.
public class SpawnScript : MonoBehaviour
{
    public static SpawnScript Instance { get; private set; }

    [SerializeField] private PlayerMovement playerObj;
    [SerializeField] private ParticleSystem spawnParticle;
    [SerializeField] private ParticleSystem spawnParticleBurst;
    [SerializeField, Min(0f)] private float respawnDelay = 0.5f;
    [SerializeField, Min(0f)] private float maxParticleWait = 3f;

    [Header("Spawn Audio")]
    [Tooltip("Use an active source on the spawn manager. If missing or disabled, a local source is used automatically.")]
    [SerializeField] private AudioSource spawnAudioSource;
    [Tooltip("Played when the spawn animation starts after the respawn delay, including the initial spawn.")]
    [SerializeField] private AudioClip spawnSound;
    [SerializeField, Range(0f, 1f)] private float spawnVolume = 1f;

    private GameObject[] doubleJumpPowerUps;
    private Vector3 respawnPosition;
    private Coroutine respawnRoutine;
    private bool isRespawning;
    private FallingPlatform[] fallingPlatforms;
    private AudioSource fallbackSpawnAudioSource;
    public Checkpoint ActiveCheckpoint { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogError("Only one SpawnScript is allowed in a gameplay scene.", this);
            enabled = false;
            return;
        }
        Instance = this;
        respawnPosition = transform.position;
    }

    private void Start()
    {
        //Find all double jumps in scene
        doubleJumpPowerUps = GameObject.FindGameObjectsWithTag("DoubleJump");

        // Cache before gameplay so disabled platforms can also be restored on death.
        fallingPlatforms = FindObjectsByType<FallingPlatform>(FindObjectsInactive.Include);
        foreach (var platform in fallingPlatforms)
        {
            if (platform.gameObject.scene == gameObject.scene)
                platform.CaptureInitialState();
        }
        if (playerObj == null)
        {
            Debug.LogError("Assign the scene's PlayerMovement to SpawnScript.", this);
            return;
        }
        BeginRespawn(0f);
    }

    public bool IsPlayer(Collider2D other)
    {
        return playerObj != null && other.GetComponentInParent<PlayerMovement>() == playerObj;
    }

    public bool SetCheckpoint(Checkpoint checkpoint, Vector3 position)
    {
        if (checkpoint == null || checkpoint == ActiveCheckpoint || isRespawning)
            return false;
        ActiveCheckpoint = checkpoint;
        respawnPosition = position;
        checkpoint.SetActiveVisual(true);
        return true;
    }

    public void KillPlayer()
    {
        if (playerObj != null && !isRespawning) BeginRespawn(respawnDelay);
        playerObj.Loselife();
    }

    private void BeginRespawn(float delay)
    {
        isRespawning = true;
        playerObj.ResetForRespawn();
        playerObj.gameObject.SetActive(false);
        if (fallingPlatforms != null)
        {
            foreach (var platform in fallingPlatforms)
            {
                if (platform != null && platform.gameObject.scene == gameObject.scene)
                    platform.ResetPlatform();
            }
        }
        respawnRoutine = StartCoroutine(RespawnAfterDelay(delay));
    }

    private IEnumerator RespawnAfterDelay(float delay)
    {
        if (delay > 0f) yield return new WaitForSeconds(delay);
        PlaySpawnSound();
        if (spawnParticle != null)
        {
            spawnParticle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            spawnParticle.transform.position = respawnPosition;
            playerObj.transform.position = respawnPosition;
            spawnParticle.Play(true);
            float elapsed = 0f;
            while (spawnParticle != null && spawnParticle.IsAlive(true) && elapsed < maxParticleWait)
            {
                elapsed += Time.deltaTime;
                yield return null;
            }
            if (spawnParticle != null)
                spawnParticle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
        respawnRoutine = null;
        SpawnPlayer();
    }

    private void PlaySpawnSound()
    {
        if (spawnSound == null) return;

        var source = spawnAudioSource;
        // The player is deliberately inactive during this animation. Never enable
        // it just to play audio; use a source on the running spawn manager instead.
        if (source == null || !source.isActiveAndEnabled)
        {
            if (fallbackSpawnAudioSource == null)
            {
                fallbackSpawnAudioSource = gameObject.AddComponent<AudioSource>();
                fallbackSpawnAudioSource.playOnAwake = false;
                fallbackSpawnAudioSource.spatialBlend = 0f;
            }
            fallbackSpawnAudioSource.enabled = true;
            fallbackSpawnAudioSource.outputAudioMixerGroup =
                source != null ? source.outputAudioMixerGroup : null;
            source = fallbackSpawnAudioSource;
        }
        source.PlayOneShot(spawnSound, spawnVolume);
    }

    public void SpawnPlayer()
    {
        if (playerObj == null) return;
        if (respawnRoutine != null) StopCoroutine(respawnRoutine);
        respawnRoutine = null;
        playerObj.transform.position = respawnPosition;
        playerObj.ResetForRespawn();
        playerObj.gameObject.SetActive(true);
        isRespawning = false;
        //Bring all Double Jump power-ups back
        foreach (GameObject powerUp in doubleJumpPowerUps)
        {
            if (powerUp != null)
            {
                powerUp.SetActive(true);
            }
        }
        if (spawnParticleBurst != null)
        {
            spawnParticleBurst.transform.position = respawnPosition;
            spawnParticleBurst.Play(true);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
