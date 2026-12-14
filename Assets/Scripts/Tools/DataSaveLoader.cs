using System.IO;
using Newtonsoft.Json;
using UnityEngine;

public sealed class DataSaveLoader
{
    private const string Filename = "data.json";

    public void Save(Data data)
    {
        string json = JsonConvert.SerializeObject(data, Formatting.Indented);
        string path = Path.Combine(Application.persistentDataPath, Filename);
        File.WriteAllText(path, json);
        Debug.Log("Saved data to " + path);//
    }

    public Data Read()
    {
        string path = Path.Combine(Application.persistentDataPath, Filename);
        Data data = null;

        // Debug.Log(path); //
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            data = JsonConvert.DeserializeObject<Data>(json);
        }

        return data;
    }
}
