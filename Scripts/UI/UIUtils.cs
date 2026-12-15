using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 用代码搭 UI 的小工具：统一取字体、创建 RectTransform / 文本 / 图片。
/// 字体统一用 TMP Settings 里的默认字体（现在是 NotoSansSC-VF SDF）。
/// </summary>
public static class UIUtils
{
    /// <summary>订单菜单统一使用的字体：NotoSansSC-VF SDF</summary>
    public static TMP_FontAsset MenuFont
    {
        get { return TMP_Settings.defaultFontAsset; }
    }

    /// <summary>创建一个带 RectTransform 的空物体</summary>
    public static RectTransform CreateRect(Transform parent, string name)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go.GetComponent<RectTransform>();
    }

    /// <summary>创建一个 TextMeshPro 文本</summary>
    public static TextMeshProUGUI CreateText(Transform parent, string name, string content, float fontSize, Color color, TextAlignmentOptions alignment)
    {
        RectTransform rect = CreateRect(parent, name);
        TextMeshProUGUI text = rect.gameObject.AddComponent<TextMeshProUGUI>();

        if (MenuFont != null)
        {
            text.font = MenuFont;
        }

        text.fontSize = fontSize;
        text.color = color;
        text.alignment = alignment;
        text.text = content;
        text.raycastTarget = false;
        text.overflowMode = TextOverflowModes.Overflow;

        return text;
    }

    /// <summary>创建一个图片（图标）。宽高作为布局首选尺寸，方便水平排列</summary>
    public static Image CreateImage(Transform parent, string name, Sprite sprite, Color color, float width, float height)
    {
        RectTransform rect = CreateRect(parent, name);
        rect.sizeDelta = new Vector2(width, height);

        Image image = rect.gameObject.AddComponent<Image>();
        image.sprite = sprite;
        image.color = color;
        image.raycastTarget = false;
        image.preserveAspect = true;

        LayoutElement layoutElement = rect.gameObject.AddComponent<LayoutElement>();
        layoutElement.preferredWidth = width;
        layoutElement.preferredHeight = height;
        layoutElement.minWidth = width;
        layoutElement.minHeight = height;

        return image;
    }
}
