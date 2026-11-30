using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
using TMPro;


public class AllManager : MonoBehaviour
{
    public int[] _estrelasQuantia;
    public static AllManager _gerenciadorPrincipalInstance;
    public int _money;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        // Se eu já possuo uma instância definida    E     a instância definida não sou eu
        if(_gerenciadorPrincipalInstance != null    &&     _gerenciadorPrincipalInstance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            _gerenciadorPrincipalInstance = this;
            gameObject.name = "GerenciadorOficial";
        }

            DontDestroyOnLoad(gameObject);
       // text.text = _money.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
