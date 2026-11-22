using System.IO;
using UnityEngine;

// 1. Plain C# class to hold the data you want to save
[System.Serializable]
public class GameData
{
    public Vector3 playerPosition;
    public int health;
    public int score;
}

// 2. MonoBehaviour script to handle saving and loading
public class SaveSystem : MonoBehaviour
{
    [Header("Target References")]
    public Transform playerTransform;

    [Header("Example Player Stats")]
    public int currentHealth = 100;
    public int currentScore = 0;

    private string saveFilePath;

    private void Awake()
    {
        // Sets a cross-platform safe path for the save file
        saveFilePath = Path.Combine(Application.persistentDataPath, "savegame.json");
    }

    public void SaveGame()
    {
        // Populate the data container
        GameData data = new GameData
        {
            playerPosition = playerTransform != null ? playerTransform.position : Vector3.zero,
            health = currentHealth,
            score = currentScore
        };

        // Convert to formatted JSON and write to disk
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(saveFilePath, json);

        Debug.Log($"Game saved to: {saveFilePath}");
    }

    public void LoadGame()
    {
        if (!File.Exists(saveFilePath))
        {
            Debug.LogWarning("No save file found to load.");
            return;
        }

        // Read from disk and convert back from JSON
        string json = File.ReadAllText(saveFilePath);
        GameData data = JsonUtility.FromJson<GameData>(json);

        // Apply loaded values back to the game
        currentHealth = data.health;
        currentScore = data.score;

        if (playerTransform != null)
        {
            // Temporarily disable CharacterController if present so it doesn't override position
            CharacterController controller = playerTransform.GetComponent<CharacterController>();
            if (controller != null) controller.enabled = false;

            playerTransform.position = data.playerPosition;

            if (controller != null) controller.enabled = true;
        }

        Debug.Log("Game loaded successfully.");
    }
}
