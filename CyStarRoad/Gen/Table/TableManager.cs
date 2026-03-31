using GameFramework.Core;
using GameFramework.Logic;
using UnityEngine;

namespace Game.Core
{
    using System.Collections.Generic;
	using System.IO;
    
    public partial class TableManager
    {
    	
        public static System.Func<string, byte[]> LoadFunc = filename =>
        {
#if UNITY_EDITOR
            UnityEngine.TextAsset ass = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.TextAsset>("Assets/GameResource/Tables/" + filename + ".bytes");
			if(ass == null)	return null;
            var bytes = GameUtil.decryptEncypt(ass.bytes);
			UnityEngine.Resources.UnloadAsset(ass);
            return bytes;
#else
			try
			{
				AssetBundle assetBundle = GameUtil.GetTableAssetBundle();
				TextAsset fs = assetBundle.LoadAsset<TextAsset>(filename + ".bytes");
				var bytes = GameUtil.decryptEncypt(fs.bytes);
				return bytes;
			}
			catch (System.Exception e) 
			{
				GameLog.LogError(e);
			}
			return null;
#endif
        };
		
		public static System.IO.BinaryReader GetBinaryReader(string file)
        {
            var bytes = LoadFunc(file);
			if(bytes == null){
				return null;
			}
            return new System.IO.BinaryReader(new System.IO.MemoryStream(bytes), new System.Text.UTF8Encoding(false));
        }
		
        public static void GetAllData()
        {
        	System.Diagnostics.Stopwatch stopwatch = new System.Diagnostics.Stopwatch();
        	stopwatch.Start();
        	InitAll();
        	stopwatch.Stop();
        	System.TimeSpan timeSpan = stopwatch.Elapsed;
			GameLog.Log("TableManager.GetAllData() " + timeSpan.TotalMilliseconds + "ms");
        }
        
        public static void InitAll()
        {
            GetAFConfig(); 
            GetAsset(); 
            GetAttr(); 
            GetDropBox(); 
            GetEffectRes(); 
            GetFirstBoard(); 
            GetItemData(); 
            GetItemResource(); 
            GetItemStatus(); 
            GetLanguage(); 
            GetLanguageDE(); 
            GetLanguageEN(); 
            GetLanguageID(); 
            GetLanguageJA(); 
            GetLanguageRU(); 
            GetLocaleKeys(); 
            GetMidasDiamond(); 
            GetMidasItem(); 
            GetPayment(); 
            GetPlayerBaseAttr(); 
            GetPopUIPriority(); 
            GetServerList(); 
            GetSoundLocale(); 
            GetSoundMedia(); 
            GetSoundMusic(); 
            GetSoundSFX(); 
            GetSoundVoice(); 
            GetUIFontColor(); 
            GetUIFontType(); 
            GetUILogicManager(); 
            GetUnicodeRegex(); 

        }
    
        public static void ResetAll()
        {
            ResetAFConfig();
            ResetAsset();
            ResetAttr();
            ResetDropBox();
            ResetEffectRes();
            ResetFirstBoard();
            ResetItemData();
            ResetItemResource();
            ResetItemStatus();
            ResetLanguage();
            ResetLanguageDE();
            ResetLanguageEN();
            ResetLanguageID();
            ResetLanguageJA();
            ResetLanguageRU();
            ResetLocaleKeys();
            ResetMidasDiamond();
            ResetMidasItem();
            ResetPayment();
            ResetPlayerBaseAttr();
            ResetPopUIPriority();
            ResetServerList();
            ResetSoundLocale();
            ResetSoundMedia();
            ResetSoundMusic();
            ResetSoundSFX();
            ResetSoundVoice();
            ResetUIFontColor();
            ResetUIFontType();
            ResetUILogicManager();
            ResetUnicodeRegex();
	
        }
        
        private static Tables_AFConfig _ins_AFConfig;
        private static Dictionary<int, TableAFConfig> g_AFConfig;
        public static Dictionary<int, TableAFConfig> AFConfig{ get{ return g_AFConfig; } }
        public static Dictionary<int, TableAFConfig> GetAFConfig()
        {
            if(g_AFConfig != null)
                return g_AFConfig;
            System.IO.BinaryReader bytes = GetBinaryReader("AFConfig");
            _ins_AFConfig = new Tables_AFConfig();
            _ins_AFConfig.Deserialize(bytes);
            bytes.Close();
            bytes = null;
            g_AFConfig = new Dictionary<int, TableAFConfig>(_ins_AFConfig.DataLength);
            var array = _ins_AFConfig._Data;
            for (int i = 0; i < array.Count; i++)
            {
                g_AFConfig.Add(array[i].getRecordId(), array[i]);
            }
            return g_AFConfig;
        }
        public static TableAFConfig GetAFConfigByID(int recordId)
        {
            if(g_AFConfig == null)
                GetAFConfig();
            if( g_AFConfig.ContainsKey(recordId))
                 return g_AFConfig[recordId];
            return null;
        }
        public static TableAFConfig GetAFConfigByIndex(int index0)
        {
            if(_ins_AFConfig == null)
                GetAFConfig();
            if( index0 >= 0 && index0 < _ins_AFConfig.DataLength )
                return _ins_AFConfig._Data[index0];
            return null;
        }
        public static List<TableAFConfig> GetAFConfigAllData()
        {
            if(_ins_AFConfig == null)
                GetAFConfig();
            return _ins_AFConfig._Data;
        }
        public static void ResetAFConfig()
        {
            TableAFConfig.ResetStatic();
            g_AFConfig = null;
            _ins_AFConfig = null;
        }
        public static int GetAFConfigDataCount()
        {
            if(g_AFConfig == null){
                GetAFConfig();
            }
            if(_ins_AFConfig != null){
                return _ins_AFConfig.DataLength;
            }
            return 0;
        }

        private static Tables_Asset _ins_Asset;
        private static Dictionary<int, TableAsset> g_Asset;
        public static Dictionary<int, TableAsset> Asset{ get{ return g_Asset; } }
        public static Dictionary<int, TableAsset> GetAsset()
        {
            if(g_Asset != null)
                return g_Asset;
            System.IO.BinaryReader bytes = GetBinaryReader("Asset");
            _ins_Asset = new Tables_Asset();
            _ins_Asset.Deserialize(bytes);
            bytes.Close();
            bytes = null;
            g_Asset = new Dictionary<int, TableAsset>(_ins_Asset.DataLength);
            var array = _ins_Asset._Data;
            for (int i = 0; i < array.Count; i++)
            {
                g_Asset.Add(array[i].getRecordId(), array[i]);
            }
            return g_Asset;
        }
        public static TableAsset GetAssetByID(int recordId)
        {
            if(g_Asset == null)
                GetAsset();
            if( g_Asset.ContainsKey(recordId))
                 return g_Asset[recordId];
            return null;
        }
        public static TableAsset GetAssetByIndex(int index0)
        {
            if(_ins_Asset == null)
                GetAsset();
            if( index0 >= 0 && index0 < _ins_Asset.DataLength )
                return _ins_Asset._Data[index0];
            return null;
        }
        public static List<TableAsset> GetAssetAllData()
        {
            if(_ins_Asset == null)
                GetAsset();
            return _ins_Asset._Data;
        }
        public static void ResetAsset()
        {
            TableAsset.ResetStatic();
            g_Asset = null;
            _ins_Asset = null;
        }
        public static int GetAssetDataCount()
        {
            if(g_Asset == null){
                GetAsset();
            }
            if(_ins_Asset != null){
                return _ins_Asset.DataLength;
            }
            return 0;
        }

        private static Tables_Attr _ins_Attr;
        private static Dictionary<int, TableAttr> g_Attr;
        public static Dictionary<int, TableAttr> Attr{ get{ return g_Attr; } }
        public static Dictionary<int, TableAttr> GetAttr()
        {
            if(g_Attr != null)
                return g_Attr;
            System.IO.BinaryReader bytes = GetBinaryReader("Attr");
            _ins_Attr = new Tables_Attr();
            _ins_Attr.Deserialize(bytes);
            bytes.Close();
            bytes = null;
            g_Attr = new Dictionary<int, TableAttr>(_ins_Attr.DataLength);
            var array = _ins_Attr._Data;
            for (int i = 0; i < array.Count; i++)
            {
                g_Attr.Add(array[i].getRecordId(), array[i]);
            }
            return g_Attr;
        }
        public static TableAttr GetAttrByID(int recordId)
        {
            if(g_Attr == null)
                GetAttr();
            if( g_Attr.ContainsKey(recordId))
                 return g_Attr[recordId];
            return null;
        }
        public static TableAttr GetAttrByIndex(int index0)
        {
            if(_ins_Attr == null)
                GetAttr();
            if( index0 >= 0 && index0 < _ins_Attr.DataLength )
                return _ins_Attr._Data[index0];
            return null;
        }
        public static List<TableAttr> GetAttrAllData()
        {
            if(_ins_Attr == null)
                GetAttr();
            return _ins_Attr._Data;
        }
        public static void ResetAttr()
        {
            TableAttr.ResetStatic();
            g_Attr = null;
            _ins_Attr = null;
        }
        public static int GetAttrDataCount()
        {
            if(g_Attr == null){
                GetAttr();
            }
            if(_ins_Attr != null){
                return _ins_Attr.DataLength;
            }
            return 0;
        }

