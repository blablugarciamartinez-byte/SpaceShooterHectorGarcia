using System.Collections;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameInstance : MonoBehaviour
{
    public static GameInstance Instance { get; private set; }
    private int level = 1;
    private int lives = 3;
    private int ammo = 5;
    private int enemiesDestroyed = 0;
    private float levelDuration = 30f;
    private int enemiesMaxSpawn = 5;
    private int enemiesMinSpawn = 1;
    private float enemiesMinSpawnTime = 1f;
    private float enemiesMaxSpawnTime = 5f;
    private string gameOverText;
    private string buttonText;
    private string finishMessage;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(LevelCountdown());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetLives(int newLives)
    {
        lives = newLives;
    }
    public int GetLives()
    {
        return lives;
    }

    public void LevelPassed()
    {
        level ++;
        enemiesMaxSpawn++;
        if (level%2 == 0)
        {
            enemiesMaxSpawnTime -= 0.2f;
            levelDuration += 5;
        }
        else if(level%3 == 0)
        {
            enemiesMinSpawn++;
            enemiesMinSpawnTime -= 0.1f;
        }
    }

    public void GameOver()
    {
        gameOverText = "Game over";
        finishMessage = "Levels cleared: " + (level-1) + " Enemies Destroyed: " + enemiesDestroyed;
        buttonText = "Retry";
        SceneManager.LoadScene("GameOverScreen");
    }

    public int GetLevel()
    {
        return level;
    }

    public int GetAmmo()
    {
        return ammo;
    }
    public void SetAmmo(int newAmmo)
    {
        ammo = newAmmo;
    }

    public int GetEnemiesDestroyed()
    {
        return enemiesDestroyed;
    }
    public void EnemyDestroyed()
    {
        enemiesDestroyed++;
    }

    public float GetMaxSpawnTime()
    {
        return enemiesMaxSpawnTime;
    }
    public float GetMinSpawnTime()
    {
        return enemiesMinSpawnTime;
    }
    public int GetMaxSpawnAmount()
    {
        return enemiesMaxSpawn;
    }
    public int GetMinSpawnAmount()
    {
        return enemiesMinSpawn;
    }

    public string GetGameOverText()
    {
        return gameOverText;
    }
    public string GetButtonText()
    {
        return buttonText;
    }
    public string GetFinishMessage()
    {
        return finishMessage;
    }

    public void ResetStats()
    {
        level = 1;
        lives = 3;
        ammo = 5;
        enemiesDestroyed = 0;
        levelDuration = 30f;
        enemiesMaxSpawn = 5;
        enemiesMinSpawn = 1;
        enemiesMinSpawnTime = 1f;
        enemiesMaxSpawnTime = 5f;
    }

    public void RestartCoroutine()
    {
        StartCoroutine(LevelCountdown());
    }
    public void StopLevelCoroutine()
    {
        StopAllCoroutines();
    }

    IEnumerator LevelCountdown()
    {
        while (true)
        {
            yield return new WaitForSeconds(levelDuration);
            LevelPassed();
            gameOverText = "Level clear!";
            finishMessage = "";
            buttonText = "Next level";
            SceneManager.LoadScene("GameOverScreen");
        }
    }
}
