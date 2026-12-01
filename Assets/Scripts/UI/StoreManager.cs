using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StoreManager : MonoBehaviour
{
    private AllManager _allManager;
    private int _moneyGain;
    [SerializeField] private TextMeshProUGUI _textMoney;
    [SerializeField] private TextMeshProUGUI _textNameChar;
    [SerializeField] private string[] _names = new string[1];
    [SerializeField] private Sprite[] _persona = new Sprite[1];
    [SerializeField] private Image _skinImagem;
    [SerializeField] private Button _buttonSelect;
    [SerializeField] private Button _buttonCostsMoney;
    private int selector = 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _allManager = FindAnyObjectByType<AllManager>();
        MoneyCount();
        _skinImagem.sprite = _persona[0];
        _textNameChar.text = _names[0];

    }

    public void NextOption()
    {
        selector++;
        if (selector > _persona.Length)
        {
            selector = 1;
        }

        Updatepersona(selector);
    }

    public void BackOption()
    {
        selector--;

        if (selector <= 0)
        {
            selector = _persona.Length;
        }

        Updatepersona(selector);
    }


    private void Updatepersona(int sPersona)
    {
        var idxPerson = sPersona - 1;
        _skinImagem.sprite = _persona[idxPerson];
        _textNameChar.text = _names[idxPerson];
        print("Numero: " + sPersona);

        if (sPersona != -1)
        {
            _buttonSelect.gameObject.SetActive(false);
            _buttonCostsMoney.gameObject.SetActive(true);
        }
        else
        {
            _buttonSelect.gameObject.SetActive(true);
            _buttonCostsMoney.gameObject.SetActive(false);
        }
    }

    void MoneyCount()
    {
        _moneyGain = _allManager._money;
        _textMoney.text = _moneyGain.ToString();

    }

    // Update is called once per frame
    void Update()
    {

    }
}
