using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using VContainer;
using VContainer.Unity;

public class StageSelectionUI : MonoBehaviour
{
    private SequenceManager sequenceManager;
    private StageProgressManager stageProgressManager;

    [SerializeField] private Button _goToTitleButton;
    [SerializeField] private StageButtonUI _stageButtonPrefab;
    [SerializeField] private Transform[] _rows;
    [SerializeField] private Sprite[] _stageButtonImages; // 20枚のステージ画像
    [SerializeField] private Sprite[] _pressedStageButtonImages;
    [SerializeField] private Sprite[] _stageClearRankImages;
    [SerializeField] private Sprite _lockedStageImage;
    [SerializeField] private GameObject _buttonPanel;
    [SerializeField] private Button _resetButton;
    [SerializeField] private Button _unlockAllStageButton;
    private readonly List<StageButtonUI> _stageButtons = new();

    private IObjectResolver _resolver;


    [Inject]
    public void Construct(SequenceManager sequenceManager, StageProgressManager stageProgressManager, IObjectResolver resolver)
    {
        this.sequenceManager = sequenceManager;
        this.stageProgressManager = stageProgressManager;
        this._resolver = resolver;
    }

    private void Awake()
    {
        if (_goToTitleButton != null)
        {
            _goToTitleButton.onClick.AddListener(() => sequenceManager.GoToTitle());
        }
        if (_resetButton != null)
        {
            _resetButton.onClick.AddListener(ResetSaveData);
        }
        if (_unlockAllStageButton != null)
        {
            _unlockAllStageButton.onClick.AddListener(UnlockAllStage);
        }
    }

    private void Start()
    {
        GenerateStageButtons();
    }

    /// <summary>
    /// セーブデータの取得と、ボタンの生成・描画を１メソッドで行っているので，ここを分割する
    /// </summary>
    private void GenerateStageButtons()
    {
        for (int stageIndex = 0; stageIndex < _stageButtonImages.Length; stageIndex++)
        {
            int rowIndex = stageIndex / 5;  // 1行の５つずつボタンを配置する
            StageButtonUI buttonUI = _resolver.Instantiate(_stageButtonPrefab, _rows[rowIndex]);
            _stageButtons.Add(buttonUI);

            int rank = stageProgressManager.GetClearRank(stageIndex);
            bool isUnlocked = stageProgressManager.IsStageUnlocked(stageIndex);

            if (isUnlocked)
            {
                buttonUI.Setup(_stageButtonImages[stageIndex], _pressedStageButtonImages[stageIndex], _stageClearRankImages[rank], isUnlocked, stageIndex, StageButtonClicked);
            }
            else
            {
                buttonUI.Setup(_lockedStageImage, _pressedStageButtonImages[stageIndex], _stageClearRankImages[rank], isUnlocked, stageIndex, StageButtonClicked);
            }
        }
    }

    private void DestroyStageButtons()
    {
        foreach (StageButtonUI buttonUI in _stageButtons)
        {
            Destroy(buttonUI.gameObject);
        }

        _stageButtons.Clear();
    }

    /// <summary>
    /// 遷移を直接実行する処理からｍＰｒｅｓｅｎｔｅｒにステージ番号を知らせる処理に変える
    /// </summary>
    /// <param name="stageIndex"></param>
    private void StageButtonClicked(int stageIndex)
    {
        //stageProgressManager.SetNextStageIndex(stageIndex);
        sequenceManager.StartStage(stageIndex);
        //if (stageIndex == 0)
        //{
        //    sequenceManager.ChangeScene("OpeningScene");
        //}
        //else
        //{
        //    sequenceManager.ChangeScene("StageScene");
        //}
    }

    // --- デバック用 ---
#if UNITY_EDITOR
    private void Update()
    {
        bool controlHeld = Input.GetKey(KeyCode.LeftControl)
            || Input.GetKey(KeyCode.RightControl);

        if (controlHeld && Input.GetKeyDown(KeyCode.R))
        {
            stageProgressManager.ResetSaveData();
            Debug.Log("セーブデータを初期化しました");
        }
    }
#endif

    // twitterアイコンのリセットボタンから呼ばれる
    private void ResetSaveData()
    {
        stageProgressManager.ResetSaveData();
        DestroyStageButtons();
        GenerateStageButtons();
    }

    private void UnlockAllStage()
    {
        stageProgressManager.UnlockAllStage();
        DestroyStageButtons();
        GenerateStageButtons();
    }
}
