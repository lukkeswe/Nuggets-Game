using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WakeNugget : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        GetComponent<NuggetManager>().enabled = true;
    }
}
