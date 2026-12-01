using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Keep this on an active Canvas/controller object, not an icon hidden on use.
[RequireComponent(typeof(RevealPlatform))]
public class RevealItem : MonoBehaviour
{
    [SerializeField, Min(0.01f)] private float duration = 3f;
    [SerializeField, Min(0)] private int remainingUses = 3;

    [Header("Button UI")]
    [SerializeField] private Button useButton;
    [Tooltip("Optional: automatically finds the TMP text under Use Button when empty.")]
    [SerializeField] private TMP_Text countText;
    private Text legacyCountText;

    private RevealPlatform revealPlatform;
    private Coroutine revealRoutine;
    public bool IsActive { get; private set; }
    public int RemainingUses => remainingUses;

    private void Awake()
    {
        revealPlatform = GetComponent<RevealPlatform>();
        if (useButton == null) useButton = GetComponentInParent<Button>(true);
        if (useButton != null && countText == null)
        {
            countText = useButton.GetComponentInChildren<TMP_Text>(true);
            if (countText == null)
                legacyCountText = useButton.GetComponentInChildren<Text>(true);
        }
        RefreshUI();
    }

    // Bind this method to the Canvas Button's On Click event.
    public void Use()
    {
        // Repeated clicks do not stack effects or restart the timer.
        if (!isActiveAndEnabled || IsActive || remainingUses <= 0) return;
        if (revealPlatform == null)
            revealPlatform = GetComponent<RevealPlatform>();
        if (revealPlatform == null) return;

        IsActive = true;
        remainingUses--;
        RefreshUI();
        revealPlatform.BeginReveal();
        revealRoutine = StartCoroutine(EndAfterDuration());
    }

    private IEnumerator EndAfterDuration()
    {
        // Use gameplay time: pausing the game also pauses this duration.
        yield return new WaitForSeconds(Mathf.Max(0.01f, duration));
        revealRoutine = null;
        EndEffect();
    }

    private void OnDisable()
    {
        if (revealRoutine != null)
        {
            StopCoroutine(revealRoutine);
            revealRoutine = null;
        }
        EndEffect();
    }

    private void EndEffect()
    {
        if (!IsActive) return;
        IsActive = false;
        if (revealPlatform != null) revealPlatform.EndReveal();
        RefreshUI();
    }

    private void RefreshUI()
    {
        string count = remainingUses.ToString();
        if (countText != null) countText.text = count;
        if (legacyCountText != null) legacyCountText.text = count;
        if (useButton == null) return;

        useButton.interactable = !IsActive && remainingUses > 0;
        // Keep the last use visible until EndReveal has restored the camera.
        if (remainingUses <= 0 && !IsActive)
            useButton.gameObject.SetActive(false);
    }
}
