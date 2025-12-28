using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public enum GameState { Playing, Paused }
    public GameState CurrentState { get; private set; }

    [Header("Grid Scaling")]
    public int baseSize = 40;
    public int sizeIncrease = 5;
    public Vector2Int currentGridSize;

    public int currentXP { get; private set; }
    public int xpToNextLevel = 100;

    [Header("References")]
    public RandomTilemap1 randomTilemap; // drag your RandomTilemap1 object here in the first scene
    public GameObject playerPrefab;       // assign your player prefab here
    private GameObject currentPlayer;     // keeps track of the current player instance

    private int lastSceneIndex = -1;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadProgress();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        SetState(GameState.Playing);
        UpdateTilemapSize();
    }

    public void SetState(GameState newState)
    {
        CurrentState = newState;
        Time.timeScale = (newState == GameState.Paused) ? 0f : 1f;
    }

    public void TogglePause()
    {
        SetState(CurrentState == GameState.Playing ? GameState.Paused : GameState.Playing);
    }

    // --- SCENE CHANGE HANDLER ---
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log($"Scene loaded: {scene.name} ({scene.buildIndex})");

        // Increase grid size only if it’s a *different* scene
        if (lastSceneIndex != -1 && scene.buildIndex != lastSceneIndex)
        {
            IncreaseGridSize();
        }

        lastSceneIndex = scene.buildIndex;

        // Update RandomTilemap reference if it's in the new scene
        if (randomTilemap == null)
            randomTilemap = FindObjectOfType<RandomTilemap1>();

        UpdateTilemapSize();
    }

    // --- GRID SIZE MANAGEMENT ---
    private void IncreaseGridSize()
    {
        currentGridSize += new Vector2Int(sizeIncrease, sizeIncrease);
        SaveProgress();
        Debug.Log($"Grid size increased to: {currentGridSize.x}x{currentGridSize.y}");
    }

    private void UpdateTilemapSize()
    {
        if (randomTilemap != null)
        {
            randomTilemap.gridSize = currentGridSize;
            randomTilemap.GenerateLevel();

            Debug.Log($"Tilemap grid updated to: {currentGridSize.x}x{currentGridSize.y}");

            SpawnPlayerAtCenter();
        }
        else
        {
            Debug.LogWarning("RandomTilemap1 not found in scene!");
        }
    }

    private void SpawnPlayerAtCenter()
    {
        // Find the player in the scene if currentPlayer is null
        if (currentPlayer == null)
            currentPlayer = GameObject.FindWithTag("Player");

        if (currentPlayer == null)
        {
            Debug.LogWarning("No player found in scene or prefab assigned!");
            return;
        }

        // Correct center calculation
        float centerX = (currentGridSize.x - 1) / 2f + 1.5f;
        float centerY = (currentGridSize.y - 1) / 2f + 1.5f;

        currentPlayer.transform.position = new Vector3(centerX, centerY, 0f);
        Debug.Log($"Player moved to center: {currentPlayer.transform.position}");
    }

    // --- XP SYSTEM ---
    public void AddXP(int amount)
    {
        currentXP += amount;
        if (currentXP >= xpToNextLevel)
        {
            currentXP -= xpToNextLevel;
            Debug.Log("XP threshold reached! Level up!");
        }
        SaveProgress();
    }

    // --- SAVE / LOAD ---
    private void SaveProgress()
    {
        PlayerPrefs.SetInt("GridX", currentGridSize.x);
        PlayerPrefs.SetInt("GridY", currentGridSize.y);
        PlayerPrefs.SetInt("PlayerXP", currentXP);
        PlayerPrefs.Save();
    }

    private void LoadProgress()
    {
        int x = PlayerPrefs.GetInt("GridX", baseSize);
        int y = PlayerPrefs.GetInt("GridY", baseSize);
        currentGridSize = new Vector2Int(x, y);
        currentXP = PlayerPrefs.GetInt("PlayerXP", 0);
    }

    public void ResetProgress()
    {
        currentGridSize = new Vector2Int(baseSize, baseSize);
        currentXP = 0;
        PlayerPrefs.DeleteKey("GridX");
        PlayerPrefs.DeleteKey("GridY");
        PlayerPrefs.DeleteKey("PlayerXP");
    }
}
