using UnityEngine;

public static class ResultData
{
    // 勝者
    public static int WinnerIndex = -1;

    // ラウンド
    public static int CurrentRound = 1;

    // 勝ち星
    public static int[] PlayerWins = new int[4];

    // スコア
    public static int[] PlayerScores = new int[4];

    // スコアモード判定
    public static bool IsScoreMode = false;

    public static bool[] IsBot = new bool[4];

    public static void SetPlayerType(int playerIndex, bool isBot)
    {
        if (playerIndex < 0 || playerIndex >= IsBot.Length)
            return;

        IsBot[playerIndex] = isBot;
    }

    //PlayerかBOTかを判定

    public static void Save()
    {
        CurrentRound = GameManager_M.CurrentRound;

        IsScoreMode =
            GameManager_M.selectedGameMode ==
            GameManager_M.Mode.ScoreMode;

        PlayerWins =
            (int[])GameManager_M.playerWins.Clone();

        PlayerScores =
            (int[])GameManager_M.currentScores.Clone();

    }

    public static void Reset()
    {
        WinnerIndex = -1;
        CurrentRound = 1;
        IsScoreMode = false;

        PlayerWins = new int[4];
        PlayerScores = new int[4];

        IsBot = new bool[4];
    }
}
