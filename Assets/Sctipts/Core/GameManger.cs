using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; 
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public BallSpawner spawner;

    [Header("UI")]
    public TextMeshProUGUI scoreText;      
    public TextMeshProUGUI bestScoreText;  
    private int currentScore = 0;
    private int bestScore = 0;

    [Header("Main Menu")]
    public GameObject mainMenuCanvas; 
    private bool isGameStarted = false;

    [Header("Line Settings")]
    public Transform aimLine;     
    public float lineY = 4.0f;    

    [Header("Spawn Settings")]
    public float ballSpawnY = 5.0f; 
    public float minX = -2.6f;   
    public float maxX = 2.6f;    
    public float spawnCooldown = 0.5f;

    private GameObject currentBall; 
    private bool isHolding = false;
    private bool isDragging = false; 
    private float nextSpawnTime = 0f;
    private float lastDropX = 0f; 

    [Header("Lose Settings")]
    public Vector2 loseZoneCenter; 
    public Vector2 loseZoneSize = new Vector2(5f, 1f); 
    public float timeToLose = 3.0f; 
    private float loseTimer = 0f;
    private bool isGameOver = false;

    [Header("Audio")]
    public AudioSource audioSource; 
    public AudioClip dropClip;
    public AudioClip loseClip;

    [Header("Menus")]
    public GameObject pauseMenuPanel; 
    public GameObject gameOverPanel;    
    public TextMeshProUGUI finalScoreText; 
    private bool isPaused = false;

    void Awake()
    {
        Instance = this;
        bestScore = PlayerPrefs.GetInt("Рекорд", 0);
    }
    void Start()
    {
        Time.timeScale = 1f;
        UpdateScoreUI();
        
    }
    
    public void QuitGame()
    {
        #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
        #else
                // Для работы в готовом .exe файле
                Application.Quit();
        #endif
    }
    
    public void StartGame()
    {
        isGameStarted = true;
        if (mainMenuCanvas != null) mainMenuCanvas.SetActive(false);
        PrepareNextBall();
    }
    public void AddScore(int level)
    {
        currentScore += (level + 1); 
        if (currentScore > bestScore)
        {
            bestScore = currentScore;
            PlayerPrefs.SetInt("Рекорд", bestScore); 
        }
        UpdateScoreUI();
    }
    void UpdateScoreUI()
    {
        if (scoreText != null) scoreText.text = "Баллы: " + currentScore;
        if (bestScoreText != null) bestScoreText.text = "Рекорд: " + bestScore;
    }
    void Update()
    {
        if (!isGameStarted) return; 
        if (Input.GetKeyDown(KeyCode.L)) StartCoroutine(GameOverRoutine()); 
        if (isGameOver || isPaused) return;
        if (isHolding && currentBall != null)
        {
            if (Input.GetMouseButtonDown(0)) isDragging = true;
            if (isDragging && Input.GetMouseButton(0)) UpdateBallPosition();
            if (Input.GetMouseButtonUp(0) && isDragging)
            {
                isDragging = false;
                DropBall();
            }
        }
        else if (Time.time >= nextSpawnTime && currentBall == null)
        {
            PrepareNextBall();
        }
        CheckLoseCondition();
    }
    void PrepareNextBall()
    {
        int randomType = Random.Range(0, 3);
        Vector3 startPos = new Vector3(lastDropX, ballSpawnY, 0f);
        currentBall = spawner.SpawnBall(randomType, startPos);
        if (currentBall == null) return;
        if (aimLine != null) aimLine.position = new Vector3(lastDropX, lineY, 0f);
        Rigidbody2D rb = currentBall.GetComponent<Rigidbody2D>();
        if (rb != null) rb.simulated = false; 
        isHolding = true;
    }
    void UpdateBallPosition()
    {
        float x = GetMouseX();
        currentBall.transform.position = new Vector3(x, ballSpawnY, 0f);
        if (aimLine != null) aimLine.position = new Vector3(x, lineY, 0f);
        lastDropX = x;
    }
    float GetMouseX()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        return Mathf.Clamp(mousePos.x, minX, maxX);
    }
    void DropBall()
    {
        isHolding = false;
        lastDropX = currentBall.transform.position.x;
        Rigidbody2D rb = currentBall.GetComponent<Rigidbody2D>();
        if (rb != null) rb.simulated = true;
        if (audioSource != null && dropClip != null) audioSource.PlayOneShot(dropClip);
        currentBall = null;
        nextSpawnTime = Time.time + spawnCooldown;
    }
    void CheckLoseCondition()
    {
        if (isGameOver) return;
        Collider2D[] hitColliders = Physics2D.OverlapBoxAll(loseZoneCenter, loseZoneSize, 0f);
        bool foundStuckBall = false;
        foreach (var col in hitColliders) 
        {
            if (col.GetComponent<ItemBase>() != null) 
            {
                Rigidbody2D rb = col.attachedRigidbody;
                if (rb != null && rb.simulated && rb.linearVelocity.magnitude < 0.2f) 
                {
                    foundStuckBall = true;
                    break; 
                } 
            }
        }
        if (foundStuckBall) 
        {
            loseTimer += Time.deltaTime;
            if (loseTimer >= timeToLose) StartCoroutine(GameOverRoutine());
        } 
        else 
        {
            loseTimer = Mathf.MoveTowards(loseTimer, 0f, Time.deltaTime);
        }
    }
    IEnumerator GameOverRoutine()
    {
        if (isGameOver) yield break;
        isGameOver = true;
        if (audioSource != null && loseClip != null)
        {
            audioSource.PlayOneShot(loseClip);
        }
        yield return new WaitForSecondsRealtime(1.0f); 
        Time.timeScale = 0f; 
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            if (finalScoreText != null)
                finalScoreText.text = "Общий счет: " + currentScore;
        }
    }
    public void RestartGame()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void ExitToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void TogglePause()
    {
        if (isGameOver || !isGameStarted) return; 

        isPaused = !isPaused;
        if (isPaused)
        {
            Time.timeScale = 0f; 
            pauseMenuPanel.SetActive(true);
        }
        else
        {
            Time.timeScale = 1f; 
            pauseMenuPanel.SetActive(false);
        }
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(loseZoneCenter, loseZoneSize);
    }
}