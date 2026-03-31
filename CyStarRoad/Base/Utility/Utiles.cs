using System;
using UnityEngine;
using System.Collections;
using HotFix_Project;
using GameFramework.Core;
using System.Collections.Generic;
using HotFix_Project;
using System.Text;
using GameFramework.Logic;
using LitJson;

namespace Game.Core
{
    public class GameUtiles
    {

        // 获取字符串获取版本号 例如：1122333 -->> 1.22.333  ,  1201032-->>2.1.32
        public static string GetVersionNumberStr(int version, int versionLenth)
        {
            string versionStr = version.ToString();
            string endVersionStr = string.Empty;
            // 版本号长度不匹配，返回
            if (versionStr.Length > versionLenth)
            {
                return "0.0.0";
            }

            // 获取大版本号，前两位
            string BigVer = versionStr.Substring(1, 1);
            string midVer = versionStr.Substring(2, 2);
            if (midVer[0] == '0')
            {
                midVer = midVer.Substring(1);
            }

            string smallVer = versionStr.Substring(4, 3);
            if (smallVer[0] == '0')
            {
                if (smallVer[1] == '0')
                {
                    smallVer = smallVer.Substring(2, 1);
                }
                else
                {
                    smallVer = smallVer.Substring(1, 2);
                }
            }

            endVersionStr = string.Format("{0}.{1}.{2}", BigVer, midVer, smallVer);
            return endVersionStr;
        }
      
        /// <summary>
        /// 玩家的Id信息 mark 这些值服务器也有一份 修改的时候记得同步
        /// </summary>
        private static long PlayerStartUid = 210100000000000000;
        // private static long PlayerUidZoom =     100000000000000;
        private static long GuildStartUid =  210400000000000000;
        public static void SetPlayerStartUid(long ownUid)
        {
            // long PlayerStartInt = ownUid / PlayerUidZoom;
            // PlayerStartUid = (ownUid / PlayerUidZoom) * PlayerUidZoom;
            // GuildStartUid = (PlayerStartInt + 3) * PlayerUidZoom;
        }

        public static int PlayerIdListRandom = 20231101;

        /// <summary>
        /// 获得显示的Uid mark 这个算法服务器也有一份 修改的时候记得同步
        /// </summary>
        /// <returns></returns>
        public static string getShowPlayerUid(long uid)
        {
            long uidTmp = (uid % PlayerStartUid);
            uidTmp += PlayerIdListRandom;
            return uidTmp.ToString();
        }

        /// <summary>
        /// 从show uid 转换成server Uid
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public static long getServerPlayerUid(long uid)
        {
            return PlayerStartUid + uid - PlayerIdListRandom;
        }

        /// <summary>
        /// 获得显示的Uid
        /// </summary>
        /// <returns></returns>
        public static string getShowGuildUid(long uid)
        {
            long uidTmp = (uid % GuildStartUid) + PlayerIdListRandom;
            return uidTmp.ToString();
        }

        /// <summary>
        /// 从show uid 转换成server Uid
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public static long getServerGuildUid(long uid)
        {
            return GuildStartUid + uid - PlayerIdListRandom;
        }

        /// <summary>
        /// 场景id和场景升星id转换
        /// </summary>
        public static int SceneIdSceneStarIdSwitch = 100;



        public static void TogOnClick(List<GameToggle> Togs, Action<int, bool> action)
        {
            bool isSelected = false;
            for (int i = 0; i < Togs.Count; i++)
            {
                int index = i;
                Togs[i].onValueChanged.AddListener((isOn) =>
                {
                    if (isSelected != isOn)
                    {
                        if (action != null)
                            action.Invoke(index, isOn);
                    }

                    isSelected = isOn;
                });
            }
        }

        /// <summary>
        /// 获取一个字符串  1/10    返回的是 10.00
        /// </summary>
        /// <param name="molecule">分子</param>
        /// <param name="denominator">分母</param>
        /// <returns></returns>
        public static string getPercentageStr(int molecule, int denominator, int dePointNum = 2)
        {
            string retData = "";
            int result = getPercentage(molecule, denominator);
            int num1 = result / 100;
            int num2 = result % 100;
            switch (dePointNum)
            {
                case 0:
                    {
                        retData = num1 + "";
                        break;
                    }
                case 1:
                    {
                        retData = num1 + "." + (num2 / 10);
                        break;
                    }
                case 2:
                    {
                        if (num2 >= 10)
                        {
                            retData = num1 + "." + num2;
                        }
                        else
                        {
                            retData = num1 + ".0" + num2;
                        }
                        break;
                    }
            }

            return retData;
        }

