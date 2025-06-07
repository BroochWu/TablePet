using UnityEngine;

public class SetRectTransform : MonoBehaviour
{
    public RectTransform target;
    public bool setWidth;
    public bool setHeight;
    Vector2 newRect;

    public void ResetRect()
    {
        if (target == null) target = this.GetComponent<RectTransform>();
        newRect.x = setWidth ? target.rect.width : GetComponent<RectTransform>().rect.width;
        newRect.y = setWidth ? target.rect.height : GetComponent<RectTransform>().rect.height;
        GetComponent<RectTransform>().sizeDelta = newRect;
    }
}
