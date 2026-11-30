using UnityEngine;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

public static class save
{

    public static void SaveChungus(logicScript ls)
    {
        BinaryFormatter formatter = new BinaryFormatter();
        string path = Application.persistentDataPath + "/chungus.sus";
        FileStream stream = new FileStream(path, FileMode.Create);

        data data = new data(ls);

        formatter.Serialize(stream, data);
        stream.Close();
    }

    public static data LoadChungus()
    {
        string path = Application.persistentDataPath + "/chungus.sus";
        if (File.Exists(path))
        {
            BinaryFormatter formatter = new BinaryFormatter();
            FileStream stream = new FileStream(path, FileMode.Open);

            data data = formatter.Deserialize(stream) as data;
            stream.Close();

            return data;
        }
        else
        {
            Debug.LogError("Save file not found in" + path);
            return null;
        }
    }
}
