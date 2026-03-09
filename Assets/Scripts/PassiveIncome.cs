using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEditor.Experimental.AssetDatabaseExperimental.AssetDatabaseCounters;

public class PassiveIncome : MonoBehaviour
{

    public TextMeshProUGUI MoneyText;
    private int pUpgradeAmt;
    private int pUpgradeCost;
    private int pAmount;

    private ButtonClick buttonClickScript;




    void Start()
    {
        buttonClickScript = GetComponent<ButtonClick>();


        pUpgradeAmt = 0;
        pUpgradeCost = 10;
        pAmount = 1;


        StartCoroutine(Loop());

    }


    IEnumerator Loop()
    {
        while (true)
        {
            AddPassiveAmount(buttonClickScript.counter, pAmount);

            buttonClickScript.UpdateText();
            yield return new WaitForSeconds(3.0f);

        }
    }

    public void Function()
    {
        PassiveIncomeUpgrade(pUpgradeAmt, pUpgradeCost, pAmount, buttonClickScript.counter);
        Debug.Log("ran function");
        return;
    }

    public void PassiveIncomeUpgrade(int pUpgradeAmt, int pUpgradeCost, int pAmount, int currentMoney)
    {
        Debug.Log("current money is " + currentMoney);
        Debug.Log("current upgrade cost is " + pUpgradeCost);
        if (currentMoney >= pUpgradeCost)
        {

            currentMoney -= pUpgradeCost;
            pUpgradeAmt += 1;
            pAmount += 1;
            pUpgradeCost = pUpgradeAmt * 25;

        }
        return;
    }

    
   

    void AddPassiveAmount(int currentMoney, int pAmount)
    {
        buttonClickScript.counter += pAmount;

    }


    void Update()
    {
        
        //AddPassiveAmount(currentMoney, pAmount);
    }
}
