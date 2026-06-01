//窗口类型定义
public enum windowType
{
    LoginWindow,//登录
    RegistWindow,//注册窗口
    GameServerWindow,//服务器窗口
    ServerListWindow,//服务器列表窗口
    CreateRoleWindow,//创建角色
    SelectRoleWindow,//选择角色窗口
    RoleCurrtInfowWinodw,//角色当前信息Window
    SkillInfoWinodow,//技能信息window
    KnapsackWindow,//背包window
    TalkWindow,//交谈相关window
    ShopWindow,//商品window
    RoleAttributeWindow,//商品window
    DeadWindow,   //角色死亡窗口
}
//角色状态
public enum RoleState
{
    Idle,
    Walk,
    Run,
    FastRun,
    Jump,
    Slider,
    Attck,
    Hit,
}

//角色类型
public enum RoleType
{
    MainRole,
    Monster,
    NPC,
    OtherRole,//其他玩家
}

//拖拽的类型
public enum DragType
{
    KanpsackSlot,//拖拽的是背包slot
    EquipSlot,//拖拽的是装备slot
}
//场景类型
public enum SceneType
{
    Scene_CreateRole,
    Scene_login,
    Scene_MainCity,
}

