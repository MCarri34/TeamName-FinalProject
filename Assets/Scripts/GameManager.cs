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
        data.currentLevel = SceneManager.GetActiveScene().name;
    }

    public void LoadData(GameData data)
    {
    }
}
