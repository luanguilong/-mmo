using Google.Protobuf.WellKnownTypes;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using YooAsset;
using static TMPro.TMP_Dropdown;

public class ChatWindow : WindowBase
{
    [SerializeField, Header("消息展示框")] private Transform _content;
    [SerializeField, Header("发送信息频道")] private TMP_Dropdown _dropdown;
    [SerializeField, Header("发送信息内容")] private TMP_InputField _iptChat;

    private void Start()
    {
        _iptChat.onSelect.AddListener((string value) =>
        {
            //当消息输入框获取焦点时候，禁用输入事件
            PlayerInputCtrl.Instance.OnDisable();
        });
        _iptChat.onDeselect.AddListener((string value) =>
        {
            //失去焦点时启用输入事件
            PlayerInputCtrl.Instance.OnEnable();
        });
    }

    public void OnSendBtnClicked()
    {
        //获取消息内容，并判断是否为空
        if (string.IsNullOrEmpty(_iptChat.text))
        {
            TipsMgr.Instance.ShowSystemTips("请输入聊天内容");
            return;
        }

        //获取聊天频道
        OptionData optionData = _dropdown.options[_dropdown.value];
        if (optionData == null)
        {
            return;
        }

        //发送数据到服务端验证


        //模拟发送成功消息
        Global.Instance.YooPackage.LoadAssetAsync($"{ConstDefine.PrefabPath}UI prefabs/ChatItemWidget")
            .Completed += (AssetOperationHandle handle) =>
            {
                GameObject go = handle.InstantiateSync();
                if (go == null) { return; }

                go.SetParent(_content);

                ChatItemWidget widget = go.GetComponent<ChatItemWidget>();
                if (widget != null)
                {
                    widget.RefreshUI(optionData.text, "昵称：", _iptChat.text);
                }

                _iptChat.text = "";

            };

    }
}
