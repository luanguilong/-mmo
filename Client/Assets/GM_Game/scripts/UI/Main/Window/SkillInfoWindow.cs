using cfg;
using Google.Protobuf;
using Google.Protobuf.Collections;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using YooAsset;

public class SkillInfoWindow : WindowBase
{
    [SerializeField, Header("技能信息列表父组件")] private Transform _content;

    [SerializeField, Header("职业")] private TMP_Text _texJob;
    [SerializeField, Header("技能升级点")] private TMP_Text _texPoint;

    // 存储技能项
    private Dictionary<int, SkillItemWidget> _skillWidgets = new Dictionary<int, SkillItemWidget>();


    //模拟生成技能Item
    private void Start()
    {


    }


    public override void RefreshUI(object obj)
    {
        MainRoleInfo mainRoleInfo = Global.Instance.MRinfo;
        if (mainRoleInfo != null)
        {
            string jobStr = mainRoleInfo.BaseInfo.JobId == 1 ? "被遗忘者" : "";
            _texJob.SetText(jobStr);
            _texPoint.SetText($"{mainRoleInfo.SkillUpPoint}");
        }

        // 根据服务端返回角色缩小的技能信息来更新ui
        RepeatedField<RoleSkillInfo> roleSkillInfoLst = obj as RepeatedField<RoleSkillInfo>;
        if (roleSkillInfoLst != null)
        {
            // 清理旧的技能项
            ClearSkillItems();

            Global.Instance.YooPackage.LoadAssetAsync($"{ConstDefine.PrefabPath}UI prefabs/SkillItemWidget")
           .Completed += (AssetOperationHandle handle) =>
           {
               for (int i = 0; i < roleSkillInfoLst.Count; i++)
               {
                   GameObject go = handle.InstantiateSync();
                   if (go == null) { return; }

                   go.transform.SetParent(_content, false);
                   SkillItemWidget widget = go.GetComponent<SkillItemWidget>();
                   if (widget != null)
                   {
                       widget.RefreshUI(roleSkillInfoLst[i]);
                       _skillWidgets[roleSkillInfoLst[i].SkillId] = widget;
                   }
               }

               Debug.Log($"创建了 {roleSkillInfoLst.Count} 个技能项");

               // 注册网络消息监听
               RegisterNetworkListeners();
           };
        }
    }

    /// <summary>
    /// 注册网络消息监听
    /// </summary>
    private void RegisterNetworkListeners()
    {
        Debug.Log("注册技能升级响应监听");

        if (SocketDispathcer.Instance != null)
        {
            // 先移除已有的监听，防止重复
            SocketDispathcer.Instance.RemoveEventHandler(NetDefine.CMD_UpgradeSkillRetCode);

            // 添加新的监听
            SocketDispathcer.Instance.AddEventHandler(NetDefine.CMD_UpgradeSkillRetCode, OnUpgradeSkillRet);

            Debug.Log($"已注册技能升级响应监听，协议码={NetDefine.CMD_UpgradeSkillRetCode}");
        }
        else
        {
            Debug.LogError("SocketDispathcer.Instance 为空");
        }
    }

    /// <summary>
    /// 注销网络消息监听
    /// </summary>
    private void UnregisterNetworkListeners()
    {
        Debug.Log("注销技能升级响应监听");

        if (SocketDispathcer.Instance != null)
        {
            SocketDispathcer.Instance.RemoveEventHandler(NetDefine.CMD_UpgradeSkillRetCode);
        }
    }

    /// <summary>
    /// 清理技能项
    /// </summary>
    private void ClearSkillItems()
    {
        foreach (var widget in _skillWidgets.Values)
        {
            if (widget != null && widget.gameObject != null)
            {
                Destroy(widget.gameObject);
            }
        }
        _skillWidgets.Clear();
    }
    /// <summary>
    /// 技能升级响应处理
    /// </summary>
    private void OnUpgradeSkillRet(ByteString data)
    {
        Debug.Log("SkillInfoWindow: 收到技能升级响应");

        try
        {
            UpgradeSkillRet ret = UpgradeSkillRet.Parser.ParseFrom(data);
            if (ret == null)
            {
                Debug.LogError("解析技能升级响应失败");
                return;
            }

            Debug.Log($"技能升级响应: 角色={ret.RoleId}, 技能={ret.SkillId}, 新等级={ret.NewLevel}, 剩余技能点={ret.SkillUpPoint}");

            // 检查是否是当前角色
            if (Global.Instance.MRinfo?.BaseInfo?.RoleId != ret.RoleId)
            {
                Debug.Log($"不是当前角色的响应，忽略");
                return;
            }

            if (ret.CmdCode == CmdCode.Succe)
            {
                // 1. 更新全局数据
                UpdateGlobalData(ret);

                // 2. 更新UI
                UpdateUI(ret);

                // 3. 通知快捷栏技能槽
                NotifySkillSlotWidgets(ret.SkillId, ret.NewLevel);

                // 4. 显示提示
                ShowSuccessMessage(ret);
            }
            else
            {
                ShowErrorMessage(ret.CmdCode);
            }
        }
        catch (Exception ex)
        {
            Debug.LogError($"处理技能升级响应异常: {ex.Message}");
        }
    }


