using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//gamneobject的扩展类
public static class GameObejectUtils
{
    public static void Show(this GameObject go, bool isActive = true)
    {
        if (go == null) return;
        go.SetActive(isActive);
    }

    public static void Show(this Transform trans, bool isActive = true)
    {
        if (trans == null) return;
        trans.gameObject.SetActive(isActive);
    }


    //Gameobject的设置父组件，位置，旋转和缩放信息
    public static void SetParent(this GameObject go, Transform parent, Vector3 pos = default, Vector3 angle = default)
    {
        if (go == null && parent == null) return;

        go.transform.SetParent(parent);
        go.transform.localPosition = pos;
        go.transform.localEulerAngles = angle;
        go.transform.localScale = Vector3.one;
    }

    //朝向目标
    public static void LookAtTarget(this Transform trans, Transform target)
    {
        if (trans == null || target == null)
        {
            return;
        }

        Vector3 dir = (target.position - trans.position).normalized;
        dir.y = 0;
        trans.rotation = Quaternion.LookRotation(dir);
    }
    //解析string类型位置和旋转信息，并设置到gameobject上
    public static void SetPos(this GameObject go, string pos)
    {
        if (go == null || string.IsNullOrEmpty(pos)) return;

        string[] posArr = pos.Split('_');
        if (posArr.Length >= 4)
        {
            go.transform.position = new Vector3(float.Parse(posArr[0]), float.Parse(posArr[1]), float.Parse(posArr[2]));
            go.transform.localEulerAngles = new Vector3(0, float.Parse(posArr[3]), 0);
        }
    }

}
