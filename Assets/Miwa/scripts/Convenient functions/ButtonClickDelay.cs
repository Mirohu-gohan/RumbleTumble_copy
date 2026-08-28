using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections;

public class ButtonClickDe : MonoBehaviour
{
    [Header("このパネルが開いた時に最初に選択するボタン")]
    [SerializeField] private GameObject firstSelectedButton;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private Button button;
    [SerializeField] private float delaySeconds = 5f;

    //ボタン連打防止
    void OnEnable()
    {
        if (button != null)
        {
            button.interactable = false;
        }

        StartCoroutine(EnableButtonAfterDelay());
    }

    private IEnumerator EnableButtonAfterDelay()
    {
        yield return new WaitForSeconds(delaySeconds);

        if (button != null)
        {
            // ボタンを有効化
            button.interactable = true;
        }

        // ボタンが有効になった後にフォーカスを当てる
        if (firstSelectedButton != null)
        {
            SetFocus();
        }
    }
    private void SetFocus()
    {
        // 現在の選択状態をクリアしてから新しく選択
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(firstSelectedButton);
    }
}
