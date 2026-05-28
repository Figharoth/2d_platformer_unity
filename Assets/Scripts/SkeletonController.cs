using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonController : MonoBehaviour
{
    private Rigidbody2D rb;
    public GameObject pointA;
    public GameObject pointB;
    public float moveSpeed;

    public Transform playerTransform;
    public bool isChasing;
    public float chaseDistance;
    private Transform currentPoint;

    public HealthBar healthBar;
    public int health = 140;
    AudioManager audioManager; // Referencja do AudioManagera

    private void Awake()
    {
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
    }

    void Start()
    {
        healthBar.SetMaxHealth(health);
        rb = GetComponent<Rigidbody2D>();
        currentPoint = pointB.transform;
    }

    private void FlipSkeleton()
    {
        // Flip the lizard when changing direction
        Vector3 SkeletonScale = transform.localScale;
        SkeletonScale.x = currentPoint == pointB.transform ? Mathf.Abs(SkeletonScale.x) : -Mathf.Abs(SkeletonScale.x);
        transform.localScale = SkeletonScale;
    }

    // Update is called once per frame
    void Update()
    {
        if (isChasing)
        {
            if (transform.position.x > playerTransform.position.x)
            {
                transform.localScale = new Vector3(-3, 3, 1);
                transform.position += Vector3.left * moveSpeed * Time.deltaTime;
            }
            if (transform.position.x < playerTransform.position.x)
            {
                transform.localScale = new Vector3(3, 3, 1);
                transform.position += Vector3.right * moveSpeed * Time.deltaTime;
            }
        }

        else
        {

            if (Vector2.Distance(transform.position, playerTransform.position) < chaseDistance)
            {
                isChasing = true;
            }

            //Vector2 point = currentPoint.position - transform.position;
            if (currentPoint == pointB.transform)
            {
                if (rb == null)
                {
                    Console.WriteLine("bagno");
                }
                rb.velocity = new Vector2(moveSpeed, 0);
            }
            else
            {
                rb.velocity = new Vector2(-moveSpeed, 0);
            }

            if (Vector2.Distance(transform.position, currentPoint.position) < 0.5f && currentPoint == pointB.transform)
            {
                currentPoint = pointA.transform;
                FlipSkeleton();
            }
            if (Vector2.Distance(transform.position, currentPoint.position) < 0.5f && currentPoint == pointA.transform)
            {
                currentPoint = pointB.transform;
                FlipSkeleton();
            }

        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Bullet")) // Check if the collision is with a bullet
        {
            Debug.Log("Hit is made");
            TakeDamage(40);
            Debug.Log("Remaining health" + health);
            Destroy(collision.gameObject);
        }
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        healthBar.SetHealth(health);
        isChasing = true;

        if (health <= 0)
        {
            Die();
        }
    }
    private void Die()
    {
        audioManager.PlaySFX(audioManager.skeletonDeath);
        Destroy(gameObject);
    }
}
