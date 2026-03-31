using Game.Core;
using GameFramework.Logic;
using GameFramework.SDK;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(TMP_Text))]
public class LinkOpener : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        TMP_Text pTextMeshPro = GetComponent<TMP_Text>();
        Camera uiCamera = GameUISystem.Inst.getUICamera();
        if (uiCamera == null)
        {
            return;
        }

        int linkIndex =
            TMP_TextUtilities.FindIntersectingLink(pTextMeshPro, eventData.position,
                uiCamera); // If you are not in a Canvas using Screen Overlay, put your camera instead of null
        if (linkIndex != -1)
        {
            // was a link clicked?
            TMP_LinkInfo linkInfo = pTextMeshPro.textInfo.linkInfo[linkIndex];
            // Application.OpenURL(linkInfo.GetLinkID());
            PlatformMgr.Inst.OpenUrl(linkInfo.GetLinkID());
        }
    }
}