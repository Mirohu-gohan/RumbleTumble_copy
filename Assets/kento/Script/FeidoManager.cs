using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FeidoManager : MonoBehaviour
{
    private Image image;

    void Start()
    {
        image = GetComponent<Image>();
    }


    public IEnumerator Faide(float duration, bool fade)
    {
        Color color = image.color;
        var startAlpha = fade ? 0.0f : 1.0f;
        var endAlpha = fade ? 1.0f : 0.0f;
        float time = 0.0f;

        while (time < duration)
        {
            time += Time.unscaledDeltaTime;
            Debug.Log("time: " + time);

            var Alpha = Mathf.Lerp(startAlpha,endAlpha,time / duration);

            image.color = new Color(color.r, color.g, color.b, Alpha);

            yield return null;
        }
        image.color = new Color(color.r, color.g, color.b, endAlpha);
    }
}
