using cfg;
using Google.Protobuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

internal class MonsterThink
{

    //当前怪兽基础信息
    RoleBaseInfo _baseInfo;

    //当前怪兽默认位置信息
    private string _bornPos;

    //当前怪兽视野范围内角色信息
    private Dictionary<int, OnlineRole> _fovRoleInfo;

    //AI类型
    private AI_TYPE _type;

    //锁定目标
    private OnlineRole _targetRole;

    //用于记录当前时间
    private long _timer;

    //AI间隔时间
    private long _intervalTimer = 50;
    //怪兽攻击时间
    private long _atkTimer;
    //怪兽攻击间隔时间
    private long _atkInterval;
    //旋转的方向
    private int _rotateDir;
    //怪兽技能信息列表
    private string _skillList;

    public MonsterThink(RoleBaseInfo baseInfo, string skillList)
    {
        _baseInfo = baseInfo;
        _bornPos = baseInfo.Pos;
        _skillList = skillList;
        _fovRoleInfo = new Dictionary<int, OnlineRole>();
    }
    //执行ai逻辑
    public void DoAI()
    {
        //当前时间大于间隔时间再去执行
        if (DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - _timer < _intervalTimer)
        {
            return;
        }
        _timer = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

        #region 根据当前怪兽与玩家距离小于80，则添加fov字典当中

        //获取所有的在线玩家数据
        Dictionary<int, OnlineRole> onlinRoleDic = Game_Global.Instance.GetOnlineRole();
        //循环所有在线玩家和当前怪兽进行ai逻辑
        foreach (var onlineRole in onlinRoleDic.Values)
        {
            if (onlineRole?.MRinfo?.BaseInfo == null)
            {
                continue;
            }

            RoleBaseInfo currRole = onlineRole.MRinfo.BaseInfo;

            float dis = DataUtils.GetStrDis(currRole.Pos, _bornPos);
            LogMsg.Info("dis::" + dis);
            //判断怪兽和当前这个玩家的距离小于80，并且在怪兽视角字典中不包含此玩家（也就是只生成一次）,在当前循环的角色游戏世界中，吧当前怪兽生成出来
            if (!_fovRoleInfo.ContainsKey(currRole.RoleId) && DataUtils.GetStrDis(currRole.Pos, _bornPos) < 80f)
            {
                _fovRoleInfo[currRole.RoleId] = onlineRole;
                //生成当前怪兽
                GenearteMonster(onlineRole);
            }

            //攻击当前怪兽和循环到的距离大于80，则移除
            if (_fovRoleInfo.ContainsKey(currRole.RoleId) && DataUtils.GetStrDis(currRole.Pos, _bornPos) > 80f)
            {
                _fovRoleInfo.Remove(currRole.RoleId);
                //删除当前怪兽
                RemoveMonster(onlineRole);
            }
        }

        #endregion


        //确定ai类型
        if (_targetRole == null)//没有锁定的目标
        {
            //随机移动
            _type = AI_TYPE.AI_MOVE_RAND;

            #region 根据当前怪兽视野内玩家（fov），找到目标并且锁定

            foreach (var fovRole in _fovRoleInfo.Values)
            {
                RoleBaseInfo currRole = fovRole.MRinfo.BaseInfo;
                if (DataUtils.GetStrDis(currRole.Pos, _bornPos) < 30 && currRole.CurrHp > 0)//没有锁定的目标
                {
                    //找到目标
                    _targetRole = fovRole;//向目标移动


                }
            }

        }
        else//有锁定的目标
        {
            RoleBaseInfo targetInfo = _targetRole.MRinfo.BaseInfo;//目标

            //根据循环的玩家和当前怪物距离小于30，并且循环的玩家hp大于0
            if (DataUtils.GetStrDis(targetInfo.Pos, _baseInfo.Pos) < 8 && targetInfo.CurrHp > 0)
            {//已经到达攻击范围

                //当前时间大于间隔时间再去执行
                if (DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - _atkTimer > _atkInterval)
                {
                    _atkTimer = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                    _atkInterval = DataUtils.Random(4000, 8000);

                    _rotateDir = DataUtils.Random(0, 2) == 0 ? -1 : 1;//围绕目标旋转的方向赋值,等于零的时候返回-1否则1（随机数返回值只有01）(这个值返回客户端，怪物wawlk行为树)
                    _intervalTimer = 2000;//当前怪兽在攻击时候，不需要ai逻辑,就是攻击动画的时候不用
                    _type = AI_TYPE.AI_IDLE;

                    Timer timer = new Timer(_ =>
                    {
                        TOAttck();//发起攻击
                        LogMsg.Info($"怪兽：：{_baseInfo.RoleId}  向玩家{targetInfo.RoleId}发起进攻");
                        timer = null;
                    }, null, 500, Timeout.Infinite);//延迟一段时间再获取随机位置
                }
                else if (DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - _atkTimer > 2000)
                {
                    //当前怪兽围绕锁定的目标进行行走
                    _type = AI_TYPE.AI_WALK;

                }
            }
            else
            {
                _type = AI_TYPE.AI_MOVE_TARGET;
            }
        }

        #endregion

        //根据ai类型执行ai

        switch (_type)
        {
            case AI_TYPE.AI_IDLE:
                ToIdle();
                break;
            case AI_TYPE.AI_MOVE_RAND://随机移动逻辑
                if (!_isToRandPos)
                {
                    RandMove();
                }
                break;
            case AI_TYPE.AI_MOVE_TARGET:
                MoveToTarget();
                break;
            case AI_TYPE.AI_WALK:
                ToWalk();
                break;
            case AI_TYPE.AI_ATTACK:
                // TOAttck();////
                break;
        }

    }
    //当前怪兽向锁定目标发起攻击
    private void TOAttck()
    {
        if (!TargetRoleIsValid())
        {
            return;
        }
        //获取怪兽技能信息
        string[] strSkillList = _skillList.Split('_');
        if (strSkillList.Length <= 0)
        {
            return;
        }
        //获取一个随机的技能      
        int skillId = int.Parse(strSkillList[DataUtils.Random(0, strSkillList.Length)]);
        Skillinfo skillinfo = LubanMGR.Instance.GetSkillinfo(skillId);
        if (skillinfo == null) { return; }



        //定义返回数据
        RoleAttackRet ret = new RoleAttackRet();
        ret.RoleId = _baseInfo.RoleId;
        ret.TargetRoleId = _targetRole.MRinfo.BaseInfo.RoleId;
        ret.SkillId = skillId;

        //通过视野范围内的玩家，判断，这些是否在攻击范围内，并且计算伤害
        Vector3 monsterPos = _baseInfo.Pos.ToVector3();
        foreach (var fovRole in _fovRoleInfo.Values)
        {
            if (fovRole?.MRinfo?.BaseInfo == null)
            {
                continue;
            }

            RoleBaseInfo fovBaseInfo = fovRole.MRinfo.BaseInfo;
            if (fovBaseInfo.CurrHp <= 0)
            {
                continue;
            }

            Vector3 targetPos = fovBaseInfo.Pos.ToVector3();
            // 攻击时朝向目标，避免怪物未转向导致扇形判定失败
            float faceYaw = GetYaw(monsterPos, targetPos);

            //判断循环到的玩家，是否在怪兽攻击范围内
            bool isRange = DataUtils.IsInAttackRange(monsterPos, faceYaw, targetPos, skillinfo.AtkDistance, 120);
            if (!isRange) { continue; }//表示循环的玩家不在范围

            //定义被攻击者数据
            BeAtkRoleRet beAtkRoleRet = new BeAtkRoleRet();
            beAtkRoleRet.BeAtkRoleId = fovBaseInfo.RoleId;

            //计算伤害（会更新 onlineRole.MRinfo.BaseInfo.CurrHp）
            DataUtils.CalculateHurt(_baseInfo, fovBaseInfo, skillinfo, beAtkRoleRet);

            if (beAtkRoleRet.BeAtkHurtLst.Count > 0)
            {
                ret.BeAtkRoleLst.Add(beAtkRoleRet);
            }
        }

        if (ret.BeAtkRoleLst.Count <= 0)
        {
            LogMsg.Info($"怪兽 {_baseInfo.RoleId} 攻击未命中任何玩家（距离/扇形/范围外）");
            return;
        }

        SyncMsg(NetDefine.CMD_SyncMonsterAttackCode, ret.ToByteString());
    }

