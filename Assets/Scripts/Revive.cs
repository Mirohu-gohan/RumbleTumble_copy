using System.Collections;
using UnityEngine;

public class Revive : MonoBehaviour
{
    private static Revive _instance;

    private static Revive Instance
    {
        get
        {
            if (_instance == null)
            {
                GameObject go = new GameObject("Revive");
                _instance = go.AddComponent<Revive>();
                DontDestroyOnLoad(go);
            }

            return _instance;
        }
    }

    public static void Schedule(GameObject target, float delay, System.Action onRevive = null)
    {
        Instance.StartCoroutine(Instance.ReviveRoutine(target, delay, onRevive));
    }

    private IEnumerator ReviveRoutine(GameObject target, float delay, System.Action onRevive)
    {
        yield return new WaitForSeconds(delay);

        if (target != null)
        {
            onRevive?.Invoke();
            target.SetActive(true);
        }
    }
}
