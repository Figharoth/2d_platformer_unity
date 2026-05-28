using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet1 : MonoBehaviour
{
    public int damage = 40;
    public LayerMask groundLayer; // Referencja do warstwy "Ground"
    
    private void Start()
    {
        // Pobierz warstwę "Ground" automatycznie
        groundLayer = LayerMask.GetMask("Ground");
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Sprawdź czy pocisk zderzył się z przeciwnikiem
        if (collision.CompareTag("Enemy"))
        {
            GetComponent<Collider2D>().enabled = false;
            GetComponent<Rigidbody2D>().velocity = Vector2.zero;
            Destroy(gameObject);
        }
        // Sprawdź czy pocisk zderzył się z obiektem na warstwie "Ground"
        else if (((1 << collision.gameObject.layer) & groundLayer) != 0)
        {
            Debug.Log("Pocisk zderzył się z obiektem warstwy Ground: " + collision.gameObject.name);
            
            // Opcjonalnie - dodaj efekt uderzenia pocisku o ziemię
            // Instantiate(hitEffectPrefab, transform.position, Quaternion.identity);
            
            // Dezaktywuj collider i zatrzymaj pocisk
            GetComponent<Collider2D>().enabled = false;
            GetComponent<Rigidbody2D>().velocity = Vector2.zero;
            
            // Zniszcz pocisk
            Destroy(gameObject);
        }
    }
}
