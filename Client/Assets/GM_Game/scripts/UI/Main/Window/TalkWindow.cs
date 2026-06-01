using cfg;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TalkWindow : WindowBase
{
    private NpcInfo _npcInfo;
    public override void RefreshUI(object obj)
    {
        _npcInfo = obj as NpcInfo;
    }
    public void OnShoppingBtnClicked()
    {
        //œ‘ æπ∫¬Ú…Ã∆∑window
        UIRoot.Instance.MainViewCtrl.ShowMainWindow(windowType.ShopWindow, _npcInfo);
        CloseWindow();
    }
}
