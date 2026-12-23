using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Kiyi
{
    public sealed class MenuLineFocus : MonoBehaviour, ISelectHandler, IDeselectHandler, IPointerEnterHandler
    {
        RectTransform stripe;
        Text caption;
        float offset;

        public void Bind(RectTransform marker,Text label)
        {
            stripe=marker;
            caption=label;
            Highlight(false);
        }
        void Highlight(bool value)
        {
            stripe.gameObject.SetActive(value);
            caption.color=Palette.Hex(value?Palette.Night:Palette.White);
            offset=value?30:18;
        }
        void Update()
        {
            var rect=caption.rectTransform;
            float x=rect.anchoredPosition.x;
            if(x!=offset) Kit.Move(rect,Mathf.MoveTowards(x,offset,Time.unscaledDeltaTime*140),0);
        }
        public void OnSelect(BaseEventData e)=>Highlight(true);
        public void OnDeselect(BaseEventData e)=>Highlight(false);
        public void OnPointerEnter(PointerEventData e)
        {
            if(e.delta.sqrMagnitude>0) GetComponent<Button>().Select();
        }
    }
}
