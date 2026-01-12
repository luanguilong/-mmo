using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

//扩展工具类


//把sring类型的坐标转换为Vector3类型
public static class ExUtils
{
    public static Vector3 ToVector3(this string pos)
    {
        if (string.IsNullOrEmpty(pos)) { return Vector3.Zero; }
        Vector3 v = new Vector3();

        string[] posArr = pos.Split('_');
        if ((posArr.Length > 3))
        {
            float.TryParse(posArr[0], out v.X);
            float.TryParse(posArr[1], out v.Y);
            float.TryParse(posArr[2], out v.Z);
        }

        return v;
    }
}

