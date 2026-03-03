using UnityEngine;

public class PipesMovement : MonoBehaviour {

    [SerializeField] private float speed = 0.65f;

    private void Update() {
        transform.position += Vector3.left * speed * Time.deltaTime;
    }

}
 