using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PartsPanel : MonoBehaviour
{
    [SerializeField] private Button[] partButtons;
    [SerializeField] private GameObject pickingPart;
    private Part currentPart;

    public void OnPartClicked(int partID)
    {
        Debug.Log("Id: " + partID);
        currentPart = Resources.Load("ScriptablesObjects/Part" + partID) as Part;
        pickingPart.GetComponent<SpriteRenderer>().sprite = currentPart.partImg;
        pickingPart.transform.localScale = new Vector3(currentPart.scaleFactor, currentPart.scaleFactor, currentPart.scaleFactor);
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
}
