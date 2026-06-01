using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoleFSMStateBase
{
    protected RoleCtrlBase _roleCtrl;
    protected Animator _animator;
    public RoleFSMStateBase(RoleCtrlBase roleCtrl, Animator animator)
    {
        _roleCtrl = roleCtrl;
        _animator = animator;
    }
    //进入状态
    public virtual void OnEnter() { }
    //退出状态
    public virtual void OnExit() { }
    // ===== 新增：每帧更新方法 =====
    public virtual void OnUpdate() { }

}
