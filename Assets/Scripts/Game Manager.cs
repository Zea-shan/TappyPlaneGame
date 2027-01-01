using System.Collections;
using Unity.Mathematics;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour

{
    [SerializeField] private GameObject obstaclePrefab;
    [SerializeField] private float spawnTimer;
    [SerializeField] private float spawnTimerMax;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private Vector2 randomnessVector;
    public bool GameRunning;
    [SerializeField] private int score;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text gameOverScore;
    [SerializeField] private GameObject gameOverScreen;
    [SerializeField] private GameObject tapImage;
    

    public void AddScore()
    {
        score += 10;
        scoreText.text = "Score: " + score;
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   
    public IEnumerator SpawnObstacleRoutine()
    {
        while (GameRunning)
        {
            if (spawnTimer > 0)
            {
                spawnTimer -= Time.deltaTime;
            }
            else
            {
                spawnTimer = spawnTimerMax;
                float offset = UnityEngine.Random.Range(randomnessVector.x, randomnessVector.y);
                Vector2 spawnPosition = new Vector2(spawnPoint.position.x, spawnPoint.position.y + offset);
                Instantiate(obstaclePrefab, spawnPosition, Quaternion.identity);
            }
            yield return null;
        }
    }
    public void StartGame()
    {
            GameRunning = true;
                StartCoroutine(SpawnObstacleRoutine());
                tapImage.SetActive(false);

    }
    public void endGame()
    {
        GameRunning = false;
        scoreText.gameObject.SetActive(false);
        gameOverScore.text = "Score: " + score;
        gameOverScreen.SetActive(true);
    }
    public void restartGame()
    {
        SceneManager.LoadScene(0);
    }
}
