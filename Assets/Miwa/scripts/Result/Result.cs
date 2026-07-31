using UnityEngine;
using UnityEngine.UI;

public class Result : MonoBehaviour
{
    [Header("UI")]
    public Text WinnerText;
    public Text modeText;

    public Text[] playerWinTexts;
    public Text[] playerScoreTexts;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 1f;

        WinnerText.text=ResultData.WinnerName;

        modeText.text = ResultData.IsScoreMode ?
            "Score Mode" :
            "Survaival";

        for (int i=0;i<4;i++)
        {
            if (playerWinTexts.Length>i)
            {
                playerWinTexts[i].text="★"+ResultData.PlayerWins[i];
            }

            if(playerScoreTexts.Length>i)
            {
                playerScoreTexts[i].text=ResultData.PlayerScores[i].ToString();
            }
        }
    }


    public void BackTitle()
    {
        ResultData.Reset();

        GameManager_M.CurrentRound = 1;

        System.Array.Clear(GameManager_M.playerWins, 0, 4);
        System.Array.Clear(GameManager_M.currentScores, 0, 4);

        UnityEngine.SceneManagement.SceneManager.LoadScene("Title");
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
