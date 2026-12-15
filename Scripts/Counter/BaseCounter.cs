using UnityEngine;

public class BaseCounter : KitchenObjectHolder
{
    [SerializeField] private GameObject selectCounter;
    public virtual void Interact(Player player)
    {
        

    }
    public virtual void InteractOperate(Player player)
    {

    }
    public void SelectCounter()
    {
        selectCounter.SetActive(true);
    }
    public void CancelSelect()
    {
        selectCounter.SetActive(false);
    }
    
}
