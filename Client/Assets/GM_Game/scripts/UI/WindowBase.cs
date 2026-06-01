using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WindowBase : MonoBehaviour
{
    public virtual void InitWindow()
    {

    }

    public virtual void show(bool isShow = true, object obj = null)
    {
        gameObject.Show(isShow);

        if (obj != null)
        {
            RefreshUI(obj);
        }
    }
    public virtual void RefreshUI(object obj)
    {

    }


    public virtual void CloseWindow()
    {
        gameObject.Show(false);
    }
}
