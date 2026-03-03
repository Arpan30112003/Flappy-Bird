using UnityEngine;

public class ObjectType : MonoBehaviour {

    public TagType tagType;
    public enum TagType {
        Score,
        Obstacle,
        Pipe
    }
}