// MemoSystem.cs
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using System.IO;
public class MenuMemoSystem : MonoBehaviour, IDragHandler, IEndDragHandler, IPointerDownHandler
{
    [Header("UI References")]
    public GameObject memoWindow;
    public RectTransform resizeHandle;
    public Transform contentParent;
    public GameObject paragraphPrefab;
    public Button addButton;
    public Button saveButton;
    public Button closeButton;
    // public Text selectionInfoText;
    // public CanvasGroup selectionInfoPanel;

    [Header("Settings")]
    public Vector2 minWindowSize = new Vector2(400, 300);
    public Vector2 maxWindowSize = new Vector2(800, 600);

    private bool isDragging;
    private bool isResizing;
    private Vector3 startDragPosition;
    private Vector3 startWindowPosition;
    private Vector2 startWindowSize;
    private List<MenuMemoParagraph> paragraphs = new List<MenuMemoParagraph>();
    private string savePath;

    void Start()
    {
        // 初始化事件监听
        addButton.onClick.AddListener(AddNewParagraph);
        saveButton.onClick.AddListener(SaveMemo);
        closeButton.onClick.AddListener(CloseMemo);

        // 设置保存路径
        savePath = Path.Combine(Application.persistentDataPath, "game_memo.json");

        // 初始加载
        LoadMemo();

        // 添加一个默认段落
        if (paragraphs.Count == 0)
        {
            AddNewParagraph();
        }

    }

    // void Update()
    // {
    //     // 窗口缩放
    //     Debug.Log("resize:" + isResizing + "  drag:" + isDragging);
    //     // 更新文本选择信息
    //     // UpdateSelectionInfo();
    // }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.pointerCurrentRaycast.gameObject == resizeHandle.gameObject)
        {
            //缩放大小
            isResizing = true;
            startDragPosition = UIManager.Instance.ScreenPosToUiPos(Input.mousePosition, true);
            startWindowSize = memoWindow.GetComponent<RectTransform>().sizeDelta;
        }
        else
        {
            isDragging = true;
            startDragPosition = UIManager.Instance.ScreenPosToUiPos(Input.mousePosition, true);
            startWindowPosition = memoWindow.transform.position;

        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (isDragging)
        {
            Vector3 delta = UIManager.Instance.ScreenPosToUiPos(Input.mousePosition, true) - startDragPosition;
            delta.z = 0;
            // memoWindow.GetComponent<RectTransform>().localPosition = startWindowPosition + delta;
            memoWindow.GetComponent<RectTransform>().position = startWindowPosition + delta;

            Vector3 newPos = memoWindow.GetComponent<RectTransform>().localPosition;
            newPos.z = 0;
            memoWindow.transform.localPosition = newPos;
        }
        if (isResizing)
        {
            isDragging = false;
            Vector2 mouseDelta = UIManager.Instance.ScreenPosToUiPos(Input.mousePosition, true) - startDragPosition;
            mouseDelta.y = -mouseDelta.y;
            Vector2 newSize = startWindowSize + 100 * mouseDelta;

            // 限制窗口大小
            newSize.x = Mathf.Clamp(newSize.x, minWindowSize.x, maxWindowSize.x);
            newSize.y = Mathf.Clamp(newSize.y, minWindowSize.y, maxWindowSize.y);

            memoWindow.GetComponent<RectTransform>().sizeDelta = newSize;
            // var i = 0;
            // foreach (Transform child in contentParent)
            // {
            //     child.GetComponent<SetRectTransform>().ResetRect();
            //     if (i <= 5)
            //     {
            //         i++;
            //         continue;
            //     }
            //     i = 0;
            //     break;
            // }

        }
    }

    // public void OnPointerExit(PointerEventData eventData)
    // {
    // }

    public void OnEndDrag(PointerEventData eventData)
    {

        Debug.Log("OnEndDrag");
        isDragging = false;
        isResizing = false;
    }

