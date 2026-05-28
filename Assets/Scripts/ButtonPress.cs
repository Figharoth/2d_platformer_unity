using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonPress : MonoBehaviour
{
    public Sprite unpressedSprite;
    public Sprite pressedSprite;
    public GameObject door; // Referencja do drzwi
    private SpriteRenderer spriteRenderer;
    private bool isPressed = false;

    // Start is called before the first frame update
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = unpressedSprite;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!isPressed && collision.CompareTag("Player"))
        {
            spriteRenderer.sprite = pressedSprite;
            isPressed = true;

            // Wywo³anie metody z drzwi
            if (door != null)
            {
                DoorController doorController = door.GetComponent<DoorController>();
                if (doorController != null)
                {
                    doorController.OpenDoor();
                }
            }
        }
    }
}
