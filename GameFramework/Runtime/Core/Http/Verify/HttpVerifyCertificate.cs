// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    HttpVerifyCertificate.cs
// Time:        2022-05-22 15:16:40
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: HttpVerifyCertificate
// ========================================================================

using UnityEngine.Networking;

namespace GameFramework.Core
{
    public class HttpVerifyCertificate : CertificateHandler
    {
        protected override bool ValidateCertificate(byte[] certificateData)
        {
            return true;
        }
        
        private static HttpVerifyCertificate s_instance;
        public static HttpVerifyCertificate Instance
        {
            get
            {
                if (s_instance == null)
                {
                    s_instance = new HttpVerifyCertificate();
                }
                return s_instance;
            }
        }
    }
}