        private static Tables_DropBox _ins_DropBox;
        private static Dictionary<int, TableDropBox> g_DropBox;
        public static Dictionary<int, TableDropBox> DropBox{ get{ return g_DropBox; } }
        public static Dictionary<int, TableDropBox> GetDropBox()
        {
            if(g_DropBox != null)
                return g_DropBox;
            System.IO.BinaryReader bytes = GetBinaryReader("DropBox");
            _ins_DropBox = new Tables_DropBox();
            _ins_DropBox.Deserialize(bytes);
            bytes.Close();
            bytes = null;
            g_DropBox = new Dictionary<int, TableDropBox>(_ins_DropBox.DataLength);
            var array = _ins_DropBox._Data;
            for (int i = 0; i < array.Count; i++)
            {
                g_DropBox.Add(array[i].getRecordId(), array[i]);
            }
            return g_DropBox;
        }
        public static TableDropBox GetDropBoxByID(int recordId)
        {
            if(g_DropBox == null)
                GetDropBox();
            if( g_DropBox.ContainsKey(recordId))
                 return g_DropBox[recordId];
            return null;
        }
        public static TableDropBox GetDropBoxByIndex(int index0)
        {
            if(_ins_DropBox == null)
                GetDropBox();
            if( index0 >= 0 && index0 < _ins_DropBox.DataLength )
                return _ins_DropBox._Data[index0];
            return null;
        }
        public static List<TableDropBox> GetDropBoxAllData()
        {
            if(_ins_DropBox == null)
                GetDropBox();
            return _ins_DropBox._Data;
        }
        public static void ResetDropBox()
        {
            TableDropBox.ResetStatic();
            g_DropBox = null;
            _ins_DropBox = null;
        }
        public static int GetDropBoxDataCount()
        {
            if(g_DropBox == null){
                GetDropBox();
            }
            if(_ins_DropBox != null){
                return _ins_DropBox.DataLength;
            }
            return 0;
        }

        private static Tables_EffectRes _ins_EffectRes;
        private static Dictionary<int, TableEffectRes> g_EffectRes;
        public static Dictionary<int, TableEffectRes> EffectRes{ get{ return g_EffectRes; } }
        public static Dictionary<int, TableEffectRes> GetEffectRes()
        {
            if(g_EffectRes != null)
                return g_EffectRes;
            System.IO.BinaryReader bytes = GetBinaryReader("EffectRes");
            _ins_EffectRes = new Tables_EffectRes();
            _ins_EffectRes.Deserialize(bytes);
            bytes.Close();
            bytes = null;
            g_EffectRes = new Dictionary<int, TableEffectRes>(_ins_EffectRes.DataLength);
            var array = _ins_EffectRes._Data;
            for (int i = 0; i < array.Count; i++)
            {
                g_EffectRes.Add(array[i].getRecordId(), array[i]);
            }
            return g_EffectRes;
        }
        public static TableEffectRes GetEffectResByID(int recordId)
        {
            if(g_EffectRes == null)
                GetEffectRes();
            if( g_EffectRes.ContainsKey(recordId))
                 return g_EffectRes[recordId];
            return null;
        }
        public static TableEffectRes GetEffectResByIndex(int index0)
        {
            if(_ins_EffectRes == null)
                GetEffectRes();
            if( index0 >= 0 && index0 < _ins_EffectRes.DataLength )
                return _ins_EffectRes._Data[index0];
            return null;
        }
        public static List<TableEffectRes> GetEffectResAllData()
        {
            if(_ins_EffectRes == null)
                GetEffectRes();
            return _ins_EffectRes._Data;
        }
        public static void ResetEffectRes()
        {
            TableEffectRes.ResetStatic();
            g_EffectRes = null;
            _ins_EffectRes = null;
        }
        public static int GetEffectResDataCount()
        {
            if(g_EffectRes == null){
                GetEffectRes();
            }
            if(_ins_EffectRes != null){
                return _ins_EffectRes.DataLength;
            }
            return 0;
        }

        private static Tables_FirstBoard _ins_FirstBoard;
        private static Dictionary<int, TableFirstBoard> g_FirstBoard;
        public static Dictionary<int, TableFirstBoard> FirstBoard{ get{ return g_FirstBoard; } }
        public static Dictionary<int, TableFirstBoard> GetFirstBoard()
        {
            if(g_FirstBoard != null)
                return g_FirstBoard;
            System.IO.BinaryReader bytes = GetBinaryReader("FirstBoard");
            _ins_FirstBoard = new Tables_FirstBoard();
            _ins_FirstBoard.Deserialize(bytes);
            bytes.Close();
            bytes = null;
            g_FirstBoard = new Dictionary<int, TableFirstBoard>(_ins_FirstBoard.DataLength);
            var array = _ins_FirstBoard._Data;
            for (int i = 0; i < array.Count; i++)
            {
                g_FirstBoard.Add(array[i].getRecordId(), array[i]);
            }
            return g_FirstBoard;
        }
        public static TableFirstBoard GetFirstBoardByID(int recordId)
        {
            if(g_FirstBoard == null)
                GetFirstBoard();
            if( g_FirstBoard.ContainsKey(recordId))
                 return g_FirstBoard[recordId];
            return null;
        }
        public static TableFirstBoard GetFirstBoardByIndex(int index0)
        {
            if(_ins_FirstBoard == null)
                GetFirstBoard();
            if( index0 >= 0 && index0 < _ins_FirstBoard.DataLength )
                return _ins_FirstBoard._Data[index0];
            return null;
        }
        public static List<TableFirstBoard> GetFirstBoardAllData()
        {
            if(_ins_FirstBoard == null)
                GetFirstBoard();
            return _ins_FirstBoard._Data;
        }
        public static void ResetFirstBoard()
        {
            TableFirstBoard.ResetStatic();
            g_FirstBoard = null;
            _ins_FirstBoard = null;
        }
        public static int GetFirstBoardDataCount()
        {
            if(g_FirstBoard == null){
                GetFirstBoard();
            }
            if(_ins_FirstBoard != null){
                return _ins_FirstBoard.DataLength;
            }
            return 0;
        }

        private static Tables_ItemData _ins_ItemData;
        private static Dictionary<int, TableItemData> g_ItemData;
        public static Dictionary<int, TableItemData> ItemData{ get{ return g_ItemData; } }
        public static Dictionary<int, TableItemData> GetItemData()
        {
            if(g_ItemData != null)
                return g_ItemData;
            System.IO.BinaryReader bytes = GetBinaryReader("ItemData");
            _ins_ItemData = new Tables_ItemData();
            _ins_ItemData.Deserialize(bytes);
            bytes.Close();
            bytes = null;
            g_ItemData = new Dictionary<int, TableItemData>(_ins_ItemData.DataLength);
            var array = _ins_ItemData._Data;
            for (int i = 0; i < array.Count; i++)
            {
                g_ItemData.Add(array[i].getRecordId(), array[i]);
            }
            return g_ItemData;
        }
        public static TableItemData GetItemDataByID(int recordId)
        {
            if(g_ItemData == null)
                GetItemData();
            if( g_ItemData.ContainsKey(recordId))
                 return g_ItemData[recordId];
            return null;
        }
        public static TableItemData GetItemDataByIndex(int index0)
        {
            if(_ins_ItemData == null)
                GetItemData();
            if( index0 >= 0 && index0 < _ins_ItemData.DataLength )
                return _ins_ItemData._Data[index0];
            return null;
        }
        public static List<TableItemData> GetItemDataAllData()
        {
            if(_ins_ItemData == null)
                GetItemData();
            return _ins_ItemData._Data;
        }
        public static void ResetItemData()
        {
            TableItemData.ResetStatic();
            g_ItemData = null;
            _ins_ItemData = null;
        }
        public static int GetItemDataDataCount()
        {
            if(g_ItemData == null){
                GetItemData();
            }
            if(_ins_ItemData != null){
                return _ins_ItemData.DataLength;
            }
            return 0;
        }

