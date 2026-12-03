using UnityEngine;
using UnityEngine.UI;

// 管理主菜单的玩家名字、编辑窗口及本地保存。
public class PlayerNameUI : MonoBehaviour
{
    private const string NameKey = "Menu.PlayerName"; // 玩家名字的本地存档键。
    private const string DefaultName = "玩家"; // 首次进入菜单时的默认名字。

    [Tooltip("欢迎牌上的玩家名字")]
    public Text nameLabel;
    [Tooltip("更改用户木牌按钮")]
    public Button changeButton;
    [Tooltip("名字编辑窗口及遮罩")]
    public GameObject dialog;
    [Tooltip("名字输入框")]
    public InputField nameInput;
    [Tooltip("保存名字的按钮")]
    public Button saveButton;
    [Tooltip("取消修改的按钮")]
    public Button cancelButton;

    // 读取上次保存的名字并绑定菜单按钮。
    private void Awake()
    {
        nameLabel.text = PlayerPrefs.GetString(NameKey, DefaultName);
        changeButton.onClick.AddListener(Open);
        saveButton.onClick.AddListener(Save);
        cancelButton.onClick.AddListener(Close);
        nameInput.onValueChanged.AddListener(RefreshSaveButton);
        dialog.SetActive(false);
    }

    // 打开编辑窗口，预填当前名字并聚焦输入框。
    public void Open()
    {
        dialog.SetActive(true);
        nameInput.text = nameLabel.text;
        RefreshSaveButton(nameInput.text);
        nameInput.Select();
        nameInput.ActivateInputField();
    }

    // value 为当前输入内容，空白名字不可保存。
    private void RefreshSaveButton(string value)
    {
        saveButton.interactable = !string.IsNullOrWhiteSpace(value);
    }

    // 确认后立即更新欢迎牌，并将名字写入本地存档。
    public void Save()
    {
        string value = nameInput.text.Trim(); // 去掉首尾空白后的名字。
        if (string.IsNullOrEmpty(value)) return;
        PlayerPrefs.SetString(NameKey, value);
        PlayerPrefs.Save();
        nameLabel.text = value;
        Close();
    }

    // 关闭窗口；未确认的输入不会保存。
    public void Close()
    {
        dialog.SetActive(false);
    }
}