    private bool TargetRoleIsValid()
    {
        if (_targetRole == null)
        {
            return false;
        }
        if (_targetRole.MRinfo.BaseInfo.CurrHp <= 0)
        {
            _targetRole = null;
            return false;
        }

        return true;
    }

    //围绕锁定的目标行走
    private void ToWalk()
    {
        _intervalTimer = 100;
        if (!TargetRoleIsValid())
        {
            return;
        }
        //获取到当前怪兽的位置信息
        Vector3 pos = _baseInfo.Pos.ToVector3();
        //获取锁定的目标位置信息
        Vector3 targetRolePos = _targetRole.MRinfo.BaseInfo.Pos.ToVector3();
        //3.根据ratgetRolePos，作为中心位置，计算出一个新的位置，进行旋转
        Vector3 newPos = DataUtils.CalculateRotatePos(pos, targetRolePos, _rotateDir);
        //4.计算出当前怪兽的旋转y值
        float yaw = GetYaw(pos, targetRolePos);//(newpos)

        MonsterRandWalkRet ret = new MonsterRandWalkRet()
        {
            RoleId = _baseInfo.RoleId,
            X = newPos.X,
            Z = newPos.Z,
            Yaw = yaw,
            WalkDir = _rotateDir,
        };

        SyncMsg(NetDefine.CMD_SyncMonsterRandWalkCode, ret.ToByteString());

        _baseInfo.Pos = $"{newPos.X}_{newPos.Y}_{newPos.Z}_{yaw}";
    }

