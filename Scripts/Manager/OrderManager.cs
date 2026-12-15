using System;
using System.Collections.Generic;
using UnityEngine;

public class OrderManager : MonoBehaviour
{
    public static OrderManager Instance { get; private set; }

    /// 订单列表发生变化（新增或完成）时触发，UI 订阅它来刷新
    public event EventHandler OnRecipeSpawned;
    public event EventHandler OnRecipeSuccessed;
    public event EventHandler OnRecipeFailed;
    [SerializeField] private RecipeListSO recipeSOList;
    [SerializeField] private float orderRate = 2f;
    [SerializeField] private int orderMaxCount = 5;
    [SerializeField] private float orderTimer = 0;
    private int successDeliveryCount = 0;

    private List<RecipeSO> orderRecipeListSO = new List<RecipeSO>();

    private bool isStartOrder = false;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        // 在 Canvas 下创建（或复用）下单菜单，并绑定到本管理器
        OrderListUI.EnsureInCanvas(this);

        isStartOrder = true;
        if (recipeSOList == null || recipeSOList.recipeList == null || recipeSOList.recipeList.Count == 0)
        {
            Debug.LogWarning("OrderManager：Recipe SO List 没配置或配方是空的，订单不会生成");
            return;
        }
        GameManager.instance.OnStateChanged += GameManager_OnStateChanged;
        
        orderTimer = orderRate; // 开局立刻出一单
    }

    private void GameManager_OnStateChanged(object sender, EventArgs e)
    {
        if (GameManager.instance.IsGamePlayingState())
        {
            StartSpawnOrder();
        }
        
    }

    private void Update()
    {
        if (!isStartOrder) return;
        if (orderRecipeListSO.Count >= orderMaxCount) return;

        orderTimer += Time.deltaTime;
        if (orderTimer >= orderRate)
        {
            orderTimer = 0;
            OrderANewRecipe();
        }
    }

    private void OrderANewRecipe()
    {
        if (recipeSOList == null || recipeSOList.recipeList == null || recipeSOList.recipeList.Count == 0)
            return;

        int index = UnityEngine.Random.Range(0, recipeSOList.recipeList.Count);
        RecipeSO recipe = recipeSOList.recipeList[index];
        if (recipe == null) return;

        orderRecipeListSO.Add(recipe);
        OnRecipeSpawned?.Invoke(this, EventArgs.Empty);
    }

    public void DeliveryRecipe(PlateKitchenObject plateKitchenObject)
    {
        RecipeSO correctRecipe = null;
        foreach (RecipeSO recipe in orderRecipeListSO)
        {
            if (IsCorrect(recipe, plateKitchenObject))
            {
                correctRecipe = recipe;
                break;
            }
        }

        if (correctRecipe == null)
        {
            Debug.Log("没有匹配上的订单（合成失败）");
            OnRecipeFailed?.Invoke(this, EventArgs.Empty);
            return;
        }
        else
        {
            orderRecipeListSO.Remove(correctRecipe);
            Debug.Log("完成订单：" + correctRecipe.recipeName);
            OnRecipeSpawned?.Invoke(this, EventArgs.Empty);
            OnRecipeSuccessed?.Invoke(this, EventArgs.Empty);
            successDeliveryCount++;
        }
            
    }

    public bool IsCorrect(RecipeSO recipe, PlateKitchenObject plateKitchenObject)
    {
        if (recipe == null || plateKitchenObject == null) return false;

        List<KitchenObjectSO> list1 = recipe.kitchenObjectSOList;
        List<KitchenObjectSO> list2 = plateKitchenObject.GetKitchenObjectSOlist();

        if (list1 == null || list2 == null) return false;
        if (list1.Count != list2.Count) return false;

        foreach (KitchenObjectSO kitchenObjectSO in list1)
        {
            if (list2.Contains(kitchenObjectSO) == false)
            {
                return false;
            }
        }
        return true;
    }

    public List<RecipeSO> GetOrderList()
    {
        return orderRecipeListSO;
    }
    
    public void StartSpawnOrder()
    {
        isStartOrder = true;
    }
    public int GetSuccessDeliveryCount()
    {
        return successDeliveryCount;
    }
}
