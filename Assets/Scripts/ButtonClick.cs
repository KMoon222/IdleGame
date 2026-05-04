using TMPro;
using UnityEngine;

public class ButtonClick : MonoBehaviour
{

    public TextMeshProUGUI MoneyText;
    
    public int counter = 0;

    private PassiveIncome passiveIncomeScript;




    public void AddOnClick()
    {
        counter = counter + passiveIncomeScript.clickAmt;
        UpdateText();

    }



    public void UpdateText()
    {

        if (counter < 1000)
        {
            MoneyText.text = "$" + counter;
        }
        else if (counter >= 1000 && counter < 1000000)
        {
            MoneyText.text = "$" + (counter / 1000f).ToString("F1") + "K";
        }
        else if (counter >= 1000000 && counter < 1000000000)
        {
            MoneyText.text = "$" + (counter / 1000000f).ToString("F1") + "M";
        }
        else
        {
            MoneyText.text = "$" + counter;
        }



        }


    void Start()
    {


        passiveIncomeScript = GetComponent<PassiveIncome>();


        UpdateText();


    }



    void Update()
    {


        UpdateText();


    }
}
