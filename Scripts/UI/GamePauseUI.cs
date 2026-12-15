using UnityEngine;
using UnityEngine.UI;

public class GamePauseUI : MonoBehaviour
{
    [SerializeField]private GameObject uiParent;
    [SerializeField]private Button resumeButton;
    [SerializeField]private Button menuButton;
    [SerializeField]private Button setingsButton;
    [SerializeField]private SetingsUI SetingsUI;
    
    private void Start()
    {
        Hide();
        GameManager.instance.OnGamePaused += GameMannger_OnGamePaused;
        GameManager.instance.OnGameUnPaused += GameMannger_OnGameUnPaused;
        resumeButton.onClick.AddListener(() =>
        {
            GameManager.instance.ToggleGame();
        });
        menuButton.onClick.AddListener(() =>
        {
            Loader.Load(Loader.Sence.GameMenuSence);
        });
        setingsButton.onClick.AddListener(() =>
        {
            SetingsUI.Show();
            Hide();
        });
    }

    private void GameMannger_OnGameUnPaused(object sender, System.EventArgs e)
    {
        Hide();
    }

    private void GameMannger_OnGamePaused(object sender, System.EventArgs e)
    {
        Show();
    }

    private void Show()
    {
        uiParent.SetActive(true);
    }
    private void Hide()
    {
        uiParent?.SetActive(false);
    }
}
