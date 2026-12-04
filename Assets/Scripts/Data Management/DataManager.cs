using Unity.VisualScripting;
using UnityEngine;
using System.Linq;
using System.Collections.Generic;
using System.IO;
using UnityEngine.SceneManagement;

public class DataManager : MonoBehaviour
{
    [Header("File Storage Config")]
    [SerializeField] private string fileName;

    public GameData gameData;
    public static DataManager Instance {get; private set;}

    private List<IDataManagement> dataManagementObjects; 

    private FileDataHandler dataHandler;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
         if (Instance != null && Instance != this)
        {
            Debug.LogError("Only one DataManager is allowed in a gameplay scene.", this);
            enabled = false;
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        dataHandler = new FileDataHandler(Application.persistentDataPath, fileName);
        dataManagementObjects = FindAllDataManagementObjects();
        LoadGame();
    }

    public void NewGame()
    {
        this.gameData = new GameData();
    }


    public void SaveGame()
    {
        foreach (IDataManagement dataManagementObject in dataManagementObjects)
        {
            dataManagementObject.SaveData(ref gameData);
        }

        // Get the current scene
        string currentScene = SceneManager.GetActiveScene().name;

        // Only save progress in gameplay scenes
        if (GameData.IsGameplayLevel(currentScene))
        {
            gameData.currentLevel = currentScene;
        }

        dataHandler.Save(gameData);

        Debug.Log("saved game data");
    }


    public void LoadGame()
    {
        this.gameData = dataHandler.Load();

        if (this.gameData == null)
        {
            Debug.Log("New save.");
            NewGame();
        }

        // Older saves may contain menu/result scenes instead of playable progress.
        if (!GameData.IsGameplayLevel(gameData.currentLevel))
            gameData.currentLevel = "Tutorial";

        foreach (IDataManagement dataManagementObject in dataManagementObjects)
        {
            dataManagementObject.LoadData(gameData);
        }

        Debug.Log("loaded game data");

    }

    private void OnApplicationQuit()
    {
        SaveGame();
    }

    private List<IDataManagement> FindAllDataManagementObjects()
    {
        IEnumerable<IDataManagement> dataManagementObjects = FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Exclude).OfType<IDataManagement>();

        return new List<IDataManagement>(dataManagementObjects);
    }
    
}
