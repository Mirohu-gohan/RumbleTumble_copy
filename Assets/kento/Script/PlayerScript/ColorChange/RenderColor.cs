using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;

public class RenderColor : MonoBehaviour
{
    private Renderer render;
    private PlayerInput input;

    int i;
    public void SetNum(int num)
    {
        i = num;
    }
    void Start()
    {
        render = GetComponent<Renderer>();
        input = transform.parent.GetComponent<PlayerInput>();

        render.material.color = Color.black;
        if (input != null)
        {
            if (input.playerIndex == 0)
            {
                render.material.color = Color.red;
            }
            else if (input.playerIndex == 1)
            {
                render.material.color = Color.blue;
            }
            else if (input.playerIndex == 2)
            {
                render.material.color = Color.green;
            }
            else if (input.playerIndex == 3)
            {
                render.material.color = Color.yellow;
            }
        }
        else
        {
            if (i == 0)
            {
                render.material.color = Color.red;
            }
            else if (i == 1)
            {
                render.material.color = Color.blue;
            }
            else if (i == 2)
            {
                render.material.color = Color.green;
            }
            else if (i == 3)
            {
                render.material.color = Color.yellow;
            }
        }
    }
}
