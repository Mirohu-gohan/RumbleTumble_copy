using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;

public class Result : MonoBehaviour
{
    private const int PlayerCount = 4;

    [Header("表示用のPrefab")]
    [SerializeField] private GameObject playerPrefab;

    [SerializeField] private GameObject botPrefab;

    [Header("生成位置")]
    [SerializeField] private Transform winPlayerSpawnPoint;

    [SerializeField] private Transform[] losePlayerSpawnPoints =
        new Transform[3];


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

    [Header("プレイヤー番号画像")]
    [Tooltip("0=Big1P、1=Big2P、2=Big3P、3=Big4P")]
    [SerializeField] private Sprite[] bigPlayerSprites = new Sprite[4];

    [Tooltip("0=Small1P、1=Small2P、2=Small3P、3=Small4P")]
    [SerializeField] private Sprite[] smallPlayerSprites = new Sprite[4];

    [Header("リザルトアニメーション")]
    [SerializeField] private Animator resultAnimator;

    /// <summary>
    /// 追記
    /// </summary>
    private GameObject joinobj;


    private void Start()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;

        SetupPlayers();
        SetupResultUI();

        if (resultAnimator != null)
        {
            resultAnimator.SetBool(
                "IsScoreMode",
                ResultData.IsScoreMode
            );
        }
        joinobj = GameObject.Find("JoinedManager");
    }

    private GameObject SpawnResultPlayer(
    int playerIndex,
    Transform spawnPoint)
    {
        if (spawnPoint == null)
            return null;

        bool isBot =
            ResultData.IsBot[playerIndex];

        GameObject prefab =
            isBot ? botPrefab : playerPrefab;

        if (prefab == null)
            return null;

        Debug.Log(
            $"{playerIndex + 1}P生成 / " +
            $"BOT={isBot} / " +
            $"Prefab={prefab.name} / " +
            $"Spawn={spawnPoint.name} / " +
            $"Position={spawnPoint.position}"
        );

        GameObject spawnedPlayer =
            Instantiate(
                prefab,
                spawnPoint.position,
                spawnPoint.rotation);

        SetPlayerColor(
            spawnedPlayer,
            playerIndex);

        StopResultPlayer(
            spawnedPlayer);

        return spawnedPlayer;
    }


    private void StopResultPlayer(GameObject playerObject)
    {
        if (playerObject==null)  return;

        PlayerInputController playerController = playerObject.GetComponent<PlayerInputController>();

        if (playerController != null)
        {
            playerController.OnMoveStop(false);
            playerController.ForceResetState();
            playerController.enabled = false;
        }


        BOTController botController = playerObject.GetComponent<BOTController>();

        if (botController != null)
        {
            botController.OnMoveStop(false);
            botController.enabled = false;
        }


        Rigidbody rb=playerObject.GetComponent<Rigidbody>();

        if(rb !=null)
        {
            rb.linearVelocity=Vector3.zero;
            rb.angularVelocity=Vector3.zero;
        }

    }



    private void SetupPlayers()
    {
        int winnerIndex =
            ResultData.WinnerIndex;

        if (winnerIndex < 0 ||
            winnerIndex >= PlayerCount)
        {
            return;
        }

        // 勝者を生成
        SpawnResultPlayer(
            winnerIndex,
            winPlayerSpawnPoint);

        // 敗者3人を生成
        int loserSlotIndex = 0;

        for (int playerIndex = 0;
             playerIndex < PlayerCount;
             playerIndex++)
        {
            // 勝者は飛ばす
            if (playerIndex == winnerIndex)
                continue;

            if (loserSlotIndex >= losePlayerSpawnPoints.Length)
                break;

            SpawnResultPlayer(
                playerIndex,
                losePlayerSpawnPoints[loserSlotIndex]);

            loserSlotIndex++;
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
        if (ResultData.PlayerWins == null ||
        playerIndex < 0 ||
        playerIndex >= ResultData.PlayerWins.Length)
        {
            Debug.LogWarning($"[Result] 無効な playerIndex ({playerIndex}) が渡されたか、PlayerWins が未初期化です。");
            return;
        }

        int winCount = ResultData.PlayerWins[playerIndex];

        Sprite yellowSprite =
            isWinner
                ? bigYellowStarSprite
                : smallYellowStarSprite;

        Sprite graySprite =
            isWinner
                ? bigGrayStarSprite
                : smallGrayStarSprite;

        if (ui != null && ui.survivalStars != null)
        {
            for (int i = 0; i < ui.survivalStars.Length; i++)
            {
                Image starImage = ui.survivalStars[i];

                if (starImage == null)
                    continue;

                bool isAcquired = i < winCount;

                starImage.sprite =
                    isAcquired
                        ? yellowSprite
                        : graySprite;
            }
        }
    }


    private void SetupScoreModeUI(
    ResultPlayerUI ui,
    int playerIndex)
    {
        if (ResultData.PlayerScores == null)
            return;

        if (playerIndex < 0 ||
            playerIndex >= ResultData.PlayerScores.Length)
            return;

        int score = ResultData.PlayerScores[playerIndex];

        if (ui.scoreText != null)
        {
            ui.scoreText.text = score.ToString();
        }
    }



    private void SetupResultUI()
    {
        int winnerIndex = ResultData.WinnerIndex;

        if (winnerIndex < 0 || winnerIndex >= PlayerCount)
        {
            return;
        }

        SetupPlayerUI(
            winnerUI,
            winnerIndex,
            true
        );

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
                false
            );

            loserSlotIndex++;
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
        Destroy(joinobj);
    }
}