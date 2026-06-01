using cfg;
using DG.Tweening;
using Google.Protobuf.Collections;
using HighlightPlus;
using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
//所有角色控制的base基类
public class RoleCtrlBase : MonoBehaviour
{
    protected Animator _animator;
    protected CharacterController _characterController;
    //角色当前状态
    public RoleState _roleState;
    protected bool _isDead = false;

    public int _actionId = Animator.StringToHash("Action");
    //跟运动动画位移速度
    private float _rootMotionSpeed;
    //角色有限状态机
    protected RoleFSM _fsm;
    //当前角色选中的目标对象
    public RoleCtrlBase _targetRole;
    //当前角色的类型
    public RoleType _roleType;

    protected HighlightManager _highlightManager;
    //摄像机朝向的目标对象
    public Transform _lookAt;
    //角色基础信息
    protected RoleBaseInfo roleBaseInfo;

    public RoleBaseInfo BaseInfo
    {
        get => roleBaseInfo;
    }

    private void Awake()
    {
        // === 新增：防重复实例化检查 ===
        RoleCtrlBase[] allRoles = UnityEngine.Object.FindObjectsOfType<RoleCtrlBase>();
        foreach (RoleCtrlBase existingRole in allRoles)
        {
            // 如果找到同名、同类型的其他实例，销毁当前实例
            if (existingRole != this && existingRole.name == gameObject.name && existingRole._roleType == _roleType)
            {
                Debug.LogWarning($"[RoleCtrlBase] 检测到重复角色实例: {gameObject.name}，销毁当前实例");
                Destroy(gameObject);
                return; // 立即返回，不再执行后续初始化
            }
        }
        _animator = GetComponent<Animator>();
        _characterController = GetComponent<CharacterController>();
        _highlightManager = GetComponent<HighlightManager>();

        _fsm = new RoleFSM(this, _animator);
        OnAwake();
    }

    private void Start()
    {
        OnStart();
        // 确保 FSM 已初始化
        if (_fsm == null)
        {
            Debug.LogError("[RoleCtrlBase] FSM 未初始化！");
            return;
        }

        Debug.Log($"[RoleCtrlBase] FSM 状态字典包含 Attck: {_fsm.GetRoleFSMState(RoleState.Attck) != null}");
    }



    internal virtual void InitCtrl(RoleType roleType, RoleBaseInfo baseInfo)
    {
        //todo
        _roleType = roleType;
        roleBaseInfo = baseInfo;
    }

    private void OnAnimatorMove()
    {
        if (_roleType == RoleType.Monster)
        {
            return;
        }

        if (_roleState == RoleState.Slider)//增加slider进 根运动运动量
        {
            _rootMotionSpeed = 5;
        }
        else if (_roleState == RoleState.Attck)
        {
            AttackState attactState = _fsm.GetRoleFSMState(RoleState.Attck) as AttackState;
            if (attactState._aktIndex == 37)
            {
                _rootMotionSpeed = 3;
            }
            if (attactState._aktIndex == 38)
            {
                _rootMotionSpeed = 1;
            }
        }
        else
        {
            _rootMotionSpeed = 1;
        }
        if (_animator.deltaPosition != Vector3.zero)
        {
            //// 只提取X/Z轴，强制Y=0，再放大3倍
            Vector3 animMove = new Vector3(_animator.deltaPosition.x, 0, _animator.deltaPosition.z) * _rootMotionSpeed;
            _characterController.Move(animMove);
            // _characterController.Move(_animator.deltaPosition * _rootMotionSpeed);
        }
    }

    private void Update()
    {//检测是否在地面
        IsGorund();

        // ===== 新增：更新状态机 =====
        // _fsm?.Update();

        OnUpdate();
    }

    public void ChangeState(RoleState state)
    {
        _fsm.ChangeState(state);
        _roleState = state;

    }

    public void HitFX(Transform target)
    {
        if (_highlightManager != null)
        {
            _highlightManager.HitFX(target);
        }
    }

    protected float _verticalSpeed;//上升正数，下降负数，重力速度
    protected float _verticalHeiht;//需要达到的高度

    //检测是否在地面
    private void IsGorund()
    {
        if (_roleType == RoleType.OtherRole) { return; }

        //需要到达高度，大于角色当前高度，角色需要上升
        if (_verticalHeiht > transform.localPosition.y && CheckShereGround())
        {
            _verticalSpeed = 20;
        }
        else if (_verticalHeiht < transform.localPosition.y && _verticalHeiht != -100)//落地后才会在重新赋值
        {
            _verticalHeiht = -100;
            _verticalSpeed = -20;
        }
        else
        {

        }

        //
        _verticalSpeed -= MathF.Abs(_verticalSpeed) * Time.deltaTime * 1.5f;//速度阻尼

        if (_verticalSpeed < -50)
        {
            //Debug.Log("_verticalSpeed::" + _verticalSpeed);
        }

        // 在地面时：若仍在起跳（目标高度高于当前），不要清掉 _verticalHeiht，否则跳不起来
        if (CheckShereGround())
        {
            bool isJumpingUp = _verticalHeiht > transform.localPosition.y + 0.05f;
            if (isJumpingUp && _verticalSpeed > 0f)
            {
                _characterController.Move(transform.up * Time.deltaTime * _verticalSpeed);
            }
            else
            {
                _verticalSpeed = -100;
                _verticalHeiht = transform.localPosition.y;
            }
        }
        else
        {
            _characterController.Move(transform.up * Time.deltaTime * _verticalSpeed);
        }
    }
    //检测是否在地面
    public bool CheckShereGround()
    {//检测当前位置周五半径范围内所有的碰撞提，有则返回true
        Vector3 pos = transform.position + new Vector3(0, 0.1f, 0);
        return Physics.CheckSphere(pos, 0.2f, 1 << LayerMask.NameToLayer("Geometry"));
    }

