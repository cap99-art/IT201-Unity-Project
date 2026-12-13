using System.ComponentModel.Design.Serialization;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class ClickScript : MonoBehaviour
{
    public static int score = 0; //these are public  
    public static int level = 0; //so that they can be displayed by the UIManager
    private Animator anim;

    [Header("Text labels")]
    [SerializeField] private TMP_Text SceneText;
    [SerializeField] private TMP_Text SceneText2;

    [Header("Other")]
    [SerializeField] private float rayDistance = 100f;

    [Header("Audio")]
    [SerializeField] private AudioSource clickAudio;

    void Start()
    {

    }

    void Update()
    {
        //checks if the left mouse button was clicked in every frame
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            CheckMouseClick();
        }
    }

    //checks for mouse clicking and outputs something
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
            //only if the player destroyed more than 10 ghosts.
            if (clickedObject.CompareTag("Spawner"))
            {
                //each level's spawn button will be tracked separately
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

            //Click an object with the "LockedScene" tag to change the
            //tag to "NextScene" only if the score is >= 20, separated by levels.
            if (clickedObject.CompareTag("LockedScene"))
            {
                if (score >= 1 && level == 0) //tutorial level
                {
                    score -= 1;
                    GameObject cam = GameObject.FindWithTag("MainCamera");
                    cam.transform.position = new Vector3(81.37f, 3.93f, 72.81f);
                    level = 1;
                    Level1Spawn.SpawnGhosts();
                    return;
                }
                if (score >= 20 && level == 1) //level 1
                {
                    score -= 20;
                    clickedObject.tag = "NextScene";
                    SceneText.text = "LEVEL 2 \n--------->";
                    Level2Spawn.SpawnGhosts();
                    return;
                }
                if (score >= 20 && level == 2) //level 2
                {
                    score -= 20;
                    clickedObject.tag = "NextScene";
                    SceneText2.text = "LEVEL 3 \n--------->";
                    Level3Spawn.SpawnGhosts();
                    return;
                }
            }

            //Click an object with the "NextScene" tag to move the position
            //of the main camera to the next area separated by levels.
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

            //Click an object with the "PreviousScene" tag to move the position
            //of the main camera to the previous area separated by levels.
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

            if (clickedObject.CompareTag("FirstGhost"))
            {
                Destroy(clickedObject);
                score++;
            }

                //Types of ghosts with different scores. Once an object with
                //the stated tag is clicked, it will add the stats and delete the ghost

                if (clickedObject.CompareTag("Slow"))
            {
                Debug.Log("You killed a ghost!");
                Destroy(clickedObject);
                score++;

                //subtract the ghost kills depending on which level it was in
                if (level == 1)
                {
                    Level1Spawn.kills--;
                }
                if (level == 2)
                {
                    score++; //bonus for killing in level 2
                    Level2Spawn.kills--;
                }
                if (level == 3)
                {
                    score++; //bonus for killing in level 3
                    Level3Spawn.kills--;
                }
            }
            if (clickedObject.CompareTag("Fast"))
            {
                Debug.Log("You killed a ghost!");
                Destroy(clickedObject);
                score += 3;

                //subtract the ghost kills depending on which level it was in
                if (level == 1)
                {
                    Level1Spawn.kills--;
                }
                if (level == 2)
                {
                    score++; //bonus for killing in level 
                    Level2Spawn.kills--;
                }
                if (level == 3)
                {
                    score ++; //bonus for killing in level 
                    Level3Spawn.kills--;
                }
            }
            if (clickedObject.CompareTag("Idle"))
            {
                Debug.Log("You killed a ghost!");
                Destroy(clickedObject);
                score += 2;
                Level1Spawn.kills--; //idle ghost only in level 1
            }

            //If any object with these tags are clicked, the current score
            //either gets subtracted by 1, or if already 0, it equals to
            //0, so that there are no negative scores.
            if (clickedObject.CompareTag("Props") || clickedObject.CompareTag("RightWall") || clickedObject.CompareTag("LeftWall"))
            {
                score -= 1;
                if (score < 0)
                {
                    score = 0;
                }

                //play sound on when clicking a object
                if (clickAudio != null)
                {
                    clickAudio.Play();
                }
                Debug.Log("You missed! -1 point");
            }
        }
    }    
}
