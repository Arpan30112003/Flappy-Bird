using UnityEngine;

public class ScoreManager : MonoBehaviour {

    [SerializeField] private ScoreEventSO scoreEventSO;
    [SerializeField] private VoidEventSO voidEventSO;

    private int score;
    public void AddScore() {
        score++;
    }
    public void ResetScore() {
        score = 0;
    }
    private void OnEnable() {
        if (voidEventSO != null) {
            voidEventSO.OnEventRaised += VoidEventSO_OnEventRaised;
        }
    }

    private void VoidEventSO_OnEventRaised(object sender, System.EventArgs e) {
        AddScore();
        if (scoreEventSO != null) {
            scoreEventSO.RaiseEvent(score);
        }
    }
}