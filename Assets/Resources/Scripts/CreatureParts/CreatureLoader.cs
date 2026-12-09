using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreatureLoader : MonoBehaviour
{
    [SerializeField] private Transform creatureBody;
    [SerializeField] private GameObject partPreFab;

    private void LoadCreature()
    {
        for (int i = 0; i < PersistentData.Instance.partsPos.Count; i++)
        {
            Part currentPart = Resources.Load("ScriptableObjects/Parts/Part_" + PersistentData.Instance.partsType[i]) as Part;

            //Vector3 partPosition = new Vector3(PersistentData.Instance.partsPos[i].x, PersistentData.Instance.partsPos[i].y, 0f);
            //Quaternion partRotation = Quaternion.Euler(0f, 0f, PersistentData.Instance.partsPos[i].z);
            GameObject newPart = Instantiate(partPreFab);//, partPosition, partRotation, creatureBody);
            newPart.name = currentPart.Name;
            newPart.GetComponent<SpriteRenderer>().sprite = currentPart.Img;
            newPart.transform.localScale = Vector3.one * currentPart.ScaleImg;
            newPart.GetComponent<CircleCollider2D>().radius = currentPart.ScaleCol;
            newPart.GetComponent<PartController>().PartData = currentPart;
            newPart.GetComponent<PartController>().SetupTraits();
            newPart.transform.SetParent(creatureBody);
            newPart.transform.localPosition = new Vector3(PersistentData.Instance.partsPos[i].x, PersistentData.Instance.partsPos[i].y, 0f);
            newPart.transform.localRotation = Quaternion.Euler(0f, 0f, PersistentData.Instance.partsPos[i].z);
        }
    }

    private void Start() {
        LoadCreature();
    }
}
