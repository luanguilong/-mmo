using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputCtrl : MonoBehaviour
{
    public static PlayerInputCtrl Instance;

    private PlayerInput _input;
    //shift相关
    public Action<bool> ShiftKeyPressEvent;
    //跳跃
    public Action Jumping;
    //技能相关按键事件
    public Action<string> SkillKeyEvent;
    //主城UI相关按键事件
    public Action<string> MainUIKeyEvent;

    public Vector2 Movement
    {
        get => _input.Player.Movement.ReadValue<Vector2>();
    }
    private void Awake()
    {
        Instance = this;
        _input = new PlayerInput();

        RegistInputEvent();
    }
    //注册输入事件
    private void RegistInputEvent()
    {
        //shift按下时
        _input.Player.shift.started += (InputAction.CallbackContext ctx) =>
        {
            ShiftKeyPressEvent?.Invoke(true);
        };
        //shift松开时
        _input.Player.shift.canceled += ctx =>
        {
            ShiftKeyPressEvent?.Invoke(false);
        };
        _input.Player.Jump.started += ctx =>
        {
            Jumping?.Invoke();
        };
        //当键盘某一个键按下时候触发
        Keyboard.current.onTextInput += c =>
        {
            if (!_input.asset.enabled)//聊天时禁用键盘事件
            {
                return;
            }
            string key = c.ToString().ToUpper();//字符串后转换大小写
            switch (key)
            {
                case "Q":
                case "E":
                case "R":
                case "F":
                case "1":
                case "2":
                case "3":
                case "4":
                case "5":
                    SkillKeyEvent?.Invoke(key);
                    break;
                case "L":
                case "B":
                case "C":
                    MainUIKeyEvent?.Invoke(key);
                    break;
            }

        };
    }

    public void OnEnable()
    {
        _input.asset.Enable();
    }

    public void OnDisable()
    {
        _input.asset.Disable();
    }
}
