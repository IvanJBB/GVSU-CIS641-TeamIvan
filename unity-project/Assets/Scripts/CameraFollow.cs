using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 5f;
    public float minX = 0f;
    public float minY = 0f;

    void LateUpdate()
    {
        if (target == null) return;

        float targetX = Mathf.Max(target.position.x, minX);
        float targetY = Mathf.Max(target.position.y, minY);

        Vector3 targetPosition = new Vector3(
            targetX,
            targetY,
            transform.position.z
        );

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            smoothSpeed * Time.deltaTime
        );
    }
}
