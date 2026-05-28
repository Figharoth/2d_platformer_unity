using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class LizardController : MonoBehaviour
{

    public GameObject pointA;
    public GameObject pointB;
    private Rigidbody2D rb;
    private Animator anim;
    private Transform currentPoint;
    public float speed = 2f;
    private float horizontalMovement;
    public float detectionRadius = 5f; // Promień wykrywania gracza
    private GameObject player;
    private bool isPlayerDetected = false;
    public float fireRate = 1f; // Czas między strzałami (w sekundach)
    private float nextFireTime = 0f;
    private bool canShoot = false;
    public GameObject bulletPrefab; // Prefab pocisku
    public Transform shootingPoint; // Punkt, z którego będzie wystrzeliwany pocisk
    public float bulletSpeed = 1f; // Prędkość pocisku
    AudioManager audioManager; // Referencja do AudioManagera
    public HealthBar healthBar;
    public int health = 100;

    private void Awake()
    {
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
    }

    private void Shoot()
    {
        GameObject bullet = Instantiate(bulletPrefab, shootingPoint.position, Quaternion.identity);
        Rigidbody2D bulletRb = bullet.GetComponent<Rigidbody2D>();
        bulletRb.velocity = new Vector2(transform.localScale.x * 3f, 0);
        Destroy(bullet, 3f);
        audioManager.PlaySFX(audioManager.lizardShoot);
    }



    // Start is called before the first frame update
    void Start()
    {
        Debug.Log(gameObject.name + " - pointA: " + (pointA != null ? pointA.name : "NULL"));
            Debug.Log(gameObject.name + " - pointB: " + (pointB != null ? pointB.name : "NULL"));
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        currentPoint = pointB.transform;
        anim.SetBool("isShooting", false);
        // Znajdź obiekt gracza
        player = GameObject.FindGameObjectWithTag("Player");
            }

    private void FlipLizard()
    {
        // Flip the lizard when changing direction
        Vector3 lizardScale = transform.localScale;
        lizardScale.x = currentPoint == pointB.transform ? Mathf.Abs(lizardScale.x) : -Mathf.Abs(lizardScale.x);
        transform.localScale = lizardScale;
    }

    // Update is called once per frame
    void Update()
    {
        // Sprawdź, czy gracz jest w zasięgu
        if (player != null)
        {
            float distanceToPlayer = Vector2.Distance(transform.position, player.transform.position);
            
            if (distanceToPlayer <= detectionRadius)
            {
                // Gracz został wykryty
                isPlayerDetected = true;
                
                // Sprawdź czy gracz jest na tej samej wysokości (z małą tolerancją)
                float heightDifference = Mathf.Abs(player.transform.position.y - transform.position.y);
                bool isPlayerAtSameHeight = heightDifference < 0.5f; // Tolerancja 0.5 jednostki
                
                // Obrót w kierunku gracza
                Vector3 direction = player.transform.position - transform.position;
                Vector3 lizardScale = transform.localScale;
                
                // Jeśli gracz jest po prawej stronie jaszczurki
                if (direction.x > 0)
                {
                    lizardScale.x = Mathf.Abs(lizardScale.x); // Patrz w prawo
                }
                // Jeśli gracz jest po lewej stronie jaszczurki
                else if (direction.x < 0)
                {
                    lizardScale.x = -Mathf.Abs(lizardScale.x); // Patrz w lewo
                }
                transform.localScale = lizardScale;
                
                // Obsługa strzelania z odstępem czasowym - tylko gdy gracz jest na tej samej wysokości
                if (Time.time >= nextFireTime && isPlayerAtSameHeight)
                {
                    // Możemy strzelać
                    anim.SetBool("isShooting", true);
                    Shoot(); // Wywołanie metody strzału
                    nextFireTime = Time.time + fireRate;
                    canShoot = true;
                }
                else if (canShoot && Time.time >= nextFireTime - fireRate + 0.3f) // Zakończ animację po 0.3s
                {
                    anim.SetBool("isShooting", false);
                    canShoot = false;
                }
                else if (!isPlayerAtSameHeight)
                {
                    // Jeśli gracz nie jest na tej samej wysokości, wyłącz animację strzelania
                    anim.SetBool("isShooting", false);
                }
            }
            else if (distanceToPlayer > detectionRadius && isPlayerDetected)
            {
                // Gracz opuścił zasięg
                isPlayerDetected = false;
                anim.SetBool("isShooting", false);
            }
        }

                // Standardowy= oruszaj się tylko jeśli nie wykryto gracza
        if (!isPlayerDetected)
        {
            if (currentPoint == pointB.transform)
            {
                rb.velocity = new Vector2(speed, 0);
            }
            else {
                rb.velocity = new Vector2(-speed, 0);
            }
        }
        else
        {
            // Zatrzymaj jaszczurkę, gdy wykryje gracza
            rb.velocity = Vector2.zero;
        }

        // Zmiana punktu docelowego
        if(Vector2.Distance(transform.position, currentPoint.position) < 0.5f && currentPoint == pointB.transform)    
        {
            currentPoint = pointA.transform;
            FlipLizard();
        }
        if(Vector2.Distance(transform.position, currentPoint.position) < 0.5f && currentPoint == pointA.transform)    
        {
            currentPoint = pointB.transform;
            FlipLizard();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Bullet")) // Check if the collision is with a bullet
        {
            TakeDamage(40);
            Destroy(collision.gameObject);
        }
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        healthBar.SetHealth(health);

        if (health <= 0)
        {
            Die();
            audioManager.PlaySFX(audioManager.lziardDeath);
        }
        audioManager.PlaySFX(audioManager.lizardHit);
    }
    private void Die()
    {
        audioManager.PlaySFX(audioManager.skeletonDeath);
        Destroy(gameObject);
    }

}
