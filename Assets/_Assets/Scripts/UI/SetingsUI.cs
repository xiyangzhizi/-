using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SetingsUI : MonoBehaviour
{
    [SerializeField] private GameObject uiParent;
    [SerializeField] private Button soundButton;
    [SerializeField] private TextMeshProUGUI soundButtonText;
    [SerializeField] private Button musicButton;
    [SerializeField] private TextMeshProUGUI musicButtonText;
    [SerializeField] private Button closeButton;
    [SerializeField] private Button upKeyButton;
    [SerializeField] private Button downKeyButton;
    [SerializeField] private Button leftKeyButton;
    [SerializeField] private Button rightKeyButton;
    [SerializeField] private Button interactKeyButton;
    [SerializeField] private Button operateKeyButton;
    [SerializeField] private Button pauseKeyButton;
    [SerializeField] private Button resetKeyButton;
    private TextMeshProUGUI resetKeyButtonText;
    private Coroutine flashCoroutine;
    private const string ResetButtonLabel = "恢复默认";

    [SerializeField] private TextMeshProUGUI upKeyButtonText;
    [SerializeField] private TextMeshProUGUI downKeyButtonText;
    [SerializeField] private TextMeshProUGUI leftKeyButtonText;
    [SerializeField] private TextMeshProUGUI rightKeyButtonText;
    [SerializeField] private TextMeshProUGUI interactKeyButtonText;
    [SerializeField] private TextMeshProUGUI operateKeyButtonText;
    [SerializeField] private TextMeshProUGUI pauseKeyButtonText;

    private bool buttonsWired;

    private void Start()
    {
        Hide();
        WireButtons();
        UpdateVisual();
    }
    private void WireButtons()
    {
        if (buttonsWired)
        {
            return;
        }

        buttonsWired = true;

        soundButton.onClick.RemoveAllListeners();
        musicButton.onClick.RemoveAllListeners();
        closeButton.onClick.RemoveAllListeners();
        upKeyButton.onClick.RemoveAllListeners();
        downKeyButton.onClick.RemoveAllListeners();
        leftKeyButton.onClick.RemoveAllListeners();
        rightKeyButton.onClick.RemoveAllListeners();
        interactKeyButton.onClick.RemoveAllListeners();
        operateKeyButton.onClick.RemoveAllListeners();
        pauseKeyButton.onClick.RemoveAllListeners();

        soundButton.onClick.AddListener(() =>
        {
            if (SoundManager.instance != null)
            {
                SoundManager.instance.ChangeVolume();
            }
            UpdateVisual();
        });
        musicButton.onClick.AddListener(() =>
        {
            if (MusicManager.Instance != null)
            {
                MusicManager.Instance.ChangeVolume();
            }
            UpdateVisual();
        });
        closeButton.onClick.AddListener(Hide);

        
        upKeyButton.onClick.AddListener(() => StartRebind(GameInput.BindingsType.Up, upKeyButtonText));
        downKeyButton.onClick.AddListener(() => StartRebind(GameInput.BindingsType.Down, downKeyButtonText));
        leftKeyButton.onClick.AddListener(() => StartRebind(GameInput.BindingsType.Left, leftKeyButtonText));
        rightKeyButton.onClick.AddListener(() => StartRebind(GameInput.BindingsType.Right, rightKeyButtonText));
        interactKeyButton.onClick.AddListener(() => StartRebind(GameInput.BindingsType.Interact, interactKeyButtonText));
        operateKeyButton.onClick.AddListener(() => StartRebind(GameInput.BindingsType.Operate, operateKeyButtonText));
        pauseKeyButton.onClick.AddListener(() => StartRebind(GameInput.BindingsType.Pause, pauseKeyButtonText));

        
        SetupRowClick(upKeyButton, GameInput.BindingsType.Up, upKeyButtonText);
        SetupRowClick(downKeyButton, GameInput.BindingsType.Down, downKeyButtonText);
        SetupRowClick(leftKeyButton, GameInput.BindingsType.Left, leftKeyButtonText);
        SetupRowClick(rightKeyButton, GameInput.BindingsType.Right, rightKeyButtonText);
        SetupRowClick(interactKeyButton, GameInput.BindingsType.Interact, interactKeyButtonText);
        SetupRowClick(operateKeyButton, GameInput.BindingsType.Operate, operateKeyButtonText);
        SetupRowClick(pauseKeyButton, GameInput.BindingsType.Pause, pauseKeyButtonText);

        
        EnsureResetButton();
        if (resetKeyButton != null)
        {
            resetKeyButton.onClick.RemoveAllListeners();
            resetKeyButton.onClick.AddListener(OnResetBindingsClicked);
        }

        if (GameInput.instance != null)
        {
            GameInput.instance.OnBindingsChanged += UpdateVisual;
        }

        
    }

    private void OnDestroy()
    {
        if (GameInput.instance != null)
        {
            GameInput.instance.OnBindingsChanged -= UpdateVisual;
        }
    }

    private void StartRebind(GameInput.BindingsType bindingType, TextMeshProUGUI label)
    {
        if (GameInput.instance == null)
        {
            Debug.LogWarning("[SetingsUI] GameInput.instance 为空，无法开始改键");
            return;
        }

        if (GameInput.instance.IsRebinding)
        {
            return;
        }

        Debug.Log("[SetingsUI] 开始改键：" + bindingType);
        if (label != null)
        {
            label.text = "按下新按键…";
        }

        try
        {
            GameInput.instance.ReBinding(bindingType, (success, message) =>
            {
                UpdateVisual();

                if (!success && message != null && message != "已取消")
                {
                    Debug.LogWarning("按键修改失败：" + message);
                }
            });
        }
        catch (System.Exception e)
        {
            Debug.LogError("[SetingsUI] 改键出错：" + e);
            if (label != null)
            {
                label.text = "改键出错";
            }
        }
    }

    
    private void SetupRowClick(Button keyButton, GameInput.BindingsType bindingType, TextMeshProUGUI label)
    {
        if (keyButton == null)
        {
            return;
        }

        RectTransform row = keyButton.transform.parent as RectTransform;
        if (row == null)
        {
            return;
        }

        TextMeshProUGUI[] texts = row.GetComponentsInChildren<TextMeshProUGUI>(true);
        for (int i = 0; i < texts.Length; i++)
        {
            texts[i].raycastTarget = false;
        }

        const string areaName = "RowClickArea";
        Transform exist = row.Find(areaName);
        GameObject area;
        if (exist != null)
        {
            area = exist.gameObject;
        }
        else
        {
            area = new GameObject(areaName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            area.transform.SetParent(row, false);
            area.transform.SetAsFirstSibling();

            RectTransform rect = area.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            rect.pivot = new Vector2(0.5f, 0.5f);

            Image image = area.GetComponent<Image>();
            image.color = new Color(1f, 1f, 1f, 0f);
            image.raycastTarget = true;

            Button button = area.GetComponent<Button>();
            button.transition = Selectable.Transition.None;
            button.targetGraphic = image;
        }

        Button areaButton = area.GetComponent<Button>();
        areaButton.onClick.RemoveAllListeners();
        areaButton.onClick.AddListener(() => StartRebind(bindingType, label));
    }

    
    private void EnsureResetButton()
    {
        if (resetKeyButton != null || closeButton == null)
        {
            return;
        }

        GameObject clone = Instantiate(closeButton.gameObject, closeButton.transform.parent);
        clone.name = "ResetKeyButton";

        RectTransform templateRect = (RectTransform)closeButton.transform;
        RectTransform cloneRect = (RectTransform)clone.transform;
        cloneRect.anchoredPosition = templateRect.anchoredPosition + new Vector2(-(templateRect.sizeDelta.x + 24f), 0f);

        TextMeshProUGUI label = clone.GetComponentInChildren<TextMeshProUGUI>(true);
        if (label != null)
        {
            label.text = ResetButtonLabel;
        }

        resetKeyButtonText = label;
        resetKeyButton = clone.GetComponent<Button>();
        resetKeyButton.onClick.RemoveAllListeners();
    }

    private void OnResetBindingsClicked()
    {
        Debug.Log("[SetingsUI] 点击了恢复默认");

        if (GameInput.instance == null)
        {
            Debug.LogWarning("[SetingsUI] GameInput.instance 为空，恢复默认没执行");
            return;
        }

        GameInput.instance.ResetAllBindings();
        UpdateVisual();
        Debug.Log("已恢复默认键位");

        // 给个可见反馈：按钮文字短暂变成“已恢复默认”
        if (resetKeyButtonText != null)
        {
            if (flashCoroutine != null)
            {
                StopCoroutine(flashCoroutine);
            }
            flashCoroutine = StartCoroutine(FlashResetLabel());
        }
    }

    private IEnumerator FlashResetLabel()
    {
        resetKeyButtonText.text = "已恢复默认";
        yield return new WaitForSecondsRealtime(1.2f);
        resetKeyButtonText.text = ResetButtonLabel;
        flashCoroutine = null;
    }

    public void Show()
    {
        // 哪怕 Start 因为别的原因没跑到，打开面板时也保证按钮是接好的
        EnsureResetButton();
        WireButtons();
        uiParent.SetActive(true);
        UpdateVisual();
    }

    private void Hide()
    {
        uiParent?.SetActive(false);
    }

    private void UpdateVisual()
    {
        // 逐个判空：任何一个管理器没准备好，也不能让 Start 里的按钮绑定跟着中断
        if (soundButtonText != null && SoundManager.instance != null)
        {
            soundButtonText.text = "音效大小：" + SoundManager.instance.GetVolume();
        }

        if (musicButtonText != null && MusicManager.Instance != null)
        {
            musicButtonText.text = "音乐大小：" + MusicManager.Instance.GetVolume();
        }

        if (GameInput.instance == null)
        {
            return;
        }

        upKeyButtonText.text = GameInput.instance.GetBindingsDisplay(GameInput.BindingsType.Up);
        downKeyButtonText.text = GameInput.instance.GetBindingsDisplay(GameInput.BindingsType.Down);
        leftKeyButtonText.text = GameInput.instance.GetBindingsDisplay(GameInput.BindingsType.Left);
        rightKeyButtonText.text = GameInput.instance.GetBindingsDisplay(GameInput.BindingsType.Right);
        interactKeyButtonText.text = GameInput.instance.GetBindingsDisplay(GameInput.BindingsType.Interact);
        operateKeyButtonText.text = GameInput.instance.GetBindingsDisplay(GameInput.BindingsType.Operate);
        pauseKeyButtonText.text = GameInput.instance.GetBindingsDisplay(GameInput.BindingsType.Pause);
    }
}
