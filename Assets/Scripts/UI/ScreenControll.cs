using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScreenControll : MonoBehaviour
{
    [SerializeField] private Toggle _toggle;
    [SerializeField] private TextMeshProUGUI _text;


    public void ToggleOn()
    {

        Screen.fullScreen = _toggle.isOn;
        if (_toggle.isOn)
        {
            _text.text = "On";
        } else
        {
            _text.text = "Off";
        }


    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        _toggle.isOn = Screen.fullScreen;
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
