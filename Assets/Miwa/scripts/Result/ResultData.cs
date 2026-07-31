using UnityEngine;

public class ResultData : MonoBehaviour
{
    [Header("勝利者名")]
    public static string WinnerName = "";

    [Header("ラウンド数")]
    public static int CurrentRound = 1;
    [Header("勝ち星")]
    public static int[] PlayerWins =new int[4];
    [Header("スコア")]
    public static int[] PlayerScores =new int[4];
    //スコアモードか判定
    public static bool IsScoreMode = false;

    public static void Save()
    {
        WinnerName = "";

        CurrentRound = GameManager_M.CurrentRound;

        IsScoreMode = GameManager_M.selectedGameMode == GameManager_M.Mode.ScoreMode;

        PlayerWins = (int[])GameManager_M.playerWins.Clone();
        PlayerScores = (int[])GameManager_M.currentScores.Clone();
    }

    public static void Reset()
    {
        WinnerName = "";

        CurrentRound = 1;

        PlayerWins =new int[4];
        PlayerScores = new int[4];
    }





    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
