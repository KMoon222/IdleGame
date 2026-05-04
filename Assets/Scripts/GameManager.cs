using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using UnityEngine;




[Serializable]
public class PlayerData
{
    public int money;
}

[Serializable]
public class DictionaryEntry
{
    public string Key;
    public int Value; 

    public DictionaryEntry() { } 
    public DictionaryEntry(string key, int value)
    {
        Key = key;
        Value = value;
    }
}

public class XMLSaver : MonoBehaviour
{
    public void SaveDictionary(Dictionary<string, int> dictionary, string fileName)
    {
        List<DictionaryEntry> entries = new List<DictionaryEntry>();
        foreach (var pair in dictionary)
        {
            entries.Add(new DictionaryEntry(pair.Key, pair.Value));
        }

        string path = Path.Combine(Application.persistentDataPath, fileName);

        XmlSerializer serializer = new XmlSerializer(typeof(List<DictionaryEntry>));
        using (FileStream stream = new FileStream(path, FileMode.Create))
        {
            serializer.Serialize(stream, entries);
        }


        XmlDocument doc = new XmlDocument();
        doc.Load(path);
        Dictionary<string, string> dict = new Dictionary<string, string>();

        foreach (XmlNode node in doc.DocumentElement.ChildNodes)
        {
            string key = node.Attributes["id"].Value;
            string value = node.InnerText;
            dict.Add(key, value);
        }
    }


}



public class GameManager : MonoBehaviour
{

    public List<Upgrade> upgrades = new List<Upgrade>();
    private ButtonClick buttonClickScript;

    public PlayerData playerData;

    private string _path;

    private string _dataPath;
    private string _textFile;


    void Awake()
    {

        buttonClickScript = FindObjectOfType<ButtonClick>();

        _path = Path.Combine(Application.persistentDataPath, "save.json");

        if (File.Exists(_path))
        {
            string json = File.ReadAllText(_path);
            PlayerData data = JsonUtility.FromJson<PlayerData>(json);
            playerData = data;
            buttonClickScript.counter = playerData.money;


        }


        _dataPath = Path.Combine(Application.persistentDataPath, "Player_Data");
        _textFile = Path.Combine(_dataPath, "Save_Data.txt");

        Directory.CreateDirectory(_dataPath);

        _textFile = Path.Combine(_dataPath, "Save_Data.txt");
        File.WriteAllText(_textFile, "<SAVE DATA>\n", Encoding.UTF8);



    }


    void Start()
    {

    }


    public void ClearMoney()
    {
        buttonClickScript.counter = 0;
    }

    private void OnApplicationQuit()
    {
        SaveJson();


        File.AppendAllText(_textFile, $"Game started: {DateTime.Now}\n");
    }




    public void QuitGame()
    {
        Application.Quit();
    }



    public void SaveJson()
    {

        var data = new PlayerData
        {
            money = buttonClickScript.counter
        };

        string json = JsonUtility.ToJson(data);

        File.WriteAllText(_path, json);
        Debug.Log($"Saved game to '{_path}'");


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






























