using UnityEngine;
using UnityEngine.UI;

public class ItemUIManager : MonoBehaviour
{
    public static ItemUIManager Instance;

    [SerializeField] private Image paintImage;
    [SerializeField] private Text itemText;

  private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        HideAll();
    }

    public void HideAll()
    {
        if (paintImage != null) paintImage.enabled = false;
        if (itemText != null) itemText.enabled = false;
    }

   
    public void ShowPaint()
    {
        if (paintImage != null)
            paintImage.enabled = true;
    }

    public void HidePaint()
    {
        if (paintImage != null)
            paintImage.enabled = false;
    }

    public void ShowText(string msg)
    {
        if (itemText != null)
        {
            itemText.text = msg;
            itemText.enabled = true;
        }
    }

    public void HideText()
    {
        if (itemText != null)
            itemText.enabled = false;
    }
}
