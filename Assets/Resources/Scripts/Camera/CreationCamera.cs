using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreationCamera : MonoBehaviour
{
    private Camera creationCamera;
    [SerializeField] private GameObject platform;
    [SerializeField] private float minZoom, maxZoom, cameraSpeed = 25f;
    private float mouseX;
    private bool enableMove = false;

    private void Start()
    {
        creationCamera = this.GetComponent<Camera>();
    }

    private void Update()
    {

        if (Input.GetButtonDown("Fire2"))
        {
            mouseX = Input.mousePosition.x;
            enableMove = true;
        }

        if (Input.GetButtonUp("Fire2"))
        {
            enableMove = false;
        }

        if (enableMove)
        {
            Vector2 mousePos = Input.mousePosition;
            float rotation = (mousePos.x - mouseX) * cameraSpeed * Time.deltaTime;
            if (mousePos.y > (Screen.height / 2))
            {
                rotation *= -1;
            }

            platform.transform.localEulerAngles += new Vector3(0, 0, rotation);
            mouseX = Input.mousePosition.x;
        }

        if (Input.mouseScrollDelta.y != 0)
        {
            //float zoom = creationCamera.transform.localPosition.z + Input.mouseScrollDelta.y;
            float zoom = creationCamera.orthographicSize - Input.mouseScrollDelta.y;

            if (zoom < minZoom) { zoom = minZoom; }
            else if (zoom > maxZoom) { zoom = maxZoom; }

            //creationCamera.transform.localPosition = new Vector3(0, 0, zoom);
            creationCamera.orthographicSize = zoom;
        }
    }
}
