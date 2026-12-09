using UnityEngine;

[CreateAssetMenu(menuName = "Custom/PartTrait/CustomColor")]
public class CustomColor : PartTrait
{
    [SerializeField] private Color newColor;

    public override void ApplyEffect(Transform part)
    {
        part.GetComponent<SpriteRenderer>().color = newColor;
    }
}
