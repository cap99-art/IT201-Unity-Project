using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [Header("1 - Text labels")]
    [SerializeField] private TMP_Text stats;
    [SerializeField] private TMP_Text AbilityText;

    [Header("2 - UI controls")]
    [SerializeField] private Toggle soundToggle;

    [Header("3 - Actual sound")]
    [SerializeField] private AudioSource uiAudio;

    // Values stored by the script (not extra GameObjects).
    private float cooldown = 0;
    private bool soundEnabled = true;
   
    private void Start()
{
    //enables the toggle if it exists
    if (soundToggle != null)
    {
        soundToggle.isOn = soundEnabled;
    }

    //enables the sound if it exists
    if (uiAudio != null)
    {
        uiAudio.playOnAwake = false;
        uiAudio.loop = true;
        uiAudio.mute = !soundEnabled;

        if (soundEnabled)
        {
            uiAudio.Play();
        }
    }
}

//When the toggle is clicked off, the music gets muted.
//When the toggle is clicked on, the music gets unmuted.
public void SetSound(bool enabled)
{
    soundEnabled = enabled;

    if (uiAudio != null)
    {
        uiAudio.mute = !soundEnabled;
    }
}

    void Update()
    {
        //in every frame, stats are tracked to be displayed as UI
        stats.text = "Level " + ClickScript.level +
            "\nPoints: " + ClickScript.score;


        //Creates a cooldown that counts from 5 to 0, including miliseconds, displayed as text UI.
        //Once the cooldown is over, the speedMultiplier goes back to normal speed.
        if (cooldown > 0)
        {
            cooldown -= Time.deltaTime;
            AbilityText.text = cooldown.ToString("F2");

            if (cooldown <= 0)
            {
                Movement.speedMultiplier = 1f;
                AbilityText.text = "";
            }
        }
    }

    //when the ability is clicked, it checks the cost, and makes
    //the cooldown 5f so that the Update function can count it down,
    //and lowers the speedMultiplier so that ghosts are slower.
    public void AbilityPressed()
    {
        if (ClickScript.score >= 5)
        {
            ClickScript.score -= 5;
            cooldown = 5f;
            Movement.speedMultiplier = 0.1f;
        }
    }
}