using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PartController : MonoBehaviour
{
    public Part PartData;

    // SetupTraits: called by CreatureLoader at the start of scene to setup custom traits of part
    public void SetupTraits()
    {
        foreach (PartTrait trait in PartData.Traits)
        {
            trait.ApplyEffect(transform);
        }
    }

    // TriggerActions: called by CreatureLoader on cooldown to excecute custom traits actions of part
    public void TriggerActions()
    {
        foreach (PartAction action in PartData.Actions)
        {
            action.ApplyEffect(transform);
        }
    }
}
