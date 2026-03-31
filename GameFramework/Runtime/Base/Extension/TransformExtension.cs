// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    TransformExtension.cs
// Time:        2021-06-24 04:47:23
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: 变换组件扩展实现。
// ========================================================================

using UnityEngine;

public static class TransformExtension
{
    /// <summary>
    /// 设置绝对位置的 x 坐标值
    /// </summary>
    /// <param name="transform"><see cref="Transform" /> 对象。</param>
    /// <param name="x">x 坐标值。</param>
    public static void SetPositionX(this Transform transform, float x)
    {
        Vector3 v = transform.position;
        v.x = x;
        transform.position = v;
    }

    /// <summary>
    /// 设置本地位置的 x 坐标。
    /// </summary>
    /// <param name="transform"></param>
    /// <param name="x"></param>
    public static void SetLocalPositionX(this Transform transform, float x)
    {
        Vector3 v = transform.localPosition;
        v.x = x;
        transform.localPosition = v;
    }

    /// <summary>
    /// 设置绝对位置的 y 坐标。
    /// </summary>
    /// <param name="transform"><see cref="Transform" /> 对象。</param>
    /// <param name="y">y 坐标值。</param>
    public static void SetPositionY(this Transform transform, float y)
    {
        Vector3 v = transform.position;
        v.y = y;
        transform.position = v;
    }

    /// <summary>
    /// 设置本地位置的 x 坐标。
    /// </summary>
    /// <param name="transform"></param>
    /// <param name="y"></param>
    public static void SetLocalPositionY(this Transform transform, float y)
    {
        Vector3 v = transform.localPosition;
        v.y = y;
        transform.localPosition = v;
    }

    /// <summary>
    /// 设置绝对位置的 z 坐标。
    /// </summary>
    /// <param name="transform"><see cref="Transform" /> 对象。</param>
    /// <param name="z">z 坐标值。</param>
    public static void SetPositionZ(this Transform transform, float z)
    {
        Vector3 v = transform.position;
        v.z = z;
        transform.position = v;
    }

    /// <summary>
    /// 设置本地位置的 x 坐标。
    /// </summary>
    /// <param name="transform"></param>
    /// <param name="z"></param>
    public static void SetLocalPositionZ(this Transform transform, float z)
    {
        Vector3 v = transform.localPosition;
        v.z = z;
        transform.localPosition = v;
    }

    /// <summary>
    /// 增加绝对位置的 x 坐标。
    /// </summary>
    /// <param name="transform"><see cref="Transform" /> 对象。</param>
    /// <param name="deltaX">x 坐标值增量。</param>
    public static void AddPositionX(this Transform transform, float deltaX)
    {
        Vector3 v = transform.position;
        v.x += deltaX;
        transform.position = v;
    }

    /// <summary>
    /// 增加相对位置的 x 坐标。
    /// </summary>
    /// <param name="transform"><see cref="Transform" /> 对象。</param>
    /// <param name="deltaX">x 坐标值。</param>
    public static void AddLocalPositionX(this Transform transform, float deltaX)
    {
        Vector3 v = transform.localPosition;
        v.x += deltaX;
        transform.localPosition = v;
    }

    /// <summary>
    /// 增加绝对位置的 y 坐标。
    /// </summary>
    /// <param name="transform"><see cref="Transform" /> 对象。</param>
    /// <param name="deltaY">y 坐标值增量。</param>
    public static void AddPositionY(this Transform transform, float deltaY)
    {
        Vector3 v = transform.position;
        v.y += deltaY;
        transform.position = v;
    }

    /// <summary>
    /// 增加相对位置的 y 坐标。
    /// </summary>
    /// <param name="transform"><see cref="Transform" /> 对象。</param>
    /// <param name="deltaY">y 坐标值。</param>
    public static void AddLocalPositionY(this Transform transform, float deltaY)
    {
        Vector3 v = transform.localPosition;
        v.y += deltaY;
        transform.localPosition = v;
    }

    /// <summary>
    /// 增加绝对位置的 z 坐标。
    /// </summary>
    /// <param name="transform"><see cref="Transform" /> 对象。</param>
    /// <param name="deltaZ">z 坐标值增量。</param>
    public static void AddPositionZ(this Transform transform, float deltaZ)
    {
        Vector3 v = transform.position;
        v.z += deltaZ;
        transform.position = v;
    }

    /// <summary>
    /// 增加相对位置的 z 坐标。
    /// </summary>
    /// <param name="transform"><see cref="Transform" /> 对象。</param>
    /// <param name="deltaZ">z 坐标值。</param>
    public static void AddLocalPositionZ(this Transform transform, float deltaZ)
    {
        Vector3 v = transform.localPosition;
        v.z += deltaZ;
        transform.localPosition = v;
    }

