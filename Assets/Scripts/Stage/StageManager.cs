using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using VContainer;
using VContainer.Unity;

public class StageManager : MonoBehaviour
{
    private int _currentStageIndex;
    private StageProgressManager stageProgressManager;
    private SequenceManager sequenceManager;
    private PauseManager pauseManager;
    private TutorialManager tutorialManager;

    [SerializeField] private GameObject[] stagePrefabs;
    private GameObject stagePrefab;

    [Header("ゲーム画面UI")]
    [SerializeField] private GameObject gameUIPanel;
    [SerializeField] private Button retryButton;
    [SerializeField] private Button startButton;
    [SerializeField] private Button menuButton;

    [Header("メニュー画面UI")]
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private Button continueButton;
    [SerializeField] private Button menuStageSelectButton;
    [SerializeField] private Button backToTitleButton;

    [Header("ゲームクリア画面UI")]
    [SerializeField] private GameObject gameClearPanel;
    [SerializeField] private Button nextStageButton;
    [SerializeField] private Button clearSelectStageButton;
    [SerializeField] private Button cleardRetryButton;
    [SerializeField] private Image[] notClearNeji; // グレーのねじをセットしてクリア時非表示にする
    [SerializeField] private Image[] clearComments;
    [SerializeField] private PerfectAnimation perfectAnimation;

    [Header("チュートリアル")]
    [SerializeField] private Button tutorialButton;
    [SerializeField] private GameObject fadePanel;

    [SerializeField] private Image nejiUI;
    [SerializeField] private Sprite[] nejiImages;

    private int getNejiCount = 0;

    private DoorsController doorsController;
    public bool CanOperateGimmicks => !fadePanel.activeInHierarchy;

    private PlayerController player;
    private GirlfriendController girl;
    private bool isStageFinished;

    private NejiController[] nejis;

    private IObjectResolver resolver;
    private AudioManager audioManager;

    private Coroutine _coroutine;


    [Inject]
    public void Construct(StageProgressManager stageProgressManager, SequenceManager sequenceManager, PauseManager pauseManager, TutorialManager tutorialManager, IObjectResolver resolver, AudioManager audioManager)
    {
        this.stageProgressManager = stageProgressManager;
        this.sequenceManager = sequenceManager;
        this.pauseManager = pauseManager;
        this.tutorialManager = tutorialManager;
        this.resolver = resolver;
        this.audioManager = audioManager;
    }

    private void Awake()
    {
        tutorialButton.onClick.AddListener(RemoveTutorial);
        tutorialButton.gameObject.SetActive(false);
        retryButton.onClick.AddListener(Retry);
        startButton.onClick.AddListener(GameStart);
        menuButton.onClick.AddListener(OpenMenu);

        cleardRetryButton.onClick.AddListener(Retry);
        nextStageButton.onClick.AddListener(GoToNextStage);
        clearSelectStageButton.onClick.AddListener(() => sequenceManager.GoToStageSelection());

        continueButton.onClick.AddListener(GameContinue);
        menuStageSelectButton.onClick.AddListener(() =>
        {
            pauseManager.GameResume();
            sequenceManager.GoToStageSelection();
        });

        backToTitleButton.onClick.AddListener(() =>
        {
            pauseManager.GameResume();
            sequenceManager.GoToTitle();
        });

        tutorialManager.OnTutorial += StartTutorial;
    }

    private void Start()
    {
        _currentStageIndex = sequenceManager.RequestedStageIndex;
        nejiUI.sprite = nejiImages[getNejiCount];
        PlayStageSequense();
    }

    private void SetStage(int stageIndex)
    {
        if (stagePrefabs[stageIndex] != null)
        {
            stagePrefab = resolver.Instantiate(stagePrefabs[stageIndex]);
        }

        IStageResultNotice[] notices = stagePrefab.GetComponentsInChildren<IStageResultNotice>(true);
        nejis = stagePrefab.GetComponentsInChildren<NejiController>(true);
        doorsController = stagePrefab.GetComponentInChildren<DoorsController>(true);
        TutorialObject[] tutorials = stagePrefab.GetComponentsInChildren<TutorialObject>(true);
        tutorialManager.Initialize(tutorials);

        player = stagePrefab.GetComponentInChildren<PlayerController>(true);
        player.PlayerDeath += StartGameSetCoroutine;
        var playerCollider = player != null ? player.GetComponent<CircleCollider2D>() : null;
        girl = stagePrefab.GetComponentInChildren<GirlfriendController>(true);

        foreach (var notice in notices)
        {
            // 呼ぶ処理を購読
            notice.StageFinished += StartGameSetCoroutine;
        }
        foreach (var neji in nejis)
        {
            neji.TriggerNeji += GetNeji;
        }
        foreach (var spring in stagePrefab.GetComponentsInChildren<SpringController>(true))
        {
            spring.Initialize(this, playerCollider);
        }
        foreach (var magnet in stagePrefab.GetComponentsInChildren<MagnetController>(true))
        {
            magnet.Initialize(this);
        }
        foreach (var fan in stagePrefab.GetComponentsInChildren<FanController>(true))
        {
            fan.Initialize(this);
        }
    }

