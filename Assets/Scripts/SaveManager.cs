using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    #region Singleton
    public static SaveManager instance;
    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogWarning("More than one instance of Save Manager found!");
            return;
        }

        instance = this;
    }
    #endregion

    public List<GameObject> currentEnemies = new List<GameObject>();

    GameData gameData = new GameData();

    public void SaveScore(int score)
    {
        string path = Application.persistentDataPath + "/score.dat";
        BinaryWriter writer = new BinaryWriter(File.Open(path, FileMode.Create));
        writer.Write(score);
        writer.Close();
    }

    public void SaveEnemies()
    {
        gameData.enemies.Clear();
        foreach(GameObject enemy in currentEnemies)
        {
            SaveData data = new SaveData();
            data.position = enemy.transform.position;
            data.rotation = enemy.transform.rotation;
            data.scale = enemy.transform.localScale;
            data.id = enemy.name.ToUpper();

            gameData.enemies.Add(data);
        }

        string json = JsonUtility.ToJson(gameData, true);
        File.WriteAllText(Application.persistentDataPath + "/save.json", json);
    }

    public void LoadScore()
    {
        string path = Application.persistentDataPath + "/score.dat";
        if (!File.Exists(path))
        {
            return;
        }

        BinaryReader reader = new BinaryReader(File.Open(path, FileMode.Open));
        GameManager.instance.SetPoints(reader.ReadInt32());
        reader.Close();
    }

    public void LoadEnemies()
    {
        string path = Application.persistentDataPath + "/save.json";

        // Check if a file exists
        if (!File.Exists(path))
        {
            return;
        }

        string json = File.ReadAllText(path);
        gameData = JsonUtility.FromJson<GameData>(json);

        foreach(GameObject enemy in currentEnemies)
        {
            ObjectPool.instance.Remove(enemy);
        }
        currentEnemies.Clear();

        foreach(SaveData data in gameData.enemies)
        {
            GameObject newEnemy = ObjectPool.instance.LoadObject(data);
            currentEnemies.Add(newEnemy);
            newEnemy.GetComponent<Ship>().Move();
        }
    }
}
