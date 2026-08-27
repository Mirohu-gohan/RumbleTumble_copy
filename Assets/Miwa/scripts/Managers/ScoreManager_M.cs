using UnityEngine;
using System.Collections;

public class ScoreModule
{
    private GameManager_M gm;

    public ScoreModule(GameManager_M manager) => gm = manager;

    public void AddScore(int playerIndex, int amount)
    {
        if (playerIndex < 0 || playerIndex >= GameManager_M.currentScores.Length) return;

        if (gm.CurrentModeState == GameManager_M.Mode.ScoreMode)
        {
            // スコアを加減算（0未満にはならない）
            GameManager_M.currentScores[playerIndex] = Mathf.Max(0, GameManager_M.currentScores[playerIndex] + amount);

            // UI更新
            if (PlayerUIManager.Instance != null)
            {
                PlayerUIManager.Instance.UpdatePlayerScore(playerIndex, GameManager_M.currentScores[playerIndex]);

                PlayerUIManager.Instance.UpdateScoreLeaderCrown();
            }

        }
    }


    public void HandlePlayerHit(int damagedPlayerIndex,Vector3 hitPosition)
    {
        if (gm.CurrentModeState != GameManager_M.Mode.ScoreMode)
        {
            return;
        }

        if (damagedPlayerIndex < 0 ||
            damagedPlayerIndex >= GameManager_M.currentScores.Length)
        {
            return;
        }

        int currentScore =
            GameManager_M.currentScores[damagedPlayerIndex];

        // 0点なら落とす点がない
        if (currentScore <= 0)
        {
            return;
        }

        // 被弾したPlayerから1点減らす
        AddScore(damagedPlayerIndex, -1);

        // その1点を星としてフィールドに落とす
        DropScoreItems(hitPosition, 1);
    }


    public void HandlePlayerDeathScore(int deadPlayerIndex, int attackerIndex, Vector3 deathPosition)
    {
        if (gm.CurrentModeState != GameManager_M.Mode.ScoreMode) return;

        if(attackerIndex != -1&& attackerIndex != deadPlayerIndex)
        {
            AddScore(attackerIndex, 3);
        }

        //int currentScore = GameManager_M.currentScores[deadPlayerIndex];

        //// 1. 倒したプレイヤーへ加点（+3点）
        //if (attackerIndex != -1 && attackerIndex != deadPlayerIndex)
        //{
        //    AddScore(attackerIndex, 3);
        //}

        //// 2. 死亡したプレイヤーの減点（持ち点の半分、最低1点）
        //if (currentScore > 0)
        //{
        //    int penalty = Mathf.Max(1, currentScore / 2);
        //    AddScore(deadPlayerIndex, -penalty);

        //    // 3. 減点された「penalty」の分だけ星を落とす（これでゲームバランスが一致！）
        //    DropScoreItems(deathPosition, penalty);
        //}
    }

    /// <summary>
    /// 指定された数だけ星を弾け出させる
    /// </summary>
    private void DropScoreItems(Vector3 position, int count)
    {
        if (gm.scoreItemPrefab == null) return;

        // 最大ドロップ数の制限（画面が重くなるのを防ぐガード）
        int spawnCount = Mathf.Min(count, 10);

        for (int i = 0; i < spawnCount; i++)
        {
            GameObject item = Object.Instantiate(gm.scoreItemPrefab, position + Vector3.up * 1.2f, Quaternion.identity);
            ScoreItem script = item.GetComponent<ScoreItem>();
            if (script != null)
            {
                // ランダムな方向に飛ばす
                Vector3 randomDir = new Vector3(Random.Range(-1f, 1f), 1.8f, Random.Range(-1f, 1f)).normalized;
                script.Launch(randomDir, Random.Range(4f, 7f));
            }
        }
    }

    public void ResetScores()
    {
        System.Array.Clear(GameManager_M.currentScores, 0, GameManager_M.currentScores.Length);
        if (PlayerUIManager.Instance != null)
        {
            for (int i = 0; i < GameManager_M.currentScores.Length; i++)
                PlayerUIManager.Instance.UpdatePlayerScore(i, 0);
        }
    }
}