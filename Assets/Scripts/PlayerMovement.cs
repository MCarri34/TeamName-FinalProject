using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.Localization.Components;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private PlayerAudio playerAudio;
    [SerializeField] private GameObject doubleJumpIcon;
    [SerializeField] private ParticleSystem jumpParticle;
    [SerializeField] private Transform jumpParticleSpawn;
    [SerializeField] private Transform landingParticleSpawn;
    [SerializeField] private ParticleSystem landingParticle;
    public enum PlayerState
    {
        Idle,
        Run,
        Jump,
        Fall,
        Dash,
        Slide,
        Crouch,
        Dead
    }
    Rigidbody2D rb;
    Vector2 movement;

    [Header("Movement")]
    public float moveSpeed = 5f;
    public float jumpForce = 7f;
    public float doubleJumpForce = 10f;
    private bool hasDoubleJumpPowerUp = false;
    private bool doubleJumpAvailable = false;


    /*
    [Header("Dash")]
    public float dashSpeed = 15;
    public float dashDuration = 0.18f;
    public float dashCooldown = 0.5f;
    public float dashTimer = 0f;
    private float dashCooldownTimer = 0f;
    */
    [Header("Number of Lives")]
    public int numberOfLives = 3;
    private int currentLives;
    [SerializeField] private TMP_Text livesText;

    private PlayerState currentState = PlayerState.Idle;
    private PlayerState previousState = PlayerState.Idle;
    bool isGrounded = false;

    // Keep track of which platform the player is standing on
    private GameObject currentGround;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (playerAudio == null) playerAudio = GetComponent<PlayerAudio>();

        if (doubleJumpIcon != null)
        {
            doubleJumpIcon.SetActive(false);
        }

        currentLives = numberOfLives;
        UpdateLivesText();
    }
    
    void OnEnable()
    {
        // Update the lives counter whenever the player spawns
        UpdateLivesText();
    }

    public void ResetForRespawn()
    {
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        movement = Vector2.zero;
        isGrounded = false;
        currentGround = null;
        currentState = PlayerState.Idle;
        previousState = PlayerState.Idle;
        ResetDoubleJump();
    }

    public void Loselife()
    {
        currentLives--;
        Debug.Log("Player lost a life. Remaining lives: " + currentLives);
        UpdateLivesText();

        if (currentLives <= 0)
        {
            SceneManager.LoadScene("Lose Screen");
        }

        if (currentLives > 0)
        {
            ResetForRespawn();
        }
    }

    public void UpdateLivesText()
    {
        if (livesText != null)
        {
            LocalizeStringEvent livesLocalization =
                livesText.GetComponent<LocalizeStringEvent>();

            if (livesLocalization != null)
            {
                // Set the current number of lives
                livesLocalization.StringReference.Arguments =
                    new object[] { currentLives };

                // Enable localization after setting the number
                livesLocalization.enabled = true;

                // Update the displayed text
                livesLocalization.RefreshString();
            }
        }
    }


    // Update is called once per frame
    void Update()
    {

        if (Keyboard.current == null)
        {
            movement = Vector2.zero;
            return;
        }

        //A and D, left and right
        movement = Vector2.zero;

        if (Keyboard.current.aKey.isPressed)
        {
            movement += Vector2.left;
        }

        if (Keyboard.current.dKey.isPressed)
        {
            movement += Vector2.right;
        }

        movement = movement.normalized;

        //Jump
        bool jumped = false;

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            if (isGrounded)
            {
                //Normal jump
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);

                rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
                spawnJumpParticle();

                isGrounded = false;
                jumped = true;
            }
            else if (hasDoubleJumpPowerUp && doubleJumpAvailable)
            {
                //One extra jump while in the air
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);

                rb.AddForce(Vector2.up * doubleJumpForce, ForceMode2D.Impulse);
                spawnJumpParticle();

                //One time only extra jump
                doubleJumpAvailable = false;

                if (doubleJumpIcon != null)
                {
                    doubleJumpIcon.SetActive(false);
                }

                jumped = true;
            }
        }

        if (jumped && playerAudio != null) playerAudio.PlayJump();
        UpdateState(jumped);
    }

    void UpdateState(bool jumped = false)
    {
        PlayerState nextState;

        if (jumped)
        {
            nextState = PlayerState.Jump;
        }
        else if (isGrounded)
        {
            nextState = movement.x == 0f ? PlayerState.Idle : PlayerState.Run;
        }
        else
        {
            nextState = rb.linearVelocity.y > 0f ? PlayerState.Jump : PlayerState.Fall;
        }

        if (nextState == currentState)
        {
            return;
        }

        previousState = currentState;
        currentState = nextState;
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(
            movement.x * moveSpeed,
            rb.linearVelocity.y
            );
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Check if the player touches a platform
        if (collision.gameObject.CompareTag("Ground"))
        {
            foreach (ContactPoint2D contact in collision.contacts)
            {
                // Only count landing on top of the platform
                if (contact.normal.y > 0.5f)
                {
                    isGrounded = true;

                    // Remember which platform we landed on
                    currentGround = collision.gameObject;
                    
                    spawnLandParticle();
                    // Play the piano sound when landing
                    if (playerAudio != null)
                    {
                        playerAudio.PlayLanding(collision.gameObject);
                    }

                    break;
                }
            }
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        // Only remove the grounded state when leaving
        // the platform the player was actually standing on
        if (collision.gameObject == currentGround)
        {
            isGrounded = false;
            currentGround = null;
        }
    }

    //Activate double jump power up
    public void ActivateDoubleJump()
    {
        hasDoubleJumpPowerUp = true;
        doubleJumpAvailable = true;

        if (doubleJumpIcon != null)
        {
            doubleJumpIcon.SetActive(true);
        }
    }

    //Detect power up
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("DoubleJump"))
        {
            ActivateDoubleJump();

            //Hide power up
            other.gameObject.SetActive(false);
        }
    }

    public void ResetDoubleJump()
    {
        hasDoubleJumpPowerUp = false;
        doubleJumpAvailable = false;

        if (doubleJumpIcon != null)
        {
            doubleJumpIcon.SetActive(false);
        }
    }

    private void spawnJumpParticle()
    {
        ParticleSystem newJumpParticle = Instantiate(jumpParticle, jumpParticleSpawn.position, jumpParticle.transform.rotation);
        newJumpParticle.Play(true);
    }

    private void spawnLandParticle()
    {
        ParticleSystem newLandParticle = Instantiate(landingParticle, landingParticleSpawn.position, landingParticle.transform.rotation);
        newLandParticle.Play(true);
    }
}
