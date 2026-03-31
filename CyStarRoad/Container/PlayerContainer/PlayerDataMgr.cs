using System.Collections.Generic;
using Game.Core;
using ProtoBuf;

namespace HotFix_Project
{
    public class PlayerDataMgr : BaseContainer<PlayerDataMgr>
    {
        private TablePlayerBaseAttr _tablePlayerBaseAttr;

        public TablePlayerBaseAttr getTablePlayerBaseAttr()
        {
            return _tablePlayerBaseAttr;
        }

        public void SetTablePlayerBaseAttr(TablePlayerBaseAttr tablePlayerBaseAttr)
        {
            _tablePlayerBaseAttr = tablePlayerBaseAttr;
        }
        

        public override void Init()
        {
            _tablePlayerBaseAttr = TablePlayerBaseAttr.GetDataByID(GameConfigWrapper.GetPlayerBaseAttrId());
        }
        /// <summary>
        /// 获取死亡的时间
        /// </summary>
        /// <returns></returns>
        public float GetPlayerDeathTime()
        {
            return _tablePlayerBaseAttr.PlayerDeathTime;
        }
        
        /// <summary>
        /// 角色的模型
        /// </summary>
        /// <returns></returns>
        public int GetPlayerModelId()
        {
            return _tablePlayerBaseAttr.SunnyModelIds[0];
        }
        
        /// <summary>
        /// 武器
        /// </summary>
        /// <returns></returns>
        public int GetWeaponModelId()
        {
            // int retData = EquipDataMgr.Inst.GetEquipModel();
            // if (retData < 1)
            // {
            //     retData = _tablePlayerBaseAttr.DefaultWeaponModelId;
            // }
            return 1;
        }
        /// <summary>
        /// 获取配置的属性
        /// </summary>
        /// <returns></returns>
        public Dictionary<AttributeType, int> GetTotalAttribute()
        {
            Dictionary<AttributeType, int> retData = new Dictionary<AttributeType, int>();
            retData.Add(AttributeType.Attack, _tablePlayerBaseAttr.Attack);
            retData.Add(AttributeType.Hp, _tablePlayerBaseAttr.Hp);
            retData.Add(AttributeType.Def,_tablePlayerBaseAttr.Def);
            retData.Add(AttributeType.HitPre, _tablePlayerBaseAttr.HitPre);
            retData.Add(AttributeType.DodgePre, _tablePlayerBaseAttr.DodgePre);
            retData.Add(AttributeType.Penetrate, _tablePlayerBaseAttr.Penetrate);
            retData.Add(AttributeType.PenetratePre, _tablePlayerBaseAttr.PenetratePre);
            retData.Add(AttributeType.CriticalResistPre, _tablePlayerBaseAttr.CriticalResistPre);
            retData.Add(AttributeType.CriticalPre, _tablePlayerBaseAttr.CriticalPre);
            retData.Add(AttributeType.CriticalMultiplePre, _tablePlayerBaseAttr.CriticalMultiplePre);
            return retData;
        }

        public int GetDefaultWeaponModelId()
        {
            return _tablePlayerBaseAttr.DefaultWeaponModelId;
        }

        /// <summary>
        /// 获取玩家拥有的技能信息
        /// </summary>
        /// <returns></returns>
        public int GetOwnSkillConfigId()
        {
            return _tablePlayerBaseAttr.OwnSkillConfigId;
        }
        /// <summary>
        /// 是不是霸体
        /// </summary>
        /// <returns></returns>
        public int GetIsSuperArmor()
        {
            return 0;
        }
        
        public override void Clear()
        {
        }
    }
}