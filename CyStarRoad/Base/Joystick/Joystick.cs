using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

//from https://www.jianshu.com/p/716c43d307b8
public class Joystick : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    // bgPos, handlePos
    public event Action<Vector2, Vector2> PointerDownEvent;
    public event Action<Vector2> DragEvent;
    public event Action PointerUpEvent;

    public event Action<Vector2> SetDirEvent;
    public event Action StopSetDirEvent;

    [SerializeField, Header("背景图的RectTrans，用于限制实际的操作区域")]
    private RectTransform _bgRectTrans;

    [SerializeField] private JoystickView _JoystickView;
    [SerializeField] private Camera UICamera;

    private Vector2 HandlePos
    {
        get { return _JoystickView.HandlePos; }
    }

    [SerializeField, Header("两点距离多远时，认为停止设置方向")]
    private float _stopSetDirDistance = 10;

    private RectTransform parentRectTransform;
    private Vector2 _minPos;
    private Vector2 _maxPos;
    private bool _hasInited = false;

    private Vector2 _bgPos;

    public void SetUICamera(Camera uiCamera)
    {
        this.UICamera = uiCamera;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!_hasInited)
        {
            Init();
        }

        Vector2 handlePos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRectTransform, eventData.position, UICamera,
            out handlePos);

        _bgPos = LimitBgPos(handlePos);
        _JoystickView.OnPointerDown(_bgPos,handlePos);
        PointerDownEvent?.Invoke(_bgPos, handlePos);
    }

    private void Init()
    {
        parentRectTransform = transform.GetComponentInParent<RectTransform>();
        Vector2 touchRegionUIPos = GetComponent<RectTransform>().anchoredPosition;
        float halfwidth = GetComponent<RectTransform>().rect.width;
        float halfheight = GetComponent<RectTransform>().rect.height;

        _minPos = new Vector2(touchRegionUIPos.x - halfwidth, touchRegionUIPos.y - halfheight);
        _maxPos = new Vector2(touchRegionUIPos.x + halfwidth, touchRegionUIPos.y + halfheight);

        _hasInited = true;
    }

    private Vector2 LimitBgPos(Vector2 pos)
    {
        pos = new Vector2(Mathf.Clamp(pos.x, _minPos.x, _maxPos.x), Mathf.Clamp(pos.y, _minPos.y, _maxPos.y));
        return pos;
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 handlePos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRectTransform, eventData.position, UICamera,
            out handlePos);
        DragEvent?.Invoke(handlePos);
        SetDirection(handlePos, _bgPos);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        _JoystickView.OnPointerUp();
        PointerUpEvent?.Invoke();
        StopSetDirEvent?.Invoke();
    }

    private void SetDirection(Vector2 handlePos, Vector2 bgPos)
    {
        var dist = Vector2.Distance(handlePos, bgPos);
        if (dist > _stopSetDirDistance)
        {
            Vector2 dir = (handlePos - bgPos).normalized * (Mathf.Min(dist, 200) / 200);
            SetDirEvent?.Invoke(dir);
        }
        else
        {
            StopSetDirEvent?.Invoke();
        }
    }
}