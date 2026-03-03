using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Event/Score Data")]
public class ScoreEventSO : ScriptableObject {

    public event EventHandler<OnScoreChangedEventArgs>OnScoreChanged;
    public class OnScoreChangedEventArgs : EventArgs { 
        public int finalScore;
    }

    public void RaiseEvent(int score) {
        OnScoreChanged?.Invoke(this, new OnScoreChangedEventArgs{
            finalScore = score
        });
    }
}