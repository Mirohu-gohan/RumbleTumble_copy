using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static GameMode;

public class GameManager_M : MonoBehaviour
{
    public static GameManager_M Instance { get; private set; }

    // --- 各モジュールの参照 ---
    public PlayerStateModule PlayerState { get; private set; }
    public ScoreModule ScoreModule { get; private set; }
    public UIModule UIModule { get; private set; }

    // --- 静的変数 ---
    public static bool _isSuddenDeathNext = false;
    public static List<int> _qualifiedIndices = new List<int>();
    public static int CurrentRound = 1;
    public static int[] playerWins = new int[4];
    public static Mode selectedGameMode = Mode.Survival;

    [Header("【デバッグ用】直接シーン再生時のモード指定")]
    public bool useDebugMode = true;
    public Mode debugGameMode = Mode.ScoreMode;

    [Header("タイマー設定")]
    public float scoreModeTimeLimit = 40f;

    [Header("UI設定")]
    public Text timerTextUI;
    public GameObject resultCanvas;
    public Text CountdownUI;

    [Header("ラウンド表示用")]
    public Text roundTextUI;

    [Header("リザルト表示用")]
    public Text resultTextUI;
    public Text winnerNameTextUI;

    [Header("サドンデス")]
    public GameObject suddenDeathUI;

    [Header("ゲーム設定")]
    public float survivalTimeLimit = 20.0f;
    public float deathYCoordinate = -10.0f;
    public float upperDeathYCoordinate = 20.0f;
    public float deathXLimit = 25.0f;
    public float deathZLimit = 25.0f;

    [Header("リザルト演出用")]
    public GameObject ResultCanvas;
    public RectTransform resultRibbon;
    public GameObject resultBlurVolume;

    [Header("スコア")]
    public Transform[] SpawnPoint;
    public float Spawntime = 3.0f;
    public static int[] currentScores = new int[4];

    [Header("スコアばらまき設定")]
    public GameObject scoreItemPrefab;
    public int dropAmountPerDeath = 1;

    public enum Mode { Survival, SuddenDeath, ScoreMode, GameOver }
    public Mode CurrentModeState;

    // 外部のSuddenDeathModeからアクセスできるようにpublicにする
    public IGameMode _currentMode;

    public float suddenDeathKnockbackMultiplier = 2.0f;
    public float currentKnockbackMultiplier = 1.0f;
    public float suddenDeathSpeedMultiplier = 10.0f;

    [HideInInspector] public GameObject join;
    [HideInInspector] public bool isGameStarted = false;
    public bool IsGameStartedProperty => isGameStarted;
    [HideInInspector] public bool isRoundEnding = false;

    //秘密のコマンド定義 ---
    private enum CommandDir { None, Up, Down, Left, Right }
    private readonly CommandDir[] controllerCommand = new CommandDir[]
    {
        CommandDir.Up, CommandDir.Up,
        CommandDir.Down, CommandDir.Down,
        CommandDir.Left, CommandDir.Right
    };
    private int commandIndex = 0;
    private bool isDpadReleased = true; // 連打防止用のフラグ

    [SerializeField] private FeidoManager _faide;

    void Awake()
    {
        Time.timeScale = 1f;

        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }

        PlayerState = new PlayerStateModule(this);
        ScoreModule = new ScoreModule(this);
        UIModule = new UIModule(this);

