using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class ResultPlayerUI
{
    [Header("プレイヤー番号画像")]
    public Image playerNumberImage;

    [Header("サバイバル用の星Image")]
    public Image[] stars = new Image[3];

    [Header("スコアモード用Text")]
    public Text[] scoreTexts;
}