    /// <summary>
    /// 更新全局数据
    /// </summary>
    private void UpdateGlobalData(UpgradeSkillRet ret)
    {
        // 更新技能点
        if (Global.Instance.MRinfo != null)
        {
            Global.Instance.MRinfo.SkillUpPoint = ret.SkillUpPoint;
        }

        // 更新技能等级
        if (Global.Instance.AllSkills.ContainsKey(ret.SkillId))
        {
            Global.Instance.AllSkills[ret.SkillId].Level = ret.NewLevel;
        }
        else
        {
            Global.Instance.AllSkills[ret.SkillId] = new RoleSkillInfo
            {
                SkillId = ret.SkillId,
                Level = ret.NewLevel
            };
        }
    }

    /// <summary>
    /// 更新UI
    /// </summary>
    private void UpdateUI(UpgradeSkillRet ret)
    {
        // 更新技能点显示
        if (_texPoint != null)
        {
            _texPoint.SetText($"{ret.SkillUpPoint}");
        }

        // 更新对应的技能项
        UpdateSkillItem(ret.SkillId, ret.NewLevel);
    }

    /// <summary>
    /// 更新技能项
    /// </summary>
    private void UpdateSkillItem(int skillId, int newLevel)
    {
        Debug.Log($"更新技能项: 技能{skillId} -> 等级{newLevel}");

        // 更新对应的技能项
        if (_skillWidgets.TryGetValue(skillId, out var widget))
        {
            if (widget != null)
            {
                // 创建更新后的技能信息
                RoleSkillInfo updatedSkill = new RoleSkillInfo
                {
                    SkillId = skillId,
                    Level = newLevel
                };

                // 刷新UI
                widget.RefreshUI(updatedSkill);

                Debug.Log($"更新技能项显示: 技能{skillId} -> 等级{newLevel}");
            }
        }
        else
        {
            Debug.LogWarning($"未找到技能项: {skillId}，尝试遍历查找");

            // 遍历查找
            foreach (Transform child in _content)
            {
                SkillItemWidget tempWidget = child.GetComponent<SkillItemWidget>();
                if (tempWidget != null && tempWidget.GetSkillId() == skillId)
                {
                    RoleSkillInfo updatedSkill = new RoleSkillInfo
                    {
                        SkillId = skillId,
                        Level = newLevel
                    };
                    tempWidget.RefreshUI(updatedSkill);

                    _skillWidgets[skillId] = tempWidget;
                    Debug.Log($"找到并更新技能项: 技能{skillId}");
                    return;
                }
            }

            Debug.LogError($"完全找不到技能项: {skillId}，可能需要重新打开技能窗口");
        }
    }


    ///// <summary>
    ///// 更新UI
    ///// </summary>
    //private void UpdateUI(UpgradeSkillRet ret)
    //{
    //    // 更新技能点显示
    //    if (_texPoint != null)
    //    {
    //        _texPoint.SetText($"{ret.SkillUpPoint}");
    //    }

    //    // 更新对应的技能项
    //    if (_skillWidgets.TryGetValue(ret.SkillId, out var widget))
    //    {
    //        if (widget != null)
    //        {
    //            RoleSkillInfo updatedSkill = new RoleSkillInfo
    //            {
    //                SkillId = ret.SkillId,
    //                Level = ret.NewLevel
    //            };
    //            widget.RefreshUI(updatedSkill);

    //            Debug.Log($"更新技能项显示: 技能{ret.SkillId} -> 等级{ret.NewLevel}");
    //        }
    //    }
    //    else
    //    {
    //        Debug.LogWarning($"未找到技能项: {ret.SkillId}，尝试遍历查找");

    //        // 遍历查找
    //        foreach (Transform child in _content)
    //        {
    //            SkillItemWidget tempWidget = child.GetComponent<SkillItemWidget>();
    //            if (tempWidget != null && tempWidget.GetSkillId() == ret.SkillId)
    //            {
    //                RoleSkillInfo updatedSkill = new RoleSkillInfo
    //                {
    //                    SkillId = ret.SkillId,
    //                    Level = ret.NewLevel
    //                };
    //                tempWidget.RefreshUI(updatedSkill);

