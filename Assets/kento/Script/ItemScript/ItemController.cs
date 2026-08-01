using UnityEngine;



public class ItemController : MonoBehaviour
{
    public Item item;

    Rigidbody rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody> ();
        rb.mass = 0.1f;
    }

    

    private void Update()
    {
        Ray ray;
        RaycastHit hit;

        var origin = transform.position + new Vector3(0, 0, 0);

        var direction = -transform.up;

        ray = new Ray(origin, direction);

        Debug.DrawRay(origin, direction * 2f, Color.red);

        if (Physics.Raycast(ray, out hit, 2f))
        {
            if (hit.collider.CompareTag("Stage"))
            {
                rb.linearVelocity = Vector3.zero;
                rb.useGravity = false;

                transform.position = new Vector3(transform.position.x, 1.5f, transform.position.z);
            }
        }
        else
        {
            rb.useGravity = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            PlayerItemEffect player = other.GetComponent<PlayerItemEffect>();

            if (player != null && !player.isEffectActive)
            {
                player.ApplyItem(item);
                Destroy(gameObject);
            }
        }
    }
}
