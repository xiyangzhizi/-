using TMPro;
using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameObject uiParent;
    [SerializeField] private TextMeshProUGUI numberText;
    

    private void Start()
    {
        Hide();
        GameManager.instance.OnStateChanged += GameManager_OnStateChanged;
    }

    private void GameManager_OnStateChanged(object sender, System.EventArgs e)
    {
        if (GameManager.instance.IsGameOverSet())
        {
            Show();
        }
    }

    private void Show()
    {
        
        uiParent.SetActive(true);
        numberText.text = OrderManager.Instance.GetSuccessDeliveryCount().ToString();
        
    }
    private void Hide()
    {
        uiParent?.SetActive(false);
        
    }
}