    public virtual bool UseSkill(Skillinfo skillinfo) { return false; }


    protected virtual void OnAwake() { }
    protected virtual void OnStart() { }

    protected virtual void OnUpdate() { }

    internal void RoleMove(Vector3 pos, Vector3 rotate, long serverTime)
    {
        //transform.localPosition = pos;
        //transform.localEulerAngles = rotate;

        transform.DOLocalMove(pos, 0.1f);
        transform.DOLocalRotate(rotate, 0.1f);

        if (_roleType == RoleType.Monster && _roleState != RoleState.Run)
        {
            ChangeState(RoleState.Run);
        }

        // long delayTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - serverTime;//计算延迟时间
        // Debug.Log("同步其他玩家移动延迟时间" + delayTime);
    }

    internal void ToWalk(Vector3 pos, Vector3 rotate, int walkDir)
    {
        transform.DOLocalMove(pos, 0.1f);
        transform.DOLocalRotate(rotate, 0.1f);

        WalkState walkState = _fsm.GetRoleFSMState(RoleState.Walk) as WalkState;
        if (walkState != null)
        {
            walkState._walkDir = walkDir;
        }

        ChangeState(RoleState.Walk);

    }

    internal void ToAttack(RoleCtrlBase targeRole, int action)
    {
        _targetRole = targeRole;

        //获取攻击状态
        AttackState attackState = _fsm.GetRoleFSMState(RoleState.Attck) as AttackState;
        // 新增：详细调试
        Debug.Log($"[ToAttack] 查找 RoleState.Attck 结果: {attackState != null}");
        Debug.Log($"[ToAttack] _fsm 状态字典包含 Attck: {_fsm.GetRoleFSMState(RoleState.Attck) != null}");

        if (attackState != null)
        {
            attackState._aktIndex = action;
            Debug.Log($"接受到{action}   3231312321");
        }
        Debug.Log($"接受到{action}");
        ChangeState(RoleState.Attck);
    }
    //被攻击
    internal void BeAttack(RoleCtrlBase monterCtrl, RepeatedField<BeAtkHurtRet> beAtkHurtLst, bool isMainRole, int hurtIterval)
    {
        Observable.Timer(TimeSpan.FromMilliseconds(500)).Subscribe(_ =>
       {//理应配表，被每个攻击多久后出现hit动画
           ChangeState(RoleState.Hit);
           //被攻击特效
       });

        //被攻击特效

        //更新ui
        int _delayTimer = 0;
        int hurtIndex = 0;
        IDisposable dis = null;
        dis = Observable.Timer(TimeSpan.FromMilliseconds(_delayTimer)).Subscribe(_ =>
         {
             if (isMainRole)
             {
                 Debug.Log($"角色{monterCtrl.BaseInfo.Nickname}  攻击主角，造成{roleBaseInfo.CurrHp - beAtkHurtLst[hurtIndex].BeAtkCurrHp}伤害");
                 roleBaseInfo.CurrHp = beAtkHurtLst[hurtIndex].BeAtkCurrHp;//更新主角血量
                                                                           //更新主角属性已经信息ui
                 UIRoot.Instance.MainViewCtrl.UPdateRoleInfo();

                 // === 新增：死亡检测 ===
                 if (roleBaseInfo.CurrHp <= 0)
                 {
                     // 禁止主角移动 / 技能（最简单：直接禁用输入组件）
                     var mainCtrl = Global.Instance.MRCtrl as MainRoleCtrl;
                     if (mainCtrl != null)
                     {
                         mainCtrl.enabled = false; // 或者在 MainRoleCtrl 里做一个 CanControl 标志
                     }
                     // 弹出死亡窗口
                     UIRoot.Instance.MainViewCtrl.ShowMainWindow(windowType.DeadWindow);
                 }
                 //添加受伤HUDtext
             }

             //更新HeadBar UI
             hurtIndex++;
             _delayTimer = hurtIterval;
             if (hurtIndex == beAtkHurtLst.Count)
             {
                 dis.Dispose();
             }
         });
    }

    //internal void ChangeState(int state)
    //{
    //    throw new NotImplementedException();
    //}
}