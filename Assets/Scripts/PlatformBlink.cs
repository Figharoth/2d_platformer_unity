using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatformBlink : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private Collider2D platformCollider;
    private float timer;
    public float offset = 0;
    public bool isPaltform;

    // Start is called before the first frame update
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        platformCollider = GetComponent<Collider2D>();
        timer = offset;
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer > 2 && isPaltform == true)
        {
            timer = 0;
            isPaltform = false;
            PlatformDisappear();
        }
        else if (timer > 2 && isPaltform == false)
        {
            timer = 0;
            isPaltform = true;
            PlatformAppear();
        }

    }

    public void PlatformDisappear()
    {
        // Ukryj platformê
        if (spriteRenderer != null)
            spriteRenderer.enabled = false;

        if (platformCollider != null)
            platformCollider.enabled = false;
    }

    public void PlatformAppear()
    {
        // Poka¿ drzwi i w³¹cz kolizjê
        if (spriteRenderer != null)
            spriteRenderer.enabled = true;

        if (platformCollider != null)
            platformCollider.enabled = true;
    }
}
