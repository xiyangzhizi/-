using UnityEngine;
//≤÷ø‚¿‡πÒÃ®
public class containerCounter : BaseCounter
{
    [SerializeField] private KitchenObjectSO kitchenObjectSO;
    private Animator animator;
    public override void Start()
    {
        base.Start();

    }
    private void Awake()
    {
        animator = GetComponentInChildren<Animator> ();
    }
    public override void Interact(Player player)
    {
        base.Interact(player);
        if (player.IsHaveKitchenObject())return;

        CreateKitchenObject(kitchenObjectSO.prefab);
        
        TransformKitchenObject(this, player);
        animator.SetTrigger("OpenClose");
    }
    
}
