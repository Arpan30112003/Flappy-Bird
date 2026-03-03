using System;
using UnityEngine;

public class PlayerController : MonoBehaviour {


    [SerializeField] private float thrust;
    Rigidbody2D rb;

    void Start() {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Jump() {
        rb.linearVelocity = Vector2.up * thrust;
    }

}
