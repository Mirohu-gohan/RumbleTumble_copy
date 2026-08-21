using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;



public class MainManager : MonoBehaviour
{
    [SerializeField] private GameObject botPrefab = default;

    [SerializeField] private Transform[] pos = default;         //生成位置
    [SerializeField] private GameObject timeUpPanel;
    [SerializeField] private Sprite[] playerIDs = default;

    private GameObject joinobj;
    int j = 0;

    [SerializeField] List<GameObject> pList;

    IEnumerator Start()
    {
        yield return null; // 1フレーム待つ
        timeUpPanel.gameObject.SetActive(false);

        for (int i = 0; i < PlayerDataHolder.Instance.players.Count; i++)
        {
            var player = PlayerDataHolder.Instance.players[i];
            var helth = player.GetComponent<PlayerHealth>();
            if (helth != null)
            {
                helth.OnStart(player, PlayerDataHolder.Instance.ID[i]);
            }
            if(player != null)
            {
                var playerIDimage = player.GetComponentInChildren<Image>();
                if(playerIDimage != null)
                playerIDimage.sprite = playerIDs[i];
            }
        }
        while (j < pos.Length)
        {
            var bot = Instantiate(botPrefab, pos[j].position, pos[j].rotation);
            var decal = bot.GetComponentInChildren<DecalColor>();
            var render = bot.GetComponentInChildren<RenderColor>();
            var health = bot.GetComponent<PlayerHealth>();
            if (decal != null && render != null)
            {
                decal.SetNum(j);
                render.SetNum(j);
            }
            if (health != null)
            {
                health.OnStart(bot.gameObject, j);
            }
            if(bot != null)
            {
                var botIDimage = bot.GetComponentInChildren<Image>();
                if(botIDimage != null)
                botIDimage.sprite = playerIDs[j];
            }

            j++;
        }

        pList = new List<GameObject>(
            GameManager_M.Instance.PlayerState.GetActivePlayers()
        );
    }

    void Awake()
    {
        // プレイヤー生成のロジックをここに記述
        joinobj = GameObject.Find("JoinedManager");
        if(PlayerDataHolder.Instance == null) {return; }
        var players = PlayerDataHolder.Instance.players;


        if(players == null) { return; }
        for (j = 0; j < players.Count; j++)
        {
            players[j].transform.position =
                pos[j].position;
            players[j].transform.rotation =
                pos[j].rotation;
        }

    }

    public void OnReset()
    {
        SceneManager.LoadScene("Start");
        Destroy(joinobj);
    }
}
