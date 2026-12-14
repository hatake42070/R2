using UnityEngine;
using UnityEngine.SceneManagement;

public enum Sequence
{ 
    Title,
    StageSelection,
    Opening,
    Stage,
    GameEnd
}


public class SequenceManager
{
    private Sequence _currentSequence;

    public void ChangeScene(string changeSceneName)
    {
        SceneManager.LoadScene(changeSceneName);
    }

    public void GameEnd()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
            UnityEngine.Application.Quit();
#endif
    }
}
