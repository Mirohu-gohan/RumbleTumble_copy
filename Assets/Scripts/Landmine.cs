using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;

public class Landmine : MonoBehaviour
{
    [Header("パラメータ")]
    public float explosionForce = 10.0f;
    public float explosionRadius = 3.0f;
    public float chainDelay = 0.5f;

    [Header("誘爆・連鎖は？")]
    public bool Chain = false;

    [Header("Prefabs")]
    public GameObject Effect;
    public GameObject Model;

    [Header("爆発音")]
    [SerializeField] private AudioSource SE;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Effect.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Player") || other.gameObject.CompareTag("cart"))
        {
            SE.PlayOneShot(SE.clip);

            Destroy(Model);
            Debug.Log("起爆！");
            Explosion();


        }
    }

        void Explosion()
    {
        // カメラの振動
        CameraShaker.Instance.Shake();

        Collider[] hits = Physics.OverlapSphere(transform.position, explosionRadius);
        foreach(Collider hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                Rigidbody rb = hit.GetComponent<Rigidbody>();
                if (rb != null)
                {

                    rb.linearVelocity = Vector3.zero;
                    rb.AddForce(Vector3.up * explosionForce, ForceMode.VelocityChange);
                }
            }

            Landmine otherBomb = hit.GetComponent<Landmine>();
            if (otherBomb != null && Chain)
            {
                SE.PlayOneShot(SE.clip);

                Destroy(Model);
                Debug.Log("誘爆！");
                // 少し遅延させて誘爆(同時だと不自然なので)
                otherBomb.Invoke(nameof(Landmine.Explosion), chainDelay);
            }
        }

        Effect.SetActive(true);

        Destroy(gameObject, 5f);
    }
}
