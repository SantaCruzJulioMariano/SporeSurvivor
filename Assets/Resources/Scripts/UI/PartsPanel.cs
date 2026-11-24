using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PartsPanel : MonoBehaviour
{
    [SerializeField] private Button[] partButtons;
    [SerializeField] private GameObject pickingPart, body;
    [SerializeField] private Camera creationCamera;
    private Part currentPart;
    private bool isPicking = false;

    private void OnPartClicked(int partID)
    {
        currentPart = Resources.Load("ScriptablesObjects/Part" + partID) as Part;
        pickingPart.GetComponent<SpriteRenderer>().sprite = currentPart.partImg;
        pickingPart.transform.localScale = Vector3.one * currentPart.scaleImg;
        pickingPart.GetComponent<Collider2D>().offset = new Vector2(0, currentPart.offsetPivot);
        pickingPart.GetComponent<CircleCollider2D>().radius = currentPart.scaleCol;
        isPicking = true;
        Debug.Log("-$" + currentPart.price);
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
                isPicking = false;
                pickingPart.GetComponent<SpriteRenderer>().sprite = null;
            }
        }
    }
}
