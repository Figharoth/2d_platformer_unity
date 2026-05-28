using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5.0f;      // Pr�dko�� poruszania si�
    public float jumpForce = 10.0f;     // Si�a skoku
    public float fallMultiplier = 3f;
    public float jumpMultiplier = 3f;
    public float jumpTime;
    Vector2 vecGravity;

    public Transform shootingPoint;     // Miejsce, z kt�rego pocisk b�dzie wystrzeliwany
    public float bulletSpeed = 5f;     // Pr�dko�� pocisku
    public GameObject bulletPrefab; // Prefab pocisku

    private Rigidbody2D rb;
    private bool isGrounded;
    private float horizontalMovement;

    // Warstwa ziemi do sprawdzania, czy gracz dotyka ziemi
    public LayerMask groundLayer;
    public Transform groundCheck;

    private bool isJumping;
    private float jumpCounter;

    Animator animator;

    public int maxBullets = 8; // Maksymalna liczba pocisków
    private List<GameObject> bulletIcons = new List<GameObject>(); // Lista ikon pocisków w HUD
    private int currentBullets; // Aktualna liczba pocisków

    public int maxHealth = 3; // Maksymalna liczba żyć gracza
    private int currentHealth;
    private List<GameObject> heartIcons = new List<GameObject>(); // Lista ikon serc w HUD
    private List<GameObject> heartIconsAll = new List<GameObject>(); // Lista ikon serc w HUD
    private bool isInvincible = false; // Flaga nieśmiertelności
    public float invincibilityDuration = 1f; // Czas trwania nieśmiertelności po trafieniu

    public Transform respawnPoint; // Punkt, w którym gracz zostanie odrodzony po śmierci

    private SpriteRenderer spriteRenderer; // Referencja do komponentu SpriteRenderer gracza

    // Parametry do kontroli odrzutu
    public float knockbackForce = 5f;
    public float knockbackDuration = 0.2f;
    private bool isKnockback = false;
    private Vector2 knockbackDirection;

    AudioManager audioManager; // Referencja do AudioManagera

    public float deathYLimit = -10f; // Y-pozycja, poniżej której gracz ginie (przepaść)

    // Parametry do kontroli szybkostrzelności
    public float fireRate = 0.5f; // Jak często gracz może strzelać (w sekundach)
    private float nextFireTime = 0f; // Czas, kiedy gracz będzie mógł oddać następny strzał

    private void Awake()
    {
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
    }
    private void Start()
    {
        vecGravity = new Vector2(0, -Physics2D.gravity.y);
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        // Inicjalizacja zmiennej czasu dla strzału
        nextFireTime = 0f;

        // Pobierz referencję do SpriteRenderer
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            if (spriteRenderer == null)
            {
                Debug.LogError("Nie znaleziono komponentu SpriteRenderer dla gracza!");
            }
        }

        // Inicjalizacja liczby pocisków
        currentBullets = maxBullets;

        // Znajdź wszystkie ikony pocisków w HUD
        GameObject[] hudBullets = GameObject.FindGameObjectsWithTag("BulletIcon");
        foreach (GameObject bullet in hudBullets)
        {
            bulletIcons.Add(bullet);
        }

        // Sortowanie ikon pocisków, aby były usuwane w odpowiedniej kolejności
        bulletIcons.Sort((a, b) => a.name.CompareTo(b.name));

        // Inicjalizacja zdrowia gracza
        currentHealth = maxHealth;

        // Znajdź wszystkie ikony serc w HUD
        GameObject[] allHearts = GameObject.FindGameObjectsWithTag("HeartIcon");
        foreach (GameObject heart in allHearts)
        {
            heartIconsAll.Add(heart);
            Debug.Log("1 do All");
        }

        heartIconsAll.Sort((a, b) => a.name.CompareTo(b.name));

        // Ustawia ostatni na nieaktywny
        heartIconsAll[3].SetActive(false);

        // Znajdź wszystkie ikony serc w HUD
        GameObject[] hudHearts = GameObject.FindGameObjectsWithTag("HeartIcon");
        foreach (GameObject heart in hudHearts)
        {
            heartIcons.Add(heart);
            Debug.Log("1 do Zwyklych");
        }

        // Sortowanie ikon serc, aby były usuwane w odpowiedniej kolejności
        heartIcons.Sort((a, b) => a.name.CompareTo(b.name));


        // Ustawienie fizyki, aby przeciwnicy nie mogli przepychać gracza
        rb.freezeRotation = true;

        // Możemy też zwiększyć masę gracza
        rb.mass = 10f;
    }

    private void Update()
    {
        // Sprawdź czy gracz spadł w przepaść
        if (transform.position.y < deathYLimit)
        {
            // Gdy gracz spadnie poniżej granicy, natychmiast umiera
            Die();
            return;
        }

        // Jeśli gracz jest w trakcie odrzutu, nie pozwalamy na sterowanie
        if (isKnockback)
            return;

        // Sprawdzanie, czy gracz jest na ziemi
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);

        horizontalMovement = Input.GetAxisRaw("Horizontal");


        // Poruszanie postaci�
        rb.velocity = new Vector2(horizontalMovement * moveSpeed, rb.velocity.y);
        animator.SetFloat("xVelocity", Math.Abs(rb.velocity.x));
        animator.SetFloat("yVelocity", rb.velocity.y);

        if (horizontalMovement > 0) // Poruszamy si� w prawo
        {
            Flip(false);  // Nie flipujemy (patrzymy w prawo)
        }
        else if (horizontalMovement < 0) // Poruszamy si� w lewo
        {
            Flip(true);   // Flipujemy (patrzymy w lewo)
        }

        // Strzelanie (spacja)
        if (Input.GetKeyDown(KeyCode.Space)) // Jeśli naciśnięto spację
        {
            // Sprawdź, czy minął cooldown
            if (Time.time >= nextFireTime)
            {
                animator.SetBool("isShooting", true); // Włącz animację
                Shoot(); // Wywołaj strzał
                // Ustaw czas następnego możliwego strzału
                nextFireTime = Time.time + fireRate;
            }
            else
            {
                // Opcjonalnie: wyświetl informację, że nie można jeszcze strzelać
                // Debug.Log("Nie można jeszcze strzelać! Poczekaj jeszcze " + (nextFireTime - Time.time) + " sekund");
            }
        }

        if (Input.GetKeyUp(KeyCode.Space)) // Je�li zwolniono spacj�
        {
            animator.SetBool("isShooting", false); // Wy��cz animacj�
        }

        // Skok (W)
        if (Input.GetKeyDown(KeyCode.W) && isGrounded)
        {
            isGrounded = false;
            rb.velocity = new Vector2(rb.velocity.x, jumpForce); // Skok w g�r�
            audioManager.PlaySFX(audioManager.jump); // Odtwarzanie dźwięku skoku
            jumpCounter = 0;
            animator.SetBool("isJumping", !isGrounded);
        }



        if (rb.velocity.y > 0 && isJumping)
        {
            rb.velocity += vecGravity * jumpMultiplier * Time.deltaTime;
            jumpCounter += Time.deltaTime;
            if (jumpCounter > jumpTime) isJumping = false;
        }

        if (Input.GetKeyUp(KeyCode.Space))
        {
            isJumping = false;
        }

        if (rb.velocity.y < 0)
        {
            rb.velocity -= vecGravity * fallMultiplier * Time.deltaTime;
        }

        if (isGrounded)
        {
            if (Mathf.Abs(rb.velocity.x) > 0.1f)
            {
                animator.SetBool("isJumping", false);
            }
            else
            {
                animator.SetBool("isJumping", false);
            }
        }
    }

    public void Shoot()
    {
        // Sprawdź czy są dostępne pociski
        if (currentBullets <= 0)
        {
            Debug.Log("Brak amunicji!");
            return; // Przerwij, jeśli nie ma już pocisków
        }
        Debug.Log("Strzał!");
        Debug.Log("Liczba pocisków: " + currentBullets);
        audioManager.PlaySFX(audioManager.shoot); // Odtwarzanie dźwięku strzału
        // Tworzenie pocisku w miejscu strzału
        GameObject bullet = Instantiate(bulletPrefab, shootingPoint.position, Quaternion.identity);
        // Nadanie pociskowi prędkości
        Rigidbody2D bulletRb = bullet.GetComponent<Rigidbody2D>();
        bulletRb.velocity = new Vector2(transform.localScale.x * bulletSpeed, 0);
        // Destroy the bullet after 3 seconds
        Destroy(bullet, 3f);

        // Zmniejsz liczbę dostępnych pocisków
        currentBullets--;

        // Aktualizuj HUD (ukryj odpowiednią ikonę pocisku)
        UpdateBulletIcons();
    }

    private void UpdateBulletIcons()
    {

        // Upewnij się, że liczba pocisków nie jest ujemna
        currentBullets = Mathf.Clamp(currentBullets, 0, maxBullets);

        Debug.Log("Aktualizacja ikon pocisków. Dostępne pociski: " + currentBullets);

        // Iteruj przez wszystkie ikony i ustaw ich widoczność
        for (int i = 0; i < bulletIcons.Count; i++)
        {
            if (bulletIcons[i] == null)
            {
                Debug.LogWarning("Ikona pocisku na pozycji " + i + " jest null!");
                continue;
            }

            // Ustaw widoczność ikony w zależności od liczby dostępnych pocisków
            bulletIcons[i].SetActive(i < currentBullets);
        }


    }

    private void Flip(bool flip)
    {
        Vector3 theScale = transform.localScale;
        theScale.x = flip ? -Mathf.Abs(theScale.x) : Mathf.Abs(theScale.x); // Ustawienie skali w osi X
        transform.localScale = theScale;
    }

    public void TakeDamage()
    {
        if (isInvincible || currentHealth <= 0)
        {
            return; // Jeśli gracz jest nieśmiertelny lub nie ma już zdrowia, nie rób nic
        }

        currentHealth--;
        UpdateHeartIcons();

        // Ustaw isHurt na true, aby uruchomić animację Hurt
        animator.SetBool("isHurt", true);

        // Wyłącz isHurt po krótkim czasie, aby wrócić do normalnych animacji
        StartCoroutine(ResetHurtAnimation());

        if (currentHealth <= 0)
        {
            audioManager.PlaySFX(audioManager.death);
            StartCoroutine(RespawnPlayer());
        }
        audioManager.PlaySFX(audioManager.damage); // Odtwarzanie dźwięku obrażeń
        StartCoroutine(InvincibilityCoroutine());
    }

    private IEnumerator RespawnPlayer()
    {
        // Zatrzymaj ruch gracza
        rb.velocity = Vector2.zero;

        // Wyłącz kontrolę gracza
        this.enabled = false;

        // Wykonaj efekt zanikania gracza
        yield return StartCoroutine(PlayerFadeOut(0.5f));

        // Poczekaj chwilę przed przeładowaniem sceny
        yield return new WaitForSeconds(0.5f);

        // Zamiast respawnować gracza, przeładuj scenę
        GameManager gameManager = FindObjectOfType<GameManager>();
        if (gameManager != null)
        {
            gameManager.ReloadLevel();
        }
        else
        {
            Debug.LogError("Nie znaleziono GameManagera! Nie można przeładować sceny.");

            // Jeśli GameManager nie zostanie znaleziony, użyj standardowego respawnu jako kopii zapasowej
            if (respawnPoint != null)
            {
                transform.position = respawnPoint.position;
            }

            // Przywróć życie gracza
            currentHealth = maxHealth;
            UpdateHeartIcons();
            RestoreAmmo();

            // Wykonaj efekt pojawiania się gracza
            yield return StartCoroutine(PlayerFadeIn(0.5f));

            // Włącz z powrotem kontrolę gracza
            this.enabled = true;
        }
    }

    private IEnumerator InvincibilityCoroutine()
    {
        isInvincible = true;

        // Uruchom efekt migania
        StartCoroutine(BlinkEffect(invincibilityDuration));

        yield return new WaitForSeconds(invincibilityDuration);
        isInvincible = false;
    }

    // Efekt migania gracza
    private IEnumerator BlinkEffect(float duration)
    {
        if (spriteRenderer == null) yield break;

        // Zapisz oryginalny kolor
        Color originalColor = spriteRenderer.color;

        // Liczba mignięć na sekundę
        float blinkFrequency = 10f;
        float elapsedTime = 0f;

        // Migaj przez określony czas
        while (elapsedTime < duration)
        {
            // Oblicz wartość przezroczystości (od 0.2 do 1.0) na podstawie czasu
            float alpha = 0.2f + Mathf.PingPong(elapsedTime * blinkFrequency, 0.8f);

            // Ustaw kolor z nową przezroczystością
            spriteRenderer.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);

            // Zwiększ licznik czasu
            elapsedTime += Time.deltaTime;

            yield return null;
        }

        // Upewnij się, że kolor wraca do oryginalnego na koniec
        spriteRenderer.color = originalColor;
    }

    private void UpdateHeartIcons()
    {
        // Ukryj ikony serc, które zostały już utracone
        for (int i = 0; i < heartIcons.Count; i++)
        {
            if (i >= currentHealth)
            {
                heartIcons[i].SetActive(false);
            }
            else
            {
                heartIcons[i].SetActive(true);
            }
        }
    }

    private IEnumerator PlayerFadeOut(float duration)
    {
        if (spriteRenderer == null) yield break;

        // Zapisz oryginalny kolor
        Color originalColor = spriteRenderer.color;
        Color targetColor = new Color(originalColor.r, originalColor.g, originalColor.b, 0f);
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float normalizedTime = elapsedTime / duration; // 0 do 1
            spriteRenderer.color = Color.Lerp(originalColor, targetColor, normalizedTime);
            yield return null;
        }

        // Upewnij się, że osiągnęliśmy pełną przezroczystość
        spriteRenderer.color = targetColor;
    }

    private IEnumerator PlayerFadeIn(float duration)
    {
        if (spriteRenderer == null) yield break;

        // Zapisz obecny kolor (przezroczysty)
        Color currentColor = spriteRenderer.color;
        Color targetColor = new Color(currentColor.r, currentColor.g, currentColor.b, 1f);
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float normalizedTime = elapsedTime / duration; // 0 do 1
            spriteRenderer.color = Color.Lerp(currentColor, targetColor, normalizedTime);
            yield return null;
        }

        // Upewnij się, że osiągnęliśmy pełną nieprzezroczystość
        spriteRenderer.color = targetColor;
    }

    private IEnumerator ResetHurtAnimation()
    {
        yield return new WaitForSeconds(0.5f); // Czas trwania animacji Hurt
        animator.SetBool("isHurt", false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("EnemyBullet")) // Jeśli gracz zostanie trafiony pociskiem jaszczurki
        {
            TakeDamage();
            Destroy(collision.gameObject); // Zniszcz pocisk po trafieniu
        }
        else if (collision.CompareTag("Ammo")) // Jeśli gracz podniesie amunicję
        {
            // Odnów amunicję
            RestoreAmmo();
            Debug.Log("Amunicja podniesiona!");
            // Odtwórz dźwięk ładowania/podnoszenia amunicji
            AudioManager audioManager = FindObjectOfType<AudioManager>();
            if (audioManager != null)
            {
                audioManager.PlaySFX(audioManager.reload);
            }

            // Zniszcz obiekt amunicji
            Destroy(collision.gameObject);
        }
        else if (collision.CompareTag("HealthPowerUp"))
        {
            IncreaseMaxHealth(1); // Dodaj jedno serce
            audioManager.PlaySFX(audioManager.reload); // Możesz stworzyć dedykowany dźwięk
            Destroy(collision.gameObject); // Zniszcz obiekt power-upa
        }
    }

    private void RestoreAmmo()
    {
        audioManager.PlaySFX(audioManager.reload); // Odtwarzanie dźwięku ładowania amunicji
        // Przywróć pełną amunicję
        currentBullets = maxBullets;

        // Aktualizuj ikony amunicji w HUD
        UpdateBulletIcons();


    }

    // Metoda do obsługi odrzutu gracza
    public void ApplyKnockback(Vector2 sourcePosition)
    {
        // Oblicz kierunek odrzutu (od źródła uderzenia)
        knockbackDirection = (Vector2)transform.position - sourcePosition;

        // Dodaj komponent pionowy, aby gracz był wyrzucany do góry
        knockbackDirection.y += 0.5f; // Można dostosować wartość, aby zmienić wysokość odrzutu

        knockbackDirection.Normalize();

        // Zwiększ siłę odrzutu 5 razy zarówno w osi X, jak i Y
        knockbackDirection *= 2.5f;

        // Wypisz informacje debugowania
        Debug.Log("Applying knockback in direction: " + knockbackDirection + " with force: " + knockbackForce);

        // Rozpocznij efekt odrzutu
        StartCoroutine(KnockbackRoutine());
    }

    private IEnumerator KnockbackRoutine()
    {
        isKnockback = true;

        // Zwiększ siłę odrzutu dla lepszego efektu
        rb.velocity = knockbackDirection * knockbackForce;

        // Poczekaj określony czas
        yield return new WaitForSeconds(knockbackDuration);

        // Zakończ odrzut
        isKnockback = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Collision with: " + collision.gameObject.name + " Tag: " + collision.gameObject.tag);

        // Sprawdź czy kolizja jest z przeciwnikiem (rozszerz warunek dla większej kompatybilności)
        if (collision.gameObject.CompareTag("Enemy") ||
            collision.gameObject.CompareTag("Skeleton") ||
            collision.gameObject.CompareTag("Bat") ||
            collision.gameObject.name.Contains("Skeleton") ||
            collision.gameObject.name.Contains("Enemy") ||
            collision.gameObject.name.Contains("Bat"))
        {
            // Zawsze odrzucaj gracza, niezależnie od nieśmiertelności
            ApplyKnockback(collision.transform.position);

            // Tylko jeśli gracz nie jest nieśmiertelny, zadaj obrażenia
            if (!isInvincible)
            {
                TakeDamage();
            }
        }
    }

    // Dodajemy metodę do obsługi stałej kolizji
    private void OnCollisionStay2D(Collision2D collision)
    {
        // Sprawdź czy kolizja jest z przeciwnikiem
        if (collision.gameObject.CompareTag("Enemy") || collision.gameObject.CompareTag("Skeleton") || collision.gameObject.CompareTag("Bat"))
        {
            // Oblicz kierunek od przeciwnika do gracza
            Vector2 direction = (transform.position - collision.transform.position).normalized;

            // Jeśli prędkość gracza jest niska, dodaj małą siłę odpychającą
            if (rb.velocity.magnitude < 2f)
            {
                rb.AddForce(direction * 3f, ForceMode2D.Impulse);
            }
        }
    }

    // Metoda wywoływana gdy gracz umiera (niezależnie od przyczyny)
    private void Die()
    {
        if (currentHealth <= 0)
            return; // Gracz już jest martwy

        audioManager.PlaySFX(audioManager.death);
        currentHealth = 0; // Ustaw zdrowie na 0
        UpdateHeartIcons();
        StartCoroutine(RespawnPlayer());
    }
    public void IncreaseMaxHealth(int amount)
    {
        maxHealth += amount;
        currentHealth = maxHealth;
        heartIcons.Clear();
        heartIcons = heartIconsAll;
        UpdateHeartIcons();
    }
}
