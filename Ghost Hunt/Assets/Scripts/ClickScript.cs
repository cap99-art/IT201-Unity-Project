using System.ComponentModel.Design.Serialization;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class ClickScript : MonoBehaviour
{
    public static int score = 0; //these are public  
    public static int level = 1; //so that they can be displayed by the UIManager

    [Header("Text labels")]
    [SerializeField] private TMP_Text SceneText;
    [SerializeField] private TMP_Text SceneText2;

    [Header("Other")]
    [SerializeField] private float rayDistance = 100f;

    //called once before Update
    void Start()
    {
        //starts the first round so that the rest can be payed for
        Level1Spawn.SpawnGhosts();
        Debug.Log("Round 1 started!");
    }

    //called once per frame
    void Update()
    {
        //checks if the left mouse button was clicked in every frame
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            CheckMouseClick();
        }
    }

    //checks for mouse clicking and does something
    //depending on which object the casted ray touches
    private void CheckMouseClick()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();

        Ray ray = Camera.main.ScreenPointToRay(mousePos);

        Debug.DrawRay(ray.origin, ray.direction * rayDistance, Color.red, 2f);
        if (Physics.Raycast(ray, out RaycastHit hit, rayDistance))
        {
            GameObject clickedObject = hit.collider.gameObject;

            //click an object with the "Spawner" tag to spawn ghosts as a new round
            //only if the player destroyed more than 12 ghosts.
            if (clickedObject.CompareTag("Spawner"))
            {
                if (Level1Spawn.kills <= 0)
                {
                    Level1Spawn.SpawnGhosts();
                    Level1Spawn.kills = 10;
                    return;
                }
                if (Level2Spawn.kills <= 0)
                {
                    Level2Spawn.SpawnGhosts();
                    Level2Spawn.kills = 10;
                    return;
                }
                if (Level3Spawn.kills <= 0)
                {
                    Level3Spawn.SpawnGhosts();
                    Level3Spawn.kills = 10;
                    return;
                }
            }
            //click an object with the "LockedScene" tag to change the
            //tag to "NextScene" only if the score is more than 20.
            if (clickedObject.CompareTag("LockedScene"))
            {
                if (score >= 20 && level == 1)
                {
                    score -= 20;
                    clickedObject.tag = "NextScene";
                    SceneText.text = "LEVEL 2 \n--------->";
                    Level2Spawn.SpawnGhosts();
                    return;
                }
                if (score >= 20 && level == 2)
                {
                    score -= 20;
                    clickedObject.tag = "NextScene";
                    SceneText2.text = "LEVEL 3 \n--------->";
                    Level3Spawn.SpawnGhosts();
                    return;
                }
            }
            //click an object with the "NextScene" tag to move the position
            //of the main camera to the next area tracked by the level variable
            if (clickedObject.CompareTag("NextScene"))
            {
                GameObject cam = GameObject.FindWithTag("MainCamera");

                if (level == 1)
                {
                    cam.transform.position = new Vector3(81.37f, 7.2f, 196.17f);
                    level = 2;
                }
                else if (level == 2)
                {
                    cam.transform.position = new Vector3(89.76f, 7.02f, 275.12f);
                    level = 3;
                }
            }
            //click an object with the "PreviousScene" tag to move the position
            //of the main camera to the previous area tracked by the level variable
            if (clickedObject.CompareTag("PreviousScene"))
            {
                GameObject cam = GameObject.FindWithTag("MainCamera");
                if (level == 2)
                {
                    cam.transform.position = new Vector3(81.37f, 3.93f, 72.81f);
                    level = 1;
                }
                if (level == 3)
                {
                    cam.transform.position = new Vector3(81.37f, 7.2f, 196.17f);
                    level = 2;
                }
            }

            //Types of ghosts with different scores. Once an object with
            //the stated tag is clicked, it will add the stats and delete the ghost
            if (clickedObject.CompareTag("Slow"))
            {
                Debug.Log("You killed a ghost!");
                Destroy(clickedObject);
                score++;

                if (level == 1)
                {
                    Level1Spawn.kills--;
                }
                if (level == 2)
                {
                    Level2Spawn.kills--;
                }
                if (level == 3)
                {
                    Level3Spawn.kills--;
                }
            }
            else if (clickedObject.CompareTag("Fast"))
            {
                Debug.Log("You killed a ghost!");
                Destroy(clickedObject);
                score += 3;

                if (level == 1)
                {
                    Level1Spawn.kills--;
                }
                if (level == 2)
                {
                    Level2Spawn.kills--;
                }
                if (level == 3)
                {
                    Level3Spawn.kills--;
                }
            }
            if (clickedObject.CompareTag("Idle"))
            {
                Debug.Log("You killed a ghost!");
                Destroy(clickedObject);
                score += 2;

                if (level == 1)
                {
                    Level1Spawn.kills--;
                }
                if (level == 2)
                {
                    Level2Spawn.kills--;
                }
                if (level == 3)
                {
                    Level3Spawn.kills--;
                }
            }
            //if any object with these tags are clicked, the current score
            //either gets subtracted by 1, or if already 0, it equals to
            //0 so that there are no negative scores.
            //Outputs the current score in the logs.
            if (clickedObject.CompareTag("Props") || clickedObject.CompareTag("RightWall") || clickedObject.CompareTag("LeftWall"))
            {
                score -= 1;
                if (score < 0)
                {
                    score = 0;
                }
                Debug.Log("You missed! -1 point");
            }
        }
    }    
}
