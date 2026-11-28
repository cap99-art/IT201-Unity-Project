using TMPro;
using UnityEngine;

public class Level2Spawn : MonoBehaviour
{
    public static Level2Spawn instance;
    private static GameObject[] spawnedObjects = new GameObject[20];
    public static int kills = 10;

    [Header("Text labels")]
    [SerializeField] private TMP_Text SpawnText;

    [Header("Ghosts")]
    [SerializeField] private GameObject ghost1;
    [SerializeField] private GameObject ghost2;
    [SerializeField] private GameObject ghost3;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        instance = this;
    }

    // Update is called once per frame
    void Update()
    {
        if (kills == 0)
        {
            SpawnText.text = "Start Round \n(ACTIVE)";
        }
        else if (kills > 0)
        {
            SpawnText.text = "Start Round \n(" + kills + " kills)";
        }
    }

    public static void SpawnGhosts()
    {
        for (int i = 0; i < spawnedObjects.Length; i++)
        {
            //clear all previous round ghosts
            if (spawnedObjects[i] != null)
            {
                Destroy(spawnedObjects[i]);
            }

            //if (i == 1) //for an idle ghost
            //{
            //    Vector3 IdlespawnPos = new Vector3(Random.Range(55f, 25f), 3.31f, Random.Range(52, 96));
            //    spawnedObjects[i] = Instantiate(instance.ghost3, IdlespawnPos, Quaternion.Euler(0f, 100f, 0f));
            //}
            //if (i == 2) //for a second idle ghost
            //{
            //    Vector3 IdlespawnPos2 = new Vector3(Random.Range(55f, 25f), 3.31f, Random.Range(52, 96));
            //    spawnedObjects[i] = Instantiate(instance.ghost3, IdlespawnPos2, Quaternion.Euler(0f, 100f, 0f));
            //}

            //creates a spawn position with the z-axis incrementally
            //changing with each loop so the ghosts end up forming columns
            Vector3 spawnPos = new Vector3(
            i * 2f + 14.74f + Random.Range(-0.5f, 0.5f), //x-axis
            0.48f, //y-axis
            161.46f + Random.Range(-0.5f, 0.5f) //z-axis
            );

            //Randomly choose between ghost types
            GameObject chosenGhost = (Random.value < 0.6f) ? instance.ghost1 : instance.ghost2;
            spawnedObjects[i] = Instantiate(chosenGhost, spawnPos, Quaternion.identity);
        }
    }
}
