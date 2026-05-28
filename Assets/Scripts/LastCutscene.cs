using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class CutsceneOnSceneStart2D : MonoBehaviour
{
    public MonoBehaviour playerControlScript; // np. PlayerMovement
    public Animator animator;      // obiekt z ParticleSystemem lub animacj¹
    public Canvas dialogCanvas;
    public TMP_Text dialogText;

    public float delayBeforeExplosion = 2f;
    public float delayBeforeDialog = 1f;

    private bool dialogActive = false;

    void Start()
    {
        // 1. Zablokuj sterowanie gracza
        if (playerControlScript != null)
            playerControlScript.enabled = false;

        // 2. Ukryj wszystko
        dialogCanvas.gameObject.SetActive(false);

        // 3. Zacznij sekwencjê
        StartCoroutine(PlayCutscene());
    }

    private System.Collections.IEnumerator PlayCutscene()
    {
        // Poczekaj
        yield return new WaitForSeconds(delayBeforeExplosion);

        // 4. Wybuch
        animator.SetTrigger("Explosion_Animation");

        yield return new WaitForSeconds(delayBeforeDialog);

        // 5. Dialog
        dialogCanvas.gameObject.SetActive(true);
        dialogText.text = "Teraz, kiedy laboratorium zosta³o zniszczone, te potwory powinny znikn¹æ na zawsze. Wracam do domu.";

        dialogActive = true;
    }

    void Update()
    {
        // 6. Klikniêcie koñczy dialog i oddaje kontrolê graczowi
        if (dialogActive && Input.GetKeyDown(KeyCode.Space))
        {
            SceneManager.LoadScene(0);
            PlayerPrefs.DeleteKey("SavedLevel");
        }
    }
}
