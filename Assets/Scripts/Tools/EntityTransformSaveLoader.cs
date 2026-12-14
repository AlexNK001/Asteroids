using System.IO;
using Newtonsoft.Json;
using UnityEngine;

public sealed class EntityTransformSaveLoader
{
    private const string Filename = "shipTransformName.json";

    public void Save(EntityTransformSubData data)
    {
        string json = JsonConvert.SerializeObject(data, Formatting.Indented);
        string path = Path.Combine(Application.persistentDataPath, Filename);
        File.WriteAllText(path, json);
        Debug.Log("Saved EntityTransform to " + path);//
    }

    public EntityTransformSubData Read()
    {
        string path = Path.Combine(Application.persistentDataPath, Filename);
        EntityTransformSubData data = null;

        Debug.Log(path); //
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            data = JsonConvert.DeserializeObject<EntityTransformSubData>(json);
        }

        return data;
    }
}