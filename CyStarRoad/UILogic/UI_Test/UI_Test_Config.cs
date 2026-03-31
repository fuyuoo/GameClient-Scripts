using System.Collections.Generic;

namespace HotFix_Project
{
    public sealed partial class UI_Test_Logic
    {
        private static readonly Dictionary<string, List<UICom_GMCommand_Logic.GMCommand>> _commandDict = new()
        {
            ["Inspector指令"] = new List<UICom_GMCommand_Logic.GMCommand>
            {
                new() { key = "ShowInsp", value = "ShowInsp" },
                new() { key = "ShowEdog", value = "ShowEdog" }
            },
            ["引导指令"] = new List<UICom_GMCommand_Logic.GMCommand>
            {
                new() { key = "引导开", value = "GuideOpen" },
                new() { key = "引导关", value = "GuideClose" }
            },
            ["其它指令"] = new List<UICom_GMCommand_Logic.GMCommand>
            {
                new() { key = "cscr", value = "cscr" },
                new() { key = "trec", value = "trec" },
                new() { key = "voice", value = "voice 2" },
                new() { key = "修改公会等级（参数：公会ID 等级）", value = "8 6" }
            },
            ["道具"] = new List<UICom_GMCommand_Logic.GMCommand>
            {
                new() { key = "gift", value = "1 1001 100" },
                new() { key = "redPacket", value = "34 10001 2" },
                new() { key = "测试邮件", value = "7 1 12000" }
            },
            ["代币"] = new List<UICom_GMCommand_Logic.GMCommand>
            {
                new() { key = "金币(+1000)", value = "3 1 1000" },
                new() { key = "钻石(+100)", value = "3 2 100" },
                new() { key = "经验(+100)", value = "3 4 100" },
                new() { key = "公会贡献(+100)", value = "3 5 100" },
                new() { key = "公会币(+100)", value = "3 6 100" },
                new() { key = "公会经验(+100)", value = "3 7 100" },
                new() { key = "公会活跃(+100)", value = "3 8 100" },
            },
        };
    }
}