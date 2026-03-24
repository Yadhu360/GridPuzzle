using System.Collections;
using UnityEngine;
using TMPro;

public class FadeText : MonoBehaviour
{
    public float showTime = 2f;
    public float fadeDuration = 1f;

    private TextMeshProUGUI text;

    void Start()
    {
        text = GetComponent<TextMeshProUGUI>();
        StartCoroutine(FadeOut());
    }

    IEnumerator FadeOut()
    {
        yield return new WaitForSeconds(showTime);

        float t = 0f;
        Color originalColor = text.color;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, t / fadeDuration);

            text.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);

            yield return null;
        }

        gameObject.SetActive(false); 
    }
}