using UnityEngine;
using UnityEngine.UI;

public class PlayerStatusUI : MonoBehaviour
{
    [Header("背景のImageコンポーネント")]
    public Image backgroundPanel;

    private Sprite myAliveSprite;
    private Sprite myDeadSprite;

    [Header("サバイバル用の星")]
    public Image[] stars;

    [Header("星の色設定")]
    public Color starOnColor = Color.yellow;
    public Color starOffColor = Color.gray;

    [Header("スコアモード用")]
    [SerializeField] private Image scoreStar;
    [SerializeField] private Text multiplyText;
    [SerializeField] private Text scoreText;

    [Header("王冠")]
    [SerializeField] private GameObject crown;


    public void SetupUI(
        int initialValue,
        Sprite alive,
        Sprite dead,
        bool isScoreMode)
    {
        myAliveSprite = alive;
        myDeadSprite = dead;

        SetCrown(false);

        if (backgroundPanel != null && myAliveSprite != null)
        {
            backgroundPanel.sprite = myAliveSprite;
            backgroundPanel.color = Color.white;
        }

        // -------------------------
        // サバイバル用
        // -------------------------
        if (stars != null)
        {
            foreach (var star in stars)
            {
                if (star != null)
                {
                    star.gameObject.SetActive(!isScoreMode);
                }
            }
        }

        // -------------------------
        // スコアモード用
        // -------------------------
        if (scoreStar != null)
        {
            scoreStar.gameObject.SetActive(isScoreMode);
        }

        if (multiplyText != null)
        {
            multiplyText.gameObject.SetActive(isScoreMode);
        }

        if (scoreText != null)
        {
            scoreText.gameObject.SetActive(isScoreMode);
        }

        if (isScoreMode)
        {
            UpdateScore(initialValue);
        }
        else
        {
            UpdateStars(initialValue);
        }
    }


    public void SetCrown(bool active)
    {
        if (crown != null)
        {
            crown.SetActive(active);
        }
    }


    public void UpdateStars(int score)
    {
        if (stars == null || stars.Length == 0)
        {
            return;
        }

        for (int i = 0; i < stars.Length; i++)
        {
            if (stars[i] != null)
            {
                stars[i].color =
                    (i < score)
                    ? starOnColor
                    : starOffColor;
            }
        }
    }


    public void UpdateScore(int score)
    {
        if (scoreText != null)
        {
            scoreText.text = score.ToString();
        }
    }


    public void SetEliminated(bool isDead)
    {
        if (backgroundPanel != null)
        {
            backgroundPanel.sprite =
                isDead
                ? myDeadSprite
                : myAliveSprite;
        }
    }
}