using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PartsManager : MonoBehaviour
{
    private const float BODY_RAD = 2.5f, PLAT_RAD = 5f; // the distence from (0,0) to body/platform circumference, aka their radius
    [SerializeField] private Button[] partButtons;
    [SerializeField] private GameObject pickingPart;
    [SerializeField] private Camera creationCamera;
    private Part currentPart;
    private bool isPicking = false, placeable = false;
    private int isOverlaping = 0;

    private void OnPartClicked(int partID)
    {
        currentPart = Resources.Load("ScriptablesObjects/Part" + partID) as Part;
        pickingPart.GetComponent<SpriteRenderer>().sprite = currentPart.partImg;
        pickingPart.transform.localScale = Vector3.one * currentPart.scaleImg;
        pickingPart.GetComponent<CircleCollider2D>().radius = currentPart.scaleCol;
        ShowPlaceable();
        isPicking = true;
        pickingPart.SetActive(true);
        Debug.Log("-$" + currentPart.price);
    }

    private void PartProjection()
    {
        //Debug.Log("meproyecto");
    }

    private void ShowPlaceable()
    {
        if (placeable)
        {
            if (currentPart.isOverlay)
            {
                pickingPart.GetComponent<SpriteRenderer>().color = Color.white;
            }
            else
            {
                pickingPart.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.1f);
                PartProjection();
            }
        }
        else
        {
            pickingPart.GetComponent<SpriteRenderer>().color = Color.red;
        }
    }

    private bool CheckPlaceable()
    {
        float cursorMag = pickingPart.transform.position.magnitude;

        if (cursorMag > PLAT_RAD || isOverlaping > 0) { return false; }

        if (currentPart.isOverlay)
        {
            if (cursorMag > BODY_RAD - (currentPart.scaleCol * currentPart.scaleImg))
            {
                return false;
            }
            else
            {
                return true;
            }
        }
        else
        {
            if (cursorMag > BODY_RAD)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }

    private void PlacePart()
    {
        Debug.Log(currentPart.partName + " placed");
        pickingPart.SetActive(false);
        isPicking = false;
    }

    public void PartTrigger(bool enter)
    {
        isOverlaping += enter ? 1 : -1;
    }

    private void Start()
    {
        for (int i = 0; i < partButtons.Length; i++)
        {
            int id = i;
            partButtons[i].onClick.AddListener(() => OnPartClicked(id));
            // OnPartClicked parameter endup being the final value of i, insted of the current value of i.
            // Probably this is because i is taken as a direction to the variable insted of its value.
        }
    }

    private void Update()
    {
        if (isPicking)
        {
            pickingPart.transform.position = (Vector2)Camera.main.ScreenToWorldPoint(Input.mousePosition);
            //+ new Vector2(0, currentPart.offsetPivot * currentPart.scaleImg);

            if (placeable != CheckPlaceable())
            {
                placeable ^= true;
                ShowPlaceable();
            }

            if (Input.GetButtonDown("Fire1"))
            {
                if (placeable == false)
                {
                    Debug.Log("+$" + currentPart.price);
                    pickingPart.SetActive(false);
                    isPicking = false;
                }
                else
                {
                    PlacePart();
                }
            }
        }
    }
}
