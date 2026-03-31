using UnityEngine;
using System.Collections.Generic;
using GameFramework.Core;

namespace GameFramework.Logic
{
    public sealed class DynamicLoadSpriteInfo
    {
        #region ============== 字段，属性定义 ======================
        private Sprite SpriteAsset { get; set; }

        private HashSet<Object> m_DisImages { get; set; }
        #endregion

        /// <summary>
        /// 初始化操作， 先加载AB，然后通过AB的异步加载接口LoadAssetAsync加载资源，并缓存起来。最后给参数直接赋值。
        /// </summary>
        /// <param name="imgName">资源名称</param>
        /// <param name="distImg">目标显示对象</param>
        public bool Init(string imgName, GameImage distImg)
        {
			//distImg.sprite = null;
			if (null == distImg) return false;
			 if (null == m_DisImages) m_DisImages = new HashSet<Object>();
			 //20231128 QYK  循环列表时   单个物体ObjectA   会被  多个DynamicLoadSpriteInfo 里的 DisImages同时持有  下方OnFinished 循环赋值是导致显示异常   先注掉
			// DisImages.Add(distImg);
			// res todo
			// SpriteAsset = AssetBundleSystem.Inst.LoadAssetFromAB<Sprite>(GameAssetType.SingleSpriteImage, imgName, imgName);
			if (null == SpriteAsset) return false;
			distImg.sprite = SpriteAsset;
            return true;
        }

        public void InitAsync(string imgName, GameImage distImg)
        {
			//distImg.sprite = null;
            if (null == distImg) return;
			if (null == m_DisImages) m_DisImages = new HashSet<Object>();
			m_DisImages.Add(distImg);
			// res todo
            // AssetBundleSystem.Inst.LoadAssetAsyncFromAB<Sprite>(GameAssetType.SingleSpriteImage, imgName, imgName, OnFinished, null);
        }
        public void InitAsync(string imgName, SpriteRenderer distImg)
        {
	        //distImg.sprite = null;
	        if (null == distImg) return;
	        if (null == m_DisImages) m_DisImages = new HashSet<Object>();
	        m_DisImages.Add(distImg);
	        // res todo
	        // AssetBundleSystem.Inst.LoadAssetAsyncFromAB<Sprite>(GameAssetType.SingleSpriteImage, imgName, imgName, OnFinished, null);
        }

		public int GetDisImagesCount()
		{
			if (null == m_DisImages) return 0;
			return m_DisImages.Count;
		}


		public int TryGetInvideImage()
        {
            if (null == m_DisImages) return 0;
            int removeCount = m_DisImages.RemoveWhere(a => a == null);
            return removeCount;
        }

		public bool RemoveGameImage(Object distImg)
		{
			if (null == m_DisImages) return false;
			if (m_DisImages.Contains(distImg))
			{
				m_DisImages.Remove(distImg);
				return true;
			}
			return false;
		}

		public void Clear()
		{
			SpriteAsset = null;
			m_DisImages.Clear();
		}


		private void OnFinished(UnityEngine.Object obj, string abName, string assetName, System.Object param)
        {
            if (null == obj)
            {
                GameLog.LogError("obj is null" + abName);
                return;
            }
			SpriteAsset = (obj as Sprite);
			foreach (var item in m_DisImages)
            {
                if (null != item)
                {
					if (item is GameImage)
					{
						((GameImage)item).sprite = SpriteAsset;
                      
                    }
					else if (item is SpriteRenderer)
					{
						((SpriteRenderer) item).sprite = SpriteAsset;
					}
					else
					{
						GameLog.LogError("错误信息" + assetName + " == ");
					}
                }
            }
        }
    }
}
