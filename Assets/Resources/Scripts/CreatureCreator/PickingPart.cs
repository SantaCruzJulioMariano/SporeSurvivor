using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickingPart : MonoBehaviour
{
    [SerializeField] PartsManager partsManager; 

    private void Start() {
        Debug.Log("loa funciono");
    }

    private void OnTriggerEnter2D(Collider2D other) {
        int collisionCode = 0;
        
        if (other.name == "Platform")
        {
            collisionCode = 1;
        }
        else if (other.name == "Body")
        {
            collisionCode = 2;
        }

        partsManager.PartTrigger(collisionCode);
    }

    private void OnTriggerExit2D(Collider2D other) {
        int collisionCode = 0;
        
        if (other.name == "Platform")
        {
            collisionCode = -1;
        }
        else if (other.name == "Body")
        {
            collisionCode = -2;
        }

        partsManager.PartTrigger(collisionCode);
    }
}