        private static Tables_ItemResource _ins_ItemResource;
        private static Dictionary<int, TableItemResource> g_ItemResource;
        public static Dictionary<int, TableItemResource> ItemResource{ get{ return g_ItemResource; } }
        public static Dictionary<int, TableItemResource> GetItemResource()
        {
            if(g_ItemResource != null)
                return g_ItemResource;
            System.IO.BinaryReader bytes = GetBinaryReader("ItemResource");
            _ins_ItemResource = new Tables_ItemResource();
            _ins_ItemResource.Deserialize(bytes);
            bytes.Close();
            bytes = null;
            g_ItemResource = new Dictionary<int, TableItemResource>(_ins_ItemResource.DataLength);
            var array = _ins_ItemResource._Data;
            for (int i = 0; i < array.Count; i++)
            {
                g_ItemResource.Add(array[i].getRecordId(), array[i]);
            }
            return g_ItemResource;
        }
        public static TableItemResource GetItemResourceByID(int recordId)
        {
            if(g_ItemResource == null)
                GetItemResource();
            if( g_ItemResource.ContainsKey(recordId))
                 return g_ItemResource[recordId];
            return null;
        }
        public static TableItemResource GetItemResourceByIndex(int index0)
        {
            if(_ins_ItemResource == null)
                GetItemResource();
            if( index0 >= 0 && index0 < _ins_ItemResource.DataLength )
                return _ins_ItemResource._Data[index0];
            return null;
        }
        public static List<TableItemResource> GetItemResourceAllData()
        {
            if(_ins_ItemResource == null)
                GetItemResource();
            return _ins_ItemResource._Data;
        }
        public static void ResetItemResource()
        {
            TableItemResource.ResetStatic();
            g_ItemResource = null;
            _ins_ItemResource = null;
        }
        public static int GetItemResourceDataCount()
        {
            if(g_ItemResource == null){
                GetItemResource();
            }
            if(_ins_ItemResource != null){
                return _ins_ItemResource.DataLength;
            }
            return 0;
        }

        private static Tables_ItemStatus _ins_ItemStatus;
        private static Dictionary<int, TableItemStatus> g_ItemStatus;
        public static Dictionary<int, TableItemStatus> ItemStatus{ get{ return g_ItemStatus; } }
        public static Dictionary<int, TableItemStatus> GetItemStatus()
        {
            if(g_ItemStatus != null)
                return g_ItemStatus;
            System.IO.BinaryReader bytes = GetBinaryReader("ItemStatus");
            _ins_ItemStatus = new Tables_ItemStatus();
            _ins_ItemStatus.Deserialize(bytes);
            bytes.Close();
            bytes = null;
            g_ItemStatus = new Dictionary<int, TableItemStatus>(_ins_ItemStatus.DataLength);
            var array = _ins_ItemStatus._Data;
            for (int i = 0; i < array.Count; i++)
            {
                g_ItemStatus.Add(array[i].getRecordId(), array[i]);
            }
            return g_ItemStatus;
        }
        public static TableItemStatus GetItemStatusByID(int recordId)
        {
            if(g_ItemStatus == null)
                GetItemStatus();
            if( g_ItemStatus.ContainsKey(recordId))
                 return g_ItemStatus[recordId];
            return null;
        }
        public static TableItemStatus GetItemStatusByIndex(int index0)
        {
            if(_ins_ItemStatus == null)
                GetItemStatus();
            if( index0 >= 0 && index0 < _ins_ItemStatus.DataLength )
                return _ins_ItemStatus._Data[index0];
            return null;
        }
        public static List<TableItemStatus> GetItemStatusAllData()
        {
            if(_ins_ItemStatus == null)
                GetItemStatus();
            return _ins_ItemStatus._Data;
        }
        public static void ResetItemStatus()
        {
            TableItemStatus.ResetStatic();
            g_ItemStatus = null;
            _ins_ItemStatus = null;
        }
        public static int GetItemStatusDataCount()
        {
            if(g_ItemStatus == null){
                GetItemStatus();
            }
            if(_ins_ItemStatus != null){
                return _ins_ItemStatus.DataLength;
            }
            return 0;
        }

        private static Tables_Language _ins_Language;
        private static Dictionary<int, TableLanguage> g_Language;
        public static Dictionary<int, TableLanguage> Language{ get{ return g_Language; } }
        public static Dictionary<int, TableLanguage> GetLanguage()
        {
            if(g_Language != null)
                return g_Language;
            System.IO.BinaryReader bytes = GetBinaryReader("Language");
            _ins_Language = new Tables_Language();
            _ins_Language.Deserialize(bytes);
            bytes.Close();
            bytes = null;
            g_Language = new Dictionary<int, TableLanguage>(_ins_Language.DataLength);
            var array = _ins_Language._Data;
            for (int i = 0; i < array.Count; i++)
            {
                g_Language.Add(array[i].getRecordId(), array[i]);
            }
            return g_Language;
        }
        public static TableLanguage GetLanguageByID(int recordId)
        {
            if(g_Language == null)
                GetLanguage();
            if( g_Language.ContainsKey(recordId))
                 return g_Language[recordId];
            return null;
        }
        public static TableLanguage GetLanguageByIndex(int index0)
        {
            if(_ins_Language == null)
                GetLanguage();
            if( index0 >= 0 && index0 < _ins_Language.DataLength )
                return _ins_Language._Data[index0];
            return null;
        }
        public static List<TableLanguage> GetLanguageAllData()
        {
            if(_ins_Language == null)
                GetLanguage();
            return _ins_Language._Data;
        }
        public static void ResetLanguage()
        {
            TableLanguage.ResetStatic();
            g_Language = null;
            _ins_Language = null;
        }
        public static int GetLanguageDataCount()
        {
            if(g_Language == null){
                GetLanguage();
            }
            if(_ins_Language != null){
                return _ins_Language.DataLength;
            }
            return 0;
        }

        private static Tables_LanguageDE _ins_LanguageDE;
        private static Dictionary<int, TableLanguageDE> g_LanguageDE;
        public static Dictionary<int, TableLanguageDE> LanguageDE{ get{ return g_LanguageDE; } }
        public static Dictionary<int, TableLanguageDE> GetLanguageDE()
        {
            if(g_LanguageDE != null)
                return g_LanguageDE;
            System.IO.BinaryReader bytes = GetBinaryReader("LanguageDE");
            _ins_LanguageDE = new Tables_LanguageDE();
            _ins_LanguageDE.Deserialize(bytes);
            bytes.Close();
            bytes = null;
            g_LanguageDE = new Dictionary<int, TableLanguageDE>(_ins_LanguageDE.DataLength);
            var array = _ins_LanguageDE._Data;
            for (int i = 0; i < array.Count; i++)
            {
                g_LanguageDE.Add(array[i].getRecordId(), array[i]);
            }
            return g_LanguageDE;
        }
        public static TableLanguageDE GetLanguageDEByID(int recordId)
        {
            if(g_LanguageDE == null)
                GetLanguageDE();
            if( g_LanguageDE.ContainsKey(recordId))
                 return g_LanguageDE[recordId];
            return null;
        }
        public static TableLanguageDE GetLanguageDEByIndex(int index0)
        {
            if(_ins_LanguageDE == null)
                GetLanguageDE();
            if( index0 >= 0 && index0 < _ins_LanguageDE.DataLength )
                return _ins_LanguageDE._Data[index0];
            return null;
        }
        public static List<TableLanguageDE> GetLanguageDEAllData()
        {
            if(_ins_LanguageDE == null)
                GetLanguageDE();
            return _ins_LanguageDE._Data;
        }
        public static void ResetLanguageDE()
        {
            TableLanguageDE.ResetStatic();
            g_LanguageDE = null;
            _ins_LanguageDE = null;
        }
        public static int GetLanguageDEDataCount()
        {
            if(g_LanguageDE == null){
                GetLanguageDE();
            }
            if(_ins_LanguageDE != null){
                return _ins_LanguageDE.DataLength;
            }
            return 0;
        }

