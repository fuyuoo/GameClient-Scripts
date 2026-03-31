// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    BuilderBundleInfo.cs
// Time:        2022-03-01 13:14:25
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: BuilderBundleInfo
// ========================================================================

namespace GameFrameworkEditor
{
    public class BuilderBundleInfo
    {
        private string m_Md5;
        private long m_Length;
        private string m_Path;
        private int m_Version;
        private string m_FullPath;

        public string Path
        {
            get
            {
                return m_Path;
            }
            set
            {
                m_Path = value;
            }
        }

        public string Md5
        {
            get
            {
                return m_Md5;
            }
            set
            {
                m_Md5 = value;
            }
        }

        public int Version
        {
            get
            {
                return m_Version;
            }
            set
            {
                m_Version = value;
            }
        }

        public long Length
        {
            get
            {
                return m_Length;
            }
            set
            {
                m_Length = value;
            }
        }

        public string FullPath
        {
            get
            {
                return m_FullPath;
            }
            set
            {
                m_FullPath = value;
            }
        }
    }
}
