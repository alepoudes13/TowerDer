using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public int Balance { get; private set; }

    [Header("Balance settings")] 
    public GameConfig gameConfig;

    [Header("UI")] 
    public TextMeshProUGUI timer;
    public TextMeshProUGUI balanceText;
    public TextMeshProUGUI gameOverText;
    public GameObject gameOverPanel;

    [Header("Scene")] 
    public Transform enemySpawnPoint;

    [HideInInspector] public bool gameOver;
    [HideInInspector] public bool isDraggingTurret;
    
    private int _currentMonster;
    private int _countdown;

    public Action OnMoneyUpdate;

    private void OnEnable()
    {
        gameOverPanel.SetActive(false);
        StartCoroutine(TimerCoroutine());
        StartCoroutine(SpawnEnemiesCoroutine());
        ChangeBalance(gameConfig.initialBalance);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.S)) {
            SceneManager.LoadScene("Scenes/Settings");
        }
    }

    IEnumerator SpawnEnemiesCoroutine()
    {
        yield return new WaitForSecondsRealtime(gameConfig.spawnDelay);
        while (!gameOver) {

            if(gameConfig.enemyPattern[_currentMonster] != null)
                Instantiate(gameConfig.enemyPattern[_currentMonster], enemySpawnPoint.position, Quaternion.identity);

            _currentMonster++;
            _currentMonster %= gameConfig.enemyPattern!.Count;

            yield return new WaitForSecondsRealtime(gameConfig.spawnFrequency);
        }
    }

    IEnumerator TimerCoroutine()
    {
        _countdown = gameConfig.levelDuration;
        while (_countdown-- > 0 && !gameOver) {
            yield return new WaitForSecondsRealtime(1f);
            
            int minute = _countdown / 60;
            int sec = _countdown % 60;
            timer.text = $"{minute}:{sec}";
        }
        
        Victory();
    }

    private void Victory()
    {
        gameOver = true;
        Time.timeScale = 0f;
        gameOverText.text = "Victory!";
        gameOverPanel.SetActive(true);
    }

    public void Loss()
    {
        gameOver = true;
        Time.timeScale = 0f;
        gameOverText.text = "Game Over...";
        gameOverPanel.SetActive(true);
    }
    
    public void ChangeBalance(int delta)
    {
        Balance += delta;
        balanceText.text = Balance.ToString();
        OnMoneyUpdate?.Invoke();
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
