// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    UnityExtension.cs
// Time:        2021-06-24 04:47:23
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: 引擎相关对象的扩展实现。
// ========================================================================

using UnityEngine;

public static class UnityExtension
{
    /// <summary>
    /// 取 <see cref="UnityEngine.Vector3" /> 的 (x, y, z) 转换为 <see cref="UnityEngine.Vector2" /> 的 (x, z)
    /// </summary>
    /// <param name="vector3">要转换的 Vector3</param>
    /// <returns>转换后的 Vector2</returns>
    public static Vector2 ToVector2(this Vector3 vector3)
    {
        return new Vector2(vector3.x, vector3.z);
    }

    /// <summary>
    /// 取 <see cref="UnityEngine.Vector2" /> 的 (x, y) 转换为 <see cref="UnityEngine.Vector3" /> 的 (x, 0, y)
    /// </summary>
    /// <param name="vector2">要转换的 Vector2</param>
    /// <returns>转换后的 Vector3</returns>
    public static Vector3 ToVector3(this Vector2 vector2)
    {
        return new Vector3(vector2.x, 0f, vector2.y);
    }

    /// <summary>
    /// 取 <see cref="UnityEngine.Vector2" /> 的 (x, y) 和给定参数 y 转换为 <see cref="UnityEngine.Vector3" /> 的 (x, 参数 y, y)
    /// </summary>
    /// <param name="vector2">要转换的 Vector2</param>
    /// <param name="y">Vector3 的 y 值</param>
    /// <returns>转换后的 Vector3</returns>
    public static Vector3 ToVector3(this Vector2 vector2, float y)
    {
        return new Vector3(vector2.x, y, vector2.y);
    }

    /// <summary>
    /// Bounds与相机是否相交检测。
    /// </summary>
    /// <param name="bound"></param>
    /// <param name="camera"></param>
    /// <returns></returns>
    public static bool CheckBoundIsInCamera(this Bounds bound, Camera camera)
    {
        System.Func<Vector4, int> outCode = (projectionPos) =>
        {
            int _code = 0;
            if (projectionPos.x < -projectionPos.w)
                _code |= 1;

            if (projectionPos.x > projectionPos.w)
                _code |= 2;

            if (projectionPos.y < -projectionPos.w)
                _code |= 4;

            if (projectionPos.y > projectionPos.w)
                _code |= 8;

            if (projectionPos.z < -projectionPos.w)
                _code |= 16;

            if (projectionPos.z > projectionPos.w)
                _code |= 32;

            return _code;
        };

        Vector4 worldPos = Vector4.one;
        int code = 63;
        for (int i = -1; i <= 1; i += 2)
        {
            for (int j = -1; j <= 1; j += 2)
            {
                for (int k = -1; k <= 1; k += 2)
                {
                    worldPos.x = bound.center.x + i * bound.extents.x;
                    worldPos.y = bound.center.y + j * bound.extents.y;
                    worldPos.z = bound.center.z + k * bound.extents.z;

                    code &= outCode(camera.projectionMatrix * camera.worldToCameraMatrix * worldPos);
                }
            }
        }

        return code == 0 ? true : false;
    }

    /// <summary>
    /// Bounds与相机是否相交检测。
    /// </summary>
    /// <param name="bounds"></param>
    /// <param name="cameraPlanes"></param>
    /// <returns></returns>
    public static bool CheckBoundIsInCamera(this Bounds bounds, Plane[] cameraPlanes)
    {
        return GeometryUtility.TestPlanesAABB(cameraPlanes, bounds);
    }
    
    /// <summary>
    /// 判断对象是否销毁。
    /// </summary>
    /// <param name="o"></param>
    /// <returns></returns>
    public static bool IsDestroyed(this Object o)
    {
        return o == null;
    }

    /// <summary>
    /// 判断对象是否为空。
    /// </summary>
    /// <param name="o"></param>
    /// <returns></returns>
    public static bool IsNull(this Object o)
    {
        return o == null;
    }

    /// <summary>
    ///设置对象激活。
    /// </summary>
    /// <param name="cpt"></param>
    /// <param name="isActive"></param>
    public static void SetGameObjectActive(this Component cpt, bool isActive)
    {
        cpt.gameObject.SetActive(isActive);
    }
}
