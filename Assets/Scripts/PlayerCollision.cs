using System;
using UnityEngine;

public class PlayerCollision : MonoBehaviour {
    
    public event EventHandler OnColliding;
    public VoidEventSO voidEventSO;

    private void OnTriggerEnter2D(Collider2D other) {
        if (other.TryGetComponent<ObjectType>(out ObjectType type)) {
            if (type.tagType == ObjectType.TagType.Score) {
                if (voidEventSO != null) {
                    voidEventSO.RaiseEvent();
                }
            }
        }
    }
    private void OnCollisionEnter2D(Collision2D other) {
        //if (other.gameObject.CompareTag("Obstacle")) {
        //    OnColliding?.Invoke(this, EventArgs.Empty);
        //}
        if (other.gameObject.TryGetComponent<ObjectType>(out ObjectType type)) {
            if (type.tagType == ObjectType.TagType.Obstacle) {
                OnColliding?.Invoke(this, EventArgs.Empty);
            }
        }
    }
}