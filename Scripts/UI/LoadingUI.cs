using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class LoadingUI : MonoBehaviour
{
    [SerializeField]private TextMeshProUGUI dotText;

    private void Start()
    {
        StartCoroutine(DotAanimation());
    }
    IEnumerator DotAanimation()
    {
        while (true)
        {
            dotText.text = ".";
            yield return new WaitForSeconds(0.3f);
            dotText.text = "..";
            yield return new WaitForSeconds(0.3f);
            dotText.text = "...";
            yield return new WaitForSeconds(0.3f);
            dotText.text = "....";
            yield return new WaitForSeconds(0.3f);
            dotText.text = ".....";
            yield return new WaitForSeconds(0.3f);
        }
    }
}
