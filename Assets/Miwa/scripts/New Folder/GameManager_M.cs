using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using static GameMode;
using System.Collections;
using UnityEngine.InputSystem; // ★新Input Systemを使うために追加

public class GameManager_M : MonoBehaviour
{
    public static GameManager_M Instance { get; private set; }

    // --- 各モジュールの参照 ---
    public PlayerStateModule PlayerState { get; private set; }
    public ScoreModule Score { get; private set; }
    public UIModule UI { get; private set; }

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

    // 外部のSuddenDeathModeからアクセスできるようにpublic（またはプロパティ）にします
    public IGameMode _currentMode;

    public float suddenDeathKnockbackMultiplier = 2.0f;
    public float currentKnockbackMultiplier = 1.0f;
    public float suddenDeathSpeedMultiplier = 10.0f;

    [HideInInspector] public GameObject join;
    [HideInInspector] public bool isGameStarted = false;
    public bool IsGameStartedProperty => isGameStarted;
    [HideInInspector] public bool isRoundEnding = false;

    // --- 新Input System用・秘密のコマンド定義 ---
    private enum CommandDir { None, Up, Down, Left, Right }
    private readonly CommandDir[] controllerCommand = new CommandDir[]
    {
        CommandDir.Up, CommandDir.Up,
        CommandDir.Down, CommandDir.Down,
        CommandDir.Left, CommandDir.Right
    };
    private int commandIndex = 0;
    private bool isDpadReleased = true; // 連打防止用のフラグ

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }

        PlayerState = new PlayerStateModule(this);
        Score = new ScoreModule(this);
        UI = new UIModule(this);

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

        UI.UpdateRoundDisplay();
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
        StartCoroutine(UI.InitializeUIWithDelay());
        SetupUIForMode();

        StartCoroutine(UI.StartCountdown());
    }

    void Update()
    {
        // --- 新Input System用 秘密のデバッグコマンド入力監視 ---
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

            // 入力の閾値判定（0.5以上しっかり傾いた・押されたか）
            if (y > 0.5f) currentInput = CommandDir.Up;
            else if (y < -0.5f) currentInput = CommandDir.Down;
            else if (x < -0.5f) currentInput = CommandDir.Left;
            else if (x > 0.5f) currentInput = CommandDir.Right;

            // スティックやボタンがニュートラル（中央）に戻ったかチェック
            if (currentInput == CommandDir.None)
            {
                isDpadReleased = true;
            }
            else if (isDpadReleased)
            {
                // 新しく倒された瞬間だけ実行（押しっぱなしによる誤判定をガード）
                isDpadReleased = false;

                if (currentInput == controllerCommand[commandIndex])
                {
                    commandIndex++;
                    if (commandIndex >= controllerCommand.Length)
                    {
                        Debug.Log("<color=cyan>【Input System コマンド成功】プレイ時間を残り3秒に短縮します！</color>");
                        ApplyShortenTimeCommand();
                        commandIndex = 0; // 成功したのでリセット
                    }
                }
                else
                {
                    // 間違えたらやり直し（ただし、今押したのが最初の「上」なら1にする）
                    commandIndex = (currentInput == controllerCommand[0]) ? 1 : 0;
                }

                // 1つのコントローラーで入力があったらこのフレームのループは抜ける
                break;
            }
        }
    }

    // --- 秘密のコマンド：各モードの内部タイマー変数を自動で書き換える処理 ---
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
            NextRound();
        }
    }

    public void NextRound(bool isTimeUp = false)
    {
        if (isRoundEnding || CurrentModeState == Mode.GameOver) return;
        isRoundEnding = true;

        if (CurrentModeState == Mode.ScoreMode)
        {
            if (isTimeUp) Score.CalculateScoreWinner();
            isGameStarted = false;
            StartCoroutine(UI.WaitAndShowResult());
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
        Debug.Log($"[ラウンド終了判定] リアル生存数: {survivorCount}, 時間切れフラグ: {isTimeUp}");

        // --- パターンA: 誰も生き残っていない場合（全員相打ち） ---
        if (survivorCount == 0)
        {
            Debug.Log("全員死亡のため、直前まで生存していたプレイヤー達でサドンデスを開始します。");
            TriggerSuddenDeath(PlayerState.LastActiveIndices);
            return;
        }

        // --- パターンB: 時間切れで2人以上生存（引き分け） ---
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

        // --- パターンC: 1人だけが生き残って決着 ---
        if (survivorCount == 1)
        {
            GameObject winner = survivors[0];
            var health = winner.GetComponent<PlayerHealth>();
            if (health != null)
            {
                playerWins[health.playerIndex]++;
                Debug.Log($"プレイヤー {health.playerIndex + 1} がラウンド勝利！");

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
        bool someoneReachedThreeWins = false;
        foreach (int wins in playerWins) if (wins >= 3) { someoneReachedThreeWins = true; break; }

        if (someoneReachedThreeWins) StartCoroutine(UI.WaitAndShowResult());
        else { CurrentRound++; RestartGame(); }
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
        foreach (var player in PlayerDataHolder.Instance.players)
        {
            if (player == null) continue;
            Destroy(player);
        }
        PlayerDataHolder.Instance.ClearList();
        CurrentRound = 1;
        _isSuddenDeathNext = false;
        _qualifiedIndices.Clear();
        System.Array.Clear(playerWins, 0, playerWins.Length);

        if (SoundManager.Instance != null) SoundManager.Instance.StopBGM();
        Destroy(join);
        SceneManager.LoadScene(s);
    }

    private void SetupUIForMode()
    {
        UI.UpdateRoundDisplay();
        bool isScore = (CurrentModeState == Mode.ScoreMode);
        if (PlayerUIManager.Instance != null)
        {
            for (int i = 0; i < playerWins.Length; i++) PlayerUIManager.Instance.UpdatePlayerUI(i, isScore);
        }
    }

    public void RegisterPlayer(GameObject p, int index) => PlayerState.RegisterPlayer(p, index);
    public void AddScore(int playerIndex, int amount) => Score.AddScore(playerIndex, amount);
    public void DropScore(Vector3 deathPosition) => Score.DropScore(deathPosition);
    public void SpawnScoreItems(Vector3 position, int count) => Score.SpawnScoreItems(position, count);
    public void ShowResultUI(string resultText) => UI.ShowResultUI(resultText);
    public List<GameObject> GetActivePlayers() => PlayerState.GetActivePlayers();
    public int GetActivePlayersCount() => PlayerState.GetActivePlayersCount();
    public string GetWinnerName() => UI.GetWinnerName();
    public string GetScoreWinnerName() => UI.GetScoreWinnerName();
    public void SetAllPlayersControl(bool enabled) => PlayerState.SetAllPlayersControl(enabled);
    public void ResetScores() => Score.ResetScores();
}