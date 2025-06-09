using System.Globalization;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SetVariableHeight : MonoBehaviour
{
    public TMP_InputField inputField;
    public int offset = 20;
    public int minHeight = 200;
    Vector2 newSizeDelta;
    public float initHeight = 110;
    float oldTextLineCount;

    TMP_TextInfo textInfo;


    void Awake()
    {
        newSizeDelta.x = GetComponent<RectTransform>().rect.width;

    }

    void Update()
    {
        SetOffset();
        SetHeight();
        Debug.Log($"linecount:{inputField.textComponent.textInfo.lineCount}");
        // if (oldTextLineCount != inputField.textComponent.textInfo.lineCount)
        // {
        //     CheckLineCount();
        // }
        // Debug.Log("offset" + offset);
    }


    void SetOffset()
    {
        offset = (inputField.textComponent.textInfo.lineCount - 1) * 20;
    }

    // void CheckLineCount()
    // {
    //     if (inputField.text.Count() == 0 ? false : (inputField.text?.Last() == '\n'))
    //     {
    //         if (oldTextLineCount < inputField.textComponent.textInfo.lineCount)
    //         {
    //             SetOffset(true);
    //         }

    //         else if (oldTextLineCount > inputField.textComponent.textInfo.lineCount)
    //         {
    //             SetOffset(false);
    //         }
    //         Debug.Log("检测到换行符");
    //     }
    //     oldTextLineCount = inputField.textComponent.textInfo.lineCount;
    //     SetHeight();
    // }

    public void SetHeight()
    {
        // RecheckPreferredHeight();
        //如果是换行符结尾，并且行数增加了，则加一行
        //如果行数减少了，就重置offset

        var newHeight = initHeight + offset;

        if (newHeight <= minHeight)
        {
            newSizeDelta.y = minHeight;
        }
        else
        {
            newSizeDelta.y = newHeight;
        }
        this.GetComponent<RectTransform>().sizeDelta = newSizeDelta;
        Debug.Log("newH" + newHeight);
    }


    // void RecheckPreferredHeight()
    // {
    //     Debug.Log($"LineCount:{textInfo.lineCount}  {oldTextLineCount}");
    //     if (textInfo.lineCount != oldTextLineCount)
    //     {
    //         SetOffset(
    //             textInfo.lineCount > oldTextLineCount
    //         );
    //         oldTextLineCount = inputField.textComponent.textInfo.lineCount;
    //     }
    //     else
    //     {
    //         if (text[^1] == '\n')
    //         {
    //             SetOffset(true);
    //             oldTextLineCount += 1;
    //             Debug.Log($"LineCount Else:{textInfo.lineCount}  {oldTextLineCount}");
    //         }

    //     }
    // }


}

