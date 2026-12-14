using UnityEngine;
using UnityEngine.Serialization;
using VContainer;


public class OpeningManager : MonoBehaviour
{
    private Animator _animator;
    private SequenceManager _sequenceManager;
    [SerializeField] private GameObject _doorsPrefab;
    private Animator _doorsAnimator;

    [Inject]
    public void Construct(SequenceManager sequenceManager)
    {
        this._sequenceManager = sequenceManager;
    }

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _doorsAnimator = _doorsPrefab.GetComponent<Animator>();
    }

    private void Start()
    {
        StartOpening();
    }

    private void StartOpening()
    {
        _animator.SetBool("start", true);
    }

    // オープニングアニメーションの最後に呼ばれる（アニメーションイベント）
    private void GoNextScene()
    {
        _sequenceManager.ChangeScene("StageScene");
    }

    private void CloseDoors()
    {
        _doorsAnimator.SetTrigger("DoorsClose");
    }

}
