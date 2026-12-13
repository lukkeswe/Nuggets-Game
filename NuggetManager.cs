using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NuggetManager : MonoBehaviour
{
    public static List<Transform> collectedNuggets = new List<Transform>();
    public float followDistance = 1.0f;
    public float smoothTime = 0.3f;

    private bool retrieved = false;
    private bool inBasket = false;
    private Transform target;
    private int nuggetIndex;
    private Vector3 currentVelocity;

    Rigidbody rb;

    public GameManager gameManager;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;

        if (gameManager == null)
        {
            gameManager = FindObjectOfType<GameManager>();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player" && !retrieved)
        {
            retrieved = true;
            rb.useGravity = true;
            rb.isKinematic = false;
            collectedNuggets.Add(transform); // Add the transform of the nugget
            nuggetIndex = collectedNuggets.Count - 1;
            if (nuggetIndex == 0)
            {
                target = GameObject.FindWithTag("Player").transform;
            }
            else
            {
                if (collectedNuggets[nuggetIndex - 1] == null)
                {
                    target = GameObject.FindWithTag("Player").transform;   
                }
                else
                {
                    target = collectedNuggets[nuggetIndex - 1];
                }
            }
        }
        if (other.tag == "basket")
        {
            target = GameObject.Find("basket").transform;
            inBasket = true;
            smoothTime = 0.5f;
        }

        else if (other.tag == "goal")
        {
            ScoreUp.scoreUp();
            gameManager.PlayGoalSound();
            Destroy(gameObject);
        }
    }

    void Update()
    {
        if (retrieved)
        {
            Vector3 targetPosition;
            if (nuggetIndex == 0)
            {
                // First nugget follows the player directly
                targetPosition = target.position;
            }
            else
            {
                //If the previous nugget has entererd the goal
                //but the following nugget is still too far from the basket
                if (collectedNuggets[nuggetIndex - 1] == null)
                {
                    //If the nugget has entered the basket area
                    if (inBasket)
                    {
                        target = GameObject.Find("basket").transform;
                    }
                    //This should never happen
                    else
                    {
                        target = GameObject.FindWithTag("Player").transform;
                        smoothTime = 0.3f;
                    }
                }
                
            }
            // Other nuggets follow the previous nugget
            targetPosition = target.position - target.forward * followDistance;

            if (rb.velocity.magnitude > 0.2f)
            {
                rb.freezeRotation = true;
                rb.constraints = RigidbodyConstraints.FreezePositionY;
            }
            else
            {
                rb.freezeRotation = false;
                rb.constraints &= ~RigidbodyConstraints.FreezePositionY;
            }

            // Smoothly move to the target position
            transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref currentVelocity, smoothTime);

            // Make the nugget face the target
            if ((targetPosition - transform.position).sqrMagnitude > 0.01f)
            {
                transform.LookAt(targetPosition);
            }
        }
    }
}
