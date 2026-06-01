using cfg;
using Google.Protobuf;
using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
/**
 * Title: 主角的控制器类
 * Description:
 */

public class MainRoleCtrl : RoleCtrlBase
{
    private PlayerInputCtrl _inputCtrl;
    private float _moveSpeed = 10;//移速
    private float _rotationSpeed = 1000;

    private GhostEffect _ghostEffect;

    [Header("f滑行")]
    public GameObject sliderEffectPrefab;
    private GameObject currentEffect;
    private Coroutine _sliderEffectCoroutine;

    // 重生点信息
    private Vector3 _spawnPosition;
    private Quaternion _spawnRotation;
    private bool _spawnInited = false;

    [Header("指定重生点")]
    public Transform SpawnPoint;
    protected override void OnAwake()
    {
        Global.Instance.MRCtrl = this;
        // 初始化摄像机跟随
        if (CameraMGR.Instance != null)
        {
            CameraMGR.Instance.InitCamera(this);
        }
        else
        {
            Debug.LogWarning("CameraMGR.Instance is null. Camera initialization will be delayed.");
            // 延迟一帧尝试初始化摄像机
            StartCoroutine(DelayedCameraInit());
        }

        _inputCtrl = GetComponent<PlayerInputCtrl>();
        _ghostEffect = GetComponent<GhostEffect>();

        UIRoot.Instance.RegistMainUIKeyEvent();
        _inputCtrl.ShiftKeyPressEvent += ShiftKeyIsPress;
        _inputCtrl.Jumping += Jumping;
        // _inputCtrl.SkillKeyEvent += SkillKey;
    }

    // 1. 在MainRoleCtrl中补充初始化时的重生点记录逻辑
    protected override void OnStart()
    {
        base.OnStart();

        // 记录初始位置和旋转作为默认重生点
        if (!_spawnInited)
        {
            _spawnPosition = transform.position;
            _spawnRotation = transform.rotation;
            _spawnInited = true;
        }

        // 延迟一帧初始化角色数据
        StartCoroutine(DelayedInitRoleData());
    }

    public void Revive()
    {
        // 回到重生点（优先使用场景里配置的 SpawnPoint）
        if (SpawnPoint != null)
        {
            transform.position = SpawnPoint.position;
            transform.rotation = SpawnPoint.rotation;
        }
        else if (_spawnInited)
        {
            transform.position = _spawnPosition;
            transform.rotation = _spawnRotation;
        }
        // 允许后续再次触发死亡流程
        _isDead = false;
        // 重置移动和状态
        _moveSpeed = 10;
        _verticalHeiht = 0;
        _verticalSpeed = 0;
        ChangeState(RoleState.Idle);
        // 如有需要可在这里重新开启控制组件
        //_inputCtrl.enabled = true;
        //_characterController.enabled = true;
    }

    private IEnumerator DelayedInitRoleData()
    {
        yield return null;

        if (Global.Instance == null)
        {
            Debug.LogError("Global.Instance is null!");
            yield break;
        }

        if (Global.Instance.MRinfo == null)
        {
            Debug.LogError("Global.Instance.MRinfo is null!");
            yield break;
        }

        if (Global.Instance.MRinfo.BaseInfo == null)
        {
            Debug.LogError("Global.Instance.MRinfo.BaseInfo is null!");
            yield break;
        }

        Debug.Log($"准备初始化主角色信息: RoleId={Global.Instance.MRinfo.BaseInfo.RoleId}, Name={Global.Instance.MRinfo.BaseInfo.Nickname}, Level={Global.Instance.MRinfo.BaseInfo.Level}");

        InitCtrl(RoleType.MainRole, Global.Instance.MRinfo.BaseInfo);

        // 验证初始化后角色信息是否有效
        if (roleBaseInfo == null)
        {
            Debug.LogError("InitCtrl后 roleBaseInfo 仍然为 null!");
        }
        else
        {
            Debug.Log($"初始化完成: RoleId={roleBaseInfo.RoleId}, CurrHp={roleBaseInfo.CurrHp}");
        }
    }


