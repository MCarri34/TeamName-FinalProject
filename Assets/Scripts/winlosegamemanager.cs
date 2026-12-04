using UnityEngine;
using UnityEngine.SceneManagement;

public class WinLoseGameManager : MonoBehaviour,　IDataManagement
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void SaveData(ref GameData data)
    {
        data.currentLevel = "Tutorial";
        Debug.Log(data.currentLevel);
    }

    public void LoadData(GameData data)
    {
    }
}
