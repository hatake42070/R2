using UnityEngine.SceneManagement;

public class SequenceManager
{
    // 現状シーン名を文字列として記述しているが今後変更するか考える
    private const string TitleScene = "TitleScene";
    private const string StageSelectScene = "StageSelectScene";
    private const string OpeningScene = "OpeningScene";
    private const string StageScene = "StageScene";

    private const int FirstStageIndex = 0;

    public int RequestedStageIndex { get; private set; } = FirstStageIndex;

    public void GoToTitle()
    {
        SceneManager.LoadScene(TitleScene);
    }

    public void GoToStageSelection()
    {
        SceneManager.LoadScene(StageSelectScene);
    }

    /// <summary>
    /// ステージ選択から呼ばれ，オープニングを経由するかの判断を行う
    /// </summary>
    /// <param name="stageIndex">遷移先のステージ番号</param>
    public void StartStage(int stageIndex)
    {
        RequestedStageIndex = stageIndex;

        string destination = stageIndex == FirstStageIndex ? OpeningScene : StageScene;

        SceneManager.LoadScene(destination);
    }

    /// <summary>
    /// オープニングシーンからステージへ遷移する
    /// </summary>
    public void CompleteOpening()
    {
        SceneManager.LoadScene(StageScene);
    }

    /// <summary>
    /// ゲーム終了処理
    /// </summary>
    public void GameEnd()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        UnityEngine.Application.Quit();
#endif
    }
}