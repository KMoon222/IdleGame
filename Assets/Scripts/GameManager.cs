using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{


   

    public List<Upgrade> upgrades = new List<Upgrade>();


    void Start()
    {

    }

    void Update()
    {
   
    }




    public Dictionary<string, int> moneyCounter = new Dictionary<string, int>
    {
        { "Coins", 0 },
        { "Gems", 0 }
    };


    public void UpdateCoins(string coins, int change)
    {
        moneyCounter[coins] += change;
    }

}

public class Upgrade
{
    public string clickUpgrade;
    public string passiveSpeedUpgrade;
    public string passiveAmountUpgrade;

}


public enum UpgradeState{ Locked, Available, Purchased}



public enum ResourceType { Coins, Gems }


 //struct UpgradeEffect { float, ResourceType }