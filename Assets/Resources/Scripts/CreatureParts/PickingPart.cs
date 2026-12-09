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
            partsManager.PartTrigger(true, false);
        }
        else if (other.tag == "OverlayPart")
        {
            partsManager.PartTrigger(true, true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.tag == "Part")
        {
            partsManager.PartTrigger(false, false);
        }
        else if (other.tag == "OverlayPart")
        {
            partsManager.PartTrigger(false, true);
        }
    }
}
