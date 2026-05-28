using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorController : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private Collider2D doorCollider;

    // Start is called before the first frame update
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        doorCollider = GetComponent<Collider2D>();
    }

    public void OpenDoor()
    {
        // Ukryj drzwi i wy³¹cz kolizjê
        if (spriteRenderer != null)
            spriteRenderer.enabled = false;

        if (doorCollider != null)
            doorCollider.enabled = false;
    }

    public void CloseDoor()
    {
        // Poka¿ drzwi i w³¹cz kolizjê
        if (spriteRenderer != null)
            spriteRenderer.enabled = true;

        if (doorCollider != null)
            doorCollider.enabled = true;
    }
}
