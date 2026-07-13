using UnityEngine;

public class ItemBoxRotator : MonoBehaviour
{
    [Header("回転の設定")]
    [Tooltip("1秒間に回転する角度（X, Y, Z）")]
    [SerializeField] private Vector3 rotationSpeed = new Vector3(0f, 90f, 0f);

    [Header("フワフワ上下移動の設定")]
    [Tooltip("チェックを入れると上下にフワフワ動きます")]
    [SerializeField] private bool enableBobbing = true;

    [Tooltip("フワフワする速さ")]
    [SerializeField] private float bobbingSpeed = 2f;

    [Tooltip("フワフワする高さの幅")]
    [SerializeField] private float bobbingHeight = 0.25f;

    [Header("一緒についてこさせる別のオブジェクト（ハテナマークなど）")]
    [Tooltip("回転はせず、上下移動だけを同期させたいオブジェクトをここに入れます")]
    [SerializeField] private Transform innerObject;

    // 初期位置を記憶するための変数
    private Vector3 startPosition;
    private Vector3 innerObjectStartPosition;

    void Start()
    {
        // アイテムボックス自身の初期位置を記憶
        startPosition = transform.position;

        // ハテナマークが設定されていれば、その初期位置も記憶しておく
        if (innerObject != null)
        {
            innerObjectStartPosition = innerObject.position;
        }
    }

    void Update()
    {
        // 1. アイテムボックス自身の回転処理
        transform.Rotate(rotationSpeed * Time.deltaTime, Space.World);

        // 2. 上下フワフワ処理
        if (enableBobbing)
        {
            // 波の計算（どれくらい上下にズレるか）
            float waveOffset = Mathf.Sin(Time.time * bobbingSpeed) * bobbingHeight;

            // アイテムボックスのY座標を更新
            transform.position = new Vector3(transform.position.x, startPosition.y + waveOffset, transform.position.z);

            // ハテナマークが設定されていれば、Y座標だけを同じように更新する（回転はしない）
            if (innerObject != null)
            {
                innerObject.position = new Vector3(innerObject.position.x, innerObjectStartPosition.y + waveOffset, innerObject.position.z);
            }
        }
    }
}