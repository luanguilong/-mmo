using cfg;
using Google.Protobuf;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainCityMGR : MonoBehaviour
{
    public static MainCityMGR Instance;

    private MainRoleInfo _mrinfo;

    private Dictionary<int, RoleCtrlBase> _onlineRoleDic;//所有在线玩家信息数据

    private Dictionary<int, RoleCtrlBase> _monsterDic;//用于存储所有的怪兽信息数据




    private void Awake()
    {
        Instance = this;
        _mrinfo = Global.Instance.MRinfo;
        _onlineRoleDic = new Dictionary<int, RoleCtrlBase>();
        _monsterDic = new Dictionary<int, RoleCtrlBase>();

        RegistCommand();
    }

    private void RegistCommand()
    {
        SocketDispathcer.Instance.AddEventHandler(NetDefine.CMD_SyncRoleEnterWorld, OnOtherOnlineRoleHandle);
        SocketDispathcer.Instance.AddEventHandler(NetDefine.CMD_SyncOtherOnlineRole, OnOtherOnlineRoleHandle);
        SocketDispathcer.Instance.AddEventHandler(NetDefine.CMD_SyncOtherRoleMove, OnSyncOtherRoleMoveHandle);
        SocketDispathcer.Instance.AddEventHandler(NetDefine.CMD_SyncOtherRoleChangState, SyncOtherRoleChangStateHandle);
        SocketDispathcer.Instance.AddEventHandler(NetDefine.CMD_RoleExitGameCode, OnRoleExitGameHandle);

        //怪兽相关
        SocketDispathcer.Instance.AddEventHandler(NetDefine.CMD_MonsterGenerateCode, OnMonsterGenrateHandle);
        SocketDispathcer.Instance.AddEventHandler(NetDefine.CMD_MonsterRemoveCode, OnMonsterRemoveHandle);
        SocketDispathcer.Instance.AddEventHandler(NetDefine.CMD_MonsterRandMoveCode, OnMonsterRandMoveHandle);
        SocketDispathcer.Instance.AddEventHandler(NetDefine.CMD_MonsterIdleStateCode, OnSyncMonsterIdleStateHandle);
        SocketDispathcer.Instance.AddEventHandler(NetDefine.CMD_SyncMonsterRandWalkCode, OnSyncMonsterRandWalkHandle);
        SocketDispathcer.Instance.AddEventHandler(NetDefine.CMD_SyncMonsterAttackCode, OnSyncMonsterAttackHandle);
    }

    private bool TryGetAliveMonster(int roleId, out RoleCtrlBase monster)
    {
        monster = null;
        if (!_monsterDic.TryGetValue(roleId, out var cached)) return false;
        if (cached == null || cached.gameObject == null)
        {
            _monsterDic.Remove(roleId);
            return false;
        }
        monster = cached;
        return true;
    }
    /// <summary>
    /// 同步怪兽攻击..
    /// </summary>
    /// <param name="data"></param>
    private void OnSyncMonsterAttackHandle(ByteString data)
    {
        RoleAttackRet ret = RoleAttackRet.Parser.ParseFrom(data);
        if (ret != null)
        {
            Debug.Log("同步怪物攻击::" + ret.ToString());
            //获取到当前怪兽，
            if (TryGetAliveMonster(ret.RoleId, out var monterCtrl) && _onlineRoleDic.ContainsKey(ret.TargetRoleId))
            {
                // 调试日志：确认怪物是否存在
                Debug.Log($"[攻击处理] 找到怪物: {monterCtrl.name}, ID: {ret.RoleId}");

                Skillinfo skillinfo = LubanMGR.Instance.GetSkillinfo(ret.SkillId);
                if (skillinfo == null)
                {
                    return;
                }
                monterCtrl.ToAttack(_onlineRoleDic[ret.TargetRoleId], skillinfo.Action);
                //获取当前怪兽攻击的目标.

                //更新被攻击者的信息数据. UI，特效...
                for (int i = 0; i < ret.BeAtkRoleLst.Count; i++)
                {
                    BeAtkRoleRet beAtkRoleRet = ret.BeAtkRoleLst[i];
                    if (_onlineRoleDic.ContainsKey(beAtkRoleRet.BeAtkRoleId) && _onlineRoleDic[beAtkRoleRet.BeAtkRoleId] != null)
                    {
                        //是否是主角
                        bool isMainRole = beAtkRoleRet.BeAtkRoleId == _mrinfo.BaseInfo.RoleId ? true : false;

                        _onlineRoleDic[beAtkRoleRet.BeAtkRoleId].BeAttack(monterCtrl, beAtkRoleRet.BeAtkHurtLst, isMainRole, skillinfo.HurtIterval);
                    }
                }
            }
            else
            {
                if (!_monsterDic.ContainsKey(ret.RoleId))
                {
                    Debug.LogWarning($"[攻击处理] 怪物字典中找不到 RoleId: {ret.RoleId}");
                }
                if (!_onlineRoleDic.ContainsKey(ret.TargetRoleId))
                {
                    Debug.LogWarning($"[攻击处理] 在线角色字典中找不到 TargetRoleId: {ret.TargetRoleId}");
                }
            }
        }
    }

    /// <summary>
    /// 同步怪兽行走
    /// </summary>
    /// <param name="data"></param>
    private void OnSyncMonsterRandWalkHandle(ByteString data)
    {
        MonsterRandWalkRet ret = MonsterRandWalkRet.Parser.ParseFrom(data);
        if (ret != null)
        {

            if (!TryGetAliveMonster(ret.RoleId, out var monster))
            {
                Debug.LogWarning($"怪物 {ret.RoleId} 不在当前场景中，忽略移动信息");
                return;
            }
            // Debug.Log("同步怪兽行走::" + ret.ToString());

            monster.ToWalk(new(ret.X, monster.transform.localPosition.y, ret.Z), new(0, ret.Yaw, 0), ret.WalkDir);
        }
    }

    /// <summary>
    /// 同步怪兽切换Idle状态
    /// </summary>
    /// <param name="data"></param>
    private void OnSyncMonsterIdleStateHandle(ByteString data)
    {
        MonsterIdleStateRet ret = MonsterIdleStateRet.Parser.ParseFrom(data);
        if (ret != null)
        {
            Debug.Log("同步怪兽切换Idle状态::" + ret.ToString());
            //获取到当前怪兽，切换为idle状态
            if (TryGetAliveMonster(ret.RoleId, out var monster))
                monster.ChangeState(RoleState.Idle);
        }
    }

    /// <summary>
    /// 同步怪兽随机移动
    /// </summary>
    /// <param name="data"></param>
    private void OnMonsterRandMoveHandle(ByteString data)
    {
        MonsterRandMoveRet ret = MonsterRandMoveRet.Parser.ParseFrom(data);
        if (ret != null)
        {
            //Debug.Log("同步怪兽随机移动::" + ret.ToString());

            if (!TryGetAliveMonster(ret.RoleId, out var monster))
            {
                Debug.LogWarning($"怪物 {ret.RoleId} 不在当前场景中，忽略移动信息");
                return;
            }
            monster.RoleMove(new(ret.X, monster.transform.localPosition.y, ret.Z), new(0, ret.Yaw, 0), 0);
        }
    }

    private void OnMonsterRemoveHandle(ByteString data)
    {
        MonsterRemoveRet ret = MonsterRemoveRet.Parser.ParseFrom(data);
        if (ret != null)
        {
            Debug.Log("同步怪兽移除::" + ret.ToString());
            //移除当前怪兽
            if (_monsterDic.ContainsKey(ret.RoleId))
            {
                if (_monsterDic[ret.RoleId] != null && _monsterDic[ret.RoleId].gameObject != null)
                    Destroy(_monsterDic[ret.RoleId].gameObject);
                _monsterDic.Remove(ret.RoleId);
            }
        }
    }

    /// <summary>
    /// 同步生成怪兽
    /// </summary>
    /// <param name="data"></param>
    private void OnMonsterGenrateHandle(ByteString data)
    {
        RoleBaseInfo baseInfo = RoleBaseInfo.Parser.ParseFrom(data);
        if (baseInfo != null)
        {
            Debug.Log("同步生成怪兽::" + baseInfo.ToString());
            //生成当前怪兽
            MonsterInfo monsterInfo = LubanMGR.Instance.GetMonsterInfoById(baseInfo.AccountId);
            if (monsterInfo != null)
            {
                CreateRole(RoleType.Monster, baseInfo, monsterInfo.PrefabPath);
            }

        }
    }
    /// <summary>
    /// 同步其他玩家退出游戏
    /// </summary>
    /// <param name="data"></param>
    private void OnRoleExitGameHandle(ByteString data)
    {
        OtherRoleExitGameRet ret = OtherRoleExitGameRet.Parser.ParseFrom(data);
        if (ret != null)
        {
            Debug.Log("同步其他玩家退出游戏::" + ret.ToString());
            //获取到当前的玩家
            if (_onlineRoleDic.ContainsKey(ret.RoleId))
            {
                //摧毁当前玩家对象
                Destroy(_onlineRoleDic[ret.RoleId].gameObject);
                _onlineRoleDic.Remove(ret.RoleId);
            }
        }
    }
    /// <summary>
    /// 同步其他玩家改变状态
    /// </summary>
    /// <param name="data"></param>
    private void SyncOtherRoleChangStateHandle(ByteString data)
    {
        OtherChangStateRet ret = OtherChangStateRet.Parser.ParseFrom(data);
        if (ret != null)
        {
            Debug.Log("同步其他玩家改变状态::" + ret.ToString());
            //获取到当前的玩家
            if (_onlineRoleDic.ContainsKey(ret.RoleId))
            {
                _onlineRoleDic[ret.RoleId].ChangeState((RoleState)ret.State);
            }
        }
    }

    /// <summary>
    /// 同步其他玩家移动
    /// </summary>
    /// <param name="data"></param>
    private void OnSyncOtherRoleMoveHandle(ByteString data)
    {
        OtherRoleMoveRet ret = OtherRoleMoveRet.Parser.ParseFrom(data);
        if (ret != null)
        {
            Debug.Log("同步其他玩家移动::" + ret.ToString());
            //获取到当前移动的玩家
            if (_onlineRoleDic.ContainsKey(ret.RoleId))
            {
                _onlineRoleDic[ret.RoleId].RoleMove(new Vector3(ret.PosX, ret.PosY, ret.PosZ), new Vector3(0, ret.RotateY), ret.ServerTime);
            }
        }
    }

    /// <summary>
    /// 同步其他在线玩家
    /// </summary>
    /// <param name="data"></param>
    /// <exception cref="NotImplementedException"></exception>
    private void OnOtherOnlineRoleHandle(ByteString data)
    {
        RoleBaseInfo roleBaseInfo = RoleBaseInfo.Parser.ParseFrom(data);
        if (roleBaseInfo != null)
        {
            Debug.Log("同步其他玩家数据::" + roleBaseInfo.ToString());
            //生成其他玩家
            CreateRole(RoleType.OtherRole, roleBaseInfo, "Role/blaze_other");
        }
    }

    private void Start()
    {
        //获取当前角色信息下的职业信息
        JobInfo jobInfo = LubanMGR.Instance.GetjobInfoByid(_mrinfo.BaseInfo.JobId);
        if (jobInfo != null)
        {
            //1.创建主角
            CreateRole(RoleType.MainRole, _mrinfo.BaseInfo, jobInfo.PrefabPath);
        }

        //"Role/blaze"


        //2.向服务端发送  主角已经进入游戏世界，  把自己的数据发送给附近的其他玩家， 其他玩家的数据发送给自己，
        //再把角色的技能相关的数据返回回来
        //再把角色的背包相关的数据返回回来
        //再把角色穿戴的装备信息返回回来
        //

        EnterWorldReq req = new EnterWorldReq()
        {
            RoleId = _mrinfo.BaseInfo.RoleId,
            ServerId = _mrinfo.ServerId,
        };
        NetSocketMgr.Client.SendData(NetDefine.CMD_EnterWorldCode, req.ToByteString());

        CreateNpc();
    }

    private void CreateNpc()
    {
        Dictionary<int, NpcInfo> npcDic = LubanMGR.Instance.GetNpcInfos();
        foreach (var item in npcDic.Values)
        {
            RoleBaseInfo roleBaseInfo = new RoleBaseInfo()
            {
                RoleId = item.Id,
                Nickname = item.Name,
                Pos = item.Pos,

            };
            //生成NPC对象
            CreateRole(RoleType.NPC, roleBaseInfo, item.PrefabPath);
        }
    }


    /// <summary>
    /// 创建角色
    /// </summary>
    /// <param name="roleType">角色类型</param>
    /// <param name="baseInfo">角色的基础信息</param>
    /// <param name="prefabPath"></param>
    private void CreateRole(RoleType roleType, RoleBaseInfo baseInfo, string prefabpath)
    {
        ResourceManager.Instance.LoadPrefabAsync(prefabpath, (GameObject role) =>
        {
            if (role == null) { return; }
            //设置角色位置信息       
            role.SetPos(baseInfo.Pos);
            RoleCtrlBase roleCtrl = role.GetComponent<RoleCtrlBase>();

            if (roleCtrl != null)
            {
                if (roleType == RoleType.OtherRole || roleType == RoleType.MainRole)
                {
                    _onlineRoleDic[baseInfo.RoleId] = roleCtrl;
                }

                if (roleType == RoleType.Monster)
                {
                    _monsterDic[baseInfo.RoleId] = roleCtrl;
                }

                //初始化角色控制器
                roleCtrl.InitCtrl(roleType, baseInfo);

            }
        });
    }
}
