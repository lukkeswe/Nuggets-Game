using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorManager : MonoBehaviour

{
    private CameraManager cameraManager;

    // Start is called before the first frame update
    void Start()
    {
        cameraManager = Camera.main.GetComponent<CameraManager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    //private void OnTriggerEnter(Collider other)
    //{
    //    if (other.CompareTag("door"))
    //    {
    //        cameraManager.ToggleIndoorState();
    //    }
    //}
    //private void OnTriggerEnter(Collider other)
    //{
    //    if (other.CompareTag("trigger"))
    //    {
    //        Camera.main.GetComponent<CameraManager>().isIndoors = true;
    //    }
    //    else
    //    {
    //        Camera.main.GetComponent<CameraManager>().isIndoors = false;
    //    }
    //    Camera.main.GetComponent<CameraManager>().EnterDoor();
    //}
}
