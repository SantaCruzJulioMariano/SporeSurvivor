using UnityEngine;

//[CreateAssetMenu(fileName = "PartTrait", menuName = "Custom/PartTrait", order = 0)]
public abstract class PartTrait : ScriptableObject
{
    public abstract void ApplyEffect(Transform part);
}