    //向锁定目标移动
    private void MoveToTarget()
    {
        _intervalTimer = 100;
        if (!TargetRoleIsValid())
        {
            return;
        }
        Move(_targetRole.MRinfo.BaseInfo.Pos.ToVector3());
    }

    //切换为idle
    private void ToIdle()
    {
        MonsterIdleStateRet ret = new MonsterIdleStateRet()
        {
            RoleId = _baseInfo.RoleId,
        };
        SyncMsg(NetDefine.CMD_MonsterIdleStateCode, ret.ToByteString());//同步给视野范围内的玩家
    }

    //随机移动
    private void RandMove()
    {
        _intervalTimer = 100;
        if (_randPos == Vector3.Zero)
        {
            _randPos = _bornPos.ToVector3();//100.0.100

            _randPos += new Vector3(DataUtils.Random(-20, 20), 0, DataUtils.Random(-20, 20));//105.0.112
        }

        Move(_randPos);

        //判断怪兽是否移动到随机目标位置,
        if (Vector3.Distance(_baseInfo.Pos.ToVector3(), _randPos) < 1f)
        {
            _intervalTimer = 50;
            _randPos = Vector3.Zero;
            _isToRandPos = true;//到达
            ToIdle();
            Timer timer = new Timer(_ =>
            {
                _isToRandPos = false;
                timer = null;
            }, null, 4000, Timeout.Infinite);//延迟一段时间再获取随机位置
        }
    }

    private void Move(Vector3 movePos)
    {
        //1.获取当前怪兽位置
        Vector3 pos = _baseInfo.Pos.ToVector3();
        //2.根据当前怪兽位置和随机位置，获取方向,归一化
        Vector3 dir = (movePos - pos).ENormalize();
        //3.计算出新的位置
        Vector3 newPos = pos + 0.02f * 2 * dir * 20;
        //4.计算出当前怪兽的旋转y值
        float yaw = GetYaw(newPos, movePos);

        MonsterRandMoveRet ret = new MonsterRandMoveRet()
        {
            RoleId = _baseInfo.RoleId,
            X = newPos.X,
            Z = newPos.Z,
            Yaw = yaw,
        };
        SyncMsg(NetDefine.CMD_MonsterRandMoveCode, ret.ToByteString());

        _baseInfo.Pos = $"{newPos.X}_{newPos.Y}_{newPos.Z}_{yaw}";
    }

