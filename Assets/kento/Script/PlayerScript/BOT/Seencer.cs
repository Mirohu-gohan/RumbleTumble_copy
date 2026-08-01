#if UNITY_EDITOR
using UnityEditor.Rendering;
#endif
using UnityEngine;

public class Seencer : MonoBehaviour
{
    private int groundLayer;
    private int layer;
    bool isGround = false;
    bool isGimic = false;
    int groundCount = 0;
    private void Start()
    {
        groundLayer = LayerMask.NameToLayer("Ground");
        layer = LayerMask.NameToLayer("Gimic");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == groundLayer)
        {
            groundCount++;
            isGround = true;
        }
        else if (other.gameObject.layer == layer)
        {
            isGimic = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.layer == groundLayer)
        {
            groundCount--;
            if(groundCount <= 0)
            {
                groundCount = 0;
                isGround = false;
            }
        }
        else if (other.gameObject.layer == layer)
        {
            isGimic = false;
        }
    }

    public bool CheckLayer()
    {
        return isGround;
    }
    public bool CheckGimic()
    {
        return isGimic;
    }
}
