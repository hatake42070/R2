using System;
using UnityEngine;
using UnityEngine.Serialization;

public class TutorialObject : MonoBehaviour
{
    [SerializeField] private Animator _animator;
    [SerializeField] private TutorialMode _tutorialMode = TutorialMode.OnGameStart;
    [SerializeField] private SpriteRenderer _hukidasi;
    [SerializeField] private SpriteRenderer _highrightRenderer;

    // チュートリアルを発生させるコライダーを設置
    [SerializeField] private TutorialTrigger2D _contactTrigger;

    public event Action<TutorialObject> TutorialEnable = delegate { };
    private bool notified = false;

    private void Awake()
    {
        if (_hukidasi)
        {
            _hukidasi.enabled = false;
        }
        if (_highrightRenderer)
        {
            _highrightRenderer.enabled = false;
        }
    }

    private void OnEnable()
    {
        if (_contactTrigger != null)
        {
            _contactTrigger.PlayerEntered += NotifyFirstContact;
        }
    }

    private void OnDisable()
    {
        if (_contactTrigger != null)
        {
            _contactTrigger.PlayerEntered -= NotifyFirstContact;
        }
    }

    public TutorialMode GetTutorialMode()
    {
        return _tutorialMode;
    }

    public void DisplayHukidasi()
    {
        if(_hukidasi)
        {
            _hukidasi.enabled = true;
        }
        if (_highrightRenderer)
        {
            _highrightRenderer.enabled = true;
        }
    }

    public void HideHukidasi()
    {
        if(_hukidasi)
        {
            _hukidasi.enabled = false;
        }
        if (_highrightRenderer)
        {
            _highrightRenderer.enabled = false;
        }
    }

    public void StartAnimation()
    {
        if(_animator)
        {
            _animator.speed = 1;
        }
    }

    public void StopAnimation()
    {
        if(_animator)
        {
            _animator.speed = 0;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (_contactTrigger == null && collision.gameObject.CompareTag("Player"))
        {
            NotifyFirstContact();
        }
    }

    private void NotifyFirstContact()
    {
        if (_tutorialMode != TutorialMode.OnFirstContact || notified) return;
        notified = true;
        TutorialEnable.Invoke(this);
    }
}
