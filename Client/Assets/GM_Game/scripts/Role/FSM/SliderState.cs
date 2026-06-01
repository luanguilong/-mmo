using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SliderState : RoleFSMStateBase
{
    private float _sliderTimer;
    private float _sliderDuration = 0.8f;  // 滑行动画时长

    public SliderState(RoleCtrlBase roleCtrl, Animator animator) : base(roleCtrl, animator)
    {
    }

    public override void OnEnter()
    {
        // 从技能信息获取Action，不要写死41
        if (_roleCtrl is MainRoleCtrl mainCtrl)
        {
            // 这里需要能从某个地方拿到当前技能的Action
            int action = 41;  // 默认值
            _animator.SetInteger(_roleCtrl._actionId, action);
        }

        _sliderTimer = 0f;
        Debug.Log("进入滑行状态");
    }

    public override void OnUpdate()
    {
        _sliderTimer += Time.deltaTime;

        // 滑行动画播放完毕，自动退出
        if (_sliderTimer >= _sliderDuration)
        {
            _roleCtrl.ChangeState(RoleState.Idle);
        }
    }

    public override void OnExit()
    {
        Debug.Log("退出滑行状态");
    }
    //public SliderState(RoleCtrlBase roleCtrl, Animator animator) : base(roleCtrl, animator)
    //{
    //}
    //public override void OnEnter()
    //{
    //    _animator.SetInteger(_roleCtrl._actionId, 41);
    //}
    //public override void OnExit()
    //{

    //}
}
