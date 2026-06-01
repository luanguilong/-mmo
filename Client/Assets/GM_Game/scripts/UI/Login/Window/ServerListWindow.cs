using Google.Protobuf.Collections;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using YooAsset;
using static UnityEngine.Rendering.VirtualTexturing.Debugging;
//服务器列表窗口
public class ServerListWindow : WindowBase
{
    [SerializeField, Header("服务器名称")] private TMP_Text _texServerName;
    [SerializeField, Header("Item父对象")] private Transform _itemParentTrans;
    private RepeatedField<GameServer> _gameServers;


    public override void RefreshUI(object obj)
    {
        GetServerListRet ret = obj as GetServerListRet;
        if (ret != null && ret.GameServers != null && ret.GameServers.Count > 0)
        {//如果缓存数据和新获取的数据一样，那么就return;
            if (_gameServers != null && _gameServers.SequenceEqual(ret.GameServers))
            {
                return;
            }
            if (Global.Instance.LoginInfo != null)
            {
                SetServerName(Global.Instance.LoginInfo.GameServers.ServerName);
            }
            _gameServers = ret.GameServers;

            GenerateServerListItem();
        }
    }

    private void SetServerName(string serverName)
    {
        _texServerName.SetText(serverName);
    }

    //生成ServerList的Item
    private async void GenerateServerListItem()
    {
        AssetOperationHandle handle = Global.Instance.YooPackage.LoadAssetAsync("Assets/GM_Game/Prefabs/UI prefabs/ServerListitemwidget");
        await handle.Task;
        for (int i = 0; i < _gameServers.Count; i++)
        {
            GameObject go = handle.InstantiateSync();
            go.transform.parent = _itemParentTrans;
            go.transform.localPosition = Vector3.zero;
            go.transform.localScale = Vector3.one;

            GameServerItem item = go.GetComponent<GameServerItem>();
            if (item != null)
            {
                item.RefreshUI(_gameServers[i]);
                item.OnItemClickedCB = OnItemClicked;
            }
        }
    }

    private GameServer _gameServer;

    //服务器列表Item被点击
    private void OnItemClicked(GameServer server)
    {
        _gameServer = server;
        SetServerName(server.ServerName);
    }

    public void OnCloseBtnClicked()
    {
        UIRoot.Instance.LoginViewCtrl.ShowWindow(windowType.GameServerWindow);
    }

    public void OnConfirmBtnClicked()
    {
        UIRoot.Instance.LoginViewCtrl.ShowWindow(windowType.GameServerWindow, _gameServer);
    }

}
