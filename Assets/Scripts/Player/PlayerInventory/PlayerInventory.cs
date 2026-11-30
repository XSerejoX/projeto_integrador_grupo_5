using UnityEngine;

public class PlayerInventory : MonoBehaviour
{

    //private AllManager _manager;
    public int RawPizzaCount { get; private set; }
    public int BakedPizzaCount { get; private set; }
    public int CoinCount { get; private set; }
    public int helper = 0;
    public int lHelper = 0;
 

    public void AddRawPizza() 
    { 
        RawPizzaCount++;
        helper++;
    }
    public void AddBakedPizza()
    {
        BakedPizzaCount++;
        lHelper++;
    }
    public void AddCoin() => CoinCount++;

    public bool TryConsumeRawPizza()
    {
        if (RawPizzaCount <= 0) return false;
        RawPizzaCount--;
        return true;
    }

    public int ConsumeAllBakedPizzas()
    {
        int amount = BakedPizzaCount;
        BakedPizzaCount = 0;
        return amount;
    }
}