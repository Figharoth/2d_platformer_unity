using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public LayerMask groundLayer; // Referencja do warstwy "Ground"
    
    private void Start()
    {
        // Pobierz warstwę "Ground" automatycznie
        groundLayer = LayerMask.GetMask("Ground");
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Sprawdź czy pocisk zderzył się z graczem
        if (collision.CompareTag("Player"))
        {
            // Pocisk trafił gracza, logika obrażeń jest obsługiwana przez gracza
            // Player powinien wywołać własną metodę TakeDamage
            GetComponent<Collider2D>().enabled = false;
            GetComponent<Rigidbody2D>().velocity = Vector2.zero;
            Destroy(gameObject);
        }
        // Sprawdź czy pocisk zderzył się z obiektem na warstwie "Ground"
        else if (((1 << collision.gameObject.layer) & groundLayer) != 0)
        {
            Debug.Log("Pocisk przeciwnika zderzył się z obiektem warstwy Ground: " + collision.gameObject.name);
            
            // Dezaktywuj collider i zatrzymaj pocisk
            GetComponent<Collider2D>().enabled = false;
            GetComponent<Rigidbody2D>().velocity = Vector2.zero;
            
            // Zniszcz pocisk
            Destroy(gameObject);
        }
    }
}
