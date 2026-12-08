using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CombatCamera : MonoBehaviour
{
    private Camera playerCamera;
    [SerializeField] private Transform player;
    [SerializeField] private float minZoom, maxZoom, cameraSpeed, zoomSpeed;
    private float playerSpeed;

    private void Start()
    {
        playerCamera = this.GetComponent<Camera>();
        playerSpeed = player.GetComponent<PlayerMovement>().GetStat(0);
    }

    private void FixedUpdate()
    {
        Vector2 offset = (Vector2)(player.position - transform.position);
        float zoom = Input.mouseScrollDelta.y;

        if (offset.magnitude > -(transform.position.z / 2))
        {
            offset = offset.normalized * Time.fixedDeltaTime * offset.magnitude * -(1 / transform.position.z)
            * cameraSpeed * playerSpeed; // When player outside the screen camera gets faster
        }
        else if (offset.magnitude > 0.01f)
        {
            offset = offset.normalized * Time.fixedDeltaTime * offset.magnitude * -(1 / transform.position.z) * cameraSpeed;
        }

        if (zoom != 0)
        {
            zoom *= Time.fixedDeltaTime * zoomSpeed;

            if (transform.position.z + zoom <= minZoom) { zoom = minZoom - transform.position.z; }
            else if (transform.position.z + zoom >= maxZoom) { zoom = maxZoom - transform.position.z; }
        }

        transform.position += new Vector3(offset.x, offset.y, zoom);
    }

}
