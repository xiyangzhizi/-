using System;
using UnityEngine;
using static UnityEditor.Rendering.CameraUI;

public class CutingCounter : BaseCounter
{
    [SerializeField]private CuttingRecipeListSO cuttingRecipeList;
    [SerializeField]private ProgressBarUI progressBarUI;
    public static event EventHandler OnCut;
    public int cuttingCount = 0;
    private Animator anim;

    private void Awake()
    {
        anim = GetComponentInChildren<Animator>();
    }
    public void Cut()
    {
        OnCut?.Invoke(this, EventArgs.Empty);
        cuttingCount++;
        anim.SetTrigger("Cut");
    }
    public override void Interact(Player player)
    {
        if (player.IsHaveKitchenObject())//玩家手上有食材
        {
            if (IsHaveKitchenObject() == false)//柜台为空
            {
                cuttingCount = 0;
                TransformKitchenObject(player, this);
            }
            else
            {
                Debug.Log("柜台已满");
            }
        }
        else
        {
            if (IsHaveKitchenObject() == false)
            {
                Debug.Log("手上有食材");
            }
            else
            {
                TransformKitchenObject(this, player);
                progressBarUI.Hide();
            }
        }
    }
    public override void InteractOperate(Player player)
    {
        if (IsHaveKitchenObject())
        {
            bool input = cuttingRecipeList.TryGetCutingRecipe(GetKitchenObject().GetKitchenObjectSO(), out CuttingRecipe cuttingRecipe);
            ;
            if (input)
            {
                Cut();
                progressBarUI.UpdateProgress((float)cuttingCount/cuttingRecipe.cuttingCountMax);

                if (cuttingCount == cuttingRecipe.cuttingCountMax)
                {
                    DestroyKitchenObject();
                    CreateKitchenObject(cuttingRecipe.output.prefab);
                }   
            }
        }

    }
}
