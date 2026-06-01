using UnityEngine;
using UnityEngine.UI;
public class DeadWindow : WindowBase
{
    [SerializeField] private Button _btnRevive;
    private void Awake()
    {
        if (_btnRevive != null)
        {
            _btnRevive.onClick.AddListener(OnReviveClick);
        }

    }
    private void OnReviveClick()
    {

        var mainCtrl = Global.Instance.MRCtrl as MainRoleCtrl;
        if (mainCtrl == null) return;

        var baseInfo = mainCtrl.BaseInfo;
        if (baseInfo != null)
        {
            baseInfo.CurrHp = baseInfo.MaxHp;
        }
        if (Global.Instance.MRinfo != null && Global.Instance.MRinfo.BaseInfo != null)
        {
            Global.Instance.MRinfo.BaseInfo.CurrHp = Global.Instance.MRinfo.BaseInfo.MaxHp;
        }

        if (Global.Instance != null)
            Global.Instance.IsAwaitingRevive = false;


        mainCtrl.Revive();


        var mainViewCtrl = UIRoot.Instance?.MainViewCtrl;
        if (mainViewCtrl != null)
        {
            mainViewCtrl.UPdateRoleInfo();
        }


        mainCtrl.enabled = true;


        CloseWindow();
    }
}