    /// <summary>
    /// 设置旋转 x 值。
    /// </summary>
    /// <param name="transform"></param>
    /// <param name="x"></param>
    public static void SetRotationX(this Transform transform, float x)
    {
        Vector3 v = transform.rotation.eulerAngles;
        v.x = x;
        transform.rotation = Quaternion.Euler(v);
    }

    /// <summary>
    /// 设置旋转 x 值。
    /// </summary>
    /// <param name="transform"></param>
    /// <param name="x"></param>
    public static void SetLocalRotationX(this Transform transform, float x)
    {
        Vector3 v = transform.localRotation.eulerAngles;
        v.x = x;
        transform.localRotation = Quaternion.Euler(v);
    }

    /// <summary>
    /// 设置旋转 y 值。
    /// </summary>
    /// <param name="transform"></param>
    /// <param name="y"></param>
    public static void SetRotationY(this Transform transform, float y)
    {
        Vector3 v = transform.rotation.eulerAngles;
        v.y = y;
        transform.rotation = Quaternion.Euler(v);
    }

    /// <summary>
    /// 设置旋转 y 值。
    /// </summary>
    /// <param name="transform"></param>
    /// <param name="y"></param>
    public static void SetLocalRotationY(this Transform transform, float y)
    {
        Vector3 v = transform.localRotation.eulerAngles;
        v.y = y;
        transform.localRotation = Quaternion.Euler(v);
    }

    /// <summary>
    /// 设置旋转 x 值。
    /// </summary>
    /// <param name="transform"></param>
    /// <param name="z"></param>
    public static void SetRotationZ(this Transform transform, float z)
    {
        Vector3 v = transform.rotation.eulerAngles;
        v.z = z;
        transform.rotation = Quaternion.Euler(v);
    }

    /// <summary>
    /// 设置旋转 z 值。
    /// </summary>
    /// <param name="transform"></param>
    /// <param name="z"></param>
    public static void SetLocalRotationZ(this Transform transform, float z)
    {
        Vector3 v = transform.localRotation.eulerAngles;
        v.z = z;
        transform.localRotation = Quaternion.Euler(v);
    }

    /// <summary>
    /// 重置本地坐标。
    /// </summary>
    /// <param name="tr"></param>
    public static void ResetLocal(this Transform tr)
    {
        tr.localPosition = Vector3.zero;
        tr.localScale = Vector3.one;
        tr.localRotation = Quaternion.identity;
    }

    /// <summary>
    /// 设置相对尺寸的 x 分量。
    /// </summary>
    /// <param name="transform"><see cref="Transform" /> 对象。</param>
    /// <param name="x">x 分量值。</param>
    public static void SetLocalScaleX(this Transform transform, float x)
    {
        Vector3 v = transform.localScale;
        v.x = x;
        transform.localScale = v;
    }

    /// <summary>
    /// 设置相对尺寸的 y 分量。
    /// </summary>
    /// <param name="transform"><see cref="Transform" /> 对象。</param>
    /// <param name="y">y 分量值。</param>
    public static void SetLocalScaleY(this Transform transform, float y)
    {
        Vector3 v = transform.localScale;
        v.y = y;
        transform.localScale = v;
    }

    /// <summary>
    /// 设置相对尺寸的 z 分量。
    /// </summary>
    /// <param name="transform"><see cref="Transform" /> 对象。</param>
    /// <param name="z">z 分量值。</param>
    public static void SetLocalScaleZ(this Transform transform, float z)
    {
        Vector3 v = transform.localScale;
        v.z = z;
        transform.localScale = v;
    }

    /// <summary>
    /// 增加相对尺寸的 x 分量。
    /// </summary>
    /// <param name="transform"><see cref="Transform" /> 对象。</param>
    /// <param name="deltaX">x 分量增量。</param>
    public static void AddLocalScaleX(this Transform transform, float deltaX)
    {
        Vector3 v = transform.localScale;
        v.x += deltaX;
        transform.localScale = v;
    }

    /// <summary>
    /// 增加相对尺寸的 y 分量。
    /// </summary>
    /// <param name="transform"><see cref="Transform" /> 对象。</param>
    /// <param name="deltaY">y 分量增量。</param>
    public static void AddLocalScaleY(this Transform transform, float deltaY)
    {
        Vector3 v = transform.localScale;
        v.y += deltaY;
        transform.localScale = v;
    }

