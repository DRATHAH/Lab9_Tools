using UnityEngine;

public interface ISaveable
{
    string SaveID {  get; }
    SaveData GetSaveData();
    void LoadSaveData(SaveData saveData);
}
