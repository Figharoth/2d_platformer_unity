using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DialogBoxController : MonoBehaviour
{
    [SerializeField]
    public List<TextMeshProUGUI> textBoxes; // Przypisz Line1, Line2, Line3
    public List<string> lines;              // Teksty dialogów

    public float typingSpeed = 0.05f;

    private Coroutine currentTyping;

    void Start()
{
    textBoxes = new List<TextMeshProUGUI>
    {
        GameObject.Find("Line1").GetComponent<TextMeshProUGUI>(),
        GameObject.Find("Line2").GetComponent<TextMeshProUGUI>(),
        GameObject.Find("Line3").GetComponent<TextMeshProUGUI>()
    };
}

    public void ShowLine(int index)
    {
        if (index < 0 || index >= lines.Count || index >= textBoxes.Count)
        {
            Debug.LogWarning("Nieprawidłowy indeks dialogu");
            return;
        }

        if (currentTyping != null)
            StopCoroutine(currentTyping);

        currentTyping = StartCoroutine(TypeLine(textBoxes[index], lines[index]));
    }

    IEnumerator TypeLine(TextMeshProUGUI textBox, string line)
    {
        textBox.text = "";
        foreach (char c in line)
        {
            textBox.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }
    }

    public void ClearAll()
    {
        foreach (var box in textBoxes)
        {
            box.text = "";
        }
    }
}
