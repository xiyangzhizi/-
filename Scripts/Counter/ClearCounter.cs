using UnityEngine;

public class ClearCounter : BaseCounter
{
    public override void Interact(Player player)
    {
        if (player.IsHaveKitchenObject())//玩家手上有物体
        {
            if (player.GetKitchenObject().TryGetComponent<PlateKitchenObject>(out PlateKitchenObject plateKitchenObject))//手上有盘子
            {
                if (IsHaveKitchenObject() == false)//柜台为空
                {
                    TransformKitchenObject(player, this);
                }
                else
                {
                    bool isSuccess = plateKitchenObject.AddKitchenObjectSO(GetKitchenObjectSO());
                    if(isSuccess)
                        DestroyKitchenObject();
                }
            }
            else//手上是食材
            {
                if (IsHaveKitchenObject() == false)//柜台为空
                {
                    TransformKitchenObject(player, this);
                }
                else
                {
                    if (GetKitchenObject().TryGetComponent<PlateKitchenObject>(out plateKitchenObject))
                    {
                        if (plateKitchenObject.AddKitchenObjectSO(player.GetKitchenObjectSO()))
                        {
                            player.DestroyKitchenObject();
                        }
                        
                    }
                }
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
            }
        }
    }

}
