using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class SetVariableHeight : MonoBehaviour
{
    public TMP_InputField inputField;
    public RectTransform rectTransform;
    public int offset = 20;
    public int minHeight = 90;
    public float initHeight = 90;

    private Vector2 newSizeDelta;
    private bool isFocused;

    void Awake()
    {
        if (rectTransform == null)
            rectTransform = GetComponent<RectTransform>();

        if (inputField == null)
            inputField = GetComponent<TMP_InputField>();

        newSizeDelta = rectTransform.sizeDelta;
        newSizeDelta.x = rectTransform.rect.width;

        // 绑定焦点事件
        inputField.onSelect.AddListener((_) => OnFocus());
        inputField.onDeselect.AddListener((_) => OnFocusLost());
    }

    void Start()
    {

        SetOffset();
        SetHeight();
    }


    void Update()
    {
        // 实时检测文本变化（可选）
        if (isFocused && inputField.isFocused)
        {
            SetOffset();
            SetHeight();
        }
    }

    void OnFocus()
    {
        isFocused = true;
        SetOffset();
        SetHeight();
    }

    void OnFocusLost()
    {
        isFocused = false;
    }

    void SetOffset()
    {
        // 计算文本行数（需要先强制刷新文本布局）
        inputField.ForceLabelUpdate();
        int lineCount = inputField.textComponent.textInfo.lineCount;

        // 根据行数计算偏移
        offset = Mathf.Max(0, lineCount - 1) * 20;
    }

    public void SetHeight()
    {
        var newHeight = initHeight + offset;
        newSizeDelta.y = Mathf.Max(minHeight, newHeight);
        rectTransform.sizeDelta = newSizeDelta;
    }
}