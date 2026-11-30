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
    private float _sliderValueM;
    private float _sliderValueSFX;

    private void Start()
    {
        
    }

    void Awake()
    {

        _mixer.GetFloat("volMusic", out _sliderValueM);
        _sliderValueM = Mathf.Pow(10, (_sliderValueM / 20));
        _sliderM.value = _sliderValueM;

        _mixer.GetFloat("volSFX", out _sliderValueSFX);
        _sliderValueSFX = Mathf.Pow(10, (_sliderValueSFX / 20));
        _sliderSFX.value = _sliderValueSFX;

        //LoadVolume();
        MudarSomMusic();
        MudarSomSFX();

    }

    // Update is called once per frame
    void Update()
    {
      MudarSomMusic();
      MudarSomSFX();  
    }

    public void MudarSomMusic()
    {
        float volume = _sliderM.value;
        _mixer.SetFloat("volMusic", Mathf.Log10(volume)*20);
        _textoMusic.text = (_sliderM.value * 100).ToString("F0") + " %";
         //PlayerPrefs.SetFloat("volMusic", _sliderM.value);
    }

    public void MudarSomSFX()
    {
        float volume = _sliderSFX.value;
        _mixer.SetFloat("volSFX", Mathf.Log10(volume)*20);
        _textoSFX.text = (_sliderSFX.value * 100).ToString("F0") + " %";
       //PlayerPrefs.SetFloat("volSFX", _sliderSFX.value);
    }

     //public void LoadVolume()
    //{
    //float volM = PlayerPrefs.GetFloat("volMusic");
    //float volSFX = PlayerPrefs.GetFloat("VolSFX");
    //}
}
