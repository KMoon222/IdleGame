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
    private float pSpeed;
    private int pSUpgradeCost;
    private int pSUpgradeAmt;

    public int clickAmt;
    private int clickUpgradeCost;
    private int clickUpgradeAmt;


    private ButtonClick buttonClickScript;

    public TextMeshProUGUI ClickAmt;
    public TextMeshProUGUI PassiveAmt;
    public TextMeshProUGUI PassiveSpeed;
    public TextMeshProUGUI UpClCost;
    public TextMeshProUGUI UpPassAmtCost;
    public TextMeshProUGUI UpPassSpeedCost;


    void Start()
    {


        buttonClickScript = GetComponent<ButtonClick>();


        pUpgradeAmt = 0;
        pUpgradeCost = 10;
        pAmount = 0;
        pSpeed = 3.0f;
        pSUpgradeCost = 25;
        pSUpgradeAmt = 0;

        clickAmt = 1;
        clickUpgradeCost = 25;
        clickUpgradeAmt = 0;

        UpdateShopText();


        StartCoroutine(Loop());

    }


    IEnumerator Loop()
    {
        while (true)
        {

            
            AddPassiveAmount(buttonClickScript.counter, pAmount);

            buttonClickScript.UpdateText();
            yield return new WaitForSeconds(pSpeed);

        }
    }

    public void Function1()
    {
        PassiveIncomeUpgrade(pUpgradeAmt, pUpgradeCost, pAmount, buttonClickScript.counter);
        //Debug.Log("ran function");
        return;
    }

    public void PassiveIncomeUpgrade(int pUpgradeAmtx, int pUpgradeCostx, int pAmountx, int currentMoneyx)
    {
        //Debug.Log("current money is " + currentMoneyx);
        //Debug.Log("current upgrade cost is " + pUpgradeCostx);
        if (currentMoneyx >= pUpgradeCostx)
        {

            currentMoneyx -= pUpgradeCostx;
            pUpgradeAmtx += 1;
            pAmountx += 1;
            pUpgradeCostx = pUpgradeAmtx * 25;
            buttonClickScript.counter = currentMoneyx;
            buttonClickScript.UpdateText();
            pUpgradeCost = pUpgradeCostx;
            pAmount = pAmountx;
            pUpgradeAmt = pUpgradeAmtx;
            //Debug.Log("current money is " + currentMoneyx);
            //Debug.Log("current upgrade cost is " + pUpgradeCost);
            //Debug.Log("current passive amount is " + pAmount);
            UpdateShopText();

        }
        return;
    }

    public void Function2()
    {
        PassiveSpeedUpgrade(buttonClickScript.counter, pSpeed, pSUpgradeCost, pSUpgradeAmt);
        return;

    }

    public void PassiveSpeedUpgrade(int currentMoneyx, float pSpeedx, int pSUpgradeCostx, int pSUpgradeAmtx)
    {

        if (pSUpgradeAmt < 5)
        {


            if (currentMoneyx >= pSUpgradeCost) {

                currentMoneyx -= pSUpgradeCostx;
                pSUpgradeAmtx += 1;
                pSpeedx -= 0.5f;
                pSUpgradeCostx = pSUpgradeAmtx * 75;
                buttonClickScript.counter = currentMoneyx;
                buttonClickScript.UpdateText();
                pSUpgradeCost = pSUpgradeCostx;
                pSpeed = pSpeedx;
                pSUpgradeAmt = pSUpgradeAmtx;
                UpdateShopText();
                //Debug.Log("first if . amt is " + pSUpgradeAmt);

            }
        }
        else if (pSUpgradeAmt >= 5 && pSUpgradeAmt < 9 )
        {
            currentMoneyx -= pSUpgradeCostx;
            pSUpgradeAmtx += 1;
            pSpeedx -= 0.1f;
            pSUpgradeCostx = pSUpgradeAmtx * 75;
            buttonClickScript.counter = currentMoneyx;
            buttonClickScript.UpdateText();
            pSUpgradeCost = pSUpgradeCostx;
            pSpeed = pSpeedx;
            pSUpgradeAmt = pSUpgradeAmtx;
            UpdateShopText();
            //Debug.Log("2nd  elif. amt is " + pSUpgradeAmt);
        }
        else if (pSUpgradeAmt == 9)
        {
            //Debug.Log("third elif. amt is " + pSUpgradeAmt);
            Debug.Log("You've reached max speed!");
            return;
        }
            return;

    }




    public void Function3()
    {
        ClickUpgrade(clickUpgradeAmt, clickUpgradeCost, clickAmt, buttonClickScript.counter);
        return;
    }


    public void ClickUpgrade(int clickUpgradeAmtx, int clickUpgradeCostx, int clickAmtx, int currentMoneyx)
    {
        if (currentMoneyx >= clickUpgradeCostx)
        {

            currentMoneyx -= clickUpgradeCostx;
            clickUpgradeAmtx += 1;
            clickAmtx += 1;
            clickUpgradeCostx = clickUpgradeAmtx * 50;
            buttonClickScript.counter = currentMoneyx;
            buttonClickScript.UpdateText();
            clickUpgradeCost = clickUpgradeCostx;
            clickAmt = clickAmtx;
            clickUpgradeAmt = clickUpgradeAmtx;
            UpdateShopText();

        }
        return;
    }










    void AddPassiveAmount(int currentMoney, int pAmount)
    {
        buttonClickScript.counter += pAmount;

    }


    public void UpdateShopText()
    {
        ClickAmt.text = "Click Amount: " + clickAmt;
        PassiveAmt.text = "Passive Amount: " + pAmount;
        PassiveSpeed.text = "Passive Speed: " + pSpeed +  " seconds";
        UpClCost.text = "Cost: " + clickUpgradeCost;
        UpPassAmtCost.text = "Cost: " + pUpgradeCost;
        UpPassSpeedCost.text = "Cost: " + pSUpgradeCost;



    }






    void Update()
    {
        
        //AddPassiveAmount(currentMoney, pAmount);
    }
}