    // ゲームのシーケンスを管理する
    private void PlayStageSequense()
    {
        isStageFinished = false;
        getNejiCount = 0;
        nejiUI.sprite = nejiImages[getNejiCount];

        nejiUI.enabled = false;
        fadePanel.SetActive(true);
        gameClearPanel.SetActive(false);
        gameUIPanel.SetActive(false);
        menuPanel.SetActive(false);
        startButton.gameObject.SetActive(true);

        //myStageIndex = stageProgressManager.GetThisStageIndex();

        pauseManager.AddPauseReason(PauseReason.StartPause);

        // stageを生成する
        SetStage(_currentStageIndex);
    }

    // リトライ（同じステージシーケンスを再呼び出し）
    private void Retry()
    {
        GameSetCancel();

        // 元のプレハブを削除する
        Destroy(stagePrefab);
        PlayStageSequense();
    }

    // スタートボタンから呼ばれる
    private void GameStart()
    {
        fadePanel.SetActive(false);
        pauseManager.RemovePauseReason(PauseReason.StartPause);
        tutorialManager.HideAllTutorials();
        startButton.gameObject.SetActive(false);
        gameUIPanel.SetActive(true);
        nejiUI.enabled = true;

        foreach (var neji in nejis)
        {
            neji.NejiUpDownAnimationStart();
        }
    }

    private void StartGameSetCoroutine(StageResult result, Vector2 direction)
    {
        // 二度呼ばれるのを防ぐ
        if (isStageFinished) return;

        isStageFinished = true;

        _coroutine = StartCoroutine(GameSetCoroutine(result, direction));
    }

    private IEnumerator GameSetCoroutine(StageResult result, Vector2 direction)
    {
        if (result == StageResult.Clear)
        {
            Debug.Log("Clear");

            // ころりアニメーション待機
            if (player != null) player.GoalAnimation(girl.transform);
            yield return new WaitForSeconds(2.5f);

            nejiUI.enabled = false;
            gameUIPanel.SetActive(false);

            fadePanel.SetActive(true);
            gameClearPanel.SetActive(true);
            SetClearRank(getNejiCount);
            //audioManager.PlaySE("result");
            stageProgressManager.RecordClear(_currentStageIndex, getNejiCount);
            getNejiCount = 0;
            _coroutine = null;
        }
        else
        {
            Debug.Log("GameOver");
            if (player != null) player.DeathAnimation(direction);
            if (girl != null) girl.GameOverAnimation();

            yield return new WaitForSeconds(1.66f);

            doorsController.CloseDoors();
            // ドアの閉まるアニメーションを待つ処理をここに書く
            yield return new WaitForSeconds(1.0f);

            _coroutine = null;
            Retry();
        }
    }

    private void GameSetCancel()
    {
        if (_coroutine == null) return;
        StopCoroutine(_coroutine);
        _coroutine = null;
    }

    private void GoToNextStage()
    {
        int nextStageIndex = stageProgressManager.GetNextStageIndex(_currentStageIndex);
        if (stagePrefabs[nextStageIndex])
        {
            //stageProgressManager.SetNextStageIndex(nextStageIndex);
            _currentStageIndex = nextStageIndex;
            Retry();
        }
        Debug.Log("次のステージはありません");
    }

    private void OpenMenu()
    {
        gameUIPanel.SetActive(false);
        fadePanel.SetActive(true);
        pauseManager.AddPauseReason(PauseReason.MenuPause);
        menuPanel.SetActive(true);
    }

    private void GameContinue()
    {
        gameUIPanel.SetActive(true);
        menuPanel.SetActive(false);
        fadePanel.SetActive(false);
        pauseManager.RemovePauseReason(PauseReason.MenuPause);
    }

    private void GetNeji()
    {
        getNejiCount++;
        nejiUI.sprite = nejiImages[getNejiCount];
    }

    // OnFirstContactチュートリアルが発生時に実行
    private void StartTutorial()
    {
        fadePanel.SetActive(true);
        tutorialButton.gameObject.SetActive(true);
    }

    // OnFirstContactチュートリアルを画面タップで終了時に実行
    private void RemoveTutorial()
    {
        tutorialButton.gameObject.SetActive(false);
        fadePanel.SetActive(false);
        tutorialManager.RemoveTutorial();
    }

    private void SetClearRank(int rank)
    {
        // 最初にリセット
        foreach (var neji in notClearNeji)
        {
            neji.enabled = true;
        }
        for (int i = 0; i < clearComments.Length; i++)
        {
            clearComments[i].enabled = false;
        }

        // 獲得したねじだけ表示
        for (int i = 0; i < rank; i++)
        {
            notClearNeji[i].enabled = false;
        }

        bool isPerfect = rank == 3;
        perfectAnimation.gameObject.SetActive(isPerfect);
        if (isPerfect) perfectAnimation.AnimationStart();
        clearComments[rank].enabled = true;
    }

    private void MenuButtonDisable()
    {
        menuButton.enabled = false;
        retryButton.enabled = false;
    }
    private void MenuButtonEnable()
    {
        menuButton.enabled = true;
        retryButton.enabled = true;
    }
}
