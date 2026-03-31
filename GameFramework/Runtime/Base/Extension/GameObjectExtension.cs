// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    GameObjectExtension.cs
// Time:        2021-06-24 04:47:23
// Author:      administrator
// Email:       administrator@cyou-inc.com
// Version:     v1.0.0
// Description: GameObject扩展实现。
// ========================================================================

using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// GameObject 扩展类
/// </summary>
public static class GameObjectExtension
{
    /// <summary>
    ///  泛型版本获取or添加组件。
    /// </summary>
    /// <param name="go">对象</param>
    /// <param name="type">组件类型</param>
    /// <returns>对象实例</returns>
    public static Component GetOrAddComponent(this GameObject go, System.Type type)
    {
        Component com = go.GetComponent(type);
        if (com == null)
        {
            com = go.AddComponent(type);
        }
        return com;
    }
    
    /// <summary>
    /// 获取or提添加组件。
    /// </summary>
    /// <param name="gameObject"></param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public static T GetOrAddComponent<T>(this GameObject gameObject) where T : Component
    {
        T component = gameObject.GetComponent<T>();
        if (component == null)
        {
            component = gameObject.AddComponent<T>();
        }

        return component;
    }
    
    /// <summary>
    /// 获取 GameObject 是否在场景中。
    /// </summary>
    /// <param name="gameObject"></param>
    /// <returns></returns>
    public static bool InScene(this GameObject gameObject)
    {
        return gameObject.scene.name != null;
    }

    /// <summary>
    /// 设置对象层级。
    /// </summary>
    /// <param name="go">对象</param>
    /// <param name="layer">层级</param>
    public static void SetLayer(this GameObject go, int layer)
    {
        if (go == null)
        {
            return;
        }
        go.layer = layer;
        Transform trans = go.transform;
        for (int i = 0; i < trans.childCount; ++i)
        {
            trans.GetChild(i).gameObject.SetLayer(layer);
        }
    }

    /// <summary>
    /// 激活自身状态, 避免直接调用性能消耗。
    /// </summary>
    /// <param name="go">待激活对象。</param>
    /// <param name="active">是否激活。</param>
    public static void ActiveSelfObject(this GameObject go, bool active)
    {
        if (go == null)
        {
            return;
        }
        if (go.activeSelf != active)
        {
            go.SetActive(active);
        }
    }

    /// <summary>
    /// 获取材质对象。
    /// </summary>
    /// <param name="go"></param>
    /// <returns></returns>
    public static Material GetMaterial(this GameObject go)
    {
        Renderer renderer = go.GetComponent<Renderer>();

        return null != renderer ? renderer.material : null;
    }

    /// <summary>
    /// 获取共享材质对象。
    /// </summary>
    /// <param name="go"></param>
    /// <returns></returns>
    public static Material GetSharedMaterial(this GameObject go)
    {
        Renderer renderer = go.GetComponent<Renderer>();

        return null != renderer ? renderer.sharedMaterial : null;
    }

    /// <summary>
    /// 获取所有材质对象。
    /// </summary>
    /// <param name="go"></param>
    /// <returns></returns>
    public static Material[] GetAllMaterials(this GameObject go)
    {
        List<Material> materials = new List<Material>();
        Renderer[] renderers = go.GetComponentsInChildren<Renderer>();
        foreach (Renderer r in renderers)
        {
            materials.AddRange(r.materials);
        }

        return materials.ToArray();
    }

    /// <summary>
    /// 获取所有共享材质对象。
    /// </summary>
    /// <param name="go"></param>
    /// <returns></returns>
    public static Material[] GetAllSharedMaterials(this GameObject go)
    {
        List<Material> materials = new List<Material>();
        Renderer[] renderers = go.GetComponentsInChildren<Renderer>();
        foreach (Renderer r in renderers)
        {
            materials.AddRange(r.sharedMaterials);
        }

        return materials.ToArray();
    }

    /// <summary>
    /// 设置对象本地坐标。
    /// </summary>
    /// <param name="go"></param>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <param name="z"></param>
    public static void SetLocalPosition(this GameObject go, float x, float y, float z)
    {
        go.transform.localPosition = new Vector3(x, y, z);
    }
    
    /// <summary>
    /// 设置对象本地坐标。
    /// </summary>
    /// <param name="go"></param>
    /// <param name="x"></param>
    /// <param name="y"></param>
    public static void SetLocalPosition(this GameObject go, float x, float y)
    {
        go.transform.localPosition = new Vector3(x, y, 0);
    }
    
    /// <summary>
    /// 设置对象世界坐标。
    /// </summary>
    /// <param name="go"></param>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <param name="z"></param>
    public static void SetPosition(this GameObject go, float x, float y, float z)
    {
        go.transform.position = new Vector3(x, y, z);
    }
    
    /// <summary>
    /// 设置对象世界坐标。
    /// </summary>
    /// <param name="go"></param>
    /// <param name="x"></param>
    /// <param name="y"></param>
    public static void SetPosition(this GameObject go, float x, float y)
    {
        go.transform.position = new Vector3(x, y, 0);
    }
    
    /// <summary>
    /// 设置本地旋转。
    /// </summary>
    /// <param name="go"></param>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <param name="z"></param>
    public static void SetLocalRotation(this GameObject go, float x, float y, float z)
    {
        go.transform.localRotation = Quaternion.Euler(x, y, z);
    }

    /// <summary>
    /// 设置本地旋转。
    /// </summary>
    /// <param name="go"></param>
    /// <param name="x"></param>
    /// <param name="y"></param>
    public static void SetLocalRotation(this GameObject go, float x, float y)
    {
        go.transform.localRotation = Quaternion.Euler(x, y, 0);
    }

    /// <summary>
    /// 设置对象旋转。
    /// </summary>
    /// <param name="go"></param>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <param name="z"></param>
    public static void SetRotation(this GameObject go, float x, float y, float z)
    {
        go.transform.rotation = Quaternion.Euler(x, y, z);
    }
    
    /// <summary>
    /// 设置本地缩放。
    /// </summary>
    /// <param name="go"></param>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <param name="z"></param>
    public static void SetLocalScale(this GameObject go, float x, float y, float z)
    {
        go.transform.localScale = new Vector3(x, y, z);
    }
    
    /// <summary>
    /// 设置本地缩放。
    /// </summary>
    /// <param name="go"></param>
    /// <param name="x"></param>
    /// <param name="y"></param>
    public static void SetLocalScale(this GameObject go, float x, float y )
    {
        go.transform.localScale = new Vector3(x, y, 1);
    }

    /// <summary>
    /// 设置本地缩放。
    /// </summary>
    /// <param name="go"></param>
    /// <param name="x"></param>
    public static void SetLocalScale(this GameObject go, float x)
    {
        go.transform.localScale = new Vector3(x, x, x);
    }
}