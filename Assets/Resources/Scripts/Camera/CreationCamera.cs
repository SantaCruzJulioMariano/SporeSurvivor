using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreationCamera : MonoBehaviour
{
    private GameObject cameraGO;
    [SerializeField] private float minZoom, maxZoom, cameraSpeed = 25f;
    private float mouseX;
    private bool enableMove = false;

    private void Start()
    {
        cameraGO = this.gameObject;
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
            float rotation = (Input.mousePosition.x - mouseX) * cameraSpeed * Time.deltaTime;
            cameraGO.transform.localEulerAngles += new Vector3(0, 0, rotation);
            mouseX = Input.mousePosition.x;
        }

        if (Input.mouseScrollDelta.y != 0)
        {
            float zoom = cameraGO.transform.localPosition.z + Input.mouseScrollDelta.y;

            if (zoom < minZoom) { zoom = minZoom; }
            else if (zoom > maxZoom) { zoom = maxZoom; }

            cameraGO.transform.localPosition = new Vector3(0, 0, zoom);
        }
    }
}
