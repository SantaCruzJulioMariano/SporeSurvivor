using UnityEngine;

[CreateAssetMenu(fileName = "Part", menuName = "Custom/Part", order = 0)]
public class Part : ScriptableObject
{
    public string partName;
    public bool isOverlay;
    public Sprite partImg;
    public int scaleFactor;
}