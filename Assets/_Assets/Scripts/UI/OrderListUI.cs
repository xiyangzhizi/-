using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 下单列表菜单：显示 OrderManager 当前的订单，订单变化（新增 / 完成 / 失败）时自动刷新。
/// 整个菜单由代码在 Canvas 下创建，不需要在场景里手动摆 UI。
/// </summary>
public class OrderListUI : MonoBehaviour
{
    private OrderManager orderManager;
    private RectTransform cardParent;
    private readonly List<RecipeUI> cards = new List<RecipeUI>();
    private bool initialized;

    /// <summary>确保 Canvas 下有一个下单菜单（没有就创建），并绑定到 orderManager</summary>
    public static OrderListUI EnsureInCanvas(OrderManager manager)
    {
        OrderListUI existing = FindFirstObjectByType<OrderListUI>();
        if (existing != null)
        {
            existing.Bind(manager);
            return existing;
        }

        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            Debug.LogWarning("OrderListUI：场景里找不到 Canvas，下单菜单没有创建");
            return null;
        }

        // 场景里如果已经有空的 OrderRecipeUI 节点就直接复用它，避免出现两个同名节点
        RectTransform panel;
        Transform reuse = canvas.transform.Find("OrderRecipeUI");
        if (reuse != null)
        {
            panel = reuse as RectTransform;
            if (panel == null)
            {
                panel = reuse.gameObject.GetComponent<RectTransform>();
            }
        }
        else
        {
            panel = UIUtils.CreateRect(canvas.transform, "OrderRecipeUI");
        }

        panel.anchorMin = new Vector2(0f, 1f);
        panel.anchorMax = new Vector2(0f, 1f);
        panel.pivot = new Vector2(0f, 1f);
        panel.anchoredPosition = new Vector2(24f, -24f);
        panel.sizeDelta = new Vector2(340f, 660f);

        OrderListUI orderListUI = panel.gameObject.GetComponent<OrderListUI>();
        if (orderListUI == null)
        {
            orderListUI = panel.gameObject.AddComponent<OrderListUI>();
        }
        orderListUI.BuildLayout();
        orderListUI.Bind(manager);
        return orderListUI;
    }

    private void Bind(OrderManager manager)
    {
        if (initialized || manager == null)
        {
            return;
        }

        orderManager = manager;
        orderManager.OnRecipeSpawned += HandleOrderChanged;
        orderManager.OnRecipeSuccessed += HandleOrderChanged;
        orderManager.OnRecipeFailed += HandleOrderChanged;

        initialized = true;
        Refresh();
    }

    private void OnDestroy()
    {
        if (orderManager == null)
        {
            return;
        }

        orderManager.OnRecipeSpawned -= HandleOrderChanged;
        orderManager.OnRecipeSuccessed -= HandleOrderChanged;
        orderManager.OnRecipeFailed -= HandleOrderChanged;
    }

    private void HandleOrderChanged(object sender, EventArgs e)
    {
        Refresh();
    }

    private void BuildLayout()
    {
        // 避免重复搭建（例如组件已存在时再次调用）
        if (cardParent != null)
        {
            return;
        }

        // 标题：下单列表
        TextMeshProUGUI title = UIUtils.CreateText(transform, "Title", "下单列表", 32f, new Color(0.86f, 0.38f, 0.12f), TextAlignmentOptions.Left);
        RectTransform titleRect = title.rectTransform;
        titleRect.anchorMin = new Vector2(0f, 1f);
        titleRect.anchorMax = new Vector2(1f, 1f);
        titleRect.pivot = new Vector2(0f, 1f);
        titleRect.offsetMin = new Vector2(6f, -44f);
        titleRect.offsetMax = new Vector2(-6f, -4f);

        // 卡片容器：从上往下排
        cardParent = UIUtils.CreateRect(transform, "Cards");
        cardParent.anchorMin = new Vector2(0f, 1f);
        cardParent.anchorMax = new Vector2(1f, 1f);
        cardParent.pivot = new Vector2(0f, 1f);
        cardParent.anchoredPosition = new Vector2(0f, -52f);
        cardParent.sizeDelta = new Vector2(0f, 0f);

        VerticalLayoutGroup cardLayout = cardParent.gameObject.AddComponent<VerticalLayoutGroup>();
        cardLayout.spacing = 12f;
        cardLayout.childAlignment = TextAnchor.UpperLeft;
        cardLayout.childControlWidth = false;
        cardLayout.childControlHeight = false;
        cardLayout.childForceExpandWidth = false;
        cardLayout.childForceExpandHeight = false;

        ContentSizeFitter fitter = cardParent.gameObject.AddComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
    }

    /// <summary>按 OrderManager 里当前的订单重建所有卡片</summary>
    private void Refresh()
    {
        if (!initialized || orderManager == null || cardParent == null)
        {
            return;
        }

        for (int i = 0; i < cards.Count; i++)
        {
            if (cards[i] != null)
            {
                cards[i].gameObject.SetActive(false);
                Destroy(cards[i].gameObject);
            }
        }
        cards.Clear();

        List<RecipeSO> orderRecipeList = orderManager.GetOrderList();
        if (orderRecipeList == null)
        {
            return;
        }

        for (int i = 0; i < orderRecipeList.Count; i++)
        {
            RecipeUI card = RecipeUI.Create(cardParent);
            card.UpdateUI(orderRecipeList[i]);
            cards.Add(card);
        }
    }
}
