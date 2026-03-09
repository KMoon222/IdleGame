using TMPro;
using UnityEngine;

public class ButtonClick : MonoBehaviour
{

    public TextMeshProUGUI MoneyText;
    public int counter = 0;




    public void AddOnClick()
    {
        counter++;
        UpdateText();

    }



    public void UpdateText()
    {
        MoneyText.text = "$" + counter;
    }


    void Start()
    {

        UpdateText();


    }



    void Update()
    {
        




    }
}
