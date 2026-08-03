using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class Result : MonoBehaviour
{
    private const int PlayerCount = 4;

    [Header("3D Player")]
    [SerializeField] private GameObject winPlayer;
    [SerializeField] private GameObject[] losePlayers = new GameObject[3];

    [Tooltip("0=赤、1=青、2=緑、3=黄")]
    [SerializeField]
    private Material[] playerMaterials =
        new Material[PlayerCount];

    [Header("勝者UI")]
    [SerializeField] private ResultPlayerUI winnerUI;

    [Header("敗者UI")]
    [SerializeField]
    private ResultPlayerUI[] loserUIs =
        new ResultPlayerUI[3];

    [Header("星画像")]
    [SerializeField] private Sprite bigYellowStarSprite;
    [SerializeField] private Sprite bigGrayStarSprite;

    [SerializeField] private Sprite smallYellowStarSprite;
    [SerializeField] private Sprite smallGrayStarSprite;

    [Header("基本表示")]
    [SerializeField] private Text winnerText;
    [SerializeField] private Text modeText;
    [Header("モード別表示")]
    [SerializeField] private GameObject survivalUI;
    [SerializeField] private GameObject scoreUI;

    [Header("プレイヤー番号画像")]
    [Tooltip("0=Big1P、1=Big2P、2=Big3P、3=Big4P")]
    [SerializeField] private Sprite[] bigPlayerSprites = new Sprite[4];

    [Tooltip("0=Small1P、1=Small2P、2=Small3P、3=Small4P")]
    [SerializeField] private Sprite[] smallPlayerSprites = new Sprite[4];

    private void Start()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;

        SetupPlayers();
        SetupResultUI();
        SetupModeUI();
    }

    private void SetupPlayers()
    {
        if (ResultData.WinnerIndex < 0 ||
            ResultData.WinnerIndex >= PlayerCount)
        {
            return;
        }

        SetPlayerColor(
            winPlayer,
            ResultData.WinnerIndex);

        SetupLosePlayers();
    }

    private void SetupLosePlayers()
    {
        int loseSlotIndex = 0;

        for (int playerIndex = 0;
             playerIndex < PlayerCount;
             playerIndex++)
        {
            if (playerIndex == ResultData.WinnerIndex)
            {
                continue;
            }

            if (loseSlotIndex >= losePlayers.Length)
            {
                break;
            }

            GameObject losePlayer =
                losePlayers[loseSlotIndex];

            // まだ配置されていない枠は無視
            if (losePlayer != null)
            {
                SetPlayerColor(
                    losePlayer,
                    playerIndex);
            }

            loseSlotIndex++;
        }
    }

    private void SetPlayerColor(
        GameObject player,
        int playerIndex)
    {
        if (player == null)
        {
            return;
        }

        if (playerIndex < 0 ||
            playerIndex >= playerMaterials.Length)
        {
            return;
        }

        Transform body =
            player.transform.Find(
                "Character_Mesh/body1");

        if (body == null)
        {
            return;
        }

        SkinnedMeshRenderer bodyRenderer =
            body.GetComponent<SkinnedMeshRenderer>();

        if (bodyRenderer == null)
        {
            return;
        }

        Material material =
            playerMaterials[playerIndex];

        if (material == null)
        {
            return;
        }

        bodyRenderer.material = material;
    }


    private void SetupPlayerUI(
    ResultPlayerUI ui,
    int playerIndex,
    bool isWinner)
    {
        if (ui == null)
        {
            return;
        }

        if (ui.playerNumberImage != null)
        {
            Sprite[] targetSprites =
                isWinner ? bigPlayerSprites : smallPlayerSprites;

            if (playerIndex >= 0 &&
                playerIndex < targetSprites.Length &&
                targetSprites[playerIndex] != null)
            {
                ui.playerNumberImage.sprite =
                    targetSprites[playerIndex];
            }
        }

        if (ResultData.IsScoreMode)
        {
            SetupScoreModeUI(ui, playerIndex);
        }
        else
        {
            SetupSurvivalUI(ui, playerIndex, isWinner);
        }
    }

    private void SetupSurvivalUI(
    ResultPlayerUI ui,
    int playerIndex,
    bool isWinner)
    {
        int winCount =
            ResultData.PlayerWins[playerIndex];

        // スコア用UIを隠す
        if (ui.scoreStar != null)
        {
            ui.scoreStar.gameObject.SetActive(false);
        }

        if (ui.scoreText != null)
        {
            ui.scoreText.gameObject.SetActive(false);
        }

        if (ui.batuText != null)
        {
            ui.batuText.gameObject.SetActive(false);
        }

        Sprite yellowSprite =
            isWinner
                ? bigYellowStarSprite
                : smallYellowStarSprite;

        Sprite graySprite =
            isWinner
                ? bigGrayStarSprite
                : smallGrayStarSprite;

        if (ui.scoreStar != null)
        {
            ui.scoreStar.gameObject.SetActive(false);
        }

        if (ui.batuText != null)
        {
            ui.batuText.gameObject.SetActive(false);
        }

        if (ui.scoreText != null)
        {
            ui.scoreText.gameObject.SetActive(false);
        }

        for (int i = 0; i < ui.survivalStars.Length; i++)
        {
            Image starImage = ui.survivalStars[i];

            if (starImage == null)
            {
                continue;
            }

            starImage.gameObject.SetActive(true);

            bool isAcquired = i < winCount;

            starImage.sprite =
                isAcquired
                    ? yellowSprite
                    : graySprite;
        }
    }


    private void SetupScoreModeUI(
    ResultPlayerUI ui,
    int playerIndex)
    {
        int score = ResultData.PlayerScores[playerIndex];

        // サバイバル用の星を消す
        foreach (Image star in ui.survivalStars)
        {
            if (star != null)
            {
                star.gameObject.SetActive(false);
            }
        }

        // スコア用の星を表示
        if (ui.scoreStar != null)
        {
            ui.scoreStar.gameObject.SetActive(true);
        }

        // × を表示
        if (ui.batuText != null)
        {
            ui.batuText.gameObject.SetActive(true);
        }

        // 数字を表示
        if (ui.scoreText != null)
        {
            ui.scoreText.gameObject.SetActive(true);
            ui.scoreText.text = score.ToString();
        }
    }



    private void SetupResultUI()
    {
        int winnerIndex = ResultData.WinnerIndex;

        SetupPlayerUI(
            winnerUI,
            winnerIndex,
            true);

        int loserSlotIndex = 0;

        for (int playerIndex = 0;
             playerIndex < PlayerCount;
             playerIndex++)
        {
            if (playerIndex == winnerIndex)
            {
                continue;
            }

            if (loserSlotIndex >= loserUIs.Length)
            {
                break;
            }

            SetupPlayerUI(
                loserUIs[loserSlotIndex],
                playerIndex,
                false);

            loserSlotIndex++;
        }
    }

    private void SetupModeUI()
    {
        if (survivalUI != null)
        {
            survivalUI.SetActive(!ResultData.IsScoreMode);
        }
        if (scoreUI != null)
        {
            scoreUI.SetActive(ResultData.IsScoreMode);
        }
    }

    public void BackTitle()
    {
        ResultData.Reset();

        GameManager_M.CurrentRound = 1;

        System.Array.Clear(
            GameManager_M.playerWins,
            0,
            GameManager_M.playerWins.Length);

        System.Array.Clear(
            GameManager_M.currentScores,
            0,
            GameManager_M.currentScores.Length);

        Time.timeScale = 1f;
        AudioListener.pause = false;

        SceneManager.LoadScene("title_UI");
    }
}