    public void AddNewParagraph()
    {
        GameObject newParaObj = Instantiate(paragraphPrefab, contentParent);
        MenuMemoParagraph newPara = newParaObj.GetComponent<MenuMemoParagraph>();
        newPara.Initialize(this);
        //newPara.GetComponent<SetRectTransform>().target = contentParent.GetComponent<RectTransform>();
        paragraphs.Add(newPara);
    }

    public void RemoveParagraph(MenuMemoParagraph paragraph)
    {
        if (paragraphs.Contains(paragraph))
        {
            paragraphs.Remove(paragraph);
            Destroy(paragraph.gameObject);
        }
    }

    // private void UpdateSelectionInfo()
    // {
    //     // 检测文本选择
    //     if (EventSystem.current.currentSelectedGameObject != null)
    //     {
    //         InputField inputField = EventSystem.current.currentSelectedGameObject.GetComponent<InputField>();
    //         if (inputField != null && inputField.isFocused)
    //         {
    //             int selectionStart = inputField.selectionAnchorPosition;
    //             int selectionEnd = inputField.selectionFocusPosition;

    //             if (selectionStart != selectionEnd)
    //             {
    //                 int start = Mathf.Min(selectionStart, selectionEnd);
    //                 int end = Mathf.Max(selectionStart, selectionEnd);
    //                 int length = end - start;

    //                 string selectedText = inputField.text.Substring(start, length);
    //                 selectedText = selectedText.Length > 20 ? selectedText.Substring(0, 20) + "..." : selectedText;

    //                 selectionInfoText.text = $"已选择: {selectedText} | 字符: {length} | 位置: {start}-{end}";
    //                 selectionInfoPanel.alpha = 1;
    //                 return;
    //             }
    //         }
    //     }

    //     // 没有选择时淡出
    //     selectionInfoPanel.alpha = Mathf.Lerp(selectionInfoPanel.alpha, 0, Time.deltaTime * 5);
    // }

    private void SaveMemo()
    {
        MemoData data = new MemoData();
        data.windowSize = memoWindow.GetComponent<RectTransform>().sizeDelta;
        data.windowPosition = memoWindow.GetComponent<RectTransform>().position;

        foreach (MenuMemoParagraph para in paragraphs)
        {
            data.paragraphs.Add(new ParagraphData
            {
                title = para.GetTitle(),
                content = para.GetContent(),
                completed = para.IsCompleted()
            });
        }

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(savePath, json);


        UIManager.Instance.Tips("保存成功喵！");

        Debug.Log("Memo saved to: " + savePath);
    }

    private void LoadMemo()
    {
        if (File.Exists(savePath))
        {
            string json = File.ReadAllText(savePath);
            MemoData data = JsonUtility.FromJson<MemoData>(json);

            // 恢复窗口状态
            memoWindow.GetComponent<RectTransform>().sizeDelta = data.windowSize;
            memoWindow.GetComponent<RectTransform>().position = data.windowPosition;

            // 加载段落
            foreach (ParagraphData paraData in data.paragraphs)
            {
                AddNewParagraph();
                MenuMemoParagraph lastPara = paragraphs[paragraphs.Count - 1];
                lastPara.SetTitle(paraData.title);
                lastPara.SetContent(paraData.content);
                lastPara.SetCompleted(paraData.completed);
            }
        }
    }

    private void CloseMemo()
    {
        SaveMemo();
        Destroy(memoWindow);
    }

    public void ShowMemo()
    {
        memoWindow.SetActive(true);
    }

    // 数据类
    [System.Serializable]
    private class MemoData
    {
        public Vector2 windowSize;
        public Vector3 windowPosition;
        public List<ParagraphData> paragraphs = new List<ParagraphData>();
    }

    [System.Serializable]
    private class ParagraphData
    {
        public string title;
        public string content;
        public bool completed;
    }
}