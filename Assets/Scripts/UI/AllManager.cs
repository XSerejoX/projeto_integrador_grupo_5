using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
using TMPro;


public class AllManager : MonoBehaviour
{
    public int[] _estrelasQuantia;
    //public int _money;
    //[SerializeField] private TextMeshProUGUI text;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DontDestroyOnLoad(gameObject);
       // text.text = _money.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
