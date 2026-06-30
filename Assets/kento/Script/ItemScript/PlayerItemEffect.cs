using System.Collections;
using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class PlayerItemEffect : MonoBehaviour
{
    [SerializeField] private DecalProjector circle;
    //[SerializeField] private DecalProjector arraw;
    [SerializeField] private GameObject arraw;

    Vector3 defaultScale;　//Playerの通常サイズ
    float defaultSpeed;    //
    float defaultWeakKnockbackForce;   //通常強攻撃力
    float defaultStrongKnockbackForce; //通常弱攻撃力
    bool isRevers = false;           //反転判定
    Vector3 defaltCircleSize;        //デカール通常サイズ  
    Vector3 defaltArrawSize;         //デカール通常サイズ 
    Vector3 circleSize;              //デカール変更後サイズ
    Vector3 arrawSize;               //デカール変更後サイズ


    

    public bool isEffectActive { get; private set; } = false;//アイテム効果中判定

    AtackController ac;
    MoveController mc;
    Reception reception;


    void Awake()
    {
        ac = GetComponent<AtackController>();
        mc = GetComponent<MoveController>();
        reception = GetComponent<Reception>();

        defaultScale = transform.localScale;
        defaultWeakKnockbackForce = ac.WeakKnockbackForce;
        defaultSpeed = mc.Speed;
        defaultStrongKnockbackForce = ac.StrongKnockbackForce;
        defaltCircleSize = circle.size;
        defaltArrawSize = arraw.transform.localScale;
    }


    public void Inited()
    {
        StopAllCoroutines();
        isRevers = false;
        var pc = GetComponent<PlayerInputController>();
        if (pc != null)
           pc.SetReverse(false);

        ItemUIManager.Instance.HideAll();


        isEffectActive = false;
        //デカールノーマル
        circle.size = defaltCircleSize;
        arraw.transform.localScale = defaltArrawSize;
        //攻撃力ノーマル
        ac.WeakKnockbackForce = defaultWeakKnockbackForce;
        ac.StrongKnockbackForce = defaultStrongKnockbackForce;
        transform.localScale = defaultScale;
    }


/*    private void OnDisable()
    {
        isRevers =false;
        ////デカールノーマル
        //circle.size = defaltCircleSize;
        //arraw.transform.localScale = defaltArrawSize;
        ////攻撃力ノーマル
        //ac.WeakKnockbackForce = defaultWeakKnockbackForce;
        //ac.StrongKnockbackForce = defaultStrongKnockbackForce;
        isEffectActive = false;
    }*/


    public void ApplyItem(Item item)
    {
        switch (item.type)
        {
            case Item.Type.RandomBox:
                RandomEfect(item);
                break;
            case Item.Type.ReverseBox:
                StartCoroutine(ReverseEfect(item));
                break;
            case Item.Type.BigBox:
                StartCoroutine(BigEfect(item));
                break;
            case Item.Type.PaintBox:
                StartCoroutine(PaintEfect(item));
                break;
        }
    }

    void RandomEfect(Item item)
    {
        int r = Random.Range(0, 3);

        if (r == 0)
        {
            StartCoroutine(BigEfect(item));
        }
        else if (r == 1)
        {
            StartCoroutine(ReverseEfect(item));
        }
        else if (r == 2)
        {
            StartCoroutine(PaintEfect(item));
        }
    }
    IEnumerator BigEfect(Item item)
    {
        transform.localScale = defaultScale * item.effectValue;
        DecalScale(0, item);
        isEffectActive = true;
        yield return new WaitForSeconds(item.duration);
        transform.localScale = defaultScale;
        DecalScale(1, item);
        isEffectActive = false;
    }

    /*IEnumerator SmallEfect(Item item)
    {
        transform.localScale = defaultScale / item.effectValue;
        DecalScale(2, item);
        mc.Speed = defaultSpeed * item.effectValue;
        reception.smallKnockback = 20;
        isEffectActive = true;
        yield return new WaitForSeconds(item.duration);
        transform.position += new Vector3(0,1,0);
        transform.localScale = defaultScale;
        DecalScale(1, item);
        mc.Speed = defaultSpeed;
        reception.smallKnockback = 1;
        isEffectActive = false;
    }*/

    IEnumerator ReverseEfect(Item item)
    {
       isEffectActive = true;

    ItemUIManager.Instance.ShowText("反転中!");

    PlayerInputController owner = GetComponent<PlayerInputController>();

    PlayerInputController[] players =
        FindObjectsByType<PlayerInputController>(FindObjectsSortMode.None);

    foreach (var p in players)
    {
        if (p == null) continue;

        // ★ 自分以外だけ反転
        if (p == owner) continue;

        p.SetReverse(true);
    }

    yield return new WaitForSeconds(item.duration);

    foreach (var p in players)
    {
        if (p == null) continue;
        if (p == owner) continue;

        p.SetReverse(false);
    }

    ItemUIManager.Instance.HideText();
    isEffectActive = false;
    }
    IEnumerator PaintEfect(Item item)
    {
        isEffectActive = true;
        // paint.enabled = true;
        ItemUIManager.Instance.ShowPaint();
        yield return new WaitForSeconds(item.duration);
        // paint.enabled = false;
        ItemUIManager.Instance.HidePaint();
        isEffectActive = false ;
    }
    void DecalScale(int i, Item item)
    {
        if (i == 0)
        {
            //デカール拡大;
            circleSize = defaltCircleSize * item.effectValue;
            circleSize.z = defaltCircleSize.z;
            circle.size = circleSize;
            arrawSize = defaltArrawSize * item.effectValue;
            arrawSize.z = defaltArrawSize.z;
            arraw.transform.localScale = arrawSize;
            //攻撃力アップ
            ac.WeakKnockbackForce = defaultWeakKnockbackForce * item.effectValue;
            ac.StrongKnockbackForce = defaultStrongKnockbackForce * item.effectValue;
        }
        else if (i == 1)
        {
            //デカールノーマル
            circle.size = defaltCircleSize;
            arraw.transform.localScale = defaltArrawSize;
            //攻撃力ノーマル
            ac.WeakKnockbackForce = defaultWeakKnockbackForce;
            ac.StrongKnockbackForce = defaultStrongKnockbackForce;
        }
        else
        {
            //デカール縮小
            circleSize = defaltCircleSize / item.effectValue;
            circleSize.z = defaltCircleSize.z;
            circle.size = circleSize;
            arrawSize = defaltArrawSize / item.effectValue;
            arrawSize.z = defaltArrawSize.z;
            arraw.transform.localScale = arrawSize;
            //攻撃力ダウン
            ac.WeakKnockbackForce = defaultWeakKnockbackForce / item.effectValue;
            ac.StrongKnockbackForce = defaultStrongKnockbackForce / item.effectValue;
        }
    }
}
