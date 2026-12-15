using UnityEngine;

public class StoveCounter : BaseCounter
{
    [SerializeField] private FryingRecipeSO fryingRecipeList;
    [SerializeField] private GameObject stoveOnVisual;
    [SerializeField] private GameObject sizzlingParticles;
    [SerializeField]private ProgressBarUI progressBarUI;
    [SerializeField] private AudioSource sound;
    public enum StoveState
    {
        Idle,
        Frying,
        Burning,
    }
    private StoveState state = StoveState.Idle;
    private FryingRecipe fryingRecipe;
    private float fryingTimer = 0;

    public override void Interact(Player player)
    {
        if (player.IsHaveKitchenObject())//玩家手上有食材
        {
            if (IsHaveKitchenObject() == false &&
                fryingRecipeList != null &&
                fryingRecipeList.TryGetFryingRecipe(player.GetKitchenObject().GetKitchenObjectSO(), out FryingRecipe recipe))//灶台为空且该食材有煎制配方
            {
                TransformKitchenObject(player, this);
                StartFrying(recipe);
            }
            else
            {
                Debug.Log("灶台上已有食材，或者这个食材不能煎");
            }
        }
        else
        {
            if (IsHaveKitchenObject() == false)
            {
                Debug.Log("玩家手上没有食材");
            }
            else
            {
                //玩家把煎到一半的食材拿走
                TransformKitchenObject(this, player);

                //关键：食材被拿走后必须复位煎制状态。
                //否则 Update() 还在计时，到点会对一个已经不存在的 kitchenObject 调 DestroyKitchenObject()
                StopFrying();
            }
        }
    }

    private void Update()
    {
        //兜底：灶台上没有食材却还处在 Frying/Burning，说明状态残留，直接复位
        if (state != StoveState.Idle && IsHaveKitchenObject() == false)
        {
            StopFrying();
            return;
        }

        switch (state)
        {
            case StoveState.Idle:
                break;

            case StoveState.Frying:
                if (fryingRecipe == null)
                {
                    StopFrying();
                    break;
                }

                fryingTimer += Time.deltaTime;
                progressBarUI.UpdateProgress(fryingTimer/ fryingRecipe.fryingTime);
                if (fryingTimer > fryingRecipe.fryingTime)
                {
                    DestroyKitchenObject();
                    CreateKitchenObject(fryingRecipe.output.prefab);
                    state = StoveState.Burning;

                    FryingRecipe newFryingRecipe = null;
                    if (fryingRecipeList != null)
                    {
                        fryingRecipeList.TryGetFryingRecipe(GetKitchenObject().GetKitchenObjectSO(), out newFryingRecipe);
                    }
                    StartBurning(newFryingRecipe);
                }
                break;

            case StoveState.Burning:
                if (fryingRecipe == null)
                {
                    StopFrying();
                    break;
                }

                fryingTimer += Time.deltaTime;
                progressBarUI.UpdateProgress(fryingTimer / fryingRecipe.fryingTime);
                if (fryingTimer > fryingRecipe.fryingTime)
                {
                    DestroyKitchenObject();
                    CreateKitchenObject(fryingRecipe.output.prefab);
                    StopFrying();
                }
                break;

            default:
                break;
        }
    }
    private void StartFrying(FryingRecipe fryingRecipe)
    {
        ShowStoveEffect();
        fryingTimer = 0;
        this.fryingRecipe = fryingRecipe;
        state = StoveState.Frying;
        sound.Play();
    }
    private void StartBurning(FryingRecipe fryingRecipe)
    {
        if (fryingRecipe == null)
        {
            Debug.Log("不能获得焦黑肉排");
            StopFrying();
            return;
        }

        ShowStoveEffect();
        fryingTimer = 0;
        this.fryingRecipe = fryingRecipe;
        state = StoveState.Burning;
        sound.Play();
    }

    private void StopFrying()
    {
        state = StoveState.Idle;
        fryingTimer = 0;
        fryingRecipe = null;
        HideStoveEffect();
        sound.Pause();
    }
    private void ShowStoveEffect()
    {
        stoveOnVisual.SetActive(true);
        sizzlingParticles.SetActive(true);
    }
    private void HideStoveEffect()
    {
        stoveOnVisual?.SetActive(false);
        sizzlingParticles?.SetActive(false);
        progressBarUI.Hide();
    }
}
