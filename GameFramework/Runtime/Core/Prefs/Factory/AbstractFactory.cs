// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    AbstractFactory.cs
// Time:        2021-12-27 20:36:32
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: AbstractFactory
// ========================================================================

namespace GameFramework.Core
{
    public abstract class AbstractFactory : IFactory
    {
        private IEncryptor m_Encryptor;
        private ISerializer m_Serializer;
        
        /// <summary>
        /// 工厂构造函数。
        /// </summary>
        public AbstractFactory() : this(null, null)
        {
        }

        /// <summary>
        /// 工厂构造函数。
        /// </summary>
        /// <param name="serializer"></param>
        public AbstractFactory(ISerializer serializer) : this(serializer, null)
        {
        }

        /// <summary>
        /// 工厂构造函数。
        /// </summary>
        /// <param name="serializer"></param>
        /// <param name="encryptor"></param>
        public AbstractFactory(ISerializer serializer, IEncryptor encryptor)
        {
            this.m_Serializer = serializer;
            this.m_Encryptor = encryptor;

            if (this.m_Serializer == null)
            {
                this.m_Serializer = new DefaultSerializer();
            }
            if (this.m_Encryptor == null)
            {
                this.m_Encryptor = new DefaultEncryptor();
            }
        }

        /// <summary>
        /// 加密器。
        /// </summary>
        public IEncryptor Encryptor
        {
            get { return this.m_Encryptor; }
            protected set { this.m_Encryptor = value; }
        }

        /// <summary>
        /// 解码器。
        /// </summary>
        public ISerializer Serializer
        {
            get { return this.m_Serializer; }
            protected set { this.m_Serializer = value; }
        }

        /// <summary>
        /// 创建缓存对象。
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public abstract Preferences Create(string name);
    }
}
