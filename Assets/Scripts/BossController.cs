using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossController : MonoBehaviour
{

    public float speed;
    private GameObject player;

    public float bulletSpeed = 5f;
    public GameObject bulletPrefab;
    public float shootInterval = 4f;

    public HealthBar healthBar;
    public int health = 140;

    public CutsceneController2D cutsceneAfterDeath;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        StartCoroutine(ShootInAllDirections());
    }


    // Update is called once per frame
    void Update()
    {
        if (player == null)
            return;
        Chase();
        Flip();
    }

    private void Chase()
    {
        transform.position = Vector2.MoveTowards(transform.position, player.transform.position, speed*Time.deltaTime);
    }

    private void Flip()
    {
        if(transform.position.x>player.transform.position.x)
            transform.rotation = Quaternion.Euler(0, 0, 0);
        else
            transform.rotation = Quaternion.Euler(0, 180, 0);
    }

    private IEnumerator ShootInAllDirections()
    {
        Debug.Log("Started shooting coroutine");
        while (true)
        {
            yield return new WaitForSeconds(shootInterval);
            Debug.Log("Boss is shooting");

            {
                for (int i = 0; i < 8; i++)
                {
                    float angle = i * 45f;
                    Vector2 direction = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));
                    Debug.Log("Strzal");
                    ShootBullet(direction);
                    Debug.Log("Po strzale");
                }
            }
        }
    }

    private void ShootBullet(Vector2 direction)
    {
        Debug.Log("Shot is made");
        GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        Rigidbody2D bulletRb = bullet.GetComponent<Rigidbody2D>();
        bulletRb.velocity = direction.normalized * bulletSpeed;
        Destroy(bullet, 3f);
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

        if (health <= 0)
        {
            Die();
        }
    }
    private void Die()
    {
        Destroy(gameObject);
        if (cutsceneAfterDeath != null)
            cutsceneAfterDeath.StartCutscene();
    }
}
