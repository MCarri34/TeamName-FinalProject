using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class FallingPlatform : MonoBehaviour
{
    [SerializeField, Min(0f)] private float fallDelay = 3f;
    [SerializeField] private float fallingGravity = 2f;

    private Rigidbody2D rb;
    private Vector3 initialPosition;
    private Quaternion initialRotation;
    private bool initialActive;
    private bool initialized;
    private bool triggered;

    private void Awake() => CaptureInitialState();

    // Called by the spawn manager for initially inactive platforms too.
    public void CaptureInitialState()
    {
        if (initialized) return;
        initialized = true;
        rb = GetComponent<Rigidbody2D>();
        initialPosition = transform.position;
        initialRotation = transform.rotation;
        initialActive = gameObject.activeSelf;
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (!triggered && collision.gameObject.CompareTag("Player"))
            StartCoroutine(Falling());
    }

    public IEnumerator Falling()
    {
        if (triggered) yield break;
        triggered = true;
        yield return new WaitForSeconds(fallDelay);
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = fallingGravity;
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
        gameObject.SetActive(initialActive);
    }
}
