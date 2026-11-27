using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickingPart : MonoBehaviour
{
    [SerializeField] PartsManager partsManager;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Part")
        {
            partsManager.PartTrigger(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.tag == "Part")
        {
            partsManager.PartTrigger(false);
        }
    }
}
