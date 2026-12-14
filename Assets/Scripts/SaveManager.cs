using UnityEngine;
using System.IO;

public class SaveManager
{
    private readonly string _savePath;
    private readonly string _backPath;
    private readonly string _tempPath;
    public SaveData Data { get; private set; }

    // コンストラクタでパスの生成
    public SaveManager()
    {
        _savePath = Path.Combine(Application.persistentDataPath, "saveData.json");
        _backPath = _savePath + ".bak";
        _tempPath = _savePath + ".tmp";
        Load();

    }

    public void Save()
    {
        string json = JsonUtility.ToJson(Data, true); // trueで整形

        // まず一時ファイルへ「全部」書き切る
        File.WriteAllText(_tempPath, json);

        if(File.Exists(_savePath))
        {
            File.Replace(_tempPath, _savePath, _backPath);
        }
        else
        {
            File.Move(_tempPath, _savePath);
        }
    }

    public void Load()
    {
        Data = TryLoad(_savePath);

        if(Data == null)
        {
            Debug.LogWarning("メインのセーブが読めません。バックアップから復旧します");
            Data = TryLoad(_backPath);
        }

        if (Data == null)
        {
            Debug.LogWarning("バックアップも読めません。新規データで開始します");
            Data = new SaveData();  // 新規作成
            Data.Stage.IsStageUnlocked[0] = true;
        }
    }

    private SaveData TryLoad(string path)
    {
        try
        {
            if (!File.Exists(path)) return null;

            string json = File.ReadAllText(path);
            return JsonUtility.FromJson<SaveData>(json);
        }
        catch (System.Exception e)
        {
            // 壊れたJSONはここで例外になる。落とさずnullを返して次の段へ
            Debug.LogWarning("セーブの読み込みに失敗: " + path + "\n" + e.Message);
            return null;
        }
    }

    public void ResetSaveData()
    {
        Data = new SaveData();
        Data.Stage.IsStageUnlocked[0] = true;
        Save();
    }

    // ALLという名前であるが、Stage1,2,4,6,11を解放する
    public void UnlockAllStage()
    {
        Data.Stage.IsStageUnlocked[1] = true;
        Data.Stage.IsStageUnlocked[3] = true;
        Data.Stage.IsStageUnlocked[5] = true;
        Data.Stage.IsStageUnlocked[10] = true;
        Save();
    }
}
