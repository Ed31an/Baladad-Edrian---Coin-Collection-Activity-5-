using UnityEngine;
using TMPro;
using System.Collections;

public class CoinCollection : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI missionText; 
    public TextMeshProUGUI coinText;
    public TextMeshProUGUI timerText;
    public GameObject victoryPanel;
    public GameObject gameOverPanel;
    public GameObject shinePrefab;

    [Header("Audio")]
    public AudioClip collectionSound; // Drag your coin sound here
    [Range(0, 1)] public float volume = 1f;

    [Header("Game State")]
    private int coinsCollected = 0;
    private float timeRemaining = 60f;
    private bool isGameActive = false;
    private bool isGameOver = false;

    void Start()
    {
        victoryPanel.SetActive(false);
        gameOverPanel.SetActive(false);
        StartCoroutine(MissionSequence());
    }

    IEnumerator MissionSequence()
    {
        Time.timeScale = 0;
        yield return new WaitForSecondsRealtime(3f);

        float duration = 1.5f;
        float currentTime = 0f;
        Color originalColor = missionText.color;

        while (currentTime < duration)
        {
            currentTime += Time.unscaledDeltaTime;
            float alpha = Mathf.Lerp(1f, 0f, currentTime / duration);
            missionText.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
            yield return null;
        }

        missionText.gameObject.SetActive(false);
        isGameActive = true;
        Time.timeScale = 1; 
    }

    void Update()
    {
        if (!isGameActive || isGameOver) return;

        if (timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;
            timerText.text = "Time: " + Mathf.CeilToInt(timeRemaining).ToString();
        }
        else
        {
            EndGame(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isGameActive || isGameOver) return;

        if (other.CompareTag("Coin"))
        {
            other.tag = "Untagged"; 
            
            coinsCollected++;
            coinText.text = "Coins: " + coinsCollected + "/30";
            
            // Play sound at the coin's position
            if (collectionSound != null)
            {
                AudioSource.PlayClipAtPoint(collectionSound, other.transform.position, volume);
            }

            Instantiate(shinePrefab, other.transform.position, Quaternion.identity);
            Destroy(other.gameObject);

            if (coinsCollected >= 30)
            {
                EndGame(true);
            }
        }
    }

    void EndGame(bool won)
    {
        isGameOver = true;
        isGameActive = false;
        Time.timeScale = 0;

        if (won)
            victoryPanel.SetActive(true);
        else
            gameOverPanel.SetActive(true);
    }
}