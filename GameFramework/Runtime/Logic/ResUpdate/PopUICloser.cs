// using UnityEngine;
// using UnityEngine.UI;
// using GameFramework.Logic;
// using System.Collections.Generic;
// using System;
// using UnityEngine.EventSystems;
//
// namespace HotFix_Project
// {
//     /// <summary>
//     /// 用于处理点击关闭弹出UI的逻辑
//     /// </summary>
//     public class PopUICloser : MonoBehaviour
//     {
//         /// <summary>
//         /// 点击时不关闭的GameObject列表
//         /// </summary>
//         public List<GameObject> m_excludeObjects = new List<GameObject>();
//     
//         /// <summary>
//         /// 每帧检测点击事件
//         /// </summary>
//         void Update()
//         {
//             if (Input.GetMouseButtonDown(0)||(Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began))
//             {
//                 // Check if the mouse was clicked over a UI element
//                 GameObject go = GetObject();
//                 if (go != null && ContainsObject(go))
//                 {
//                     //GameLog.Info("Clicked on the UI :" + go.name);
//                 }
//                 else
//                 {
//                     gameObject.SetActive(false);
//                 }
//             }
//         }
//     
//         /// <summary>
//         /// 获取当前点击的GameObject
//         /// </summary>
//         /// <returns>点击到的GameObject，如果没有点击到UI则返回null</returns>
//         private GameObject GetObject()
//         {
//             PointerEventData eventDataCurrentPosition = new PointerEventData(EventSystem.current);
//             eventDataCurrentPosition.position = new Vector2
//                 (
// #if UNITY_EDITOR
//             Input.mousePosition.x, Input.mousePosition.y
// #elif UNITY_ANDROID || UNITY_IOS
//            Input.touchCount > 0 ? Input.GetTouch(0).position.x : 0, Input.touchCount > 0 ? Input.GetTouch(0).position.y : 0
// #endif
//             );
//             List<RaycastResult> results = new List<RaycastResult>();
//             EventSystem.current.RaycastAll(eventDataCurrentPosition, results);
//             if (results.Count > 0)
//             {
//                 return results[0].gameObject;
//             }
//             else
//             {
//                 return null;
//             }
//         }
//     
//         /// <summary>
//         /// 判断点击的GameObject是否在排除列表或其子对象中
//         /// </summary>
//         /// <param name="go">要判断的GameObject</param>
//         /// <returns>如果在排除列表或其子对象中返回true，否则返回false</returns>
//         private bool ContainsObject(GameObject go)
//         {
//             if (go == null)
//             {
//                 GameLog.LogWarning("PopUICloser: ContainsObject parameter go is null");
//                 return false;
//             }
//     
//             if (ContainsObject(gameObject, go))
//             {
//                 return true;
//             }
//     
//             GameObject excludeObj = null;
//             for (int i = 0, imax = m_excludeObjects.Count; i < imax; ++i)
//             {
//                 excludeObj = m_excludeObjects[i];
//                 if (excludeObj != null && ContainsObject(excludeObj, go))
//                 {
//                     return true;
//                 }
//             }
//     
//             return false;
//         }
//     
//         /// <summary>
//         /// 判断一个GameObject是否是另一个GameObject的子对象
//         /// </summary>
//         /// <param name="parentGO">父对象</param>
//         /// <param name="childGO">子对象</param>
//         /// <returns>如果是子对象返回true，否则返回false</returns>
//         public bool ContainsObject(GameObject parentGO, GameObject childGO)
//         {
//             if (parentGO == null || childGO == null)
//             {
//                 return false;
//             }
//     
//             Transform current = childGO.transform;
//             while (current != null)
//             {
//                 if (current == parentGO.transform)
//                 {
//                     return true;
//                 }
//                 current = current.parent;
//             }
//     
//             return false;
//         }
//     }
// }
