using UnityEngine;

[CreateAssetMenu(fileName = "Part", menuName = "Custom/Part", order = 0)]
public class Part : ScriptableObject
{
    public int id;
    public string partName;
    //public float offsetPivot; // If equal to 0 then Part is overlay
    public bool isOverlay;
    public Sprite partImg;
    public float scaleImg, scaleCol; // Scale factor for the image (Sprite) and collider2D
    public int price;
}