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
        if ((posArr.Length >= 3))
        {
            float.TryParse(posArr[0], out v.X);
            float.TryParse(posArr[1], out v.Y);
            float.TryParse(posArr[2], out v.Z);
        }

        return v;
    }

    //把sring类型位置信息，获取旋转y值
    public static float ToRotateY(this string pos)
    {
        float rotataeY = 0;

        if (!string.IsNullOrEmpty(pos))
        {
            string[] posArr = pos.Split('_');
            if (posArr.Length >= 4)
            {
                float.TryParse(posArr[3], out rotataeY);
            }
        }
        return rotataeY;
    }


    /// <summary>
    /// 归一化
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public static Vector3 ENormalize(this Vector3 value)
    {
        float num = Magnitude(value);
        if (num > 1E-05f)
        {
            return value / num;
        }

        return Vector3.Zero;
    }

    public static float Magnitude(Vector3 vector)
    {
        return (float)Math.Sqrt(vector.X * vector.X + vector.Y * vector.Y + vector.Z * vector.Z);
    }

}

