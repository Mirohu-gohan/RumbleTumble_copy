using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Localization.Settings;

public class UIModule
{
    private GameManager_M gm;

    public UIModule(GameManager_M manager) => gm = manager;

    //Gameラウンド表示
    public void UpdateRoundDisplay()
    {
        if (gm.roundTextUI != null)
        {
            if (GameManager_M.selectedGameMode == GameManager_M.Mode.ScoreMode)
            {
                gm.roundTextUI.gameObject.SetActive(false);
                return;
            }
            gm.roundTextUI.gameObject.SetActive(true);

            string localizedText = LocalizationSettings.StringDatabase.GetLocalizedString(
               "UI_text",
               "RoundFormat",
               new object[] { GameManager_M.CurrentRound }
              );
            gm.roundTextUI.text = localizedText;
        }
    }

    public IEnumerator InitializeUIWithDelay()
    {
        yield return null;
        if (PlayerUIManager.Instance != null)
        {
            bool isScoreMode = (gm.CurrentModeState == GameManager_M.Mode.ScoreMode);
            PlayerUIManager.Instance.InitializePlayerUI(GameManager_M.playerWins.Length, isScoreMode);

            if (gm.CurrentModeState == GameManager_M.Mode.SuddenDeath)
            {
                for (int i = 0; i < GameManager_M.playerWins.Length; i++)
                {
                    if (!GameManager_M._qualifiedIndices.Contains(i)) PlayerUIManager.Instance.SetPlayerDead(i);
                }
            }
        }
        for (int i = 0; i < GameManager_M.playerWins.Length; i++)
        {
            if (gm.CurrentModeState == GameManager_M.Mode.ScoreMode)
                PlayerUIManager.Instance.UpdatePlayerScore(i, GameManager_M.currentScores[i]);
            else
                PlayerUIManager.Instance.UpdatePlayerStars(i, GameManager_M.playerWins[i]);
        }
    }

    public IEnumerator StartGameSequence()
    {
        gm.isGameStarted = false;
        gm.PlayerState.SetAllPlayersControl(false);

        // サドンデスの場合だけ表示
        if (gm.CurrentModeState == GameManager_M.Mode.SuddenDeath)
        {
            if (gm.suddenDeathUI != null)
            {
                gm.suddenDeathUI.SetActive(true);

                // 2秒表示
                yield return new WaitForSeconds(2.0f);

                gm.suddenDeathUI.SetActive(false);
            }
        }

        else
        {
            // 通常モードでは念のため非表示
            if (gm.suddenDeathUI != null)
            {
                gm.suddenDeathUI.SetActive(false);
            }
        }

        // その後カウントダウン
        yield return gm.StartCoroutine(StartCountdown());
    }



    //Gameスタート時のカウントダウン
    public IEnumerator StartCountdown()
    {
        yield return null;
        gm.isGameStarted = false;

        // カウントダウン開始前に全員の操作・BOTの思考を止める
        gm.PlayerState.SetAllPlayersControl(false);

        // サドンデス突入時などに、前の慣性で滑っていかないよう物理速度を完全にゼロにする
        foreach (var player in gm.GetActivePlayers())
        {
            if (player == null) continue;
            Rigidbody rb = player.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
        }

        // ここで初めてサドンデスフラグをリセット
        GameManager_M._isSuddenDeathNext = false;

        int count = 3;
        while (count > 0)
        {
            if (gm.CountdownUI != null)
            {
                gm.CountdownUI.text = count.ToString();
                gm.CountdownUI.color = (count <= 1) ? Color.red : Color.white;
                gm.StartCoroutine(GhostTrailEffect(gm.CountdownUI));

                gm.PlayerState.SetAllPlayersControl(false);

                yield return new WaitForSeconds(1.0f);
                count--;
            }
        }

        if (gm.CountdownUI != null)
        {
            gm.CountdownUI.text = "Fight!!";
            gm.CountdownUI.color = Color.yellow;
            gm.StartCoroutine(GhostTrailEffect(gm.CountdownUI));

            if (SoundManager.Instance != null) SoundManager.Instance.PlaySE(SoundManager.Instance.gameStartGongSE);
            gm.isGameStarted = true;

            gm.PlayerState.SetAllPlayersControl(true);

            yield return new WaitForSeconds(1.0f);
            gm.CountdownUI.text = "";
        }
    }