    /// <summary>
    /// 增加相对尺寸的 z 分量。
    /// </summary>
    /// <param name="transform"><see cref="Transform" /> 对象。</param>
    /// <param name="deltaZ">z 分量增量。</param>
    public static void AddLocalScaleZ(this Transform transform, float deltaZ)
    {
        Vector3 v = transform.localScale;
        v.z += deltaZ;
        transform.localScale = v;
    }

    /// <summary>
    /// 重置对象节点。
    /// </summary>
    /// <param name="transform"><see cref="Transform" /> 对象。</param>
    /// <param name="parent">父对象。</param>
    public static void ResetParent(this Transform transform, Transform parent)
    {
        transform.SetParent(parent, false);
        transform.localPosition = Vector3.zero;
        transform.localScale = Vector3.one;
        transform.localRotation = Quaternion.identity;
    }

    /// <summary>
    /// 清除所有子节点。
    /// </summary>
    /// <param name="transform"></param>
    public static void ClearChild(this Transform transform)
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            GameObject.Destroy(transform.GetChild(i).gameObject);
        }
    }

    /// <summary>
    /// 设置对象本地坐标。
    /// </summary>
    /// <param name="transform"></param>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <param name="z"></param>
    public static void SetLocalPosition(this Transform transform, float x, float y, float z)
    {
        Vector3 v = transform.localPosition;
        v.x = x;
        v.y = y;
        v.z = z;
        transform.localPosition = v;
    }

    /// <summary>
    /// 设置对象本地坐标。
    /// </summary>
    /// <param name="transform"></param>
    /// <param name="x"></param>
    /// <param name="y"></param>
    public static void SetLocalPosition(this Transform transform, float x, float y)
    {
        Vector3 v = transform.localPosition;
        v.x = x;
        v.y = y;
        // v.z = 0; //z用原来的z
        transform.localPosition = v;
    }

    /// <summary>
    /// 设置对象世界坐标。
    /// </summary>
    /// <param name="transform"></param>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <param name="z"></param>
    public static void SetPosition(this Transform transform, float x, float y, float z)
    {
        Vector3 v = transform.position;
        v.x = x;
        v.y = y;
        v.z = z;
        transform.position = v;
    }

    /// <summary>
    /// 设置对象世界坐标。
    /// </summary>
    /// <param name="transform"></param>
    /// <param name="x"></param>
    /// <param name="y"></param>
    public static void SetPosition(this Transform transform, float x, float y)
    {
        Vector3 v = transform.position;
        v.x = x;
        v.y = y;
        v.z = 0;
        transform.position = v;
    }

    /// <summary>
    /// 设置本地旋转。
    /// </summary>
    /// <param name="transform"></param>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <param name="z"></param>
    public static void SetLocalRotation(this Transform transform, float x, float y, float z)
    {
        transform.localRotation = Quaternion.Euler(x, y, z);
    }

    /// <summary>
    /// 设置本地旋转。
    /// </summary>
    /// <param name="transform"></param>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <param name="z"></param>
    public static void SetLocalRotation(this Transform transform, float x, float y)
    {
        transform.localRotation = Quaternion.Euler(x, y, 0);
    }

    /// <summary>
    /// 设置对象旋转。
    /// </summary>
    /// <param name="transform"></param>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <param name="z"></param>
    public static void SetRotation(this Transform transform, float x, float y, float z)
    {
        transform.rotation = Quaternion.Euler(x, y, z);
    }

    /// <summary>
    /// 设置对象旋转。
    /// </summary>
    /// <param name="transform"></param>
    /// <param name="x"></param>
    /// <param name="y"></param>
    public static void SetRotation(this Transform transform, float x, float y)
    {
        transform.rotation = Quaternion.Euler(x, y, 0);
    }

    /// <summary>
    /// 设置本地缩放。
    /// </summary>
    /// <param name="transform"></param>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <param name="z"></param>
    public static void SetLocalScale(this Transform transform, float x, float y, float z)
    {
        transform.localScale = new Vector3(x, y, z);
    }

    /// <summary>
    /// 设置本地缩放。
    /// </summary>
    /// <param name="transform"></param>
    /// <param name="x"></param>
    /// <param name="y"></param>
    public static void SetLocalScale(this Transform transform, float x, float y)
    {
        transform.localScale = new Vector3(x, y, 1);
    }

    /// <summary>
    /// 设置本地缩放。
    /// </summary>
    /// <param name="transform"></param>
    /// <param name="x"></param>
    public static void SetLocalScale(this Transform transform, float x)
    {
        transform.localScale = new Vector3(x, x, x);
    }
}