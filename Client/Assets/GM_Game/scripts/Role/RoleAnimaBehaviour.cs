using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;

public class RoleAnimaBehaviour : MonoBehaviour
{
    private RoleCtrlBase _roleCtrl;
    [SerializeField] private Transform _effectPos;

    private void Awake()
    {
        _roleCtrl = GetComponent<RoleCtrlBase>();
    }

    private void AnimaEnd()
    {
        _roleCtrl.ChangeState(RoleState.Idle);
    }

    private void DoAttackConfig(AtkConfigEntity entity)
    {
        if (entity._effect != null && entity._effect._fx)
        {
            //实例化特效
            ParticleSystem fx = Instantiate(entity._effect._fx);
            if (fx != null)
            {
                if (!string.IsNullOrEmpty(entity._effect._parentName))
                {//设置父组件
                    Transform parent = _roleCtrl.transform.Find(entity._effect._parentName);
                    fx.transform.SetParent(parent);
                }
                fx.transform.localPosition = entity._effect._pos;
                fx.transform.localEulerAngles = entity._effect._eulerAngle;
                //fx.transform.localScale = Vector3.one;
            }
        }
        //震屏信息
        if (entity._shakeScreenInfo._duration > 0)
        {
            Observable.Timer(TimeSpan.FromMilliseconds(entity._shakeScreenInfo._delay)).Subscribe(_ =>
            {
                //震屏
                CameraMGR.Instance.ImpulseScreen(entity._shakeScreenInfo._duration, entity._shakeScreenInfo._force);
            });
        }
    }



    private void PlayEffect(AnimationEvent animEvent)
    {
        RoleATKConfig config = animEvent.objectReferenceParameter as RoleATKConfig;
        int index = animEvent.intParameter;
        if (config != null)
        {
            AtkConfigEntity entity = config.atkConfigEntities[index];
            if (!string.IsNullOrEmpty(animEvent.stringParameter))
            {
                switch (animEvent.stringParameter)
                {
                    case "Skill03_2":
                        entity._effect._pos = _roleCtrl.transform.localPosition + _roleCtrl.transform.forward * 6;
                        entity._effect._eulerAngle = new Vector3(-90, _roleCtrl.transform.localEulerAngles.y, _roleCtrl.transform.localEulerAngles.z);
                        break;
                    case "Skill04_2":
                        entity._effect._pos = _roleCtrl.transform.localPosition + _roleCtrl.transform.forward * 10;
                        break;
                }

            }
            DoAttackConfig(entity);
        }
        if (_roleCtrl._targetRole != null)
        {
            _roleCtrl._targetRole.ChangeState(RoleState.Hit);
            _roleCtrl.HitFX(_roleCtrl._targetRole.transform);
        }

    }


}