        private static Tables_LanguageEN _ins_LanguageEN;
        private static Dictionary<int, TableLanguageEN> g_LanguageEN;
        public static Dictionary<int, TableLanguageEN> LanguageEN{ get{ return g_LanguageEN; } }
        public static Dictionary<int, TableLanguageEN> GetLanguageEN()
        {
            if(g_LanguageEN != null)
                return g_LanguageEN;
            System.IO.BinaryReader bytes = GetBinaryReader("LanguageEN");
            _ins_LanguageEN = new Tables_LanguageEN();
            _ins_LanguageEN.Deserialize(bytes);
            bytes.Close();
            bytes = null;
            g_LanguageEN = new Dictionary<int, TableLanguageEN>(_ins_LanguageEN.DataLength);
            var array = _ins_LanguageEN._Data;
            for (int i = 0; i < array.Count; i++)
            {
                g_LanguageEN.Add(array[i].getRecordId(), array[i]);
            }
            return g_LanguageEN;
        }
        public static TableLanguageEN GetLanguageENByID(int recordId)
        {
            if(g_LanguageEN == null)
                GetLanguageEN();
            if( g_LanguageEN.ContainsKey(recordId))
                 return g_LanguageEN[recordId];
            return null;
        }
        public static TableLanguageEN GetLanguageENByIndex(int index0)
        {
            if(_ins_LanguageEN == null)
                GetLanguageEN();
            if( index0 >= 0 && index0 < _ins_LanguageEN.DataLength )
                return _ins_LanguageEN._Data[index0];
            return null;
        }
        public static List<TableLanguageEN> GetLanguageENAllData()
        {
            if(_ins_LanguageEN == null)
                GetLanguageEN();
            return _ins_LanguageEN._Data;
        }
        public static void ResetLanguageEN()
        {
            TableLanguageEN.ResetStatic();
            g_LanguageEN = null;
            _ins_LanguageEN = null;
        }
        public static int GetLanguageENDataCount()
        {
            if(g_LanguageEN == null){
                GetLanguageEN();
            }
            if(_ins_LanguageEN != null){
                return _ins_LanguageEN.DataLength;
            }
            return 0;
        }

        private static Tables_LanguageID _ins_LanguageID;
        private static Dictionary<int, TableLanguageID> g_LanguageID;
        public static Dictionary<int, TableLanguageID> LanguageID{ get{ return g_LanguageID; } }
        public static Dictionary<int, TableLanguageID> GetLanguageID()
        {
            if(g_LanguageID != null)
                return g_LanguageID;
            System.IO.BinaryReader bytes = GetBinaryReader("LanguageID");
            _ins_LanguageID = new Tables_LanguageID();
            _ins_LanguageID.Deserialize(bytes);
            bytes.Close();
            bytes = null;
            g_LanguageID = new Dictionary<int, TableLanguageID>(_ins_LanguageID.DataLength);
            var array = _ins_LanguageID._Data;
            for (int i = 0; i < array.Count; i++)
            {
                g_LanguageID.Add(array[i].getRecordId(), array[i]);
            }
            return g_LanguageID;
        }
        public static TableLanguageID GetLanguageIDByID(int recordId)
        {
            if(g_LanguageID == null)
                GetLanguageID();
            if( g_LanguageID.ContainsKey(recordId))
                 return g_LanguageID[recordId];
            return null;
        }
        public static TableLanguageID GetLanguageIDByIndex(int index0)
        {
            if(_ins_LanguageID == null)
                GetLanguageID();
            if( index0 >= 0 && index0 < _ins_LanguageID.DataLength )
                return _ins_LanguageID._Data[index0];
            return null;
        }
        public static List<TableLanguageID> GetLanguageIDAllData()
        {
            if(_ins_LanguageID == null)
                GetLanguageID();
            return _ins_LanguageID._Data;
        }
        public static void ResetLanguageID()
        {
            TableLanguageID.ResetStatic();
            g_LanguageID = null;
            _ins_LanguageID = null;
        }
        public static int GetLanguageIDDataCount()
        {
            if(g_LanguageID == null){
                GetLanguageID();
            }
            if(_ins_LanguageID != null){
                return _ins_LanguageID.DataLength;
            }
            return 0;
        }

        private static Tables_LanguageJA _ins_LanguageJA;
        private static Dictionary<int, TableLanguageJA> g_LanguageJA;
        public static Dictionary<int, TableLanguageJA> LanguageJA{ get{ return g_LanguageJA; } }
        public static Dictionary<int, TableLanguageJA> GetLanguageJA()
        {
            if(g_LanguageJA != null)
                return g_LanguageJA;
            System.IO.BinaryReader bytes = GetBinaryReader("LanguageJA");
            _ins_LanguageJA = new Tables_LanguageJA();
            _ins_LanguageJA.Deserialize(bytes);
            bytes.Close();
            bytes = null;
            g_LanguageJA = new Dictionary<int, TableLanguageJA>(_ins_LanguageJA.DataLength);
            var array = _ins_LanguageJA._Data;
            for (int i = 0; i < array.Count; i++)
            {
                g_LanguageJA.Add(array[i].getRecordId(), array[i]);
            }
            return g_LanguageJA;
        }
        public static TableLanguageJA GetLanguageJAByID(int recordId)
        {
            if(g_LanguageJA == null)
                GetLanguageJA();
            if( g_LanguageJA.ContainsKey(recordId))
                 return g_LanguageJA[recordId];
            return null;
        }
        public static TableLanguageJA GetLanguageJAByIndex(int index0)
        {
            if(_ins_LanguageJA == null)
                GetLanguageJA();
            if( index0 >= 0 && index0 < _ins_LanguageJA.DataLength )
                return _ins_LanguageJA._Data[index0];
            return null;
        }
        public static List<TableLanguageJA> GetLanguageJAAllData()
        {
            if(_ins_LanguageJA == null)
                GetLanguageJA();
            return _ins_LanguageJA._Data;
        }
        public static void ResetLanguageJA()
        {
            TableLanguageJA.ResetStatic();
            g_LanguageJA = null;
            _ins_LanguageJA = null;
        }
        public static int GetLanguageJADataCount()
        {
            if(g_LanguageJA == null){
                GetLanguageJA();
            }
            if(_ins_LanguageJA != null){
                return _ins_LanguageJA.DataLength;
            }
            return 0;
        }

        private static Tables_LanguageRU _ins_LanguageRU;
        private static Dictionary<int, TableLanguageRU> g_LanguageRU;
        public static Dictionary<int, TableLanguageRU> LanguageRU{ get{ return g_LanguageRU; } }
        public static Dictionary<int, TableLanguageRU> GetLanguageRU()
        {
            if(g_LanguageRU != null)
                return g_LanguageRU;
            System.IO.BinaryReader bytes = GetBinaryReader("LanguageRU");
            _ins_LanguageRU = new Tables_LanguageRU();
            _ins_LanguageRU.Deserialize(bytes);
            bytes.Close();
            bytes = null;
            g_LanguageRU = new Dictionary<int, TableLanguageRU>(_ins_LanguageRU.DataLength);
            var array = _ins_LanguageRU._Data;
            for (int i = 0; i < array.Count; i++)
            {
                g_LanguageRU.Add(array[i].getRecordId(), array[i]);
            }
            return g_LanguageRU;
        }
        public static TableLanguageRU GetLanguageRUByID(int recordId)
        {
            if(g_LanguageRU == null)
                GetLanguageRU();
            if( g_LanguageRU.ContainsKey(recordId))
                 return g_LanguageRU[recordId];
            return null;
        }
        public static TableLanguageRU GetLanguageRUByIndex(int index0)
        {
            if(_ins_LanguageRU == null)
                GetLanguageRU();
            if( index0 >= 0 && index0 < _ins_LanguageRU.DataLength )
                return _ins_LanguageRU._Data[index0];
            return null;
        }
        public static List<TableLanguageRU> GetLanguageRUAllData()
        {
            if(_ins_LanguageRU == null)
                GetLanguageRU();
            return _ins_LanguageRU._Data;
        }
        public static void ResetLanguageRU()
        {
            TableLanguageRU.ResetStatic();
            g_LanguageRU = null;
            _ins_LanguageRU = null;
        }
        public static int GetLanguageRUDataCount()
        {
            if(g_LanguageRU == null){
                GetLanguageRU();
            }
            if(_ins_LanguageRU != null){
                return _ins_LanguageRU.DataLength;
            }
            return 0;
        }