    // 外部调用释放技能
    public override bool UseSkill(Skillinfo skillinfo)
    {
        if (skillinfo == null || roleBaseInfo == null || roleBaseInfo.CurrHp <= 0)
        {
            Debug.Log($"UseSkill失败: skillinfo={skillinfo != null}, roleBaseInfo={roleBaseInfo != null}, HP={roleBaseInfo?.CurrHp}");
            return false;
        }

        // 获取攻击状态
        AttackState attackState = _fsm.GetRoleFSMState(RoleState.Attck) as AttackState;
        if (attackState == null)
        {
            Debug.Log("状态机中未找到AttackState");
            return false;
        }

        // 根据技能类型执行不同的逻辑
        switch (skillinfo.Type)
        {
            case 1: // 普通攻击
            case 2: // 技能
                return HandleAttackSkill(skillinfo);

            case 3: // 滑行技能
                return HandleSlideSkill(skillinfo);

            default:
                Debug.Log($"UseSkill: 未知技能类型={skillinfo.Type}, 技能={skillinfo.Name}");
                return false;
        }
        ////攻击状态机中处理攻击动画 todo
        //AttackState attactState = _fsm.GetRoleFSMState(RoleState.Attck) as AttackState;
        //attactState._atkType = 1;
        //ChangeState(RoleState.Attck);
        //return true;
    }

    /// <summary>
    /// 处理攻击类技能
    /// </summary>
    private bool HandleAttackSkill(Skillinfo skillinfo)
    {
        AttackState attackState = _fsm.GetRoleFSMState(RoleState.Attck) as AttackState;
        if (attackState == null)
        {
            Debug.Log("状态机中未找到AttackState");
            return false;
        }

        attackState._atkType = skillinfo.Type;

        if (skillinfo.Type == 2)
        {
            attackState._skillId = skillinfo.Id;
            Debug.Log($"释放特殊技能:{skillinfo.Name}, ID={skillinfo.Id}, Type={skillinfo.Type}");
        }
        else
        {
            attackState._skillId = 0;
            Debug.Log($"释放普通攻击: Type={skillinfo.Type}");
        }

        ChangeState(RoleState.Attck);
        return true;
    }

    /// <summary>
    /// 处理滑行技能
    /// </summary>
    private bool HandleSlideSkill(Skillinfo skillinfo)
    {
        Debug.Log($"释放滑行技能:{skillinfo.Name}, ID={skillinfo.Id}");

        // 切换到滑行状态
        ChangeState(RoleState.Slider);

        // 创建滑行特效
        if (sliderEffectPrefab != null && currentEffect == null && _sliderEffectCoroutine == null)
        {
            _sliderEffectCoroutine = StartCoroutine(CreateSliderEffectWithDelay(0.12f));
        }

        return true;
    }

    private IEnumerator DelayedCameraInit()
    {
        // 等待一帧确保CameraMGR已被实例化
        yield return null;

        if (CameraMGR.Instance != null)
        {
            CameraMGR.Instance.InitCamera(this);
        }
        else
        {
            Debug.LogError("CameraMGR.Instance is still null after waiting! Check if CameraMGR exists in scene.");
        }
    }

    // 由按键触发释放技能
    private void SkillKey(string key)
    {


        AttackState attactState = _fsm.GetRoleFSMState(RoleState.Attck) as AttackState;
        switch (key)
        {
            case "F":// 触发 slider 动画
                ChangeState(RoleState.Slider);
                if (sliderEffectPrefab != null && currentEffect == null && _sliderEffectCoroutine == null)
                {
                    _sliderEffectCoroutine = StartCoroutine(CreateSliderEffectWithDelay(0.12f));
                }
                break;
            case "Q":
                attactState._atkType = 1;
                ChangeState(RoleState.Attck);
                break;
            case "E":// 触发 skill01 动画
                attactState._atkType = 2;
                attactState._aktIndex = 36;
                ChangeState(RoleState.Attck);
                break;
            case "R":// 触发 skill02 动画
                attactState._atkType = 2;
                attactState._aktIndex = 37;
                ChangeState(RoleState.Attck);
                break;
            case "1":// 触发 skill03 动画
                attactState._atkType = 2;
                attactState._aktIndex = 38;
                ChangeState(RoleState.Attck);
                break;
            case "2":// 触发 skill04 动画
                attactState._atkType = 2;
                attactState._aktIndex = 39;
                ChangeState(RoleState.Attck);
                break;
        }
    }
    // 滑行状态开始后延迟0.1秒生成特效+调整位置
    private IEnumerator CreateSliderEffectWithDelay(float delayTime)
    {
        // 延迟0.1秒（100毫秒）
        yield return new WaitForSeconds(delayTime);

        // 如果仍在滑行状态且特效未生成，则创建
        if (_roleState == RoleState.Slider && currentEffect == null)
        {
            // 实例化滑行特效并作为角色的子物体
            currentEffect = Instantiate(sliderEffectPrefab, transform);
            // 调整特效位置和旋转，使其位于角色脚后跟附近
            currentEffect.transform.localPosition = new Vector3(0.51f, 0.72f, -0.64f);
            currentEffect.transform.localEulerAngles = new Vector3(0, -90, -80.7f);
            currentEffect.transform.localScale = new Vector3(1f, 1f, 1f);
        }

        // 重置协程引用
        _sliderEffectCoroutine = null;
    }
    //跳跃
    private void Jumping()
    {

        if (_roleState == RoleState.Idle || _roleState == RoleState.Run || _roleState == RoleState.FastRun)
        {
            //通过计时器延迟0.1秒后增加垂直高度，模拟起跳蓄力效果
            Observable.Timer(TimeSpan.FromMilliseconds(100)).Subscribe(_ =>
            {
                _verticalHeiht = transform.localPosition.y + 8f;
            });
            ChangeState(RoleState.Jump);
        }
    }

