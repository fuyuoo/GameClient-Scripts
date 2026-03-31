using System.Collections.Generic;

namespace HotFix_Project
{
    // 请求账号列表和服务器列表结构
    public class BeforeLoginRequest
    {
        public string channel;
        public string uuid;
        public string sdktype;
    }
    //服务器列表的数据信息
    public class ClientServerInfo
    {
        public int logicServerId; //服务器的id
        public string logicServerName; //服的名字
        public int logicGroupId; //组的Id
        public string logicGroupName; //组的名字
        public int tuiJian; //推荐状态
        public int state; //维护状态
    }

    //选服的列表信息
    public class WebRoleBase
    {
        public int localServerId;       //所在的服务器列表
    }

    //请求账号在所有服的数据
    public class BeforeLoginResponse
    {
        public int lastLoinServerId;        //最后一次登录的服务器

        public List<WebRoleBase> haveRoleServerList = new List<WebRoleBase>();  //有角色的列表信息

        public List<ClientServerInfo> allServerList = new List<ClientServerInfo>(); // 所有的服务器列表信息
    }

}