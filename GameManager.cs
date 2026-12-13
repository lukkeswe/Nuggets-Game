using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    static int points = 0;
    Text result;

    public AudioSource audioSource1;
    public AudioSource audioSource2;
    public AudioSource audioSource3;

    public AudioClip goalSound;
    public AudioClip winSound;
    public AudioClip walkingSound;

    // Start is called before the first frame update
    void Start()
    {
        Cursor.visible = false;

        points = 0;
        if (goalSound != null && audioSource1 == null) { audioSource1 = gameObject.AddComponent<AudioSource>(); }
        if (winSound != null && audioSource2 == null) { audioSource2 = gameObject.AddComponent<AudioSource>(); }
        if (walkingSound != null && audioSource3 == null) { audioSource3 = gameObject.AddComponent<AudioSource>(); }
    }

    static void scoreUp()
    {
        points++;
    }

    public void PlayGoalSound()
    {
        if (audioSource1 != null && goalSound != null)
        {
            audioSource1.PlayOneShot(goalSound);
        }
        else
        {
            Debug.LogWarning("AudioSource or AudioClip is missing.");
        }
    }
    public void PlayWinSound()
    {
        if (audioSource2 != null && winSound != null)
        {
            if (!audioSource2.isPlaying)
            {
                audioSource2.PlayOneShot(winSound);
            }
            
        }
        else
        {
            Debug.LogWarning("AudioSource or AudioClip is missing.");
        }
    }
    public void PlayWalkingSound()
    {
        if (audioSource3 != null && walkingSound != null)
        {
            audioSource3.PlayOneShot(walkingSound);
        }
        else
        {
            Debug.LogWarning("AudioSource or AudioClip is missing.");
        }
    }

    // Update is called once per frame
    void Update()
    {
        //GameObject obj = GameObject.Find("txtScore");
        //if (obj != null)
        //{
        //    result = obj.GetComponent<Text>();
        //    result.text = "Points: " + points;
        //}
    }
}
