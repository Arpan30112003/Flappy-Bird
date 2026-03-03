using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Event/VoidEvent")]
public class VoidEventSO : ScriptableObject {

    public event EventHandler OnEventRaised;
    public void RaiseEvent() {
        OnEventRaised?.Invoke(this, EventArgs.Empty);
    }
}