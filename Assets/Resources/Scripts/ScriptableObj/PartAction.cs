using UnityEngine;

//[CreateAssetMenu(fileName = "PartAction", menuName = "Custom/PartAction", order = 0)]
public abstract class PartAction : ScriptableObject
{
    public abstract void ApplyEffect(Transform part);
}