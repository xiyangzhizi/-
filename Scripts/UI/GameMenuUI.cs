using UnityEngine;
using UnityEngine.UI;

public class GameMenuUI : MonoBehaviour
{
    [SerializeField] private Button startButton;
    [SerializeField] private Button quiteButton;
    private void Start()
    {
        startButton.onClick.AddListener(() =>
        {
            Loader.Load(Loader.Sence.GameSence);
        });
        quiteButton.onClick.AddListener(() =>
        {
            Application.Quit();
        });

    }
}
