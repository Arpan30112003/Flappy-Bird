using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour {


    [SerializeField] private Text scoreText;
    [SerializeField] private GameObject gameOverImage;
    [SerializeField] private GameObject startGameImage;
    [SerializeField] private GameObject playButton;
    [SerializeField] private GameObject restartButton;

    [SerializeField] private PlayerCollision playerCollision;
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private ScoreEventSO scoreEventSO;



    private void Start() {
        Time.timeScale = 0f;
        gameOverImage.SetActive(false);
        restartButton.SetActive(false);
        scoreText.enabled = false;
        scoreManager = GetComponent<ScoreManager>();


        playerCollision.OnColliding += Player_OnColliding;
        scoreEventSO.OnScoreChanged += ScoreEventSO_OnScoreChanged;
       // ScoringZone.OnScoreChanged += ScoringZone_OnScoreChanged;
    }

    private void ScoreEventSO_OnScoreChanged(object sender, ScoreEventSO.OnScoreChangedEventArgs e) {
        scoreText.text = e.finalScore.ToString();
    }

    //private void ScoringZone_OnScoreChanged(object sender, ScoringZone.OnScoreChangedEventArgs e) {
    //    scoreText.text =e.score.ToString();
    //}

    private void Player_OnColliding(object sender, System.EventArgs e) {
        gameOverImage.SetActive(true);
        restartButton.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Play() {
        Time.timeScale = 1.0f;
        playButton.SetActive(false);
        startGameImage.SetActive(false);
        scoreText.enabled = true;
    }
    public void Restart() {
        Time.timeScale = 1.0f;
        restartButton.SetActive(false);
        gameOverImage.SetActive(false);
        scoreManager.ResetScore();
        SceneManager.LoadScene(0);
    }

    private void OnDisable() {
       // ScoringZone.OnScoreChanged -= ScoringZone_OnScoreChanged;
        playerCollision.OnColliding -= Player_OnColliding;
        scoreEventSO.OnScoreChanged -= ScoreEventSO_OnScoreChanged;
    }
}
