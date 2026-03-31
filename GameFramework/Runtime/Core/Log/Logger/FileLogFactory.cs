/****************************************************************
 * COPYRIGHT © 2025 CHANGYOU.COM LIMITED. ALL RIGHTS RESERVED.
 *
 * @ AUTHOR: 赵朝凡
 * @ E-MAIL: zhaochaofan@cyou-inc.com
 * @ CREATE TIME: 2025年12月18日 13:21:47
 * @ MODIFIED BY: 赵朝凡
 * @ MODIFIED TIME: 2025年12月18日 13:25:52
 * @ DESCRIPTION:
 ****************************************************************/

namespace GameFramework.Core
{
    public class FileLogFactory : DefaultLogFactory
    {
        public FileLogFactory() : base()
        {
            GameDebugger.Init(true, "Game log!");
        }
        
        protected override ILog Create(string name)
        {
            return new FileLog(name, this);
        }
    }
}