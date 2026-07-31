using UnityEngine;

public class PlayerScoreHandler : MonoBehaviour
{
    private PlayerHealth _health;
    private int lastAttackerIndex = -1;

    private void Awake()
    {
        _health = GetComponent<PlayerHealth>();
    }

    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            var attackerHealth = collision.gameObject.GetComponent<PlayerHealth>();
            if (attackerHealth != null)
            {
                SetLastAttacker(attackerHealth.playerIndex);
            }
        }
    }

    public void SetLastAttacker(int index)
    {
        if (_health == null || index == _health.playerIndex) return;
        lastAttackerIndex = index;
    }

    public void HandleDeath()
    {
        if (_health == null) return;

        // ScoreModule側の統一処理にすべて任せる！
        if (GameManager_M.Instance != null && GameManager_M.Instance.ScoreModule != null)
        {
            GameManager_M.Instance.ScoreModule.HandlePlayerDeathScore(
                _health.playerIndex,
                lastAttackerIndex,
                transform.position
            );
        }

        lastAttackerIndex = -1;
    }
}