using UnityEngine;

public class damageMat : MonoBehaviour
{
    public Material[] materials;  // Inspectorでマテリアルを並べる
    int currentIndex = 0;
    Renderer rend;

    void Start()
    {
        rend = GetComponent<Renderer>();
        if (materials.Length > 0)
            rend.material = materials[0];
    }

<<<<<<< HEAD
    void Update()
    {
       /* if (Input.GetKeyDown(KeyCode.Space))
            NextMaterial();*/
    }
=======
    //void Update()
    //{
        //if (Input.GetKeyDown(KeyCode.Space))
            //NextMaterial();
    //}
>>>>>>> origin/Yuge

    public void NextMaterial()
    {
        if (materials.Length == 0) return;
        currentIndex = (currentIndex + 1) % materials.Length;
        rend.material = materials[currentIndex];
    }
}