    //                _skillWidgets[ret.SkillId] = tempWidget;
    //                Debug.Log($"找到并更新技能项: 技能{ret.SkillId}");
    //                return;
    //            }
    //        }

    //        Debug.LogError($"完全找不到技能项: {ret.SkillId}，可能需要重新打开技能窗口");
    //    }
    //}

    /// <summary>
    /// 通知快捷栏技能槽
    /// </summary>
    private void NotifySkillSlotWidgets(int skillId, int newLevel)
    {
        Debug.Log($"通知快捷栏技能槽: 技能{skillId} -> 等级{newLevel}");

        // 查找场景中所有的SkillSlotWidget
        SkillSlotWidget[] skillSlots = FindObjectsOfType<SkillSlotWidget>(true); // true表示包含未激活的

        int notifiedCount = 0;
        foreach (var slot in skillSlots)
        {
            if (slot.GetSkillId() == skillId)
            {
                // 调用升级通知方法
                slot.OnSkillUpgraded(newLevel);
                notifiedCount++;
            }
        }

        Debug.Log($"已通知 {notifiedCount} 个快捷栏技能槽");
    }

    /// <summary>
    /// 显示成功消息
    /// </summary>
    private void ShowSuccessMessage(UpgradeSkillRet ret)
    {
        if (TipsMgr.Instance != null)
        {
            // 获取技能名称
            Skillinfo skillInfo = LubanMGR.Instance.GetSkillinfo(ret.SkillId);
            string skillName = skillInfo != null ? skillInfo.Name : $"技能{ret.SkillId}";

            TipsMgr.Instance.ShowSystemTips($"{skillName}升级成功！当前等级: {ret.NewLevel}");
        }
    }

    /// <summary>
    /// 显示错误消息
    /// </summary>
    private void ShowErrorMessage(CmdCode cmdCode)
    {
        string errorMsg = GetErrorMessage(cmdCode);

        Debug.LogWarning($"技能升级失败: {errorMsg}");

        if (TipsMgr.Instance != null)
        {
            TipsMgr.Instance.ShowSystemTips(errorMsg);
        }
    }

    /// <summary>
    /// 获取错误信息
    /// </summary>
    private string GetErrorMessage(CmdCode cmdCode)
    {
        switch (cmdCode)
        {
            case CmdCode.SkillMaxLevel: return "技能已达最大等级";
            case CmdCode.LevelNotEnough: return "玩家等级不足";
            case CmdCode.PreSkillRequired: return "前置技能未学习";
            case CmdCode.SkillPointNotEnough: return "技能点不足";
            case CmdCode.MoneyDeficit: return "技能点不足";
            case CmdCode.RoleNoExist: return "角色不存在";
            case CmdCode.ReqParamError: return "技能不存在";
            case CmdCode.ServerError: return "服务器错误";
            default: return $"技能升级失败，错误码: {cmdCode}";
        }
    }

    /// <summary>
    /// 窗口关闭时的清理
    /// </summary>
    public override void CloseWindow()
    {
        base.CloseWindow();

        // 注销网络消息监听
        UnregisterNetworkListeners();

        // 清理技能项
        ClearSkillItems();
    }


    //public override void RefreshUI(object obj)
    //{
    //    MainRoleInfo mainRoleInfo = Global.Instance.MRinfo;
    //    if (mainRoleInfo != null)
    //    {
    //        string jobStr = "";
    //        if (mainRoleInfo.BaseInfo.JobId == 1)
    //        {
    //            jobStr = "被遗忘者";
    //        }

    //        _texJob.SetText(jobStr);
    //        _texPoint.SetText($"{mainRoleInfo.SkillUpPoint}");
    //    }

    //    //根据服务端返回角色缩小的技能信息来更新ui
    //    RepeatedField<RoleSkillInfo> roleSkillInfoLst = obj as RepeatedField<RoleSkillInfo>;
    //    if (roleSkillInfoLst != null)
    //    {

    //        Global.Instance.YooPackage.LoadAssetAsync($"{ConstDefine.PrefabPath}UI prefabs/SkillItemWidget")
    //       .Completed += (AssetOperationHandle handle) =>
    //       {
    //           for (int i = 0; i < roleSkillInfoLst.Count; i++)
    //           {
    //               GameObject go = handle.InstantiateSync();
    //               if (go == null) { return; }

    //               go.SetParent(_content);
    //               SkillItemWidget widget = go.GetComponent<SkillItemWidget>();
    //               if (widget != null)
    //               {

    //                   widget.RefreshUI(roleSkillInfoLst[i]);
    //               }
    //           }
    //       };
    //    }
    //}
}
