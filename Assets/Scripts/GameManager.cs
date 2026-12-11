using UnityEngine;

/// <summary>
/// Tracks the score, spawns enemies at the spawn points, and ends the game
/// when the player wins (reaches winScore) or loses (dies).
/// </summary>
public class GameManager : MonoBehaviour
{
    private static GameManager instance;

    [SerializeField] private int winScore = 50;
    [SerializeField] private float spawnInterval = 2f;
    [SerializeField] private GameObject[] enemyPrefabs;
    [SerializeField] private Transform playerTransform;

    private Transform[] spawnLocations;
    private int score = 0;
    private float spawnTimer = 0f;
    private bool isGameOver = false;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public static GameManager GetInstance()
    {
        return instance;
    }

    void Start()
    {
        GameObject[] spawnObjects = GameObject.FindGameObjectsWithTag("SpawnPoint");// TODO: Fill spawnLocations with every spawn point in the scene.
        spawnLocations = new Transform[spawnObjects.Length];
        for (int i = 0; i < spawnObjects.Length; i++)
        {
            spawnLocations[i] = spawnObjects[i].transform;
        }
        //       Hint: Finding objects by their tag gives you GameObjects, but spawnLocations holds Transforms.
    }

    void Update()
    {
        if (isGameOver) return;
        spawnTimer += Time.deltaTime;
        if (spawnTimer >= spawnInterval)
        {
            SpawnEnemy();
            spawnTimer = 0f;
        }
        // TODO: Call SpawnEnemy() every spawnInterval seconds until the game is over.
        //       Hint: Use spawnTimer to count up the time that has passed, and reset it after each spawn.
    }

    /// <summary>
    /// Called by the player whenever they pick up a coin.
    /// </summary>
    public void AddScore(int value)
    {
        if (isGameOver) return; // TODO: Add value to the score and log it.
        score += value;
        Debug.Log("score: " + score);

        if (score >= winScore)
        {
            WinGame();
        }
        // TODO: Call WinGame() when the score reaches winScore.
    }

    /// <summary>
    /// Spawns one random enemy at one random spawn point and points it at the player.
    /// </summary>
    public void SpawnEnemy()
    {
        if (enemyPrefabs.Length == 0 || spawnLocations.Length == 0) return;// TODO: Spawn a random enemy from enemyPrefabs at a random spawn location.
        int randomEnemyIndex = Random.Range(0, enemyPrefabs.Length); //       Hint: With ints, Random.Range never returns its max value, so the array's Length is safe to use.
        int randomSpawnIndex = Random.Range(0, spawnLocations.Length);
        GameObject newEnemy = Instantiate(enemyPrefabs[randomEnemyIndex], spawnLocations[randomSpawnIndex].position, Quaternion.identity);
        Enemy enemyScript = newEnemy.GetComponent<Enemy>();
        if (enemyScript != null)
        {
            enemyScript.SetTarget(playerTransform);
        }
        // TODO: Set the new enemy's target to the player.
    }

    /// <summary>
    /// Called by the player when their health reaches zero.
    /// </summary>
    public void PlayerDied()
    {
        if (isGameOver) return;// TODO: End the game and log that the player lost.
        isGameOver = true;
        Debug.Log("Game Over! You SUC!");
    }


    private void WinGame()
    {
        if (isGameOver) return;// TODO: End the game and log that the player won.
        isGameOver = true;
        Debug.Log("You WIN!");
    }


    public int GetScore()
    {
        return score;
    }

    public bool IsGameOver()
    {
        return isGameOver;
    }
    public Transform GetPlayer()
    {
         return playerTransform; 
    }
}