        PlayerState.Awake();
        AudioListener.pause = false;
    }

    void Start()
    {
        Time.timeScale = 1.0f;
        isRoundEnding = false;
        CurrentModeState = selectedGameMode;

        if (resultCanvas != null) resultCanvas.SetActive(false);
        if (timerTextUI != null) timerTextUI.gameObject.SetActive(true);

        UIModule.UpdateRoundDisplay();
        CurrentModeState = selectedGameMode;

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayBGM(_isSuddenDeathNext ? SoundManager.Instance.suddenDeathBGM : SoundManager.Instance.normalBattleBGM);
        }

        if (_isSuddenDeathNext)
        {
            ChangeMode(new SuddenDeathMode());
        }
        else
        {
            _qualifiedIndices.Clear();
            if (CurrentModeState == Mode.ScoreMode) ChangeMode(new ScoreMode(timerTextUI, scoreModeTimeLimit));
            else ChangeMode(new SurvivalMode(timerTextUI, survivalTimeLimit));
        }

        join = GameObject.Find("JoinedManager");
        StartCoroutine(UIModule.InitializeUIWithDelay()); 
        SetupUIForMode();

        StartCoroutine(UIModule.StartGameSequence());
    }

    void Update()
    {
        // ---  新Input System用 秘密のデバッグコマンド入力監視 ---
        if (isGameStarted && CurrentModeState != Mode.GameOver)
        {
            CheckControllerCommandInput();
        }

        if (!isGameStarted || CurrentModeState == Mode.GameOver) return;

        if (_currentMode != null) _currentMode.OnUpdate();
        PlayerState.CheckPlayersFalling();
    }

    private void CheckControllerCommandInput()
    {
        if (Gamepad.all.Count == 0) return;

        foreach (var gamepad in Gamepad.all)
        {
            if (gamepad == null || gamepad.dpad == null || gamepad.leftStick == null) continue;

            Vector2 dpadVec = gamepad.dpad.ReadValue();
            Vector2 stickVec = gamepad.leftStick.ReadValue();

            float x = (Mathf.Abs(dpadVec.x) > Mathf.Abs(stickVec.x)) ? dpadVec.x : stickVec.x;
            float y = (Mathf.Abs(dpadVec.y) > Mathf.Abs(stickVec.y)) ? dpadVec.y : stickVec.y;

            CommandDir currentInput = CommandDir.None;

            if (y > 0.5f) currentInput = CommandDir.Up;
            else if (y < -0.5f) currentInput = CommandDir.Down;
            else if (x < -0.5f) currentInput = CommandDir.Left;
            else if (x > 0.5f) currentInput = CommandDir.Right;

            if (currentInput == CommandDir.None)
            {
                isDpadReleased = true;
            }
            else if (isDpadReleased)
            {
                isDpadReleased = false;

                if (currentInput == controllerCommand[commandIndex])
                {
                    commandIndex++;
                    if (commandIndex >= controllerCommand.Length)
                    {
                        Debug.Log("<color=cyan>【Input System コマンド成功】プレイ時間を残り3秒に短縮します！</color>");
                        ApplyShortenTimeCommand();
                        commandIndex = 0;
                    }
                }
                else
                {
                    commandIndex = (currentInput == controllerCommand[0]) ? 1 : 0;
                }

                break;
            }
        }
    }

    private void ApplyShortenTimeCommand()
    {
        if (_currentMode == null) return;

        System.Type modeType = _currentMode.GetType();
        string[] targetFields = new string[] { "remainingTime", "currentTime", "timeLimit", "timer", "time" };
        bool fieldFound = false;

        foreach (string fieldName in targetFields)
        {
            var field = modeType.GetField(fieldName, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            if (field != null && (field.FieldType == typeof(float) || field.FieldType == typeof(int)))
            {
                if (field.FieldType == typeof(float)) field.SetValue(_currentMode, 3.0f);
                else field.SetValue(_currentMode, 3);
                fieldFound = true;
                break;
            }
        }

        if (!fieldFound)
        {
            Debug.LogWarning("タイマー変数が見つからなかったため、即時タイムアップを実行します。");
            if (CurrentModeState == Mode.ScoreMode) TimeExpiredForSurvival();
            else NextRound(true);
        }
    }

    public void ChangeMode(IGameMode newMode)
    {
        if (_currentMode != null) _currentMode.OnExit();
        _currentMode = newMode;
        if (_currentMode != null) _currentMode.OnEnter();

        if (newMode is SurvivalMode) CurrentModeState = Mode.Survival;
        else if (newMode is SuddenDeathMode) CurrentModeState = Mode.SuddenDeath;
        else if (newMode is GameOverMode) CurrentModeState = Mode.GameOver;
        else if (newMode is ScoreMode) CurrentModeState = Mode.ScoreMode;
    }

    public void TimeExpiredForSurvival() => NextRound(true);

    public void OnPlayerEliminated(GameObject eliminatedPlayer)
    {
        if (isRoundEnding || CurrentModeState == Mode.GameOver) return;

        int realSurvivorCount = 0;
        var allPlayers = PlayerState.GetActivePlayers();

        foreach (var p in allPlayers)
        {
            if (p != null && p != eliminatedPlayer && p.activeInHierarchy)
            {
                realSurvivorCount++;
            }
        }

        if (realSurvivorCount <= 1)
        {
            //NextRound();
            StartCoroutine(Next());
        }
    }

    private IEnumerator Next()
    {
        Time.timeScale = 0f;
        yield return StartCoroutine(_faide.Faide(0.1f, true));
        Time.timeScale = 1f;
        NextRound();
    }

    public void NextRound(bool isTimeUp = false)
    {
        if (isRoundEnding || CurrentModeState == Mode.GameOver) return;
        isRoundEnding = true;

        if (CurrentModeState == Mode.ScoreMode)
        {
            // スコア集計等のロジックは必要に応じてScoreModuleに呼び出しを追加
            isGameStarted = false;
            StartCoroutine(UIModule.WaitAndShowResult());
            return;
        }

        List<GameObject> survivors = new List<GameObject>();
        foreach (var p in PlayerState.GetActivePlayers())
        {
            if (p != null && p.activeInHierarchy)
            {
                survivors.Add(p);
            }
        }

        int survivorCount = survivors.Count;

        if (survivorCount == 0)
        {
            TriggerSuddenDeath(PlayerState.LastActiveIndices);
            return;
        }

        if (isTimeUp && survivorCount > 1)
        {
            List<int> survivorIndices = new List<int>();
            foreach (var p in survivors)
            {
                var health = p.GetComponent<PlayerHealth>();
                if (health != null) survivorIndices.Add(health.playerIndex);
            }

            Debug.Log($"時間切れ引き分けのため、生き残っている {survivorIndices.Count} 人のみでサドンデスを開始します。");
            TriggerSuddenDeath(survivorIndices);
            return;
        }

        if (survivorCount == 1)
        {
            GameObject winner = survivors[0];
            var health = winner.GetComponent<PlayerHealth>();
            if (health != null)
            {
                playerWins[health.playerIndex]++;
                Debug.Log($"プレイヤー {health.playerIndex + 1} がラウンド勝利！");

                if (PlayerUIManager.Instance != null)
                {
                    PlayerUIManager.Instance.SetRoundWinnerCrown(
                        health.playerIndex
                    );
                }

                StartCoroutine(WaitAndCheckGameWinner(health.playerIndex));
            }
        }
        else
        {
            CheckForGameWinner();
        }
    }

    private IEnumerator WaitAndCheckGameWinner(int winnerIndex)
    {
        if (PlayerUIManager.Instance != null)
        {
            PlayerUIManager.Instance.UpdatePlayerStars(winnerIndex, playerWins[winnerIndex]);
        }

        yield return new WaitForSeconds(1.2f);

        CheckForGameWinner();
    }

    private void CheckForGameWinner()
    {
        Debug.Log("CheckForGameWinner");
        bool someoneReachedThreeWins = false;
        foreach (int wins in playerWins) if (wins >= 3) { someoneReachedThreeWins = true; break; }

        if (someoneReachedThreeWins)
        {
            StartCoroutine(UIModule.WaitAndShowResult());
        }
        else { Debug.Log("Restart"); CurrentRound++; RestartGame(); }
    }

    private void TriggerSuddenDeath(List<int> qualifiers)
    {
        _isSuddenDeathNext = true;
        _qualifiedIndices = new List<int>(qualifiers);
        RestartGame();
    }

    public void RestartGame() => SceneManager.LoadScene(SceneManager.GetActiveScene().name);

    public void BackToJoinScene(string s)
    {
        Time.timeScale = 1f;

        // 1. シーン遷移の二重実行をガード
        if (isRoundEnding) return;
        isRoundEnding = true;

        // 2. PlayerDataHolder が存在する場合のみプレイヤーの削除とリストクリアを行う
        if (PlayerDataHolder.Instance != null)
        {
            if (PlayerDataHolder.Instance.players != null)
            {
                foreach (var player in PlayerDataHolder.Instance.players)
                {
                    if (player == null) continue;
                    Destroy(player);
                }
            }
            PlayerDataHolder.Instance.ClearList();
        }

        // 3. 静的変数・状態のリセット
        CurrentRound = 1;
        _isSuddenDeathNext = false;

        if (_qualifiedIndices != null)
        {
            _qualifiedIndices.Clear();
        }

        if (playerWins != null)
        {
            System.Array.Clear(playerWins, 0, playerWins.Length);
        }

        // 4. サウンドの停止
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.StopBGM();
        }

        // 5. join (JoinedManager) の安全な破棄
        if (join)
        {
            join.SetActive(false);
            Destroy(join);
            join = null;
        }

        // 6. シーンの読み込み
        SceneManager.LoadScene(s);
    }

    private void SetupUIForMode()
    {
        UIModule.UpdateRoundDisplay();
        bool isScore = (CurrentModeState == Mode.ScoreMode);
        if (PlayerUIManager.Instance != null)
        {
            for (int i = 0; i < playerWins.Length; i++) PlayerUIManager.Instance.UpdatePlayerUI(i, isScore);
        }
    }

    // --- ラッパー（仲介）メソッド群 ---
    public void RegisterPlayer(GameObject p, int index) => PlayerState.RegisterPlayer(p, index);
    public void AddScore(int playerIndex, int amount) => ScoreModule.AddScore(playerIndex, amount);
    public void ShowResultUI(string resultText) => UIModule.ShowResultUI(resultText);
    public List<GameObject> GetActivePlayers() => PlayerState.GetActivePlayers();
    public int GetActivePlayersCount() => PlayerState.GetActivePlayersCount();
    public int GetWinnerIndex() => UIModule.GetWinnerIndex();
    public int GetScoreWinnerIndex() => UIModule.GetScoreWinnerIndex();
    public void SetAllPlayersControl(bool enabled) => PlayerState.SetAllPlayersControl(enabled);
    public void ResetScores() => ScoreModule.ResetScores();
}