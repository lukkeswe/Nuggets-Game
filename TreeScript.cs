using System.Collections;
using System.Collections.Generic;
//using System.Numerics;
//using System.Threading.Tasks.Dataflow;
using UnityEngine;

public class TreeScript : MonoBehaviour
{
    Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = false;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Floor")
        {
            //if (transform.position.y < 0.01f)
            //{
            //    Destroy(gameObject);
            //}
            //else 
            //{
                rb.velocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
                rb.useGravity = false;
                rb.isKinematic = true;
            //}
        }
        else if (collision.gameObject.tag == "tree")
        {
            float collisionY = collision.transform.position.y;
            transform.position = new Vector3(transform.position.x, collisionY, transform.position.z);
        }
    }
}