        private static Tables_LocaleKeys _ins_LocaleKeys;
        private static Dictionary<int, TableLocaleKeys> g_LocaleKeys;
        public static Dictionary<int, TableLocaleKeys> LocaleKeys{ get{ return g_LocaleKeys; } }
        public static Dictionary<int, TableLocaleKeys> GetLocaleKeys()
        {
            if(g_LocaleKeys != null)
                return g_LocaleKeys;
            System.IO.BinaryReader bytes = GetBinaryReader("LocaleKeys");
            _ins_LocaleKeys = new Tables_LocaleKeys();
            _ins_LocaleKeys.Deserialize(bytes);
            bytes.Close();
            bytes = null;
            g_LocaleKeys = new Dictionary<int, TableLocaleKeys>(_ins_LocaleKeys.DataLength);
            var array = _ins_LocaleKeys._Data;
            for (int i = 0; i < array.Count; i++)
            {
                g_LocaleKeys.Add(array[i].getRecordId(), array[i]);
            }
            return g_LocaleKeys;
        }
        public static TableLocaleKeys GetLocaleKeysByID(int recordId)
        {
            if(g_LocaleKeys == null)
                GetLocaleKeys();
            if( g_LocaleKeys.ContainsKey(recordId))
                 return g_LocaleKeys[recordId];
            return null;
        }
        public static TableLocaleKeys GetLocaleKeysByIndex(int index0)
        {
            if(_ins_LocaleKeys == null)
                GetLocaleKeys();
            if( index0 >= 0 && index0 < _ins_LocaleKeys.DataLength )
                return _ins_LocaleKeys._Data[index0];
            return null;
        }
        public static List<TableLocaleKeys> GetLocaleKeysAllData()
        {
            if(_ins_LocaleKeys == null)
                GetLocaleKeys();
            return _ins_LocaleKeys._Data;
        }
        public static void ResetLocaleKeys()
        {
            TableLocaleKeys.ResetStatic();
            g_LocaleKeys = null;
            _ins_LocaleKeys = null;
        }
        public static int GetLocaleKeysDataCount()
        {
            if(g_LocaleKeys == null){
                GetLocaleKeys();
            }
            if(_ins_LocaleKeys != null){
                return _ins_LocaleKeys.DataLength;
            }
            return 0;
        }

        private static Tables_MidasDiamond _ins_MidasDiamond;
        private static Dictionary<int, TableMidasDiamond> g_MidasDiamond;
        public static Dictionary<int, TableMidasDiamond> MidasDiamond{ get{ return g_MidasDiamond; } }
        public static Dictionary<int, TableMidasDiamond> GetMidasDiamond()
        {
            if(g_MidasDiamond != null)
                return g_MidasDiamond;
            System.IO.BinaryReader bytes = GetBinaryReader("MidasDiamond");
            _ins_MidasDiamond = new Tables_MidasDiamond();
            _ins_MidasDiamond.Deserialize(bytes);
            bytes.Close();
            bytes = null;
            g_MidasDiamond = new Dictionary<int, TableMidasDiamond>(_ins_MidasDiamond.DataLength);
            var array = _ins_MidasDiamond._Data;
            for (int i = 0; i < array.Count; i++)
            {
                g_MidasDiamond.Add(array[i].getRecordId(), array[i]);
            }
            return g_MidasDiamond;
        }
        public static TableMidasDiamond GetMidasDiamondByID(int recordId)
        {
            if(g_MidasDiamond == null)
                GetMidasDiamond();
            if( g_MidasDiamond.ContainsKey(recordId))
                 return g_MidasDiamond[recordId];
            return null;
        }
        public static TableMidasDiamond GetMidasDiamondByIndex(int index0)
        {
            if(_ins_MidasDiamond == null)
                GetMidasDiamond();
            if( index0 >= 0 && index0 < _ins_MidasDiamond.DataLength )
                return _ins_MidasDiamond._Data[index0];
            return null;
        }
        public static List<TableMidasDiamond> GetMidasDiamondAllData()
        {
            if(_ins_MidasDiamond == null)
                GetMidasDiamond();
            return _ins_MidasDiamond._Data;
        }
        public static void ResetMidasDiamond()
        {
            TableMidasDiamond.ResetStatic();
            g_MidasDiamond = null;
            _ins_MidasDiamond = null;
        }
        public static int GetMidasDiamondDataCount()
        {
            if(g_MidasDiamond == null){
                GetMidasDiamond();
            }
            if(_ins_MidasDiamond != null){
                return _ins_MidasDiamond.DataLength;
            }
            return 0;
        }

        private static Tables_MidasItem _ins_MidasItem;
        private static Dictionary<int, TableMidasItem> g_MidasItem;
        public static Dictionary<int, TableMidasItem> MidasItem{ get{ return g_MidasItem; } }
        public static Dictionary<int, TableMidasItem> GetMidasItem()
        {
            if(g_MidasItem != null)
                return g_MidasItem;
            System.IO.BinaryReader bytes = GetBinaryReader("MidasItem");
            _ins_MidasItem = new Tables_MidasItem();
            _ins_MidasItem.Deserialize(bytes);
            bytes.Close();
            bytes = null;
            g_MidasItem = new Dictionary<int, TableMidasItem>(_ins_MidasItem.DataLength);
            var array = _ins_MidasItem._Data;
            for (int i = 0; i < array.Count; i++)
            {
                g_MidasItem.Add(array[i].getRecordId(), array[i]);
            }
            return g_MidasItem;
        }
        public static TableMidasItem GetMidasItemByID(int recordId)
        {
            if(g_MidasItem == null)
                GetMidasItem();
            if( g_MidasItem.ContainsKey(recordId))
                 return g_MidasItem[recordId];
            return null;
        }
        public static TableMidasItem GetMidasItemByIndex(int index0)
        {
            if(_ins_MidasItem == null)
                GetMidasItem();
            if( index0 >= 0 && index0 < _ins_MidasItem.DataLength )
                return _ins_MidasItem._Data[index0];
            return null;
        }
        public static List<TableMidasItem> GetMidasItemAllData()
        {
            if(_ins_MidasItem == null)
                GetMidasItem();
            return _ins_MidasItem._Data;
        }
        public static void ResetMidasItem()
        {
            TableMidasItem.ResetStatic();
            g_MidasItem = null;
            _ins_MidasItem = null;
        }
        public static int GetMidasItemDataCount()
        {
            if(g_MidasItem == null){
                GetMidasItem();
            }
            if(_ins_MidasItem != null){
                return _ins_MidasItem.DataLength;
            }
            return 0;
        }

        private static Tables_Payment _ins_Payment;
        private static Dictionary<int, TablePayment> g_Payment;
        public static Dictionary<int, TablePayment> Payment{ get{ return g_Payment; } }
        public static Dictionary<int, TablePayment> GetPayment()
        {
            if(g_Payment != null)
                return g_Payment;
            System.IO.BinaryReader bytes = GetBinaryReader("Payment");
            _ins_Payment = new Tables_Payment();
            _ins_Payment.Deserialize(bytes);
            bytes.Close();
            bytes = null;
            g_Payment = new Dictionary<int, TablePayment>(_ins_Payment.DataLength);
            var array = _ins_Payment._Data;
            for (int i = 0; i < array.Count; i++)
            {
                g_Payment.Add(array[i].getRecordId(), array[i]);
            }
            return g_Payment;
        }
        public static TablePayment GetPaymentByID(int recordId)
        {
            if(g_Payment == null)
                GetPayment();
            if( g_Payment.ContainsKey(recordId))
                 return g_Payment[recordId];
            return null;
        }
        public static TablePayment GetPaymentByIndex(int index0)
        {
            if(_ins_Payment == null)
                GetPayment();
            if( index0 >= 0 && index0 < _ins_Payment.DataLength )
                return _ins_Payment._Data[index0];
            return null;
        }
        public static List<TablePayment> GetPaymentAllData()
        {
            if(_ins_Payment == null)
                GetPayment();
            return _ins_Payment._Data;
        }
        public static void ResetPayment()
        {
            TablePayment.ResetStatic();
            g_Payment = null;
            _ins_Payment = null;
        }
        public static int GetPaymentDataCount()
        {
            if(g_Payment == null){
                GetPayment();
            }
            if(_ins_Payment != null){
                return _ins_Payment.DataLength;
            }
            return 0;
        }

