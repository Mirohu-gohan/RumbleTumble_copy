using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class ResultPlayerUI
{
    [Header("プレイヤー番号画像")]
    public Image playerNumberImage;

    [Header("サバイバル用の星Image")]
    public Image[] survivalStars = new Image[3];

    [Header("スコアText")]
    public TMP_Text scoreText;
    public TMP_Text batuText;
    public Image scoreStar;
}
