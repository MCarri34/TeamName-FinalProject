using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour, IDataManagement
{
   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void SaveData(ref GameData data)
    {
        string sceneName = SceneManager.GetActiveScene().name;
        if (GameData.IsGameplayLevel(sceneName)) data.currentLevel = sceneName;
    }

    public void LoadData(GameData data)
    {
    }
}
