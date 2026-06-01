using System;
using System.Collections;
using System.Collections.Generic;

using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

public class GameServerItem : MonoBehaviour
{
    [SerializeField] private Image _imgRunState;
    [SerializeField] private TMP_Text _texServerName;

    private GameServer _gameServer;
    //点击次数
    private int _clickCount;

    public Action<GameServer> OnItemClickedCB;
    internal void RefreshUI(GameServer gameServer)
    {
        _gameServer = gameServer;
        Color color = Color.white;
        if (gameServer.RunState == 1)
        {
            color = Color.red;
        }
        else if (gameServer.RunState == 2)
        {
            color = Color.yellow;
        }
        else if (gameServer.RunState == 3)
        {
            color = Color.green;
        }
        _imgRunState.color = color;

        string str = "";
        if (gameServer.IsNew == 1)
        {
            str = "(新服)";
        }

        _texServerName.SetText(gameServer.ServerName + str);
    }

    public void OnItemClicked()
    {
        _clickCount++;
        ResetCount();

        if (_clickCount >= 2)//双击
        {
            UIRoot.Instance.LoginViewCtrl.ShowWindow(windowType.GameServerWindow, _gameServer);
        }

        OnItemClickedCB?.Invoke(_gameServer);
    }

    private void ResetCount()
    {
        Observable.Timer(TimeSpan.FromSeconds(3000)).Subscribe(_ =>
        {
            _clickCount = 0;
        });
    }
}
