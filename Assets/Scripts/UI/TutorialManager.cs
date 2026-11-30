using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
public class TutorialManager : MonoBehaviour
{
    //Lista das falas
    [SerializeField] string[] _falas = new string[1];

    [SerializeField] bool[] _tocarAnimacao = new bool[13];

    //Lista de personagens
    [SerializeField] Sprite[] _personagens = new Sprite[1];

    //Lista de personagens2
    [SerializeField] Sprite[] _personagensL = new Sprite[1];

    //Lista de Imagens do tutorial
    [SerializeField] Sprite[] _imagensTuto = new Sprite[1];

    //Caixa de texto UI
    [SerializeField] private TextMeshProUGUI _caixadeTexto;

    //Caixa de imagens do tutorial
    [SerializeField] private Image _caixaImagem;

    //Caixa de imagens dos personagensL
    [SerializeField] private Image _caixaPersonagensL;
    //Caixa de imagens dos personagensL
    [SerializeField] private Image _caixaPersonagens;
    [SerializeField] private NewPlayerController playerController;
    [SerializeField] private Animator animation;

    //Numero de memoria das falas

    private int _falaAtual = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerController.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AvancarDialogo()
    {
        //So pegar fala se ela existir
        if (_falaAtual < _falas.Length)
        {
            //Atualizar texto na caixo
            //Pegando a memoria de qual é a fala atual
            _caixadeTexto.text = _falas[_falaAtual];

            //Confirmamos se Imagem Personagem tem uma imagem
            if (_personagens[_falaAtual] != null)
            {
                _caixaPersonagens.enabled = true;
                _caixaPersonagens.sprite = _personagens[_falaAtual];

                //Se nao tiver
            } else
            {
                _caixaPersonagens.enabled = false;
            }


            //Confirmamos se Imagem Personagem2 tem uma imagem
            if (_personagensL[_falaAtual] != null)
            {
                _caixaPersonagensL.gameObject.SetActive(true);
                _caixaPersonagensL.sprite = _personagensL[_falaAtual];

                //Se nao tiver
            }
            else
            {
                _caixaPersonagensL.gameObject.SetActive(false);
            }


            if (_tocarAnimacao[_falaAtual] != false)
            {
                Animator animation = _caixaPersonagensL.GetComponent<Animator>();
                animation.SetTrigger("Anim");
            }


            //Confirmamos se Imagem Tuto tem uma imagem
            if (_imagensTuto[_falaAtual] != null)
            {
                _caixaImagem.enabled = true;
                _caixaImagem.sprite = _imagensTuto[_falaAtual];

                //Se nao tiver
            }
            else
            {
                _caixaImagem.enabled = false;
            }

            //Conta a fala tocada
            _falaAtual++;
        }
        else
        {
            gameObject.SetActive(false);
            playerController.enabled = true;
        }

    }
}
