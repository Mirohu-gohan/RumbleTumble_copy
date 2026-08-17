using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int playerIndex;
    private GameObject playerObj;
    public BOTController bot;
    public PlayerInputController player;

    public void OnStart(GameObject obj, int id)
    {
        playerObj = obj;
        playerIndex = id;

        if (GameManager_M.Instance != null)
        {
            GameManager_M.Instance.RegisterPlayer(playerObj, playerIndex);
        }

        bool isBot =
            bot != null ||
            GetComponent<BOTController>() != null;

        ResultData.SetPlayerType(playerIndex, isBot);
    }

    public void OnFallOut()
    {
        if (GameManager_M.Instance != null)
        {
            // GameManager側に死亡通知（ここで非表示処理やサドンデス移行判定が行われる）
            GameManager_M.Instance.OnPlayerEliminated(gameObject);
        }

        // ★ Destroy(gameObject); は削除します！
        // オブジェクトを破壊してしまうとサドンデスやリスポーンで復帰できなくなります。
    }
}