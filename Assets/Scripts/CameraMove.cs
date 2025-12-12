using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMove : MonoBehaviour
{
    public float FollowSpeed = 500f;
    public Transform target;
    public float zoomOutLevel = 5f; // Higher value zooms out

    private Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();
        cam.orthographicSize = zoomOutLevel; // Set initial zoom level
    }

    void Update()
    {
        // Follow the player with a smooth transition
        Vector3 newPos = new Vector3(target.position.x, target.position.y, -10f);
        transform.position = Vector3.Slerp(transform.position, newPos, FollowSpeed * Time.deltaTime);

        // Adjust orthographic size to zoom out
        cam.orthographicSize = zoomOutLevel;
    }
}