    private bool _isToRandPos = false;//是否到达随机位置
    private Vector3 _randPos;//随机位置

    /// <summary>
    /// 获取Yaw轴
    /// </summary>
    /// <param name="vectorA"></param>
    /// <param name="vectorB"></param>
    /// <returns></returns>
    public static float GetYaw(Vector3 vectorA, Vector3 vectorB)
    {
        // 计算从A到B的方向
        Vector3 direction = vectorB - vectorA;
        // 计算Y轴旋转（水平方向）
        return (float)Math.Atan2(direction.X, direction.Z) * 57.29578f;
    }

    //移除怪兽
    private void RemoveMonster(OnlineRole onlineRole)
    {
        MonsterRemoveRet ret = new MonsterRemoveRet()
        {
            RoleId = _baseInfo.RoleId,
        };
        SendMsg(onlineRole, NetDefine.CMD_MonsterRemoveCode, ret.ToByteString());
    }

    //生成怪兽，循环到角色的游戏世界
    private void GenearteMonster(OnlineRole onlineRole)
    {
        //开始同步
        SendMsg(onlineRole, NetDefine.CMD_MonsterGenerateCode, _baseInfo.ToByteString());
    }
    //同步怪兽视野范围内所有玩家
    private void SyncMsg(int protoCode, ByteString data)
    {
        foreach (var item in _fovRoleInfo.Values)
        {
            SendMsg(item, protoCode, data);
        }
    }

    private void SendMsg(OnlineRole onlineRole, int protoCode, ByteString data)
    {
        // 1. 检查OnlineRole对象本身是否为null
        if (onlineRole == null)
        {
            LogMsg.Info("[MonsterThink.SendMsg] onlineRole is null!");
            return;
        }

        // 2. 检查OnlineRole持有的SessionId是否有效（比如 > 0）
        if (onlineRole.GateSessionId <= 0) // 用于查找 gate->game 的 Session
        {
            LogMsg.Info($"[MonsterThink.SendMsg] onlineRole's GateSessionId is invalid! RoleId: {onlineRole.MRinfo?.BaseInfo?.RoleId}");
            return;
        }

        if (onlineRole.unitySessionId <= 0)
        {
            LogMsg.Info($"[MonsterThink.SendMsg] onlineRole's unitySessionId is invalid! RoleId: {onlineRole.MRinfo?.BaseInfo?.RoleId}, unitySessionId={onlineRole.unitySessionId}");
            return;
        }

        // 3. 【核心修正】先获取Session，并立即检查
        Session session = SessionMgr.Instance.GetSession(onlineRole.GateSessionId);
        if (session == null)
        {
            LogMsg.Info($"[MonsterThink.SendMsg] GetSession failed! Using GateSessionId: {onlineRole.GateSessionId} for RoleId: {onlineRole.MRinfo?.BaseInfo?.RoleId}");
            return; // 如果Session都找不到，直接返回，不要执行后面的SendData
        }

        // 4. 【核心修正】只发送一次数据，并加上try-catch
        try
        {
            // 注意：这里我们只保留一次发送。教程里怎么写我们不管，先保证逻辑正确。
            session.SendData(onlineRole.unitySessionId, protoCode, data);
        }
        catch (System.Exception e)
        {
            LogMsg.Info($"[MonsterThink.SendMsg] SendData Exception! Error: {e.Message}");
        }
        ////开始同步
        //Session session = SessionMgr.Instance.GetSession(onlineRole.GateSessionId);
        //session.SendData(onlineRole.unitySessionId, protoCode, data);
    }
}

