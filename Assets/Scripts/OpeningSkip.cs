using System;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

// スキップできない
public class OpeningSkip : MonoBehaviour
{
    private Button _skipButton;
    private float _doubleClickInterval = 0.3f;
    private float _lastClickTime = -1f;

    private Camera _mainCamera;

    private SequenceManager _sequenceManager;

    [Inject]
    public void Construct(SequenceManager sequenceManager)
    {
        this._sequenceManager = sequenceManager;
    }

    void Start()
    {
        _mainCamera = Camera.main;
    }

    private void Update()
    {
        if(Input.GetMouseButtonDown(0)) // 左クリックを感知 -> 画面タップに変える
        {
            Vector2 worldPoint = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            RaycastHit2D hit = Physics2D.Raycast(worldPoint, Input.mousePosition);

            if(hit.collider != null)
            {
                onSkipButtonCkicked();
            }
        }
    }

    private void onSkipButtonCkicked()
    {
        float timeSinceLastClick = Time.time - _lastClickTime;
        Debug.Log("click");

        if (timeSinceLastClick <= _doubleClickInterval)
        {
            // ダブルクリック時の処理
            OnDoubleClick();
            _lastClickTime = -1f; // リセット
        }
        else
        {
            _lastClickTime = Time.time;
        }
    }

    private void OnDoubleClick()
    {
        _sequenceManager.ChangeScene("StageScene");
    }
}
