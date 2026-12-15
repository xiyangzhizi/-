using UnityEngine;
using UnityEngine.UI;

public class KitchenObjectGridUI : MonoBehaviour
{
    [SerializeField] private KitchenObjectIconUI iconTemplateUI;
    private void Start()
    {
        iconTemplateUI.Hide();
    }
    public void ShowKitchenObjectUI(KitchenObjectSO kitchenObjectSO)
    {
        KitchenObjectIconUI newIconUI = Instantiate(iconTemplateUI,transform);
        newIconUI.Show(kitchenObjectSO.sprite);
    }

}
