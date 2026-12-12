using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackgroundFollow : MonoBehaviour
{
    public Transform cameraTransform;

    void LateUpdate()
    {
        if (cameraTransform != null)
        {
            transform.position = new Vector3(
                cameraTransform.position.x,
                cameraTransform.position.y,
                0f
            );
        }
    }
}

