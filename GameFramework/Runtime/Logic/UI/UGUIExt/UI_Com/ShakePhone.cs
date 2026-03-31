using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using GameFramework.Core;

namespace GameFramework.Logic
{

	public class ShakePhone : MonoBehaviour
	{
		public static void CreateShakePhone(Action action)
		{
			GameObject obj = GameMainController.Inst.gameObject;
			if (obj != null)
			{
				ShakePhone shakePhone = obj.GetComponent<ShakePhone>();
				if (shakePhone == null)
				{
					shakePhone = obj.AddComponent<ShakePhone>();
				}

				shakePhone.shakeCallBack = action;

				GameLog.Log("tianpeng: 创建 shakePhone");
			}
		}

		public static void RemoveShakePhone()
		{
			GameObject obj = GameMainController.Inst.gameObject;
			if (obj != null)
			{
				ShakePhone shakePhone = obj.GetComponent<ShakePhone>();
				if (shakePhone != null)
				{
					GameObject.Destroy(shakePhone);

					GameLog.Log("tianpeng: 销毁 shakePhone");
				}
			}
		}

		Coroutine _coroutine;
		private bool _isShake; //触发了

		private bool _canShake = true; //可以晃动

		//private WaitForEndOfFrame _endFrame = new WaitForEndOfFrame();
		private WaitForSeconds _forSeconds = new WaitForSeconds(5);
		private float _lastY;
		private float _lastX;
		private float _distance = 0.75f; //晃动大于这个距离
		public Action shakeCallBack;

		void Start()
		{
			if (_coroutine != null)
			{
				StopCoroutine(_coroutine);
			}

			_coroutine = StartCoroutine(ShakeCor());
		}

		System.Collections.IEnumerator ShakeCor()
		{
			while (true)
			{
				yield return null;
				GameLog.Log("正常 _endFrame" + Time.time);
				if (_canShake)
				{
					CheckShake();

					if (_isShake)
					{
						yield return _forSeconds;
						_isShake = false;
					}
				}
			}
		}

		private void CheckShake()
		{
			GameLog.Log(" _lastX: " + _lastX + "   _lastY: " + _lastY);
			float disX = Input.acceleration.x - _lastX;
			float disY = Input.acceleration.y - _lastY;
			_lastX = Input.acceleration.x;
			_lastY = Input.acceleration.y;

			GameLog.Log("disX: " + disX + "  disY: " + disY + "  当前x: " + Input.acceleration.x + "   当前Y：" +
			            Input.acceleration.y);

			//赋值必须在上面  不然  下次晃动时间 会直接触发 
			if (_isShake)
			{
				GameLog.Log("正在晃动 不能继续晃动");
				return;
			}

			if (disX > _distance || disY > _distance)
			{
				_isShake = true;

#if UNITY_ANDROID
            Handheld.Vibrate();
#endif
				shakeCallBack?.Invoke();
				_lastX = 0;
				_lastY = 0;
				GameLog.Log("晃动成功一次");
			}
		}

		//设置可以 晃动
		public void CanShake(bool boo)
		{
			_canShake = boo;
		}


		private void OnDestroy()
		{
			if (_coroutine != null)
			{
				StopCoroutine(_coroutine);
				_coroutine = null;
			}

			if (shakeCallBack != null)
			{
				shakeCallBack = null;
			}
		}
	}
}