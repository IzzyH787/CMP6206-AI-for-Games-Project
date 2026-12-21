using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class SheepFlockManager : MonoBehaviour
{
    public static SheepFlockManager Instance; 

    [Header("Set Values")]
    const string kPredatorTag = "Predator";
    static int numSheep = 46;
    public Transform minBounds;
    public Transform maxBounds;

    [Header("Scene Values")]
    public List<GameObject> sheepInScene = new List<GameObject>();
    public List<GameObject> deadSheep = new List<GameObject>();
    public List<GameObject> predators = new List<GameObject>();

    [Header("Object References")]
    public GameObject sheepPrefab;

    private void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        FindAllPredators();
        SpawnSheep();
    }
    void FindAllPredators()
    {
        predators.Clear();
        foreach (GameObject _predator in GameObject.FindGameObjectsWithTag(kPredatorTag))
        {
            predators.Add(_predator);
        }
    }

    public void SpawnSheep()
    {
        for (int i = 0; i < numSheep; i++)
        {

            // Spawn sheep
            sheepInScene.Add((GameObject)Instantiate(
                sheepPrefab,
                RandomPositionInField(),
                Quaternion.LookRotation(new Vector3(Random.Range(-1, 1), 0, Random.Range(-1, 1)))));
        }
    }

    public Vector3 RandomPositionInField()
    {
        return new Vector3(
            Random.Range(minBounds.position.x, maxBounds.position.x),
            0,
            Random.Range(minBounds.position.z, maxBounds.position.z)
            );
    }

    public Vector3 CentreOfFlock()
    {
        Vector3 centre = Vector3.zero;
        int groupSize = 0;
        foreach (GameObject _sheep in sheepInScene)
        {
            centre += _sheep.transform.position;
            groupSize++;
        }
        if (groupSize == 0)
            return Vector3.zero;

        centre /= groupSize;
        return centre;
    }
}
