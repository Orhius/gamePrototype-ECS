using UnityEngine;

public abstract class WindowUI : MonoBehaviour
{
    public virtual void Show(bool state)
    {
        gameObject.SetActive(state);
    }
}
