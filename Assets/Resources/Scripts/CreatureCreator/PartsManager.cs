using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PartsManager : MonoBehaviour
{
    [SerializeField] private Button[] partButtons;
    [SerializeField] private GameObject pickingPart, body;
    [SerializeField] private Camera creationCamera;
    private Part currentPart;
    private bool isPicking = false, isOverlay, placeable = false;

    private void OnPartClicked(int partID)
    {
        currentPart = Resources.Load("ScriptablesObjects/Part" + partID) as Part;
        pickingPart.GetComponent<SpriteRenderer>().sprite = currentPart.partImg;
        pickingPart.transform.localScale = Vector3.one * currentPart.scaleImg;
        pickingPart.GetComponent<Collider2D>().offset = new Vector2(0, currentPart.offsetPivot);
        pickingPart.GetComponent<CircleCollider2D>().radius = currentPart.scaleCol;
        isOverlay = (currentPart.offsetPivot == 0);
        ShowPlaceable();
        isPicking = true;
        pickingPart.SetActive(true);
        Debug.Log("-$" + currentPart.price);
    }

    private void ShowPlaceable()
    {
        if (placeable)
        {
            pickingPart.GetComponent<SpriteRenderer>().color = Color.white;
        }
        else
        {
            pickingPart.GetComponent<SpriteRenderer>().color = Color.red;
        }
    }

    private void CheckPlaceable()
    {
        Debug.Log("sosplaceable?");
        placeable = true;
    }

    private void PartProjection()
    {
        Debug.Log("meproyecto");
        placeable = true;
    }

    public void PartTrigger(int colCode)
    {
        switch (colCode)
        {
            case 1:
                if (!isOverlay) { PartProjection(); }
                break;
            case 2:
                if (isOverlay) { CheckPlaceable(); } else { placeable = false; }
                break;
            case -1:
                placeable = false; 
                break;
            case -2:
                if (isOverlay) { placeable = false; } else { PartProjection(); }
                break;
            default:
                Debug.Log("techocaste");
                break;
        }

        ShowPlaceable();

        Debug.Log("placeable: " + placeable);
    }

    private void Start()
    {
        for (int i = 0; i < partButtons.Length; i++)
        {
            int id = i;
            partButtons[i].onClick.AddListener(() => OnPartClicked(id));
            // OnPartClicked parameter endup being the final value of i, insted of the current value of i.
            // Probably this is because i is taken as a direction tu the variable insted of its value.
        }
    }

    private void Update()
    {
        if (isPicking)
        {
            pickingPart.transform.position = (Vector2)Camera.main.ScreenToWorldPoint(Input.mousePosition)
            - new Vector2(0, currentPart.offsetPivot * currentPart.scaleImg);



            if (Input.GetButtonDown("Fire1"))
            {
                Debug.Log("+$" + currentPart.price);
                placeable = false;
                pickingPart.SetActive(false);
                isPicking = false;
            }
        }
    }
}
