using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class CharacterSaveData
{
    public float Money;
    public float Exp;
    public int Level;
    public float ExpNext;
}

[Serializable]
public class InventoryCartSlotData
{
    public string cartItemId; // id of CartItems ScriptableObject
}

[Serializable]
public class InventoryCartSaveData
{
    public List<InventoryCartSlotData> slots = new List<InventoryCartSlotData>();
}

[Serializable]
public class GameSaveData
{
    public CharacterSaveData character = new CharacterSaveData();
    public InventoryCartSaveData cartInventory = new InventoryCartSaveData();
}

public static class SaveSystem
{
    static string SavePath => Path.Combine(Application.persistentDataPath, "game_save.json");

    public static void Save(GameSaveData data)
    {
        try
        {
            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(SavePath, json);
            Debug.Log($"Saved to {SavePath}\n{json}");
        }
        catch (Exception e)
        {
            Debug.LogError($"Save failed: {e}");
        }
    }

    public static bool TryLoad(out GameSaveData data)
    {
        data = null;
        try
        {
            if (!File.Exists(SavePath)) return false;
            string json = File.ReadAllText(SavePath);
            data = JsonUtility.FromJson<GameSaveData>(json);
            return data != null;
        }
        catch (Exception e)
        {
            Debug.LogError($"Load failed: {e}");
            data = null;
            return false;
        }
    }
}


