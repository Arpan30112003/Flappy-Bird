using System;
using UnityEngine;

public class PipeDestroyer : MonoBehaviour {

    [SerializeField] private PipeSpawner pipeSpawner;

    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.TryGetComponent<ObjectType>(out ObjectType type)) {
            if (type.tagType == ObjectType.TagType.Pipe) {
                pipeSpawner.ReturnObjectToPool(collision.gameObject);
            }
        }
    }
}