        private static Tables_PlayerBaseAttr _ins_PlayerBaseAttr;
        private static Dictionary<int, TablePlayerBaseAttr> g_PlayerBaseAttr;
        public static Dictionary<int, TablePlayerBaseAttr> PlayerBaseAttr{ get{ return g_PlayerBaseAttr; } }
        public static Dictionary<int, TablePlayerBaseAttr> GetPlayerBaseAttr()
        {
            if(g_PlayerBaseAttr != null)
                return g_PlayerBaseAttr;
            System.IO.BinaryReader bytes = GetBinaryReader("PlayerBaseAttr");
            _ins_PlayerBaseAttr = new Tables_PlayerBaseAttr();
            _ins_PlayerBaseAttr.Deserialize(bytes);
            bytes.Close();
            bytes = null;
            g_PlayerBaseAttr = new Dictionary<int, TablePlayerBaseAttr>(_ins_PlayerBaseAttr.DataLength);
            var array = _ins_PlayerBaseAttr._Data;
            for (int i = 0; i < array.Count; i++)
            {
                g_PlayerBaseAttr.Add(array[i].getRecordId(), array[i]);
            }
            return g_PlayerBaseAttr;
        }
        public static TablePlayerBaseAttr GetPlayerBaseAttrByID(int recordId)
        {
            if(g_PlayerBaseAttr == null)
                GetPlayerBaseAttr();
            if( g_PlayerBaseAttr.ContainsKey(recordId))
                 return g_PlayerBaseAttr[recordId];
            return null;
        }
        public static TablePlayerBaseAttr GetPlayerBaseAttrByIndex(int index0)
        {
            if(_ins_PlayerBaseAttr == null)
                GetPlayerBaseAttr();
            if( index0 >= 0 && index0 < _ins_PlayerBaseAttr.DataLength )
                return _ins_PlayerBaseAttr._Data[index0];
            return null;
        }
        public static List<TablePlayerBaseAttr> GetPlayerBaseAttrAllData()
        {
            if(_ins_PlayerBaseAttr == null)
                GetPlayerBaseAttr();
            return _ins_PlayerBaseAttr._Data;
        }
        public static void ResetPlayerBaseAttr()
        {
            TablePlayerBaseAttr.ResetStatic();
            g_PlayerBaseAttr = null;
            _ins_PlayerBaseAttr = null;
        }
        public static int GetPlayerBaseAttrDataCount()
        {
            if(g_PlayerBaseAttr == null){
                GetPlayerBaseAttr();
            }
            if(_ins_PlayerBaseAttr != null){
                return _ins_PlayerBaseAttr.DataLength;
            }
            return 0;
        }

        private static Tables_PopUIPriority _ins_PopUIPriority;
        private static Dictionary<int, TablePopUIPriority> g_PopUIPriority;
        public static Dictionary<int, TablePopUIPriority> PopUIPriority{ get{ return g_PopUIPriority; } }
        public static Dictionary<int, TablePopUIPriority> GetPopUIPriority()
        {
            if(g_PopUIPriority != null)
                return g_PopUIPriority;
            System.IO.BinaryReader bytes = GetBinaryReader("PopUIPriority");
            _ins_PopUIPriority = new Tables_PopUIPriority();
            _ins_PopUIPriority.Deserialize(bytes);
            bytes.Close();
            bytes = null;
            g_PopUIPriority = new Dictionary<int, TablePopUIPriority>(_ins_PopUIPriority.DataLength);
            var array = _ins_PopUIPriority._Data;
            for (int i = 0; i < array.Count; i++)
            {
                g_PopUIPriority.Add(array[i].getRecordId(), array[i]);
            }
            return g_PopUIPriority;
        }
        public static TablePopUIPriority GetPopUIPriorityByID(int recordId)
        {
            if(g_PopUIPriority == null)
                GetPopUIPriority();
            if( g_PopUIPriority.ContainsKey(recordId))
                 return g_PopUIPriority[recordId];
            return null;
        }
        public static TablePopUIPriority GetPopUIPriorityByIndex(int index0)
        {
            if(_ins_PopUIPriority == null)
                GetPopUIPriority();
            if( index0 >= 0 && index0 < _ins_PopUIPriority.DataLength )
                return _ins_PopUIPriority._Data[index0];
            return null;
        }
        public static List<TablePopUIPriority> GetPopUIPriorityAllData()
        {
            if(_ins_PopUIPriority == null)
                GetPopUIPriority();
            return _ins_PopUIPriority._Data;
        }
        public static void ResetPopUIPriority()
        {
            TablePopUIPriority.ResetStatic();
            g_PopUIPriority = null;
            _ins_PopUIPriority = null;
        }
        public static int GetPopUIPriorityDataCount()
        {
            if(g_PopUIPriority == null){
                GetPopUIPriority();
            }
            if(_ins_PopUIPriority != null){
                return _ins_PopUIPriority.DataLength;
            }
            return 0;
        }

        private static Tables_ServerList _ins_ServerList;
        private static Dictionary<int, TableServerList> g_ServerList;
        public static Dictionary<int, TableServerList> ServerList{ get{ return g_ServerList; } }
        public static Dictionary<int, TableServerList> GetServerList()
        {
            if(g_ServerList != null)
                return g_ServerList;
            System.IO.BinaryReader bytes = GetBinaryReader("ServerList");
            _ins_ServerList = new Tables_ServerList();
            _ins_ServerList.Deserialize(bytes);
            bytes.Close();
            bytes = null;
            g_ServerList = new Dictionary<int, TableServerList>(_ins_ServerList.DataLength);
            var array = _ins_ServerList._Data;
            for (int i = 0; i < array.Count; i++)
            {
                g_ServerList.Add(array[i].getRecordId(), array[i]);
            }
            return g_ServerList;
        }
        public static TableServerList GetServerListByID(int recordId)
        {
            if(g_ServerList == null)
                GetServerList();
            if( g_ServerList.ContainsKey(recordId))
                 return g_ServerList[recordId];
            return null;
        }
        public static TableServerList GetServerListByIndex(int index0)
        {
            if(_ins_ServerList == null)
                GetServerList();
            if( index0 >= 0 && index0 < _ins_ServerList.DataLength )
                return _ins_ServerList._Data[index0];
            return null;
        }
        public static List<TableServerList> GetServerListAllData()
        {
            if(_ins_ServerList == null)
                GetServerList();
            return _ins_ServerList._Data;
        }
        public static void ResetServerList()
        {
            TableServerList.ResetStatic();
            g_ServerList = null;
            _ins_ServerList = null;
        }
        public static int GetServerListDataCount()
        {
            if(g_ServerList == null){
                GetServerList();
            }
            if(_ins_ServerList != null){
                return _ins_ServerList.DataLength;
            }
            return 0;
        }

        private static Tables_SoundLocale _ins_SoundLocale;
        private static Dictionary<int, TableSoundLocale> g_SoundLocale;
        public static Dictionary<int, TableSoundLocale> SoundLocale{ get{ return g_SoundLocale; } }
        public static Dictionary<int, TableSoundLocale> GetSoundLocale()
        {
            if(g_SoundLocale != null)
                return g_SoundLocale;
            System.IO.BinaryReader bytes = GetBinaryReader("SoundLocale");
            _ins_SoundLocale = new Tables_SoundLocale();
            _ins_SoundLocale.Deserialize(bytes);
            bytes.Close();
            bytes = null;
            g_SoundLocale = new Dictionary<int, TableSoundLocale>(_ins_SoundLocale.DataLength);
            var array = _ins_SoundLocale._Data;
            for (int i = 0; i < array.Count; i++)
            {
                g_SoundLocale.Add(array[i].getRecordId(), array[i]);
            }
            return g_SoundLocale;
        }
        public static TableSoundLocale GetSoundLocaleByID(int recordId)
        {
            if(g_SoundLocale == null)
                GetSoundLocale();
            if( g_SoundLocale.ContainsKey(recordId))
                 return g_SoundLocale[recordId];
            return null;
        }
        public static TableSoundLocale GetSoundLocaleByIndex(int index0)
        {
            if(_ins_SoundLocale == null)
                GetSoundLocale();
            if( index0 >= 0 && index0 < _ins_SoundLocale.DataLength )
                return _ins_SoundLocale._Data[index0];
            return null;
        }
        public static List<TableSoundLocale> GetSoundLocaleAllData()
        {
            if(_ins_SoundLocale == null)
                GetSoundLocale();
            return _ins_SoundLocale._Data;
        }
        public static void ResetSoundLocale()
        {
            TableSoundLocale.ResetStatic();
            g_SoundLocale = null;
            _ins_SoundLocale = null;
        }
        public static int GetSoundLocaleDataCount()
        {
            if(g_SoundLocale == null){
                GetSoundLocale();
            }
            if(_ins_SoundLocale != null){
                return _ins_SoundLocale.DataLength;
            }
            return 0;
        }