        /// <summary>
        /// 获取一个字符串  1/10    返回的是 0.1000
        /// </summary>
        /// <param name="molecule">分子</param>
        /// <param name="denominator">分母</param>
        /// <returns></returns>
        public static string getPercentageStr1(int molecule, int denominator, int dePointNum = 4)
        {
            string retData = "";
            int result = getPercentage(molecule, denominator);
            int num1 = result / 10000;
            int num2 = result % 10000;
            switch (dePointNum)
            {
                case 0:
                    {
                        retData = num1 + "";
                        break;
                    }
                case 1:
                    {
                        retData = num1 + "." + num2 / 1000;
                        break;
                    }
                case 2:
                    {
                        if (num2 >= 1000)
                        {
                            retData = num1 + "." + num2;
                        }
                        else
                        {
                            retData = num1 + ".0" + num2 / 100;
                        }
                        break;
                    }
                case 3:
                    {
                        if (num2 >= 1000)
                        {
                            retData = num1 + "." + num2;
                        }
                        else if (num2 >= 100)
                        {
                            retData = num1 + ".0" + num2;
                        }
                        else
                        {
                            retData = num1 + ".00" + num2 / 10;
                        }
                        break;
                    }
                case 4:
                    {
                        if (num2 >= 1000)
                        {
                            retData = num1 + "." + num2;
                        }
                        else if (num2 >= 100)
                        {
                            retData = num1 + ".0" + num2;
                        }
                        else if (num2 >= 10)
                        {
                            retData = num1 + ".00" + num2;
                        }
                        else
                        {
                            retData = num1 + ".000" + num2;
                        }
                        break;
                    }
            }
            return retData;
        }

        /**
         * 缩放比信息
         */
        public const long ZoomRatio10W = 1000000;

        /**
	     * 获取百分比 最后的值 真正用需要 除以10000
	     *
	     * @param molecule
	     * @param denominator
	     * @return
	     */
        public static int getPercentage(int molecule, int denominator)
        {
            // 添加对分母为0的判断
            if (denominator == 0)
            {
                return 0;
            }
            
            int retData = 0;
            long scaleMolecule = molecule * ZoomRatio10W;
            long middleNum = scaleMolecule / denominator;
            long leftMiddleNum = middleNum % 100;
            if (leftMiddleNum >= 50)
            {
                retData = (int)middleNum / 100 + 1;
            }
            else
            {
                retData = (int)middleNum / 100;
            }
            if (retData < 0)
            {
                retData = 0;
            }
            return retData;
        }

        /// <summary>
        /// 拼接举报URL方法
        /// </summary>
        public static void GenerateUrl(string url, Dictionary<string, string> fields, out string resultUrl)
        {
            StringBuilder sb = new StringBuilder(url);
            bool bFirst = true;
            foreach (KeyValuePair<string, string> pair in fields)
            {
                if (bFirst)
                {
                    sb.Append("?");
                    bFirst = false;
                }
                else
                {
                    sb.Append("&");
                }
                sb.Append(pair.Key);
                sb.Append("=");
                sb.Append(pair.Value);
            }
            resultUrl = sb.ToString();
        }
        private static long getNowTime()
        {
            return DateTime.Now.Ticks / 1000;
        }

        private static int getRandInt()
        {
            return new System.Random().Next(0, 10000);
        }

        /// <summary>
        /// 切换到登录界面
        /// </summary>
        /// <param name="bLogoutSdk"></param>
        public static void LogOutToLoginScene(
            GlobalDataMgr.BackLoginUIFrom backLoginUIFrom = GlobalDataMgr.BackLoginUIFrom.FirstLogin)
        {
            GameLog.Log("GameUtiles LogOutToLoginScene  bLogoutSdk = " + backLoginUIFrom);
            GlobalDataMgr.Inst.BackLoginFrom = backLoginUIFrom;
            GlobalDataMgr.Inst.isReloadLoginScene = true;
            UI_LoginGame_Logic uI_LoginGame_Logic = GameUISystem.Inst.TryGetUI<UI_LoginGame_Logic>(UIID.UI_LoginGame);
            if (uI_LoginGame_Logic == null)
            {
                GlobalDataMgr.Inst.ShowLoading(UI_LoadingType.ToLoginScene);
            }
            SceneController.Inst.ChangeSceneLogic<LoginScene>();
        }



