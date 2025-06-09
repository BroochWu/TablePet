// MemoParagraph.cs
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class MenuMemoParagraph : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("References")]
    public Toggle completionToggle;
    public InputField titleInput;
    public TMP_InputField contentInput;
    public TextMeshProUGUI strikethroughText;
    public TextMeshProUGUI trueDescText;
    public Button deleteButton;

    private MenuMemoSystem memoSystem;
    private bool isCompleted = false;

    public void Initialize(MenuMemoSystem system)
    {
        memoSystem = system;

        // 设置初始值
        deleteButton.gameObject.SetActive(false);
        titleInput.text = "新段落 " + (memoSystem.transform.childCount + 1);
        contentInput.text = "";
        Debug.Log("memoSystem.transform.childCount" + memoSystem.transform.childCount);

        //GetComponent<SetRectTransform>().target = memoSystem.contentParent.GetComponent<RectTransform>();

        completionToggle.isOn = false;
        strikethroughText.gameObject.SetActive(false);
        UpdateStrikethrough();

        // 添加事件监听
        completionToggle.onValueChanged.AddListener(OnCompletionToggled);
        deleteButton.onClick.AddListener(OnDeleteClicked);
        titleInput.onValueChanged.AddListener(OnTitleChanged);
        contentInput.onValueChanged.AddListener(OnContentChanged);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        deleteButton.gameObject.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        deleteButton.gameObject.SetActive(false);
    }

    private void OnCompletionToggled(bool value)
    {
        isCompleted = value;
        UpdateStrikethrough();
    }

    private void UpdateStrikethrough()
    {
        strikethroughText.gameObject.SetActive(isCompleted);
        trueDescText.enabled = !isCompleted;
        strikethroughText.text = contentInput.text;
    }

    private void OnDeleteClicked()
    {
        memoSystem.RemoveParagraph(this);
    }

    private void OnTitleChanged(string value)
    {
        // 可以添加额外逻辑
    }

    private void OnContentChanged(string value)
    {
        strikethroughText.text = value;
    }

    public string GetTitle()
    {
        return titleInput.text;
    }

    public void SetTitle(string title)
    {
        titleInput.text = title;
    }

    public string GetContent()
    {
        return contentInput.text;
    }

    public void SetContent(string content)
    {
        contentInput.text = content;
        strikethroughText.text = content;
    }

    public bool IsCompleted()
    {
        return isCompleted;
    }

    public void SetCompleted(bool completed)
    {
        isCompleted = completed;
        completionToggle.isOn = completed;
        UpdateStrikethrough();
    }
}