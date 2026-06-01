using System;
using System.Collections;
using System.Collections.Generic;

using TMPro;
using UnityEngine;
using UnityEngine.UI;
//选择角色window
public class SelectRoleWindow : WindowBase
{
    [SerializeField, Header("头像图片")] private Image _imgHead;
    [SerializeField, Header("昵称")] private TMP_Text _texNickname;
    [SerializeField, Header("职业")] private TMP_Text _texJOB;
    [SerializeField, Header("等级")] private TMP_Text _texLevel;

    public Action<int> StartGameBtnClicked;

    private int _roleId;

    public override void RefreshUI(object obj)
    {
        CreateRoleRet createRole = obj as CreateRoleRet;
        if (createRole != null)
        {
            _roleId = createRole.RoleId;
            _texNickname.SetText(createRole.Nickname);
            string jobStr = "";
            if (createRole.JobId == 1)
            {
                jobStr = "被遗忘者";
            }//==2时候为其他

            _texJOB.SetText($"职业:{jobStr}");
            _texLevel.SetText($"Lv.{createRole.Level}");
        }
    }

    //开始游戏按钮点击事件
    public void OnstartGameBtnClicked()
    {
        StartGameBtnClicked?.Invoke(_roleId);
    }
}
