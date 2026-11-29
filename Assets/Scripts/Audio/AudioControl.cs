using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
public class AudioControl : MonoBehaviour
{
    [SerializeField] private Slider _sliderM;
    [SerializeField] private Slider _sliderSFX;
    [SerializeField] private AudioMixer _mixer;
    [SerializeField] private TextMeshProUGUI _textoMusic;
    [SerializeField] private TextMeshProUGUI _textoSFX;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //LoadVolume();
        _sliderM = GetComponent<Slider>();
        _sliderSFX = GetComponent<Slider>();
        MudarSomMusic();
        MudarSomSFX();

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void MudarSomMusic()
    {
        float volume = _sliderM.value;
        _mixer.SetFloat("volMusic", Mathf.Log10(volume)*20);
        _textoMusic.text = _sliderM.value.ToString() + " %";
        // PlayerPrefs.SetFloat("volMusic", _sliderM.value);
    }

    public void MudarSomSFX()
    {
        float volume = _sliderSFX.value;
        _mixer.SetFloat("volSFX", Mathf.Log10(volume)*20);
        _textoSFX.text = _sliderSFX.value.ToString() + " %";
        //PlayerPrefs.SetFloat("volSFX", _sliderSFX.value);
    }

    // public void LoadVolume()
    //{
    //float volM = PlayerPrefs.GetFloat("volMusic", 100f);
    //float volSFX = PlayerPrefs.GetFloat("VolSFX", 100f);
    //}
}
