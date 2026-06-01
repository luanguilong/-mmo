using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public Transform playerSpawnPoint;   // 在 Inspector 里拖入 PlayerSpawnPoint
    public GameObject player;            // 在 Inspector 里拖入你的主角对象
    public GameObject reviveUI;          // 在 Inspector 里拖入复活UI面板
    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }
    // 主角死亡时调用
    public void OnPlayerDead()
    {
        // 暂停角色控制、播放死亡动画等（你可以在 Player 脚本里处理）
        ShowReviveUI();
    }
    public void ShowReviveUI()
    {
        if (reviveUI != null)
            reviveUI.SetActive(true);

        // 如果需要也可以暂停游戏时间
        // Time.timeScale = 0f;
    }
    //    public void RevivePlayer()
    //    {
    //        if (reviveUI != null)
    //            reviveUI.SetActive(false);
    //        // Time.timeScale = 1f; // 如果你有暂停游戏的话
    //        // 把主角传送回初始出生点
    //        if (player != null && playerSpawnPoint != null)
    //        {
    //            player.transform.position = playerSpawnPoint.position;
    //            player.transform.rotation = playerSpawnPoint.rotation;
    //        }
    //        // 恢复主角状态（血量、动画、控制）
    //        PlayerHealth health = player.GetComponent<PlayerHealth>();
    //        if (health != null)
    //        {
    //            health.Revive();
    //        }
    //    }
}
