using HotFix_Project;
using GameFramework.Base;
using GameFramework.Core;
using GameFramework.Logic;
using UnityEngine;

namespace Game.Core
{
    using System.Collections.Generic;
	using System.IO;
    
    public partial class TableManagerEx
    {
        public static System.Func<string, byte[]> LoadFunc = filename =>
        {
#if UNITY_EDITOR
            UnityEngine.TextAsset ass = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.TextAsset>("Assets/GameResource/Tables/" + filename + ".bytes");
            if (ass == null)
            {
	            return null;
            }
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
			GameLog.Log("TableManagerEx.GetAllData() " + timeSpan.TotalMilliseconds + "ms");
        }
        
        public static void InitAll()
        {
			GetGameConfig(); 
        }
    
        public static void ResetAll()
        {
			ResetGameConfig();
        }
        
        private static Tables_GameConfig _ins_GameConfig;
        private static Dictionary<int, TableGameConfig> g_GameConfig;
        public static Dictionary<int, TableGameConfig> GameConfig{ get{ return g_GameConfig; } }
        public static Dictionary<int, TableGameConfig> GetGameConfig()
        {
            if(g_GameConfig != null)
                return g_GameConfig;
            System.IO.BinaryReader bytes = GetBinaryReader("GameConfig");
            _ins_GameConfig = new Tables_GameConfig();
            _ins_GameConfig.Deserialize(bytes);
            bytes.Close();
            bytes = null;
            g_GameConfig = new Dictionary<int, TableGameConfig>(_ins_GameConfig.DataLength);
            var array = _ins_GameConfig._Data;
            for (int i = 0; i < array.Count; i++)
            {
                g_GameConfig.Add(array[i].getRecordId(), array[i]);
            }
            return g_GameConfig;
        }
        public static TableGameConfig GetGameConfigByID(int recordId)
        {
            if(g_GameConfig == null)
                GetGameConfig();
            if( g_GameConfig.ContainsKey(recordId))
                 return g_GameConfig[recordId];
            return null;
        }
        public static TableGameConfig GetGameConfigByIndex(int index0)
        {
            if(_ins_GameConfig == null)
                GetGameConfig();
            if( index0 >= 0 && index0 < _ins_GameConfig.DataLength )
                return _ins_GameConfig._Data[index0];
            return null;
        }
        public static List<TableGameConfig> GetGameConfigAllData()
        {
            if(_ins_GameConfig == null)
                GetGameConfig();
            return _ins_GameConfig._Data;
        }
        public static void ResetGameConfig()
        {
            TableGameConfig.ResetStatic();
            g_GameConfig = null;
            _ins_GameConfig = null;
        }
        public static int GetGameConfigDataCount()
        {
            if(g_GameConfig == null){
                GetGameConfig();
            }
            if(_ins_GameConfig != null){
                return _ins_GameConfig.DataLength;
            }
            return 0;
        }

    }
}
