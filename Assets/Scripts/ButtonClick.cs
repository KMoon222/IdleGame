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
        MoneyText.text = "$" + counter;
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
