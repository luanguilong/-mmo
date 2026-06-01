using cfg;
using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;

public class AttackState : RoleFSMStateBase
{
    public int _aktIndex = 30;
    public int _atkType = 1;
    public int _skillId = 0; // 新增：存储技能ID
    private IDisposable _obs;

    // ===== 新增：攻击计时器 =====
    private float _attackTimer;
    private float _attackDuration = 0.8f;  // 普通攻击动画时长
    public AttackState(RoleCtrlBase roleCtrl, Animator animator) : base(roleCtrl, animator)
    {

    }
    public override void OnEnter()
    {
        Debug.Log($"进入攻击状态: atkType={_atkType}, skillId={_skillId}, aktIndex={_aktIndex}");

        int finalAnimIndex = _aktIndex;

        if (_atkType == 1)
        {
            _aktIndex++;

            if (_obs != null) { _obs.Dispose(); }//清楚事件流
            _obs = Observable.Timer(TimeSpan.FromMilliseconds(1300)).Subscribe(_ =>
            {
                _aktIndex = 30;
            });

            if (_aktIndex >= 36)
            {
                _aktIndex = 30;
            }
            finalAnimIndex = _aktIndex;
        }
        if (_atkType == 2)
        { // 技能攻击：根据技能ID获取动画索引
            if (_skillId > 0)
            {
                // 从技能表中获取动画索引
                Skillinfo skillInfo = LubanMGR.Instance.GetSkillinfo(_skillId);
                if (skillInfo != null)
                {
                    finalAnimIndex = skillInfo.Action;
                    Debug.Log($"技能攻击，从技能表读取动画索引: {finalAnimIndex}");
                }
                else
                {
                    Debug.LogError($"找不到技能配置: {_skillId}");
                }
            }
        }

        //攻击时面朝怪物
        if (_roleCtrl._targetRole != null)//目标对象不等于空
        {
            _roleCtrl.transform.LookAtTarget(_roleCtrl._targetRole.transform);
        }
        //  _animator.SetInteger(_roleCtrl._actionId, _aktIndex);
        // 使用 Unity 内置的 Animator.StringToHash 方法
        _animator.SetInteger(_roleCtrl._actionId, finalAnimIndex);
        // 【可选】增加日志，确认进入状态和参数值
        Debug.Log($"【验证】设置 Action = {_aktIndex}, 读取回来 = {_animator.GetInteger("Action")}");
        Debug.Log($"AttactState OnEnter: _aktIndex = {_aktIndex}, Animator Param 'Action' = {_animator.GetInteger("Action")}");
    }

    // ===== 新增：每帧更新 =====
    public override void OnUpdate()
    {
        _attackTimer += Time.deltaTime;

        // 动画播放完毕，自动退出
        if (_attackTimer >= _attackDuration)
        {
            _roleCtrl.ChangeState(RoleState.Idle);
        }
    }
    public override void OnExit()
    {
        if (_obs != null)
        {
            _obs.Dispose();
        }
    }

}
