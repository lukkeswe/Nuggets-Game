using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    private Transform target;
    [SerializeField] private Vector3 offset;
    [SerializeField] private float sensitivity = 3.0f;
    [SerializeField] private float controllerSensitivity = 2.0f;
    [SerializeField] private float outdoorDistance = 10.0f;
    [SerializeField] private float indoorDistance = 3.0f;
    [SerializeField] private float cameraHeight = 2.0f;

    private float currentX = 0f;
    private float currentY = 0f;
    private const float Y_ANGLE_MIN = -20f;
    private const float Y_ANGLE_MAX = 80f;
    public bool isIndoors = false;
    private bool playerFound;

    // Start is called before the first frame update
    void Start()
    {
        target = GameObject.FindWithTag("Player").transform;
        if (target == null)
        {
            Debug.LogError("Player object not found. Please ensure there is a GameObject named 'Player' in the scene.");
            playerFound = false;

        }
        else
        {
            playerFound = true;
        }
        offset = new Vector3(offset.x, offset.y, -outdoorDistance);
    }

    // Update is called once per frame
    void Update()
    {
        if (!playerFound)
        {
            target = GameObject.FindWithTag("Player").transform;
            if (target != null)
            {
                playerFound = true;
                Debug.Log("Player object found. Camera will now follow the player.");
            }
            else
            {
                Debug.LogWarning("Player object still not found. Please ensure there is a GameObject named 'Player' in the scene.");
                return; // Exit the Update method if the player is still not found
            }
        } else
        {
            // Mouse input
            currentX += Input.GetAxis("Mouse X") * sensitivity;
            currentY -= Input.GetAxis("Mouse Y") * sensitivity;

            //Controller input
            currentX += Input.GetAxis("RightStickHorizontal") * controllerSensitivity;
            currentY -= Input.GetAxis("RightStickVertical") * controllerSensitivity;

            currentY = Mathf.Clamp(currentY, Y_ANGLE_MIN, Y_ANGLE_MAX);

            //transform.position = target.position + offset;

            offset.z = isIndoors ? -indoorDistance : -outdoorDistance;
        }
    }
    private void LateUpdate()
    {
        if (playerFound)
        {
            Quaternion rotation = Quaternion.Euler(currentY, currentX, 0);
            Vector3 desiredPosition = target.position + rotation * offset;

            transform.position = desiredPosition;
            transform.LookAt(target.position + Vector3.up * cameraHeight);
        }
    }
    public void ToggleIndoorState(bool indoorState)
    {
        isIndoors = indoorState;
        Debug.Log("camera state: " + isIndoors); 
    }
}
