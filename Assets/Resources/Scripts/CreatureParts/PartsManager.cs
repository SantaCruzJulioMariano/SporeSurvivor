using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PartsManager : MonoBehaviour
{
    private const float BODY_RAD = 2.5f, PLAT_RAD = 5f; // the distence from (0,0) to body/platform circumference, aka their radius
    [SerializeField] private Button[] partButtons;
    [SerializeField] private GameObject pickingPart, partPreFab, partSelected;
    [SerializeField] private Transform creatureBody, projectionPos;
    [SerializeField] private LayerMask clickable;
    private Part currentPart;
    private bool isPicking = false, placeable = false;
    private int isOverlaping = 0;

    private void OnPartClicked(int partID)
    {
        currentPart = Resources.Load("ScriptableObjects/Parts/Part_" + partID) as Part;
        pickingPart.GetComponent<SpriteRenderer>().sprite = currentPart.Img;
        pickingPart.transform.localScale = Vector3.one * currentPart.ScaleImg;
        pickingPart.GetComponent<CircleCollider2D>().radius = currentPart.ScaleCol;
        pickingPart.transform.rotation = Quaternion.identity;

        if (!currentPart.OverlayPart)
        {
            pickingPart.GetComponent<CircleCollider2D>().offset = new Vector2(0f, currentPart.ScaleCol - 0.5f);
        }
        else
        {
            pickingPart.GetComponent<CircleCollider2D>().offset = new Vector2(0f, 0f);
        }

        ShowPlaceable();
        isPicking = true;
        pickingPart.SetActive(true);
        Debug.Log("-$" + currentPart.Price);
    }

    private void PartProjection(Vector2 cursorPos)
    {
        projectionPos.parent.transform.up = new Vector3(cursorPos.x, cursorPos.y, 0f);
        pickingPart.transform.rotation = projectionPos.rotation;
        pickingPart.transform.position = projectionPos.position;
    }

    private void ShowPlaceable()
    {
        if (placeable)
        {
            pickingPart.GetComponent<SpriteRenderer>().color = Color.white;

            if (!currentPart.OverlayPart)
            {
                projectionPos.localPosition = new Vector3(0f, 2.3f + (currentPart.ScaleImg / 2), 0f);
            }
        }
        else
        {
            pickingPart.GetComponent<SpriteRenderer>().color = Color.red;

            if (!currentPart.OverlayPart && isOverlaping <= 0)
            {
                pickingPart.transform.rotation = Quaternion.identity;
            }
        }
    }

    private bool CheckPlaceable(float cursorMag)
    {
        if (cursorMag > PLAT_RAD || isOverlaping > 0) { return false; }

        if (currentPart.OverlayPart)
        {
            if (cursorMag > BODY_RAD - (currentPart.ScaleCol * currentPart.ScaleImg))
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
        GameObject newPart = Instantiate(partPreFab, pickingPart.transform.position, pickingPart.transform.rotation);
        newPart.name = ""+currentPart.ID;  //currentPart.Name;
        newPart.GetComponent<SpriteRenderer>().sprite = currentPart.Img;
        newPart.transform.localScale = Vector3.one * currentPart.ScaleImg;
        newPart.GetComponent<CircleCollider2D>().radius = currentPart.ScaleCol;

        if (!currentPart.OverlayPart)
        {
            newPart.tag = "Part";
            newPart.GetComponent<SpriteRenderer>().sortingOrder = 1;
            newPart.GetComponent<CircleCollider2D>().offset = new Vector2(0f, currentPart.ScaleCol - 0.5f);
        }

        newPart.transform.SetParent(creatureBody);
        isOverlaping = 0;

        Debug.Log(currentPart.Name + " placed");
        pickingPart.SetActive(false);
        isPicking = false;
    }

    private void SelectPart(GameObject part)
    {
        if (part.tag == "Part")
        {
            partSelected = part;

            Debug.Log("Seleccionada la parte " + partSelected.name);

            // move RotationUI to part.transform.posotion
        }
    }

    private void DeselectPart()
    {
        partSelected = null;

        Debug.Log("Part unselected");
    }

    public void PartTrigger(bool enter, bool overlayPart)
    {
        if (overlayPart != currentPart.OverlayPart) { return; }
        isOverlaping += enter ? 1 : -1;
        Debug.Log("toco");
    }

    public void TaskUploadCreature()
    {
        List<Vector3> childrenPos = new List<Vector3>();
        List<int> childrenType = new List<int>();

        for (int i = 0; i < creatureBody.childCount; i++)
        {
            Transform child = creatureBody.GetChild(i);
            childrenPos.Add(new Vector3(child.localPosition.x, child.localPosition.y, child.eulerAngles.z));
            childrenType.Add(int.Parse(child.name));
        }

        PersistentData.Instance.partsPos = childrenPos;
        PersistentData.Instance.partsType = childrenType;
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
            Vector2 cursorPos = (Vector2)Camera.main.ScreenToWorldPoint(Input.mousePosition);
            pickingPart.transform.position = cursorPos;

            if (placeable != CheckPlaceable(cursorPos.magnitude))
            {
                placeable ^= true;
                ShowPlaceable();
            }

            if (!currentPart.OverlayPart && (placeable || isOverlaping > 0))
            {
                PartProjection(cursorPos);
            }

            if (Input.GetButtonDown("Fire1"))
            {
                if (placeable == false)
                {
                    Debug.Log("+$" + currentPart.Price);
                    pickingPart.SetActive(false);
                    isPicking = false;
                    isOverlaping = 0;
                }
                else
                {
                    PlacePart();
                }
            }
        }
        else if (Input.GetButtonDown("Fire1"))
        {
            Vector2 mousePos = (Vector2)Camera.main.ScreenToWorldPoint(Input.mousePosition);
            RaycastHit2D hit;
            hit = Physics2D.Raycast(mousePos, Vector2.zero, 0.0001f, clickable);

            if (hit)
            {
                SelectPart(hit.collider.gameObject);
            }
            else
            {
                DeselectPart();
            }
        }
    }
}
