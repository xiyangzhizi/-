using TMPro;
using UnityEngine;

public class CountDownUI : MonoBehaviour
{
    [SerializeField]private TextMeshProUGUI numberUI;
    private void Start()
    {
        GameManager.instance.OnStateChanged += GameManger_OnStateChanged;
    }
    private void Update()
    {
        if (GameManager.instance.IsCountDown())
        {
            numberUI.text =Mathf.CeilToInt(GameManager.instance.GetCountDownTimer()).ToString();
        }
    }
    private void GameManger_OnStateChanged(object sender, System.EventArgs e)
    {
        if (GameManager.instance.IsCountDown())
        {
            numberUI.gameObject.SetActive(true);
        }
        else
        {
            numberUI.gameObject.SetActive(false); 
        }
    }
}
