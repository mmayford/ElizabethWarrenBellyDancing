using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BDCreativeControlScript: MonoBehaviour
{
    public Camera mainCamera;
    public GameObject hipsTarget;
    public GameObject chestTarget;
    Vector3 hipsOrigin;
    Vector3 chestOrigin;

    GameObject currentTarget;
    Vector3 currentTargetOrigin;

    bool xyMovement = true;
    //Vector3 savedHipPosition;
    Vector3 savedTargetPosition;

    // Start is called before the first frame update
    void Start()
    {
        hipsOrigin = hipsTarget.transform.position;
        chestOrigin = chestTarget.transform.position;

        // Default target is hips
        currentTarget = hipsTarget;
        currentTargetOrigin = hipsOrigin;
        savedTargetPosition = hipsOrigin;
    }

    // Update is called once per frame
    void Update()
    {
        // control which target to move
        if (BDInputScript.controlChest && currentTarget != chestTarget)
        {
            currentTarget = chestTarget;
            currentTargetOrigin = chestOrigin;
            savedTargetPosition = chestTarget.transform.position; //change to origin?
        }
        else if(!BDInputScript.controlChest && currentTarget != hipsTarget) {
            currentTarget = hipsTarget;
            currentTargetOrigin = hipsOrigin;
            savedTargetPosition = hipsTarget.transform.position; //change to origin?
        }

        Vector3 newPosition = MouseToWorldPosition(currentTargetOrigin);

        if (BDInputScript.isShiftPressed)
        {
            // First change movemnt type to XZ plane
            if (xyMovement)
            {
                xyMovement = false;
                savedTargetPosition = currentTargetOrigin;

                // Save Y and Z positions when switching movement types
                savedTargetPosition.y = currentTarget.transform.position.y;
                savedTargetPosition.z = currentTarget.transform.position.z;
            }

            newPosition = MouseToWorldPosition(savedTargetPosition);
            newPosition = RotateWorldPosition(newPosition, savedTargetPosition);
        }
        else
        {
            xyMovement = true;
        }

        currentTarget.transform.position = newPosition;
    }

    // Use initial position of object (should be constant)?
    Vector3 MouseToWorldPosition(Vector3 targetObjectPosition)
    {
        // Calculate z distance from camera plane to the target object
        Vector3 cameraToObject = targetObjectPosition - mainCamera.transform.position;
        float zDistance = Vector3.Dot(cameraToObject, mainCamera.transform.forward);

        //return the world position of the mouse cursor
        return mainCamera.ScreenToWorldPoint(new Vector3(BDInputScript.mousePos.x, BDInputScript.mousePos.y, zDistance));
    }

    // Rotates the givent position about the X axis of the target object
    Vector3 RotateWorldPosition(Vector3 worldPos, Vector3 targetObjectPosition)
    {
        // 3. Calculate offset from target's original position
        Vector3 offset = worldPos - targetObjectPosition;

        // 4. Rotate the offset 90° around the target's X-axis
        Quaternion xRotation = Quaternion.Euler(90f, 0f, 0f); // 90° about X
        Vector3 rotatedOffset = xRotation * offset;

        // 5. Apply rotated offset to the target's position
        return targetObjectPosition + rotatedOffset;
    }


    }
