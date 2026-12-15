using Unity.VectorGraphics;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance { get; private set; }
    private const string SOUNDMANAGER_VALUME = "SoundValume";

    [SerializeField] private AudioClipRefsSO audioClipRefsSO;

    private int volume = 5;
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        LoadeValume();
    }

    private void Start()
    {
        if (OrderManager.Instance != null)
        {
            OrderManager.Instance.OnRecipeSuccessed += OrderManager_OnRecipeSuccessed;
            OrderManager.Instance.OnRecipeFailed += OrderManager_OnRecipeFailed;
        }

        CutingCounter.OnCut += CutingCounter_OnCut;
        KitchenObjectHolder.OnDrop += KitchenObjectHolder_OnDrop;
        KitchenObjectHolder.OnPickUP += KitchenObjectHolder_OnPickUP;
        TranshCounter.OnObjectTrashed += TranshCounter_OnObjectTrashed;
       
    }

    private void OnDestroy()
    {
        if (OrderManager.Instance != null)
        {
            OrderManager.Instance.OnRecipeSuccessed -= OrderManager_OnRecipeSuccessed;
            OrderManager.Instance.OnRecipeFailed -= OrderManager_OnRecipeFailed;
        }

        CutingCounter.OnCut -= CutingCounter_OnCut;
        KitchenObjectHolder.OnDrop -= KitchenObjectHolder_OnDrop;
        KitchenObjectHolder.OnPickUP -= KitchenObjectHolder_OnPickUP;
        TranshCounter.OnObjectTrashed -= TranshCounter_OnObjectTrashed;
    }

    private void TranshCounter_OnObjectTrashed(object sender, System.EventArgs e)
    {
        
        PlaySound(audioClipRefsSO != null ? audioClipRefsSO.trash : null);
    }

    private void KitchenObjectHolder_OnPickUP(object sender, System.EventArgs e)
    {
        PlaySound(audioClipRefsSO != null ? audioClipRefsSO.objectPickUp : null);
    }

    private void KitchenObjectHolder_OnDrop(object sender, System.EventArgs e)
    {
        PlaySound(audioClipRefsSO != null ? audioClipRefsSO.objectDrop : null);
    }

    private void CutingCounter_OnCut(object sender, System.EventArgs e)
    {
        PlaySound(audioClipRefsSO != null ? audioClipRefsSO.chop : null);
    }

    private void OrderManager_OnRecipeFailed(object sender, System.EventArgs e)
    {
        PlaySound(audioClipRefsSO != null ? audioClipRefsSO.deliveryFail : null);
    }

    private void OrderManager_OnRecipeSuccessed(object sender, System.EventArgs e)
    {
        PlaySound(audioClipRefsSO != null ? audioClipRefsSO.deliverySuccessed : null);
    }

    public void PlayStepSound()
    {
        PlaySound(audioClipRefsSO != null ? audioClipRefsSO.footStep : null);
    }

    public void PlayStepSound(Vector3 position)
    {
        // 脚步声在玩家位置播，别用相机位置（相机是俯视角，听着会发飘）
        PlaySound(audioClipRefsSO != null ? audioClipRefsSO.footStep : null, position);
    }

    private void PlaySound(AudioClip[] clips, float value = 1.0f)
    {
        Vector3 position = Camera.main != null ? Camera.main.transform.position : transform.position;
        PlaySound(clips, position, value);
    }

    private void PlaySound(AudioClip[] clips, Vector3 position, float value = 1.0f)
    {
        if (clips == null || clips.Length == 0) return;

        int index = Random.Range(0, clips.Length);
        AudioSource.PlayClipAtPoint(clips[index], position, value * (volume / 10.0f));
    }
    public void ChangeVolume()
    {
        volume++;
        if (volume > 10)
        {
            volume = 0;
        }
        SaveVolume();
    }
    public int GetVolume()
    {
        return volume;
    }
    private void SaveVolume()
    {
        PlayerPrefs.SetInt(SOUNDMANAGER_VALUME,volume);
    }
    private void LoadeValume()
    {
        volume = PlayerPrefs.GetInt(SOUNDMANAGER_VALUME,volume);
    }
}
