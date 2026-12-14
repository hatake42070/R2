using UnityEngine;

/// <summary>
/// ステージの進捗（クリア状況）を管理する
/// </summary>
public class StageProgressManager
{
    //private int _nextStageIndex = 0;

    private readonly SaveManager _saveManager;
    private StageSaveData StageData => _saveManager.Data.Stage;

    // テスト時のみステージを1,2,4,6の順に開放する
    private int GetTestStageIndex(int stageIndex) => stageIndex switch
    {
        0 => 1,
        1 => 3,
        3 => 5,
        5 => 10,
        _ => 0
    };


    public StageProgressManager(SaveManager saveManager)
    {
        _saveManager = saveManager;
    }

    public void RecordClear(int stageIndex, int score)
    {
        StageData.StageClearRanks[stageIndex] = Mathf.Max(StageData.StageClearRanks[stageIndex], score);

        if (StageData.IsStageUnlocked[GetTestStageIndex(stageIndex)] == false)
        {
            StageData.IsStageUnlocked[GetTestStageIndex(stageIndex)] = true;
        }

        _saveManager.Save();
    }

    public int GetClearRank(int stageIndex)
    {
        return StageData.StageClearRanks[stageIndex];
    }

    public bool IsStageUnlocked(int stageIndex)
    {
        return StageData.IsStageUnlocked[stageIndex];
    }

    //public void SetNextStageIndex(int stageIndex)
    //{
    //    _nextStageIndex = stageIndex;
    //}

    //public int GetThisStageIndex()
    //{
    //    return _nextStageIndex;
    //}

    public int GetNextStageIndex(int stageIndex)
    {
        return GetTestStageIndex(stageIndex);
    }

    public void ResetSaveData()
    {
        _saveManager.ResetSaveData();
    }

    public void UnlockAllStage()
    {
        _saveManager.UnlockAllStage();
    }
}
