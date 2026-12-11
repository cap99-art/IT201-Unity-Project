using TMPro;
using UnityEngine;

public class Level2Spawn : MonoBehaviour
{
    //Allows the static variables to be used in the inspector,
    //and be referenced in other scripts like the ClickScript.
    public static Level2Spawn instance;
    private static GameObject[] spawnedObjects = new GameObject[17];
    public static int kills = 10;

    [Header("Text labels")]
    [SerializeField] private TMP_Text SpawnText;

    [Header("Ghosts")]
    [SerializeField] private GameObject ghost1;
    [SerializeField] private GameObject ghost2;
    [SerializeField] private GameObject ghost3;

    void Start()
    {
        instance = this;
    }

    void Update()
    {
        //Every frame, kills are tracked so that the spawn system
        //can only be used if kills is 0.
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

            if (i == 1) //for a flying ghost
            {
                Vector3 IdlespawnPos = new Vector3(Random.Range(19.91f, 60.54f), 0.56f, Random.Range(172.07f, 190.33f));
                spawnedObjects[i] = Instantiate(instance.ghost3, IdlespawnPos, Quaternion.Euler(0f, 0f, 0f));
            }
            if (i == 2) //for a second flying ghost
            {
                Vector3 IdlespawnPos2 = new Vector3(Random.Range(19.91f, 60.54f), 0.56f, Random.Range(192.07f, 200.33f));
                spawnedObjects[i] = Instantiate(instance.ghost3, IdlespawnPos2, Quaternion.Euler(0f, 0f, 0f));
            }
            if (i == 3) //for a third flying ghost
            {
                Vector3 IdlespawnPos3 = new Vector3(Random.Range(19.91f, 60.54f), 0.56f, Random.Range(208.07f, 214.33f));
                spawnedObjects[i] = Instantiate(instance.ghost3, IdlespawnPos3, Quaternion.Euler(0f, 0f, 0f));
            }

            //creates a spawn position with the z-axis incrementally
            //changing with each loop so the ghosts end up forming columns
            Vector3 spawnPos = new Vector3(
            i * 3f + 17.3f + Random.Range(-0.5f, 0.5f), //x-axis
            0.48f, //y-axis
            172.06f + Random.Range(-0.5f, 0.5f) //z-axis
            );

            //Randomly choose between ghost types but more
            //likely to spawn ghost 1.
            GameObject chosenGhost = (Random.value < 0.6f) ? instance.ghost1 : instance.ghost2;
            spawnedObjects[i] = Instantiate(chosenGhost, spawnPos, Quaternion.identity);
        }
    }
}
