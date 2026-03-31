using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class JoystickView : MonoBehaviour
{
    [SerializeField] private Joystick _virtualJoystick;
    [SerializeField] private RectTransform _bgRectTrans;

    public Vector2 BgPos
    {
        get { return _bgRectTrans.anchoredPosition; }
    }

    [SerializeField] private RectTransform _handleRectTrans;

    public Vector2 HandlePos
    {
        get { return _handleRectTrans.position; }
    }

    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField, Range(0, 1)] private float _hideAlpha = 0.2f;
    private Vector2 _bgDefaultPos;
    [SerializeField] private float _handleAndBgMaxDistance = 200;

    void Start()
    {
        Init();
    }

    private void OnDestroy()
    {
        Destroy();
    }

    void Init()
    {
        //记录当前位置为默认位置
        _bgDefaultPos = GetComponent<RectTransform>().anchoredPosition;
        Hide();
        ResetPos();
        _virtualJoystick.SetDirEvent += OnSetDir;
        _virtualJoystick.StopSetDirEvent += OnStopSetDir;
        _virtualJoystick.DragEvent += OnDrag;
    }

    void Destroy()
    {
        if (_virtualJoystick != null)
        {
            _virtualJoystick.SetDirEvent -= OnSetDir;
            _virtualJoystick.StopSetDirEvent -= OnStopSetDir;
            _virtualJoystick.DragEvent -= OnDrag;
        }
    }

    private void Hide()
    {
        _canvasGroup.alpha = _hideAlpha;
    }

    private void Show()
    {
        _canvasGroup.alpha = 1;
    }

    private void ResetPos()
    {
        _bgRectTrans.anchoredPosition = _bgDefaultPos;
        _handleRectTrans.anchoredPosition = _bgDefaultPos;
    }

    private void LimitHandlePos(Vector2 pos)
    {
        if (Vector2.Distance(pos, (Vector2)_bgRectTrans.anchoredPosition) > _handleAndBgMaxDistance)
        {
            pos = (Vector2)_bgRectTrans.anchoredPosition +
                  (pos - (Vector2)_bgRectTrans.anchoredPosition).normalized * _handleAndBgMaxDistance;
        }

        _handleRectTrans.anchoredPosition = pos;
    }


    #region 关注joystick的一些事件

    public void OnPointerDown(Vector2 bgPos, Vector2 handlePos)
    {
        _bgRectTrans.anchoredPosition = bgPos;
        LimitHandlePos(handlePos);
        Show();
    }

    private void OnSetDir(Vector2 dir)
    {
        if (IsInHide())
        {
            Show();
        }

        bool IsInHide()
        {
            return _canvasGroup.alpha == _hideAlpha;
        }
    }

    private void OnStopSetDir()
    {
        // Hide();
        // ResetPos();
    }

    private void OnDrag(Vector2 handlePos)
    {
        LimitHandlePos(handlePos);
    }

    public void OnPointerUp()
    {
        Hide();
        ResetPos();
    }

    #endregion
}