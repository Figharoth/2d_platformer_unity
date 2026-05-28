using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public float FollowSpeed = 2f; // Speed of the camera follow
    public Transform Target; // The target to follow (e.g., the player)

    // Update is called once per frame
    void Update()
    {
        // Zachowaj obecną pozycję Y kamery
        float currentY = transform.position.y;
        
        // Twórz nową pozycję tylko ze zmianą X, zachowując Y i Z
        Vector3 newPos = new Vector3(Target.position.x, currentY, -10f);
        transform.position = Vector3.Slerp(transform.position, newPos, FollowSpeed * Time.deltaTime);
    }
}
