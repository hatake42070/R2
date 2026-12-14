using System;
using UnityEngine;

public class SaveData
{
    public int Version = 1;
    public StageSaveData Stage = new();
    public SoundSaveData Sound = new();
}

[Serializable]
public class StageSaveData
{
    public bool[] IsStageUnlocked = new bool[20];  // ステージがアンロックされている：true
    public int[] StageClearRanks = new int[20];    // ステージのクリアランク（０～３）
}

[Serializable]
public class SoundSaveData
{
    public bool IsMuted;
}
