using UnityEngine;

[CreateAssetMenu(fileName = "Part_", menuName = "Custom/Part", order = 0)]
public class Part : ScriptableObject
{
    public int ID;
    public string Name;
    //public float offsetPivot; // If equal to 0 then Part is overlay
    public bool OverlayPart;
    public Sprite Img;
    public float ScaleImg, ScaleCol; // Scale factor for the image (Sprite) and collider2D
    public int Price;
    public PartTrait[] Traits;
    public PartAction[] Actions;
}