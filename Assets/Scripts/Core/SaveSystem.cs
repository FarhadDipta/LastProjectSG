using System;
using System.IO;
using UnityEngine;

[Serializable]
public class SaveData
{
    public int highScore;
    public int bestWave;
    public float bestClearTime; // 0 berarti belum pernah menang
    public int totalWins;
}

public static class SaveSystem
{
    private static readonly string FilePath =
        Path.Combine(Application.persistentDataPath, "savegame.json");

    public static string GetSaveFilePath() => FilePath;

    public static SaveData Load()
    {
        try
        {
            if (!File.Exists(FilePath))
                return new SaveData();

            string json = File.ReadAllText(FilePath);
            SaveData data = JsonUtility.FromJson<SaveData>(json);
            return data ?? new SaveData();
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"SaveSystem: gagal membaca savegame.json ({ex.Message})");
            return new SaveData();
        }
    }

    public static void Save(SaveData data)
    {
        try
        {
            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(FilePath, json);
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"SaveSystem: gagal menyimpan savegame.json ({ex.Message})");
        }
    }

    /// <summary>
    /// Menyimpan hasil sesi baru dan mengembalikan true jika mencetak High Score baru.
    /// </summary>
    public static bool RecordRun(bool isWin, int score, int waveReached, float clearTime)
    {
        SaveData data = Load();
        bool isNewHighScore = score > data.highScore;

        if (isNewHighScore)
            data.highScore = score;

        if (waveReached > data.bestWave)
            data.bestWave = waveReached;

        if (isWin)
        {
            data.totalWins++;
            if (data.bestClearTime <= 0f || clearTime < data.bestClearTime)
                data.bestClearTime = clearTime;
        }

        Save(data);
        Debug.Log($"Data tersimpan di: {FilePath}");
        return isNewHighScore;
    }

    public static void ResetData()
    {
        Save(new SaveData());
    }
}