        private static PBDropItemDataInfo GetDropItemTypeInfoInList(List<PBDropItemDataInfo> list, int id)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].ItemType == AwardItemType.Item && list[i].ItemId == id)
                {
                    return list[i];
                }
            }

            return null;
        }






        /// <summary>
        /// 将二维数组字符串转换为二维数组
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static List<List<int>> ParseStringToListArray(string input)
        {
            if (string.IsNullOrEmpty(input) || "-1".Equals(input) || "0".Equals(input))
            {
                return null;
            }
            string oriStr = input;
            input = input.Trim();
            if (!input.StartsWith("[["))
            {
                //Console.WriteLine("[Utiles][ParseStringToListArray] StartWith [[ Error, at input: " + oriStr);
                // return null;
                throw new Exception("[Utiles][ParseStringToListArray] StartWith [[ Error, at input: " + oriStr);
            }
            if (!input.EndsWith("]]"))
            {
                //Console.WriteLine("[Utiles][ParseStringToListArray] EndWith ]] Error, at input: " + oriStr);
                // return null;
                throw new Exception("[Utiles][ParseStringToListArray] EndWith ]] Error, at input: " + oriStr);
            }
            try
            {
                string cStr = input.Replace("[[", "").Replace("]]", "");
                string[] elements = cStr.Split("],[", StringSplitOptions.None);
                // 创建对应的 List 数组
                List<List<int>> listArray = new List<List<int>>();
                // 将元素转化为整数填充到数组中
                foreach (string element in elements)
                {
                    string[] nums = element.Split(',');
                    List<int> list = new List<int>();
                    foreach (string numStr in nums)
                    {
                        int num = int.Parse(numStr);
                        list.Add(num);
                    }
                    listArray.Add(list);
                }
                return listArray;
            }
            catch (Exception ex)
            {
                //Console.WriteLine("[Utiles][ParseStringToListArray] Parse Error, at input: " + oriStr + ", ex: " + ex);
                throw ex;
            }
            // return null;
        }
        /// <summary>
        /// 显示需要的数据
        /// </summary>
        public struct ItemShowStruct
        {
            public int id;
            public string name;
            public int icon;
            public string iconCorner;
            public int qulity;
            public AwardItemType awardItemType;
            public int num;//显示数量 Diamond Exp Gold大数字
        }
        
        public const int GoldItemId = 2;
        public const int DiamondItemId = 3;
        public const int EXPItemId = 4;
        public const int PowerItemId = 5;
        public const int HallowsItemId = 8;
        public const int GuildCoinItemId = 6;
        

        /// <summary>
        /// 将一个数字型字符串 转换为 纯数字
        /// </summary>
        /// <param name="intStr"></param>
        /// <returns></returns>
        public static int ParseIntStrToInt(String intStr)
        {
            if (intStr == null || intStr == "")
            {
                return -1;
            }
            int result;
            if (int.TryParse(intStr, out result))
            {
                return result;
            }
            else
            {
                return -1;
            }
        }

        /// <summary>
        /// 将一个yyyy-MM-dd HH:mm:ss 格式的字符串 转换为 秒级时间戮
        /// </summary>
        /// <param name="dateStr">yyyy-MM-dd HH:mm:ss</param>
        /// <returns></returns>
        public static int ParseDateStrToInt(String dateStr)
        {
            if (dateStr == null || dateStr == "" || dateStr == "-1")
            {
                return -1;
            }
            return (int)ServerTime.getSecondTime(dateStr);
            // // 解析日期字符串为 DateTime 对象
            // DateTime dateTime = DateTime.ParseExact(dateStr, "yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
            //
            // // 将 DateTime 转换为 DateTimeOffset
            // DateTimeOffset dateTimeOffset = new DateTimeOffset(dateTime);
            //
            // // 获取秒级 Unix 时间戳
            // return (int)dateTimeOffset.ToUnixTimeSeconds();
        }
    }
}
