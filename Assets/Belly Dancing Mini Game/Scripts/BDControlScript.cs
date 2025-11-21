using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BDControlScript: MonoBehaviour
{
    public Camera mainCamera;
    public GameObject hipsTarget;
    Vector3 hipsOrigin;

    bool xyMovement = true;
    Vector3 savedHipPosition;

    // Start is called before the first frame update
    void Start()
    {
        hipsOrigin = hipsTarget.transform.position;
        savedHipPosition = hipsOrigin;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 newPosition = MouseToWorldPosition(hipsOrigin);

        if (BDInputScript.isShiftPressed)
        {
            // First change movemnt type to XZ plane
            if (xyMovement)
            {
                xyMovement = false;
                savedHipPosition = hipsOrigin;

                // Save Y and Z positions when switching movement types
                savedHipPosition.y = hipsTarget.transform.position.y;
                savedHipPosition.z = hipsTarget.transform.position.z;
            }

            newPosition = MouseToWorldPosition(savedHipPosition);
            newPosition = RotateWorldPosition(newPosition, savedHipPosition);
        }
        else
        {

            xyMovement = true;
            //if (!xyMovement)
            //{
            //    // First change movemnt type to XY plane
            //    xyMovement = true;
            //    savedHipPosition = hipsOrigin;

            //    // Save Y and Z positions when switching movement types
            //    savedHipPosition.y = hipsTarget.transform.position.y;
            //    savedHipPosition.z = hipsTarget.transform.position.z;
            //}
            //newPosition = MouseToWorldPosition(savedHipPosition);
        }

        hipsTarget.transform.position = newPosition;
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
