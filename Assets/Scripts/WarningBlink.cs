using UnityEngine;
using UnityEngine.Rendering.Universal;

public class WarningBlink : MonoBehaviour
{
    [Header("点滅設定")]
    [SerializeField] private float blinkSpeed = 5f;
    [SerializeField] private float minAlpha = 0.15f;
    [SerializeField] private float maxAlpha = 1.0f;

    [Header("時間経過で変化させる設定")]
    [Tooltip("trueの場合、Initialize()で渡した時間に応じて「薄い点滅→濃い点滅」に変化する")]
    [SerializeField] private bool intensifyOverTime = true;

    [Tooltip("進行度(0〜1)に応じて底のアルファ値をどこまで持ち上げるか（1に近いほど常時濃くなる）")]
    [SerializeField] private float floorAlphaAtEnd = 0.8f;

    [Tooltip("進行度(0〜1)に応じて点滅速度をどこまで上げるか（倍率）")]
    [SerializeField] private float speedMultiplierAtEnd = 3f;

    [Header("旧設定（Initialize未使用時のみ有効）")]
    [Tooltip("Initialize()を使わない場合、時間無制限でだんだん速くするか")]
    [SerializeField] private bool accelerate = false;
    [SerializeField] private float accelerateRate = 2f;

    private DecalProjector decal;
    private float elapsed;
    private float totalDuration = -1f; // -1ならInitialize未呼び出し

    private void Awake()
    {
        decal = GetComponent<DecalProjector>();
    }

    public void Initialize(float warningDuration)
    {
        totalDuration = Mathf.Max(warningDuration, 0.01f);
        elapsed = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        elapsed -= Time.deltaTime;

        float currentSpeed = blinkSpeed;
        float currentFloor = minAlpha;

        if (totalDuration > 0f && intensifyOverTime)
        {
            // 0(表示直後) 〜 1(スポーン直前) の進行度
            float progress = Mathf.Clamp01(elapsed / totalDuration);

            // 進行度が上がるほど、点滅の「底」が持ち上がっていく＝濃く見える
            currentFloor = Mathf.Lerp(minAlpha, floorAlphaAtEnd, progress);

            // 進行度が上がるほど、点滅速度も上がる＝焦燥感が出る
            currentSpeed = Mathf.Lerp(blinkSpeed, blinkSpeed * speedMultiplierAtEnd, progress);
        }
        else if (accelerate)
        {
            // Initialize未使用時の旧挙動（時間無制限でだんだん速く）
            currentSpeed += elapsed * accelerateRate;
        }

        float t = (Mathf.Sin(elapsed * currentSpeed) + 1f) * 0.5f;
        decal.fadeFactor = Mathf.Lerp(currentFloor, maxAlpha, t);
    }
}
