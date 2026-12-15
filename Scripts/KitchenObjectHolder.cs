using System;
using UnityEngine;

public class KitchenObjectHolder : MonoBehaviour
{
    [SerializeField] protected Transform holdPoint;
    protected KitchenObject kitchenObject;
    public static event EventHandler OnDrop;
    public static event EventHandler OnPickUP;
    public virtual void Start()
    {

    }

    public KitchenObject GetKitchenObject()
    {
        return kitchenObject;
    }
    public KitchenObjectSO GetKitchenObjectSO()
    {
        return kitchenObject.GetKitchenObjectSO();
    }
    public bool IsHaveKitchenObject()
    {
        return kitchenObject != null;
    }

    public void SetKitchenObject(KitchenObject kitchenObject)
    {
        if (this.kitchenObject != kitchenObject && kitchenObject != null && this is BaseCounter)
        {
            OnDrop?.Invoke(this,EventArgs.Empty);
        }
        else if (this.kitchenObject != kitchenObject && kitchenObject != null && this is Player)
        {
            OnPickUP?.Invoke(this, EventArgs.Empty);
        }
        this.kitchenObject = kitchenObject;
        kitchenObject.transform.localPosition = Vector3.zero;  
    }

    public Transform GetHoldPoint()
    {
        return holdPoint;
    }

    public void TransformKitchenObject(KitchenObjectHolder sourceCounter, KitchenObjectHolder targetCounter)
    {
        if (sourceCounter.kitchenObject == null)
        {
            Debug.Log("没有食材，转移失败");
            return;
        }
        else if (targetCounter.kitchenObject != null)
        {
            Debug.Log("人物身上有食材，转移失败");
            return;
        }

        targetCounter.AddKitchenObject(sourceCounter.GetKitchenObject());
        sourceCounter.ClearKitchenObject();
    }

    public void AddKitchenObject(KitchenObject kitchenObject)
    {
        kitchenObject.transform.SetParent(holdPoint);
        SetKitchenObject(kitchenObject);
    }

    public void ClearKitchenObject()
    {
        kitchenObject = null;
    }

    public void CreateKitchenObject(GameObject kitchenObjectPrefab)
    {
        KitchenObject kitchenObject = Instantiate(kitchenObjectPrefab, holdPoint).GetComponent<KitchenObject>();
        SetKitchenObject(kitchenObject);
    }

    public void DestroyKitchenObject()
    {
        // 没有食材时直接返回：否则 kitchenObject.gameObject 会抛 NullReferenceException
        if (kitchenObject == null)
        {
            return;
        }

        Destroy(kitchenObject.gameObject);
        ClearKitchenObject();
    }
}
