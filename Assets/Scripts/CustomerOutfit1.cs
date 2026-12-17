using UnityEngine;

// Put this on the Zuri prefab and the Mia prefab
public class CustomerOutfit : MonoBehaviour
{
    // The three child objects that show what the customer is wearing
    public SpriteRenderer topSlot;
    public SpriteRenderer bottomSlot;
    public SpriteRenderer shoesSlot;

    public void Wear(ClothingType type, Sprite clothing)
    {
        if (type == ClothingType.Top)
        {
            topSlot.sprite = clothing;
        }
        else if (type == ClothingType.Bottom)
        {
            bottomSlot.sprite = clothing;
        }
        else if (type == ClothingType.Shoes)
        {
            shoesSlot.sprite = clothing;
        }
    }
}