    private IEnumerator GhostTrailEffect(Text uiText)
    {
        Text ghost = Object.Instantiate(uiText, uiText.transform.parent);
        ghost.transform.localPosition = uiText.transform.localPosition;

        float duration = 0.6f;
        float elapsed = 0f;
        Vector3 startScale = Vector3.one;
        Vector3 endScale = new Vector3(3.0f, 3.0f, 1f);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            ghost.transform.localScale = Vector3.Lerp(startScale, endScale, t);
            ghost.color = new Color(uiText.color.r, uiText.color.g, uiText.color.b, 1f - t);
            yield return null;
        }
        Object.Destroy(ghost.gameObject);
    }   

    #region   リザルト表示


    private void DestroyBattlePlayers()
    {
        if (PlayerDataHolder.Instance == null)
            return;

        foreach (GameObject player in PlayerDataHolder.Instance.players)
        {
            if (player != null)
            {
                Object.Destroy(player);
            }
        }

        PlayerDataHolder.Instance.ClearList();
    }


    public IEnumerator WaitAndShowResult()
    {
        // ゲーム終了
        gm.isGameStarted = false;

        // Player/BOT操作停止
        gm.PlayerState.SetAllPlayersControl(false);


        // 終了SEなどを鳴らすならここ
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.StopBGM();

            if (SoundManager.Instance.gameEndGongSE != null)
            {
                SoundManager.Instance.PlaySE(
                    SoundManager.Instance.gameEndGongSE
                );
            }
        }

        // 0.3秒スローモーション
        Time.timeScale = 0.5f;

        yield return new WaitForSecondsRealtime(0.5f);

        Time.timeScale = 0f;

        
        foreach (GameObject player in gm.GetActivePlayers())
        {
            if (player == null)
                continue;

            Rigidbody rb = player.GetComponent<Rigidbody>();

            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
        }

        //静止
        yield return new WaitForSecondsRealtime(0.5f);


        // Resultへ渡すデータを保存
        ResultData.Save();

        ResultData.WinnerIndex =
            gm.CurrentModeState == GameManager_M.Mode.ScoreMode
                ? GetScoreWinnerIndex()
                : GetWinnerIndex();

        // シーン移動前に必ず戻す
        Time.timeScale = 1f;
        AudioListener.pause = false;

        SceneManager.LoadScene("ResultScene");
    }

    public void ShowResultUI(string resultText)
    {


        if (gm.resultCanvas != null) gm.resultCanvas.SetActive(true);

        var pm = Object.FindFirstObjectByType<PauseManager>();
        if (pm != null && pm.pausePanel != null) pm.pausePanel.SetActive(false);

        if (gm.resultBlurVolume != null) gm.resultBlurVolume.SetActive(true);

        if (gm.winnerNameTextUI != null)
        {
            gm.winnerNameTextUI.text = resultText;
            gm.winnerNameTextUI.gameObject.SetActive(true);
        }

        if (gm.resultTextUI != null)
        {
            gm.resultTextUI.text = "Result";
            gm.resultTextUI.gameObject.SetActive(true);
        }

        if (gm.resultRibbon != null)
        {
            gm.resultRibbon.gameObject.SetActive(true);
        }

        Button firstButton = gm.resultCanvas.GetComponentInChildren<Button>();
        if (firstButton != null) firstButton.Select();
    }

    public int GetWinnerIndex()
    {
       for(int i =0; i <GameManager_M.playerWins.Length; i++)
        {
            if (GameManager_M.playerWins[i] >=3)
            {
                return i;
            }
        }
        return -1;
    }

    public int GetScoreWinnerIndex()
    {
        int maxScore = -1;
        int winnerIndex = -1;

        for (int i = 0; i < GameManager_M.currentScores.Length; i++)
        {
            if (GameManager_M.currentScores[i] > maxScore)
            {
                maxScore = GameManager_M.currentScores[i];
                winnerIndex = i;
            }
        }

        return winnerIndex;
    }
    #endregion
}
