using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

[ExecuteAlways]
public class BillboardAdjustable : MonoBehaviour
{
    [Header("カメラ")]
    [SerializeField]
    [Tooltip("空欄ならMainCameraを自動取得します")]
    private Camera targetCamera;

    [Header("角度の微調整（オフセット）")]
    [SerializeField]
    [Tooltip("スプライトやUIが裏返る場合は Y を 180 にしてください")]
    private Vector3 rotationOffset = new Vector3(0, 180, 0);

    void Start()
    {
        if (Application.isPlaying)
        {
            ApplyDirection();
        }
    }

    void OnValidate()
    {
        ApplyDirection();
    }

    // Editor拡張（ボタン）からも呼び出せるように public に変更
    public void ApplyDirection()
    {
        if (targetCamera == null)
        {
            targetCamera = Camera.main;
            if (targetCamera == null) return;
        }

        // 1. 全軸でカメラの方向を向く
        transform.LookAt(targetCamera.transform);

        // 2. インスペクターで設定した角度分をさらに回す
        transform.Rotate(rotationOffset, Space.Self);
    }
}

// ---------------------------------------------------------
// ここから下がインスペクターを書き換えてボタンを追加する処理
// ---------------------------------------------------------
#if UNITY_EDITOR
[CustomEditor(typeof(BillboardAdjustable))]
public class BillboardAdjustableEditor : Editor
{
    public override void OnInspectorGUI()
    {
        // 元のインスペクターUI（カメラやオフセットの項目）をそのまま表示
        DrawDefaultInspector();

        // スクリプト本体を取得
        BillboardAdjustable billboard = (BillboardAdjustable)target;

        // UIに少し余白（隙間）を作る
        GUILayout.Space(10);

        // 更新ボタンを作成
        if (GUILayout.Button("向きを更新 (Update Direction)", GUILayout.Height(30)))
        {
            // ボタンが押されたら、スクリプト本体のApplyDirection()を実行
            billboard.ApplyDirection();
        }
    }
}
#endif