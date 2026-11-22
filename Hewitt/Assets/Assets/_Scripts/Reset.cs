using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Reset : MonoBehaviour
{
    [Header("References")]
    public SaveSystem saveSystem;

    [Header("Default Starting Values")]
    public Vector3 startingPosition = Vector3.zero;
    public int defaultHealth = 100;
    public int defaultScore = 0;

    [Header("Reset Options")]
    [Tooltip("If true, reloads the active scene after deleting the save file.")]
    public bool reloadCurrentScene = true;

    private string saveFilePath;

    private void Awake()
    {
        // Must match the exact file name used in SaveSystem.cs
        saveFilePath = Path.Combine(Application.persistentDataPath, "savegame.json");
    }

    public void ResetGame()
    {
        // 1. Delete the save file from disk if it exists
        if (File.Exists(saveFilePath))
        {
            File.Delete(saveFilePath);
            Debug.Log("Save file deleted.");
        }

        // 2. Option A: Reload the entire scene (cleanest way to reset enemies, items, and physics)
        if (reloadCurrentScene)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }

        // 2. Option B: Manually reset values in-memory without reloading the scene
        if (saveSystem != null)
        {
            saveSystem.currentHealth = defaultHealth;
            saveSystem.currentScore = defaultScore;

            if (saveSystem.playerTransform != null)
            {
                CharacterController controller = saveSystem.playerTransform.GetComponent<CharacterController>();
                if (controller != null) controller.enabled = false;

                saveSystem.playerTransform.position = startingPosition;

                if (controller != null) controller.enabled = true;
            }
        }

        Debug.Log("Game state reset to default values.");
    }
}

