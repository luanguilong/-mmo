using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WalkState : RoleFSMStateBase
{
    public int _walkDir;
    public WalkState(RoleCtrlBase roleCtrl, Animator animator) : base(roleCtrl, animator)
    {
    }

    public override void OnEnter()
    {
        _animator.SetFloat("Movement", 1);
        _animator.SetFloat("Walk", _walkDir);
    }

    public override void OnExit()
    {

    }
}