        private static Tables_SoundMedia _ins_SoundMedia;
        private static Dictionary<int, TableSoundMedia> g_SoundMedia;
        public static Dictionary<int, TableSoundMedia> SoundMedia{ get{ return g_SoundMedia; } }
        public static Dictionary<int, TableSoundMedia> GetSoundMedia()
        {
            if(g_SoundMedia != null)
                return g_SoundMedia;
            System.IO.BinaryReader bytes = GetBinaryReader("SoundMedia");
            _ins_SoundMedia = new Tables_SoundMedia();
            _ins_SoundMedia.Deserialize(bytes);
            bytes.Close();
            bytes = null;
            g_SoundMedia = new Dictionary<int, TableSoundMedia>(_ins_SoundMedia.DataLength);
            var array = _ins_SoundMedia._Data;
            for (int i = 0; i < array.Count; i++)
            {
                g_SoundMedia.Add(array[i].getRecordId(), array[i]);
            }
            return g_SoundMedia;
        }
        public static TableSoundMedia GetSoundMediaByID(int recordId)
        {
            if(g_SoundMedia == null)
                GetSoundMedia();
            if( g_SoundMedia.ContainsKey(recordId))
                 return g_SoundMedia[recordId];
            return null;
        }
        public static TableSoundMedia GetSoundMediaByIndex(int index0)
        {
            if(_ins_SoundMedia == null)
                GetSoundMedia();
            if( index0 >= 0 && index0 < _ins_SoundMedia.DataLength )
                return _ins_SoundMedia._Data[index0];
            return null;
        }
        public static List<TableSoundMedia> GetSoundMediaAllData()
        {
            if(_ins_SoundMedia == null)
                GetSoundMedia();
            return _ins_SoundMedia._Data;
        }
        public static void ResetSoundMedia()
        {
            TableSoundMedia.ResetStatic();
            g_SoundMedia = null;
            _ins_SoundMedia = null;
        }
        public static int GetSoundMediaDataCount()
        {
            if(g_SoundMedia == null){
                GetSoundMedia();
            }
            if(_ins_SoundMedia != null){
                return _ins_SoundMedia.DataLength;
            }
            return 0;
        }

        private static Tables_SoundMusic _ins_SoundMusic;
        private static Dictionary<int, TableSoundMusic> g_SoundMusic;
        public static Dictionary<int, TableSoundMusic> SoundMusic{ get{ return g_SoundMusic; } }
        public static Dictionary<int, TableSoundMusic> GetSoundMusic()
        {
            if(g_SoundMusic != null)
                return g_SoundMusic;
            System.IO.BinaryReader bytes = GetBinaryReader("SoundMusic");
            _ins_SoundMusic = new Tables_SoundMusic();
            _ins_SoundMusic.Deserialize(bytes);
            bytes.Close();
            bytes = null;
            g_SoundMusic = new Dictionary<int, TableSoundMusic>(_ins_SoundMusic.DataLength);
            var array = _ins_SoundMusic._Data;
            for (int i = 0; i < array.Count; i++)
            {
                g_SoundMusic.Add(array[i].getRecordId(), array[i]);
            }
            return g_SoundMusic;
        }
        public static TableSoundMusic GetSoundMusicByID(int recordId)
        {
            if(g_SoundMusic == null)
                GetSoundMusic();
            if( g_SoundMusic.ContainsKey(recordId))
                 return g_SoundMusic[recordId];
            return null;
        }
        public static TableSoundMusic GetSoundMusicByIndex(int index0)
        {
            if(_ins_SoundMusic == null)
                GetSoundMusic();
            if( index0 >= 0 && index0 < _ins_SoundMusic.DataLength )
                return _ins_SoundMusic._Data[index0];
            return null;
        }
        public static List<TableSoundMusic> GetSoundMusicAllData()
        {
            if(_ins_SoundMusic == null)
                GetSoundMusic();
            return _ins_SoundMusic._Data;
        }
        public static void ResetSoundMusic()
        {
            TableSoundMusic.ResetStatic();
            g_SoundMusic = null;
            _ins_SoundMusic = null;
        }
        public static int GetSoundMusicDataCount()
        {
            if(g_SoundMusic == null){
                GetSoundMusic();
            }
            if(_ins_SoundMusic != null){
                return _ins_SoundMusic.DataLength;
            }
            return 0;
        }

        private static Tables_SoundSFX _ins_SoundSFX;
        private static Dictionary<int, TableSoundSFX> g_SoundSFX;
        public static Dictionary<int, TableSoundSFX> SoundSFX{ get{ return g_SoundSFX; } }
        public static Dictionary<int, TableSoundSFX> GetSoundSFX()
        {
            if(g_SoundSFX != null)
                return g_SoundSFX;
            System.IO.BinaryReader bytes = GetBinaryReader("SoundSFX");
            _ins_SoundSFX = new Tables_SoundSFX();
            _ins_SoundSFX.Deserialize(bytes);
            bytes.Close();
            bytes = null;
            g_SoundSFX = new Dictionary<int, TableSoundSFX>(_ins_SoundSFX.DataLength);
            var array = _ins_SoundSFX._Data;
            for (int i = 0; i < array.Count; i++)
            {
                g_SoundSFX.Add(array[i].getRecordId(), array[i]);
            }
            return g_SoundSFX;
        }
        public static TableSoundSFX GetSoundSFXByID(int recordId)
        {
            if(g_SoundSFX == null)
                GetSoundSFX();
            if( g_SoundSFX.ContainsKey(recordId))
                 return g_SoundSFX[recordId];
            return null;
        }
        public static TableSoundSFX GetSoundSFXByIndex(int index0)
        {
            if(_ins_SoundSFX == null)
                GetSoundSFX();
            if( index0 >= 0 && index0 < _ins_SoundSFX.DataLength )
                return _ins_SoundSFX._Data[index0];
            return null;
        }
        public static List<TableSoundSFX> GetSoundSFXAllData()
        {
            if(_ins_SoundSFX == null)
                GetSoundSFX();
            return _ins_SoundSFX._Data;
        }
        public static void ResetSoundSFX()
        {
            TableSoundSFX.ResetStatic();
            g_SoundSFX = null;
            _ins_SoundSFX = null;
        }
        public static int GetSoundSFXDataCount()
        {
            if(g_SoundSFX == null){
                GetSoundSFX();
            }
            if(_ins_SoundSFX != null){
                return _ins_SoundSFX.DataLength;
            }
            return 0;
        }

        private static Tables_SoundVoice _ins_SoundVoice;
        private static Dictionary<int, TableSoundVoice> g_SoundVoice;
        public static Dictionary<int, TableSoundVoice> SoundVoice{ get{ return g_SoundVoice; } }
        public static Dictionary<int, TableSoundVoice> GetSoundVoice()
        {
            if(g_SoundVoice != null)
                return g_SoundVoice;
            System.IO.BinaryReader bytes = GetBinaryReader("SoundVoice");
            _ins_SoundVoice = new Tables_SoundVoice();
            _ins_SoundVoice.Deserialize(bytes);
            bytes.Close();
            bytes = null;
            g_SoundVoice = new Dictionary<int, TableSoundVoice>(_ins_SoundVoice.DataLength);
            var array = _ins_SoundVoice._Data;
            for (int i = 0; i < array.Count; i++)
            {
                g_SoundVoice.Add(array[i].getRecordId(), array[i]);
            }
            return g_SoundVoice;
        }
        public static TableSoundVoice GetSoundVoiceByID(int recordId)
        {
            if(g_SoundVoice == null)
                GetSoundVoice();
            if( g_SoundVoice.ContainsKey(recordId))
                 return g_SoundVoice[recordId];
            return null;
        }
        public static TableSoundVoice GetSoundVoiceByIndex(int index0)
        {
            if(_ins_SoundVoice == null)
                GetSoundVoice();
            if( index0 >= 0 && index0 < _ins_SoundVoice.DataLength )
                return _ins_SoundVoice._Data[index0];
            return null;
        }
        public static List<TableSoundVoice> GetSoundVoiceAllData()
        {
            if(_ins_SoundVoice == null)
                GetSoundVoice();
            return _ins_SoundVoice._Data;
        }
        public static void ResetSoundVoice()
        {
            TableSoundVoice.ResetStatic();
            g_SoundVoice = null;
            _ins_SoundVoice = null;
        }
        public static int GetSoundVoiceDataCount()
        {
            if(g_SoundVoice == null){
                GetSoundVoice();
            }
            if(_ins_SoundVoice != null){
                return _ins_SoundVoice.DataLength;
            }
            return 0;
        }

