using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance {  get; private set; }
    private AudioSource audioSource;
    private const string MUSICMANAGER_VOLUME = "MusicManagerVolume";
    private float originalVolume;
    private int volume;//用户可以设置的大小;
    private void Awake()
    {
        Instance = this;
        audioSource = GetComponent<AudioSource>();
        LoadeValume();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        originalVolume = audioSource.volume;
        
        UpdataVolume();
    }
    public void ChangeVolume()
    {
        volume++;
        if (volume > 10)
        {
            volume = 0;
        }
        UpdataVolume();
    }
    private void UpdataVolume()
    {
        if (volume == 0)
        {
            audioSource.enabled = false;
        }
        else
        {
            audioSource.enabled = true;
            audioSource.volume = originalVolume * (volume / 10f);
        }
        SaveVolume();
    }
    public int GetVolume()
    {
        return volume;
    }
    private void SaveVolume()
    {
        PlayerPrefs.SetInt(MUSICMANAGER_VOLUME, volume);
    }
    private void LoadeValume()
    {
        volume = PlayerPrefs.GetInt(MUSICMANAGER_VOLUME,volume);
    }

}
