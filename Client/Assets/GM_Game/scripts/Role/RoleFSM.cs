using Google.Protobuf;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//角色有限状态机
public class RoleFSM
{
    RoleCtrlBase _roleCtrl;
    //用于存储角色所有的状态统一管理
    private Dictionary<RoleState, RoleFSMStateBase> _stateDic;

    public RoleFSM(RoleCtrlBase roleCtrl, Animator animator)
    {
        _roleCtrl = roleCtrl;
        _stateDic = new Dictionary<RoleState, RoleFSMStateBase>();

        _stateDic[RoleState.Idle] = new IdleState(roleCtrl, animator);
        _stateDic[RoleState.Walk] = new WalkState(roleCtrl, animator);
        _stateDic[RoleState.Run] = new RunState(roleCtrl, animator);
        _stateDic[RoleState.FastRun] = new FastRunState(roleCtrl, animator);
        _stateDic[RoleState.Jump] = new JumpState(roleCtrl, animator);
        _stateDic[RoleState.Slider] = new SliderState(roleCtrl, animator);
        _stateDic[RoleState.Attck] = new AttackState(roleCtrl, animator);
        _stateDic[RoleState.Hit] = new HitState(roleCtrl, animator);

    }

    //public void Update()
    //{
    //    if (_stateDic.ContainsKey(_roleCtrl._roleState))
    //    {
    //        _stateDic[_roleCtrl._roleState].OnUpdate();
    //    }
    //}

    //获取状态
    public RoleFSMStateBase GetRoleFSMState(RoleState roleState)
    {
        if (_stateDic.ContainsKey(roleState))
        {
            return _stateDic[roleState];
        }
        return null;
    }
    //改变角色状态
    public void ChangeState(RoleState newState)
    {
        if (!_stateDic.ContainsKey(newState))
        {
            return;
        }
        //角色当前状态等于要改变的状态，return，除了攻击
        if (_roleCtrl._roleState == newState && newState != RoleState.Attck)
        {
            return;
        }

        if (_roleCtrl._roleType == RoleType.MainRole)
        {
            //向服务端发起，当前角色 主角状态切换的请求
            RoleChangStateReq req = new RoleChangStateReq()
            {
                RoleId = Global.Instance.MRinfo.BaseInfo.RoleId,
                State = (int)newState
            };
            NetSocketMgr.Client.SendData(NetDefine.CMD_RoleChangStateCOde, req.ToByteString());

            if (CameraMGR.Instance._isOpenRoleAttrWindow)
            {
                CameraMGR.Instance.RecoverAngle();
            }

        }
        //退出当前状态
        _stateDic[_roleCtrl._roleState].OnExit();

        //角色状态赋值
        _roleCtrl._roleState = newState;

        //进入新状态
        _stateDic[newState].OnEnter();
    }
}
