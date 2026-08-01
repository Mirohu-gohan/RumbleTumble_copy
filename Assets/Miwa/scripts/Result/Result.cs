using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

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

    [Header("UI")]
    [SerializeField] private Text winnerText;
    [SerializeField] private Text modeText;

    [SerializeField] private Text[] playerWinTexts;
    [SerializeField] private Text[] playerScoreTexts;

    private void Start()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;

        SetupPlayers();
        SetupTexts();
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

    private void SetupTexts()
    {
        if (winnerText != null)
        {
            winnerText.text =
                $"{ResultData.WinnerIndex + 1}P";
        }

        if (modeText != null)
        {
            modeText.text =
                ResultData.IsScoreMode
                    ? "SCORE MODE"
                    : "SURVIVAL";
        }

        for (int i = 0; i < PlayerCount; i++)
        {
            if (playerWinTexts != null &&
                i < playerWinTexts.Length &&
                playerWinTexts[i] != null)
            {
                playerWinTexts[i].text =
                    $"★ × {ResultData.PlayerWins[i]}";

                playerWinTexts[i].gameObject.SetActive(
                    !ResultData.IsScoreMode);
            }

            if (playerScoreTexts != null &&
                i < playerScoreTexts.Length &&
                playerScoreTexts[i] != null)
            {
                playerScoreTexts[i].text =
                    $"× {ResultData.PlayerScores[i]}";

                playerScoreTexts[i].gameObject.SetActive(
                    ResultData.IsScoreMode);
            }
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