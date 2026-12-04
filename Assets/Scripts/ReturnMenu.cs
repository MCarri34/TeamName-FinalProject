using UnityEngine.SceneManagement;
using UnityEngine;

public class ReturnMenu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ReturnToMenu()
    {
        DataManager.Instance.SaveGame();
        SceneManager.LoadScene("MainMenu");
    }
}