    //Shift键按下时切换为加速跑状态
    private void ShiftKeyIsPress(bool ispress)
    {
        if (ispress)
        {
            _moveSpeed = 15;
        }
        else
        {
            _moveSpeed = 10;
        }
    }



    protected override void OnUpdate()
    {
        if (_roleState == RoleState.Slider)
        {
            _ghostEffect.CreateGhostEffectObject(Color.black, 0.2f, 0.2f, 0.2f, 0.2f);
        }


        PlayerMovement();
    }
    //角色移动逻辑
    private void PlayerMovement()
    {
        if (_roleState == RoleState.Attck) { return; }
        //wasd
        if (_inputCtrl.Movement != Vector2.zero)//有输入时
        {
            //将二维输入转换为三维方向
            Vector3 target = new Vector3(_inputCtrl.Movement.x, 0, _inputCtrl.Movement.y);
            //根据移动速度和帧时间计算位移量
            target = target * Time.deltaTime * _moveSpeed;
            //根据速度切换状态到run或fastrun
            if (_roleState != RoleState.Jump && _roleState != RoleState.Slider)
            {
                if (_moveSpeed == 10)
                {
                    ChangeState(RoleState.Run);
                }
                else if (_moveSpeed == 15)
                {

                    ChangeState(RoleState.FastRun);
                }
            }

            //将方向转换到摄像机坐标系
            target = Camera.main.transform.TransformDirection(target);
            target.y = 0;

            //平滑旋转角色朝向移动方向
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(target),
              _rotationSpeed * Time.deltaTime);


            _characterController.Move(target);
        }
        else
        {
            if (_roleState == RoleState.Run || _roleState == RoleState.FastRun)
            {
                ChangeState(RoleState.Idle);
                _characterController.Move(Vector3.up * _verticalSpeed * Time.deltaTime);//new
            }
        }
    }
    private void OnDestroy()
    {
        if (currentEffect != null)
        {
            Destroy(currentEffect);
        }
        if (_sliderEffectCoroutine != null)
        {
            StopCoroutine(_sliderEffectCoroutine);
        }
    }
    private Vector3 _position;
    private void LateUpdate()
    {
        if (transform.localPosition != _position)
        {
            _position = transform.localPosition;

            // 安全检查
            if (roleBaseInfo == null)
            {
                Debug.LogError("roleBaseInfo is null! 无法发送移动请求");
                return;
            }

            if (roleBaseInfo.RoleId <= 0)
            {
                Debug.LogError($"角色ID无效: {roleBaseInfo.RoleId}，请检查角色初始化");
                return;
            }

            // Debug.Log($"同步角色位置: RoleId={roleBaseInfo.RoleId}, Pos=({_position.x}, {_position.y}, {_position.z})");
            //构建网络消息并发送到服务器
            RoleMoveReq req = new RoleMoveReq()
            {
                RoleId = roleBaseInfo.RoleId,
                PosX = _position.x,
                PosY = _position.y,
                PosZ = _position.z,
                RotateY = transform.localEulerAngles.y,
                //使用时间戳解决网络延迟问题
                ServerTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
            };
            NetSocketMgr.Client.SendData(NetDefine.CMD_RoleMoveCode, req.ToByteString());
        }
    }

}
