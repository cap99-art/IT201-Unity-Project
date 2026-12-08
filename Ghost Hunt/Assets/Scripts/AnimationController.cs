using UnityEngine;

public class AnimationController : MonoBehaviour
{
    [Header("Assign the animated object here")]
    public GameObject prefab1;

    private Animator anim;

    private void Start()
    {
        if (prefab1 != null)
        {
            anim = prefab1.GetComponent<Animator>();
        }
    }

    private void Update()
    {
        // Change animation states with number keys
        //if (Input.GetKeyDown(KeyCode.Alpha1)) ChangeAnimationState(1);
    }

    // Change Animator integer parameter called "state"
    public void ChangeAnimationState(int state)
    {
        if (anim != null)
        {
            anim.SetInteger("state", 1);
        }
    }
}
