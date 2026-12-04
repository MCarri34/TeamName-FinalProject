using UnityEngine;

[System.Serializable]

public class GameData 
{
    public string currentLevel;

    // Save/load whitelist: add each new gameplay scene's exact name here
    // Keep menu and win/lose scenes out so they cannot replace playable progress.
    private static readonly string[] GameplayScenes =
    {
        "Tutorial", "Maze", "Falling Platform Ryle Test"
    };

    public static bool IsGameplayLevel(string sceneName)
    {
        return System.Array.IndexOf(GameplayScenes, sceneName) >= 0;
    }

    public GameData()
    {
        this.currentLevel = "Tutorial";
    }
}
