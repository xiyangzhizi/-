using System.Collections.Generic;
using UnityEngine;

public class PlateKitchenObject : KitchenObject
{
    [SerializeField]private List<KitchenObjectSO> validKitchenObjectSOList = new List<KitchenObjectSO>();
    [SerializeField]private PlateCompleteVisual plateCompleteVisual;
    [SerializeField] private KitchenObjectGridUI kitchenObjectGridUI;
    private List<KitchenObjectSO> kitchenObjectSOList = new List<KitchenObjectSO>();
    public bool AddKitchenObjectSO(KitchenObjectSO kitchenObjectSO)
    {
        if(kitchenObjectSOList.Contains(kitchenObjectSO))
            return false;
        if(validKitchenObjectSOList.Contains(kitchenObjectSO) == false)
            return false;
        plateCompleteVisual.ShowKitchenObject(kitchenObjectSO);
        kitchenObjectGridUI.ShowKitchenObjectUI(kitchenObjectSO);
        kitchenObjectSOList.Add(kitchenObjectSO);
        return true;
    }
    public List<KitchenObjectSO> GetKitchenObjectSOlist()
    {
        return kitchenObjectSOList;
    }
}
