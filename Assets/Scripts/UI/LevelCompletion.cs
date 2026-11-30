using UnityEngine;

public class LevelCompletion : MonoBehaviour
{

    [SerializeField] private PlayerInventory plInvent;
    [SerializeField] private NewPlayerController plControl;
    [SerializeField] private ShowManager sManager;
    private AllManager localManager;
    private int starCount = 0;
    [SerializeField] private int levelID;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        localManager = FindAnyObjectByType<AllManager>();
    }

    public void EndingPlay()
    {
        //Se o jogador conseguir o painel de vitoria
        if (sManager.VictoryLevelPanel.activeSelf == true)
        {
            //ganha uma estrela da fase
            starCount++;
        }

        //Se o jogador pega todas as 3 moedas 
        if (plInvent.CoinCount == 3)
        {
            //ganha uma estrela da fase
            starCount++;
        }

        //Se o jogador não gastou dashes
        if (plControl.DashCharges == 2)
        {
            //ganha uma estrela da fase
            starCount++;
        }

        //Salva a queantidade de estrelas ganhas nessa fase
        if(starCount > localManager._estrelasQuantia[levelID])
        {
            localManager._estrelasQuantia[levelID] = starCount;
            localManager._money += plInvent.CoinCount;
        }

        print("Salvei o nivel " + levelID + " em " + starCount + " estrelas");

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
