using TMPro;
using UnityEngine;

public class DialogueBubbleUI : MonoBehaviour
{
    [SerializeField] private TMP_Text text;
    private float timer;

    public bool IsVisible => timer > 0f;

    public void Show(string richText, float duration)
    {
        text.text = richText;
        timer = duration;
        gameObject.SetActive(true);
    }

    private void Update()
    {
        if (timer <= 0f) return;
        if (Time.timeScale == 0f) return;

        timer -= Time.deltaTime;
        if (timer <= 0f)
            gameObject.SetActive(false);
    }
}