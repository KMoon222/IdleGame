using System.Collections;
using NUnit.Framework;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
//using static UnityEditor.Experimental.AssetDatabaseExperimental.AssetDatabaseCounters;
using UnityEngine.UI;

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

    public GameObject passive1AddButton;
    public GameObject passiveGroup1;
    public GameObject passiveSprite1;

    public GameObject passive2AddButton;
    public GameObject passiveGroup2;
    public GameObject passiveSprite2;

    private bool passiveUnlocked = false;

    private bool passiveUnlocked2 = false;

    private bool oneTime = false;

    private int pAmount2;
    private int pUpgradeAmt2;
    private int pUpgradeCost2;
    private float pSpeed2;
    private int pSUpgradeCost2;
    private int pSUpgradeAmt2;
    public TextMeshProUGUI PassiveAmt2;
    public TextMeshProUGUI PassiveSpeed2;
    public TextMeshProUGUI UpPassAmtCost2;
    public TextMeshProUGUI UpPassSpeedCost2;

    public TextMeshProUGUI buyTextClick;
    public TextMeshProUGUI buyTextPassiveAmt;
    public TextMeshProUGUI buyTextPassiveSpeed;
    public TextMeshProUGUI buyTextPassiveAmt2;
    public TextMeshProUGUI buyTextPassiveSpeed2;

    private string message;


    void Start()
    {


        buttonClickScript = GetComponent<ButtonClick>();

        cheatSpeed += MaxPassive1;
        cheatSpeed += MaxPassive2;




        pUpgradeAmt = 0;
        pUpgradeCost = 100;
        pAmount = 1;
        pSpeed = 3.0f;
        pSUpgradeCost = 250;
        pSUpgradeAmt = 0;

        pUpgradeAmt2 = 0;
        pUpgradeCost2 = 500;
        pAmount2 = 10;
        pSpeed2 = 5.0f;
        pSUpgradeCost2 = 750;
        pSUpgradeAmt2 = 0;



        clickAmt = 1;
        clickUpgradeCost = 25;
        clickUpgradeAmt = 0;

        UpdateShopText();

        StartCoroutine(Loop());
        StartCoroutine(Loop2());

    }

    

    IEnumerator Loop()
    {
        while (true)
        {

            if (passiveUnlocked == true) {
                AddPassiveAmount(buttonClickScript.counter, pAmount);
            }


            buttonClickScript.UpdateText();
            yield return new WaitForSeconds(pSpeed);

        }
    }

    IEnumerator Loop2()
    {
        while (true)
        {

            if (passiveUnlocked2 == true)
            {
                AddPassiveAmount(buttonClickScript.counter, pAmount2);
            }

            buttonClickScript.UpdateText();
            yield return new WaitForSeconds(pSpeed2);

        }
    }


    public void Function1()
    {
        PerformPurchase(pUpgradeCost, ref buttonClickScript.counter, out message);
        buyTextPassiveAmt.text = message;
        StartCoroutine(ShowText(buyTextPassiveAmt));
        PassiveIncomeUpgrade(pUpgradeAmt, pUpgradeCost, pAmount, buttonClickScript.counter);
        return;
    }

    public void PassiveIncomeUpgrade(int pUpgradeAmtx, int pUpgradeCostx, int pAmountx, int currentMoneyx)
    {
        if (currentMoneyx >= pUpgradeCostx)
        {

            currentMoneyx -= pUpgradeCostx;
            pUpgradeAmtx += 1;
            pAmountx += 1;
            pUpgradeCostx = pUpgradeAmtx * 200;
            buttonClickScript.counter = currentMoneyx;
            buttonClickScript.UpdateText();
            pUpgradeCost = pUpgradeCostx;
            pAmount = pAmountx;
            pUpgradeAmt = pUpgradeAmtx;
            UpdateShopText();

        }
        return;
    }

    public void Function2()
    {
        PerformPurchase(pSUpgradeCost, ref buttonClickScript.counter, out message);
        buyTextPassiveSpeed.text = message;
        StartCoroutine(ShowText(buyTextPassiveSpeed));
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
                pSUpgradeCostx = pSUpgradeAmtx * 300;
                buttonClickScript.counter = currentMoneyx;
                buttonClickScript.UpdateText();
                pSUpgradeCost = pSUpgradeCostx;
                pSpeed = pSpeedx;
                pSUpgradeAmt = pSUpgradeAmtx;
                UpdateShopText();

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
        }
        else if (pSUpgradeAmt == 9)
        {
            //Debug.Log("You've reached max speed!");
            return;
        }
            return;

    }


    public void Function3()
    {
        PerformPurchase(clickUpgradeCost, ref buttonClickScript.counter, out message);
        buyTextClick.text = message;
        StartCoroutine(ShowText(buyTextClick));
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

            if (clickUpgradeAmtx == 2)
            {
                passive1AddButton.SetActive(true);
            }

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

        PassiveAmt2.text = "Passive Amount: " + pAmount2;
        PassiveSpeed2.text = "Passive Speed: " + pSpeed2 + " seconds";
        UpPassAmtCost2.text = "Cost: " + pUpgradeCost2;


        if (pSUpgradeAmt == 9)
        {
            UpPassSpeedCost.text = "Max!";
        }
        else
        {
            UpPassSpeedCost.text = "Cost: " + pSUpgradeCost;
        }

        if (pSUpgradeAmt2 == 13)
        {
            UpPassSpeedCost2.text = "Max!";
        }
        else
        {
            UpPassSpeedCost2.text = "Cost: " + pSUpgradeCost2;
        }



    }

    void UnlockPassive1(int currentMoneyx)
    {

        if (currentMoneyx >= 50)
        {
            currentMoneyx -= 50;
            buttonClickScript.counter = currentMoneyx;
            passiveGroup1.SetActive(true);
            buyTextPassiveAmt.gameObject.SetActive(true);
            buyTextPassiveSpeed.gameObject.SetActive(true);
            passiveSprite1.SetActive(true);
            passive1AddButton.SetActive(false);
            passiveUnlocked = true;
        }

        return;
    }

    public void Function8()
    {
        UnlockPassive1(buttonClickScript.counter);
    }

    void UnlockPassive2(int currentMoneyx)
    {

        if (currentMoneyx >= 1000)
        {
            currentMoneyx -= 1000;
            buttonClickScript.counter = currentMoneyx;
            passiveGroup2.SetActive(true);
            passiveSprite2.SetActive(true);
            passive2AddButton.SetActive(false);
            passiveUnlocked2 = true;
        }

        return;
    }

    public void Function9()
    {
        UnlockPassive2(buttonClickScript.counter);
    }



    public void Cheat()
    {
        buttonClickScript.counter += 1000;

    }


    public void Cheat2()
    {
        buttonClickScript.counter += 100000;

    }


    void Update()
    {


        if (oneTime == false)
        {
            if (buttonClickScript.counter >= 1000)
            {
                passive2AddButton.SetActive(true);
                oneTime = true;
            }
        }



    }







    public void Function12()
    {
        PerformPurchase(pUpgradeCost2, ref buttonClickScript.counter, out message);
        buyTextPassiveAmt2.text = message;
        StartCoroutine(ShowText(buyTextPassiveAmt2));
        PassiveIncomeUpgrade2(pUpgradeAmt2, pUpgradeCost2, pAmount2, buttonClickScript.counter);
        return;
    }

    public void PassiveIncomeUpgrade2(int pUpgradeAmtx2, int pUpgradeCostx2, int pAmountx2, int currentMoneyx2)
    {
        if (currentMoneyx2 >= pUpgradeCostx2)
        {

            currentMoneyx2 -= pUpgradeCostx2;
            pUpgradeAmtx2 += 1;
            pAmountx2 += 10;
            pUpgradeCostx2 = pUpgradeAmtx2 * 800;
            buttonClickScript.counter = currentMoneyx2;
            buttonClickScript.UpdateText();
            pUpgradeCost2 = pUpgradeCostx2;
            pAmount2 = pAmountx2;
            pUpgradeAmt2 = pUpgradeAmtx2;
            UpdateShopText();

        }
        return;
    }





    public void Function22()
    {
        PerformPurchase(pSUpgradeCost2, ref buttonClickScript.counter, out message);
        buyTextPassiveSpeed2.text = message;
        StartCoroutine(ShowText(buyTextPassiveSpeed2));
        PassiveSpeedUpgrade2(buttonClickScript.counter, pSpeed2, pSUpgradeCost2, pSUpgradeAmt2);
        return;

    }

    public void PassiveSpeedUpgrade2(int currentMoneyx2, float pSpeedx2, int pSUpgradeCostx2, int pSUpgradeAmtx2)
    {
        if (pSUpgradeAmt2 < 9)
        {


            if (currentMoneyx2 >= pSUpgradeCost2)
            {

                currentMoneyx2 -= pSUpgradeCostx2;
                pSUpgradeAmtx2 += 1;
                pSpeedx2 -= 0.5f;
                pSUpgradeCostx2 = pSUpgradeAmtx2 * 1000;
                buttonClickScript.counter = currentMoneyx2;
                buttonClickScript.UpdateText();
                pSUpgradeCost2 = pSUpgradeCostx2;
                pSpeed2 = pSpeedx2;
                pSUpgradeAmt2 = pSUpgradeAmtx2;
                UpdateShopText();

            }
        }
        else if (pSUpgradeAmt2 >= 9 && pSUpgradeAmt2 < 13)
        {
            currentMoneyx2 -= pSUpgradeCostx2;
            pSUpgradeAmtx2 += 1;
            pSpeedx2 -= 0.1f;
            pSUpgradeCostx2 = pSUpgradeAmtx2 * 75;
            buttonClickScript.counter = currentMoneyx2;
            buttonClickScript.UpdateText();
            pSUpgradeCost2 = pSUpgradeCostx2;
            pSpeed2 = pSpeedx2;
            pSUpgradeAmt2 = pSUpgradeAmtx2;
            UpdateShopText();
        }
        else if (pSUpgradeAmt2 == 13)
        {
            //Debug.Log("You've reached max speed!");
            return;
        }
        return;

    }



    public delegate void CheatEvent();
    public event CheatEvent cheatSpeed;

    public void OnCheatButtonClick()
    {
        try
        {
            cheatSpeed.Invoke();
        }
        catch (System.NullReferenceException)
        {
            Debug.Log("cheat fx exception");
        }
        //Debug.Log("cheatinvoke");
    }


    public void PerformPurchase(int cost, ref int currentBalance, out string message)
    {
        if (currentBalance >= cost)
        {
            message = "Bought!";
            return;
        }
        else
        {
            message = "Not enough money!";
            return;
        }
    }



    public void MaxPassive1()
    {
        pSpeed = 0.1f;
        pSUpgradeAmt = 9;
        UpdateShopText();

    }

    public void MaxPassive2()
    {
        pSpeed2 = 0.1f;
        pSUpgradeAmt2 = 13;
        UpdateShopText();

    }


    // text.text = message;




    // PerformPurchase(cost, buttonClickScript.counter, message);



    // StartCoroutine(ShowTextRoutine());


    private IEnumerator ShowText(TextMeshProUGUI text)
    {
        text.gameObject.SetActive(true);

        yield return new WaitForSeconds(2f);

        text.gameObject.SetActive(false);
    }


}
