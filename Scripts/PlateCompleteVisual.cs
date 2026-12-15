using System;
using System.Collections.Generic;
using UnityEngine;

public class PlateCompleteVisual : MonoBehaviour
{
    [Serializable]
    public class KichenObjectSO_Model
    {
        public KitchenObjectSO kitchenObjectSO;
        public GameObject model;
    }

    [SerializeField]private List<KichenObjectSO_Model> modelMap;
    public void ShowKitchenObject(KitchenObjectSO kitchenObjectSO)
    {
        foreach (KichenObjectSO_Model item in modelMap)
        {
            if (item.kitchenObjectSO == kitchenObjectSO)
            {
                item.model.SetActive(true);
            }
        }
    }
}