        private static Tables_UIFontColor _ins_UIFontColor;
        private static Dictionary<int, TableUIFontColor> g_UIFontColor;
        public static Dictionary<int, TableUIFontColor> UIFontColor{ get{ return g_UIFontColor; } }
        public static Dictionary<int, TableUIFontColor> GetUIFontColor()
        {
            if(g_UIFontColor != null)
                return g_UIFontColor;
            System.IO.BinaryReader bytes = GetBinaryReader("UIFontColor");
            _ins_UIFontColor = new Tables_UIFontColor();
            _ins_UIFontColor.Deserialize(bytes);
            bytes.Close();
            bytes = null;
            g_UIFontColor = new Dictionary<int, TableUIFontColor>(_ins_UIFontColor.DataLength);
            var array = _ins_UIFontColor._Data;
            for (int i = 0; i < array.Count; i++)
            {
                g_UIFontColor.Add(array[i].getRecordId(), array[i]);
            }
            return g_UIFontColor;
        }
        public static TableUIFontColor GetUIFontColorByID(int recordId)
        {
            if(g_UIFontColor == null)
                GetUIFontColor();
            if( g_UIFontColor.ContainsKey(recordId))
                 return g_UIFontColor[recordId];
            return null;
        }
        public static TableUIFontColor GetUIFontColorByIndex(int index0)
        {
            if(_ins_UIFontColor == null)
                GetUIFontColor();
            if( index0 >= 0 && index0 < _ins_UIFontColor.DataLength )
                return _ins_UIFontColor._Data[index0];
            return null;
        }
        public static List<TableUIFontColor> GetUIFontColorAllData()
        {
            if(_ins_UIFontColor == null)
                GetUIFontColor();
            return _ins_UIFontColor._Data;
        }
        public static void ResetUIFontColor()
        {
            TableUIFontColor.ResetStatic();
            g_UIFontColor = null;
            _ins_UIFontColor = null;
        }
        public static int GetUIFontColorDataCount()
        {
            if(g_UIFontColor == null){
                GetUIFontColor();
            }
            if(_ins_UIFontColor != null){
                return _ins_UIFontColor.DataLength;
            }
            return 0;
        }

        private static Tables_UIFontType _ins_UIFontType;
        private static Dictionary<int, TableUIFontType> g_UIFontType;
        public static Dictionary<int, TableUIFontType> UIFontType{ get{ return g_UIFontType; } }
        public static Dictionary<int, TableUIFontType> GetUIFontType()
        {
            if(g_UIFontType != null)
                return g_UIFontType;
            System.IO.BinaryReader bytes = GetBinaryReader("UIFontType");
            _ins_UIFontType = new Tables_UIFontType();
            _ins_UIFontType.Deserialize(bytes);
            bytes.Close();
            bytes = null;
            g_UIFontType = new Dictionary<int, TableUIFontType>(_ins_UIFontType.DataLength);
            var array = _ins_UIFontType._Data;
            for (int i = 0; i < array.Count; i++)
            {
                g_UIFontType.Add(array[i].getRecordId(), array[i]);
            }
            return g_UIFontType;
        }
        public static TableUIFontType GetUIFontTypeByID(int recordId)
        {
            if(g_UIFontType == null)
                GetUIFontType();
            if( g_UIFontType.ContainsKey(recordId))
                 return g_UIFontType[recordId];
            return null;
        }
        public static TableUIFontType GetUIFontTypeByIndex(int index0)
        {
            if(_ins_UIFontType == null)
                GetUIFontType();
            if( index0 >= 0 && index0 < _ins_UIFontType.DataLength )
                return _ins_UIFontType._Data[index0];
            return null;
        }
        public static List<TableUIFontType> GetUIFontTypeAllData()
        {
            if(_ins_UIFontType == null)
                GetUIFontType();
            return _ins_UIFontType._Data;
        }
        public static void ResetUIFontType()
        {
            TableUIFontType.ResetStatic();
            g_UIFontType = null;
            _ins_UIFontType = null;
        }
        public static int GetUIFontTypeDataCount()
        {
            if(g_UIFontType == null){
                GetUIFontType();
            }
            if(_ins_UIFontType != null){
                return _ins_UIFontType.DataLength;
            }
            return 0;
        }

        private static Tables_UILogicManager _ins_UILogicManager;
        private static Dictionary<int, TableUILogicManager> g_UILogicManager;
        public static Dictionary<int, TableUILogicManager> UILogicManager{ get{ return g_UILogicManager; } }
        public static Dictionary<int, TableUILogicManager> GetUILogicManager()
        {
            if(g_UILogicManager != null)
                return g_UILogicManager;
            System.IO.BinaryReader bytes = GetBinaryReader("UILogicManager");
            _ins_UILogicManager = new Tables_UILogicManager();
            _ins_UILogicManager.Deserialize(bytes);
            bytes.Close();
            bytes = null;
            g_UILogicManager = new Dictionary<int, TableUILogicManager>(_ins_UILogicManager.DataLength);
            var array = _ins_UILogicManager._Data;
            for (int i = 0; i < array.Count; i++)
            {
                g_UILogicManager.Add(array[i].getRecordId(), array[i]);
            }
            return g_UILogicManager;
        }
        public static TableUILogicManager GetUILogicManagerByID(int recordId)
        {
            if(g_UILogicManager == null)
                GetUILogicManager();
            if( g_UILogicManager.ContainsKey(recordId))
                 return g_UILogicManager[recordId];
            return null;
        }
        public static TableUILogicManager GetUILogicManagerByIndex(int index0)
        {
            if(_ins_UILogicManager == null)
                GetUILogicManager();
            if( index0 >= 0 && index0 < _ins_UILogicManager.DataLength )
                return _ins_UILogicManager._Data[index0];
            return null;
        }
        public static List<TableUILogicManager> GetUILogicManagerAllData()
        {
            if(_ins_UILogicManager == null)
                GetUILogicManager();
            return _ins_UILogicManager._Data;
        }
        public static void ResetUILogicManager()
        {
            TableUILogicManager.ResetStatic();
            g_UILogicManager = null;
            _ins_UILogicManager = null;
        }
        public static int GetUILogicManagerDataCount()
        {
            if(g_UILogicManager == null){
                GetUILogicManager();
            }
            if(_ins_UILogicManager != null){
                return _ins_UILogicManager.DataLength;
            }
            return 0;
        }

        private static Tables_UnicodeRegex _ins_UnicodeRegex;
        private static Dictionary<int, TableUnicodeRegex> g_UnicodeRegex;
        public static Dictionary<int, TableUnicodeRegex> UnicodeRegex{ get{ return g_UnicodeRegex; } }
        public static Dictionary<int, TableUnicodeRegex> GetUnicodeRegex()
        {
            if(g_UnicodeRegex != null)
                return g_UnicodeRegex;
            System.IO.BinaryReader bytes = GetBinaryReader("UnicodeRegex");
            _ins_UnicodeRegex = new Tables_UnicodeRegex();
            _ins_UnicodeRegex.Deserialize(bytes);
            bytes.Close();
            bytes = null;
            g_UnicodeRegex = new Dictionary<int, TableUnicodeRegex>(_ins_UnicodeRegex.DataLength);
            var array = _ins_UnicodeRegex._Data;
            for (int i = 0; i < array.Count; i++)
            {
                g_UnicodeRegex.Add(array[i].getRecordId(), array[i]);
            }
            return g_UnicodeRegex;
        }
        public static TableUnicodeRegex GetUnicodeRegexByID(int recordId)
        {
            if(g_UnicodeRegex == null)
                GetUnicodeRegex();
            if( g_UnicodeRegex.ContainsKey(recordId))
                 return g_UnicodeRegex[recordId];
            return null;
        }
        public static TableUnicodeRegex GetUnicodeRegexByIndex(int index0)
        {
            if(_ins_UnicodeRegex == null)
                GetUnicodeRegex();
            if( index0 >= 0 && index0 < _ins_UnicodeRegex.DataLength )
                return _ins_UnicodeRegex._Data[index0];
            return null;
        }
        public static List<TableUnicodeRegex> GetUnicodeRegexAllData()
        {
            if(_ins_UnicodeRegex == null)
                GetUnicodeRegex();
            return _ins_UnicodeRegex._Data;
        }
        public static void ResetUnicodeRegex()
        {
            TableUnicodeRegex.ResetStatic();
            g_UnicodeRegex = null;
            _ins_UnicodeRegex = null;
        }
        public static int GetUnicodeRegexDataCount()
        {
            if(g_UnicodeRegex == null){
                GetUnicodeRegex();
            }
            if(_ins_UnicodeRegex != null){
                return _ins_UnicodeRegex.DataLength;
            }
            return 0;
        }


    }
}
