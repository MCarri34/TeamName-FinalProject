
using UnityEngine;

public class TutorialUI : MonoBehaviour
{
    [SerializeField] private GameObject tutorialPanel;
    [SerializeField] private GameObject helpButton;

    void Start()
    {
        //Show tutorial when scene starts
        tutorialPanel.SetActive(true);

        //Hide help button until tutorial is closed
        helpButton.SetActive(false);

        //Stop game while tutorial panel open
        Time.timeScale = 0f;
    }

    public void CloseTutorial()
    {
        tutorialPanel.SetActive(false);
        helpButton.SetActive(true);

        //Start game
        Time.timeScale = 1f;
    }

    public void OpenTutorial()
    {
        tutorialPanel.SetActive(true);
        helpButton.SetActive(false);
    }
}