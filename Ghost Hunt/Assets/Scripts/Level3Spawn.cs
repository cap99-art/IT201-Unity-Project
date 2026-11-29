using TMPro;
using UnityEngine;

public class Level3Spawn : MonoBehaviour
{
    //Allows the static variables to be used in the inspector,
    //and be referenced in other scripts like the ClickScript.
    public static Level3Spawn instance;
    private static GameObject[] spawnedObjects = new GameObject[17];
    public static int kills = 10;

    [Header("Text labels")]
    [SerializeField] private TMP_Text SpawnText;

    [Header("Ghosts")]
    [SerializeField] private GameObject ghost1;
    [SerializeField] private GameObject ghost2;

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

            //creates a spawn position with the z-axis incrementally
            //changing with each loop so the ghosts end up forming columns
            Vector3 spawnPos = new Vector3(
            i * 4f + 20.3f + Random.Range(-0.5f, 0.5f), //x-axis
            0.48f, //y-axis
            249.98f + Random.Range(-0.5f, 0.5f) //z-axis
            );

            //Randomly choose between ghost types but more
            //likely to spawn ghost 1.
            GameObject chosenGhost = (Random.value < 0.6f) ? instance.ghost1 : instance.ghost2;
            spawnedObjects[i] = Instantiate(chosenGhost, spawnPos, Quaternion.identity);
        }
    }
}
