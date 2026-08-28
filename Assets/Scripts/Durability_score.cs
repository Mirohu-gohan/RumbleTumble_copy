using UnityEngine;

public class Durability_score : MonoBehaviour
{
    damageMat damage;

    [SerializeField] private int durability;
    [SerializeField] private float interval;

    private int count = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        damage = GetComponent<damageMat>();
    }

    // Update is called once per frame
    void Update()
    {
        if ((durability - count) == 0)
        {
            GameObject[] target = GameObject.FindGameObjectsWithTag("Meteor");
            foreach (GameObject obj in target)
            {
                Destroy(obj);
            }

            Revive.Schedule(this.gameObject, interval, OnRevive);

            this.gameObject.SetActive(false);
        }
    }

    private void OnRevive()
    {
        count = 0;
        Debug.Log(this.gameObject.name + "復活：耐久度リセット");
    }

    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Meteor"))
        {
            damage.NextMaterial();

            count++;
            Debug.Log(this.gameObject.name + " の耐久値の減少 : " + (durability - count) + " / " + durability);

        }
    }
}
