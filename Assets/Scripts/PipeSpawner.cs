using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    [SerializeField] private Vector2 minPosition;
    [SerializeField] private Vector2 maxPosition;
    [SerializeField] private GameObject pipe;
    [SerializeField] private int numberOfPipes;

    private bool isSpawning = true;
    private List<GameObject> instantiatedPipe = new List<GameObject>();


    void Start()
    {
        ObjectInstantiate();
        //InvokeRepeating("Spawn", 0.2f, 1f);
        StartCoroutine(PipeSpawn());
    }

    /// <summary>
    /// This Will Instantiate the pipes before the start of the game
    /// </summary>
    public void ObjectInstantiate() {
        for (int i = 0; i < numberOfPipes; i++) {
            GameObject obj = Instantiate(pipe);
            obj.SetActive(false);
            obj.transform.SetParent(this.transform,false);
            instantiatedPipe.Add(obj);
        }
    }
    /// <summary>
    /// This Method will return a gameobject when called from the objectpool list
    /// </summary>
    public GameObject GetObjectFromPool() {
        if (instantiatedPipe.Count == 0) {
            Debug.Log("List is empty");
            return null;
        }
        else {
            for (int i = 0; i < instantiatedPipe.Count; i++) {
                GameObject item = instantiatedPipe[i];
                if (!item.activeInHierarchy) {
                    return item;
                }
            }
        }
        return null;
    }
    /// <summary>
    /// This method is for deactivating the gameobject and seting its position and rotation
    /// </summary>
    public void ReturnObjectToPool(GameObject usedObject) {
        usedObject.SetActive(false);
        usedObject.transform.position = Vector3.zero;
        usedObject.transform.rotation = Quaternion.identity;
    }
    /// <summary>
    /// This method is for changing the pipes position before activating
    /// </summary>
    public void Spawn() {
        Vector2 position = new Vector2(transform.position.x, Random.Range(minPosition.y, maxPosition.y));
        GameObject pipes = GetObjectFromPool();
        if (pipes != null) {
            pipes.SetActive(true);
            pipes.transform.position = position;
            pipes.transform.rotation = Quaternion.identity;
        }
    }
    IEnumerator PipeSpawn() {
        yield return new WaitForSeconds(0.2f);
        while (isSpawning) {
            Spawn();
            yield return new WaitForSeconds(1f);
        }
    }
}
