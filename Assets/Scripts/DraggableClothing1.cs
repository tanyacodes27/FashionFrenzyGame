using UnityEngine;

// The three kinds of clothing in the game
public enum ClothingType { Top, Bottom, Shoes }

// Put this on every clothing item hanging on the rails
public class DraggableClothing : MonoBehaviour
{
    public ClothingType type;   // choose Top, Bottom or Shoes in the Inspector
    public Sprite wornSprite;   // optional: picture to show on the customer

    private SpriteRenderer spriteRenderer;
    private Vector3 startPosition;
    private Vector3 grabOffset;
    private int startOrder;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Mouse button pressed on this item
    void OnMouseDown()
    {
        startPosition = transform.position;
        startOrder = spriteRenderer.sortingOrder;
        spriteRenderer.sortingOrder = 100;   // draw in front while dragging
        grabOffset = transform.position - MouseWorldPosition();
    }

    // Mouse held and moving
    void OnMouseDrag()
    {
        transform.position = MouseWorldPosition() + grabOffset;
    }

    // Mouse button released
    void OnMouseUp()
    {
        // Look at everything under the mouse
        Collider2D[] hits = Physics2D.OverlapPointAll(MouseWorldPosition());

        foreach (Collider2D hit in hits)
        {
            CustomerOutfit customer = hit.GetComponentInParent<CustomerOutfit>();

            if (customer != null)
            {
                Sprite spriteToWear = wornSprite != null ? wornSprite : spriteRenderer.sprite;
                customer.Wear(type, spriteToWear);
                break;
            }
        }

        // The item always goes back to its place on the rail
        transform.position = startPosition;
        spriteRenderer.sortingOrder = startOrder;
    }

    // Turns the mouse position on screen into a position in the game world
    Vector3 MouseWorldPosition()
    {
        Vector3 position = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        position.z = 0;
        return position;
    }
}
