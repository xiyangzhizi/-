using System;
using System.Collections.Generic;
using UnityEngine;
[Serializable]
public class CuttingRecipe
{
    public KitchenObjectSO input;
    public KitchenObjectSO output;
    public int cuttingCountMax;
}
[CreateAssetMenu()]
public class CuttingRecipeListSO : ScriptableObject
{
    public List<CuttingRecipe> list;
    public KitchenObjectSO GetOutput(KitchenObjectSO input)//遍历cutingRecipe的list中有没有对应的
    {
        foreach (CuttingRecipe recipe in list)
        {
            if (recipe.input == input)
            {
                return recipe.output;
            }
            
        }
        return null;
    }
    public bool TryGetCutingRecipe(KitchenObjectSO input,out CuttingRecipe cuttingRecipe)
    {
        foreach (CuttingRecipe recipe in list)
        {
            if (recipe.input == input)
            {
                cuttingRecipe = recipe;
                return true;
            }

        }
        cuttingRecipe = null;
        return false;
    }
}