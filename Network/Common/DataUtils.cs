using cfg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;


public class DataUtils : Singleton<DataUtils>
{
    //登录时,缓存登录的时间毫秒..
    public Dictionary<string, long> _loginTimeDic = new Dictionary<string, long>();

    /// <summary>
    /// 添加登录毫秒值
    /// </summary>
    /// <param name="username"></param>
    /// <param name="time"></param>
    public void AddLoginMilliseconds(string username, long milliseconds)
    {
        //if (!_loginTimeDic.ContainsKey(username))
        //{
        //    _loginTimeDic.Add(username, milliseconds);
        //}
        _loginTimeDic[username] = milliseconds;
    }

    public long GetLoginMilliseconds(string username)
    {
        if (_loginTimeDic.ContainsKey(username))
        {
            return _loginTimeDic[username];
        }
        return 0;
    }

    /// <summary>
    /// 验证中国大陆手机号（11位，以1开头）
    /// 支持最新号段：13/14/15/16/17/18/19
    /// </summary>
    //public static bool IsValidMobile(string phone)
    //{
    //    // 正则表达式解析：
    //    // ^1          以1开头
    //    // [3-9]       第二位为3-9
    //    // \d{9}$      后续9位数字
    //    const string pattern = @"^1[3-9]\d{9}$";

    //    return Regex.IsMatch(phone, pattern);
    //}

    /// <summary>
    /// 验证账号是否合法
    /// </summary>
    /// <param name="username"></param>
    /// <returns></returns>
    /// 
    public static string GetMD5Hash(string input)
    {
        // 使用MD5创建哈希对象
        using (MD5 md5Hash = MD5.Create())
        {
            // 将输入字符串转换为字节数组并计算哈希
            byte[] data = md5Hash.ComputeHash(Encoding.UTF8.GetBytes(input));

            // 创建一个新的Stringbuilder来收集字节并创建字符串
            StringBuilder sBuilder = new StringBuilder();

            // 循环字节数组并格式化每个字节为两个十六进制数字
            for (int i = 0; i < data.Length; i++)
            {
                sBuilder.Append(data[i].ToString("x2"));
            }

            return sBuilder.ToString();
        }
    }
    public static bool IsValidUserName(string username)
    {
        // 正则表达式：以字母开头，后面可以跟任意数量的字母、数字或下划线
        string pattern = @"^[A-Za-z][A-Za-z0-9_]*$";
        return Regex.IsMatch(username, pattern);
    }

    /// <summary>
    /// 获取距离
    /// </summary>
    /// <param name="pos1"></param>
    /// <param name="pos2"></param>
    /// <returns></returns>
    public static float GetStrDis(string pos1, string pos2)
    {
        Vector3 p1 = pos1.ToVector3();
        Vector3 p2 = pos2.ToVector3();
        return Vector3.Distance(p1, p2); ;
    }

    private static Random _random = new Random();

    public static int Random(int min, int max)
    {
        return _random.Next(min, max);
    }

    /// <summary>
    /// 围绕centerPos位置，计算出一个dir方向(向左 or 向右)的位置
    /// </summary>
    /// <param name="currPos">当前的位置</param>
    /// <param name="centerPos">目标位置，作为中心点.</param>
    /// <param name="dir">向左ro向右旋转</param>
    /// <returns></returns>
    public static Vector3 CalculateRotatePos(Vector3 currPos, Vector3 centerPos, int dir)
    {
        // 计算旋转角度增量
        float angleDelta = 100 * 0.02f * dir;


        // 计算相对位置
        float dx = currPos.X - centerPos.X;
        float dz = currPos.Z - centerPos.Z;

        // 计算旋转（弧度）
        float rad = angleDelta * (float)Math.PI / 360f;
        float cos = (float)Math.Cos(rad);
        float sin = (float)Math.Sin(rad);

        // 绕Y轴旋转
        float newX = centerPos.X + (dx * cos - dz * sin);
        float newZ = centerPos.Z + (dx * sin + dz * cos);

        return new Vector3(newX, currPos.Y, newZ);
    }


    /// <summary>
    /// 判断B是否在A的正面扇形范围内
    /// </summary>
    /// <param name="aPos">目标对象位置</param>
    /// <param name="aRotationY">A对象的旋转Y值</param>
    /// <param name="bPos">判断对象的位置</param>
    /// <param name="attackDistance">攻击距离</param>
    /// <param name="attackAngle">攻击角度内</param>
    /// <returns></returns>
    public static bool IsInAttackRange(Vector3 aPos, float aRotationY, Vector3 bPos, float attackDistance, float attackAngle)
    {
        float distance = Vector3.Distance(aPos, bPos);
        LogMsg.Info($"distance::" + distance);
        // 2. 检查距离
        if (distance > attackDistance) { return false; }

        // 3. 计算A的前向方向
        double rad = aRotationY * Math.PI / 180f;
        double forwardX = Math.Sin(rad);
        double forwardZ = Math.Cos(rad);

        // 1. 计算水平面距离（平方，避免开方）
        float dx = bPos.X - aPos.X;
        float dz = bPos.Z - aPos.Z;
        float dirX = dx / distance;
        float dirZ = dz / distance;

        // 5. 计算角度（使用点积）
        double dot = forwardX * dirX + forwardZ * dirZ;
        LogMsg.Info($"dot::" + dot);
        // 6. 直接比较余弦值（避免acos计算）
        double cosHalfAngle = Math.Cos(attackAngle * 0.5f * Math.PI / 180f);
        return dot >= cosHalfAngle;
    }

    public static void CalculateHurt(RoleBaseInfo atkBaseInfo, RoleBaseInfo beAtkBaseInfo, Skillinfo skillinfo, BeAtkRoleRet beAtkRoleRet)
    {
        //根据技能造成的伤害次数，定义伤害数据
        for (int i = 0; i < skillinfo.HurtCount; i++)
        {
            BeAtkHurtRet beAtkHurtRet = new BeAtkHurtRet();//定义伤害数据

            //计算伤害
            //1.基础伤害=攻击力+攻击者穿透+攻击者技能伤害-被攻击者的防御
            int baseHurt = atkBaseInfo.Akt + atkBaseInfo.Penet + skillinfo.Hurt - beAtkBaseInfo.Def;
            //2.是否暴击
            bool isCrit = Random(0, 100) > (atkBaseInfo.Crit + 0.05f) ? false : true;
            //3.暴击伤害计算
            float critHurt = isCrit ? 1.5f : 1;
            //4.随机伤害
            float randomHurt = Random(90, 111) / 100f;
            //5.计算最终伤害
            int hurt = (int)Math.Round(baseHurt * critHurt * randomHurt);

            hurt = hurt < 1 ? 1 : hurt;

            //更新被攻击者生命值
            if (beAtkBaseInfo.CurrHp <= hurt)
            {
                beAtkBaseInfo.CurrHp = 0;
            }
            else
            {
                beAtkBaseInfo.CurrHp -= hurt;
            }

            beAtkHurtRet.Hurt = hurt;
            beAtkHurtRet.IsCrit = isCrit;
            beAtkHurtRet.BeAtkCurrHp = beAtkBaseInfo.CurrHp;

            beAtkRoleRet.BeAtkHurtLst.Add(beAtkHurtRet);
        }
    }
}

