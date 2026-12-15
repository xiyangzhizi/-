using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 一张订单卡片：上面是配方名，下面是配方里所有食材的图标。
/// 卡片由代码搭建，OrderListUI 创建后调用 UpdateUI(recipeSO) 填内容。
/// </summary>
public class RecipeUI : MonoBehaviour
{
    private TextMeshProUGUI recipeNameText;
    private RectTransform iconParent;

    /// <summary>在 parent 下创建一张空卡片</summary>
    public static RecipeUI Create(Transform parent)
    {
        RectTransform cardrect = UIUtils.CreateRect(parent, "RecipeCard");
        cardrect.sizeDelta = new Vector2(340f, 96f);

        LayoutElement cardLayout = cardrect.gameObject.AddComponent<LayoutElement>();
        cardLayout.preferredWidth = 340f;
        cardLayout.preferredHeight = 96f;

        Image background = cardrect.gameObject.AddComponent<Image>();
        background.color = new Color(1f, 1f, 1f, 0.92f);
        background.raycastTarget = false;

        RecipeUI recipeUI = cardrect.gameObject.AddComponent<RecipeUI>();
        recipeUI.BuildContent();
        return recipeUI;
    }

    private void BuildContent()
    {
        // 配方名
        recipeNameText = UIUtils.CreateText(transform, "RecipeName", string.Empty, 26f, new Color(0.22f, 0.18f, 0.14f), TextAlignmentOptions.Left);
        RectTransform nameRect = recipeNameText.rectTransform;
        nameRect.anchorMin = new Vector2(0f, 1f);
        nameRect.anchorMax = new Vector2(1f, 1f);
        nameRect.pivot = new Vector2(0f, 1f);
        nameRect.offsetMin = new Vector2(14f, -36f);
        nameRect.offsetMax = new Vector2(-14f, -6f);

        // 食材图标容器
        iconParent = UIUtils.CreateRect(transform, "Icons");
        iconParent.anchorMin = new Vector2(0f, 0f);
        iconParent.anchorMax = new Vector2(1f, 0f);
        iconParent.pivot = new Vector2(0.5f, 0f);
        iconParent.offsetMin = new Vector2(14f, 8f);
        iconParent.offsetMax = new Vector2(-14f, 56f);

        HorizontalLayoutGroup iconLayout = iconParent.gameObject.AddComponent<HorizontalLayoutGroup>();
        iconLayout.spacing = 8f;
        iconLayout.childAlignment = TextAnchor.MiddleLeft;
        iconLayout.childControlWidth = false;
        iconLayout.childControlHeight = false;
        iconLayout.childForceExpandWidth = false;
        iconLayout.childForceExpandHeight = false;
    }

    /// <summary>用一份配方刷新这张卡片</summary>
    public void UpdateUI(RecipeSO recipeSO)
    {
        if (recipeSO == null || recipeNameText == null || iconParent == null)
        {
            return;
        }

        recipeNameText.text = recipeSO.recipeName;

        // 清掉上一次的图标
        for (int i = iconParent.childCount - 1; i >= 0; i--)
        {
            Destroy(iconParent.GetChild(i).gameObject);
        }

        if (recipeSO.kitchenObjectSOList == null)
        {
            return;
        }

        foreach (KitchenObjectSO kitchenObjectSO in recipeSO.kitchenObjectSOList)
        {
            if (kitchenObjectSO == null || kitchenObjectSO.sprite == null)
            {
                continue;
            }

            UIUtils.CreateImage(iconParent, kitchenObjectSO.name, kitchenObjectSO.sprite, Color.white, 46f, 46f);
        }
    }
}
