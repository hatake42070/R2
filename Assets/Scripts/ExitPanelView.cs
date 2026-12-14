using System;
using UnityEngine;
using UnityEngine.UI;

namespace Korori.Title
{
    public class ExitPanelView : MonoBehaviour
    {
        [Header("ゲーム終了類")]
        [Tooltip("ゲーム終了パネル")]
        [SerializeField] private GameObject _exitPanel;
        [Tooltip("ゲームを終了するボタン「はい」")]
        [SerializeField] private Button _exitConfirmButton;
        [Tooltip("ゲーム終了パネルを閉じるボタン「いいえ」")]
        [SerializeField] private Button _exitCancelButton;
        [Tooltip("ゲーム終了パネルのアニメーター")]
        [SerializeField] private Animator _exitAnimator;
        [Tooltip("終了パネルアニメーションから通知を得るための参照")]
        [SerializeField] private PanelAnimationEvents _exitPanelEvents;

        public event Action Closed;
        public event Action GameExitRequested;

        private void OnEnable()
        {
            _exitConfirmButton.onClick.AddListener(RaiseGameExitRequested);
            _exitCancelButton.onClick.AddListener(CloseExitPanel);

            _exitPanelEvents.Opened += HandlerOpenedExitPanel;
            _exitPanelEvents.Closed += RaiseClosedExitPanel;
        }

        private void OnDisable()
        {
            _exitConfirmButton.onClick.RemoveListener(RaiseGameExitRequested);
            _exitCancelButton.onClick.RemoveListener(CloseExitPanel);

            _exitPanelEvents.Opened -= HandlerOpenedExitPanel;
            _exitPanelEvents.Closed -= RaiseClosedExitPanel;
        }

        private void Start()
        {
            _exitPanel.SetActive(false);
        }

        /// <summary>
        /// 終了パネル開く
        /// </summary>
        public void Open()
        {
            _exitConfirmButton.interactable = false;
            _exitCancelButton.interactable = false;
            _exitPanel.SetActive(true);
            _exitAnimator.SetTrigger("ExitOpen");
        }

        /// <summary>
        /// 終了パネルを閉じる。閉じてから開くボタンを有効化
        /// </summary>
        private void CloseExitPanel()
        {
            _exitConfirmButton.interactable = false;
            _exitCancelButton.interactable = false;
            _exitAnimator.SetTrigger("ExitClose");
        }

        /// <summary>
        /// 終了パネルが開ききった時に「はい」「いいえ」ボタンを有効化する
        /// </summary>
        private void HandlerOpenedExitPanel()
        {
            _exitConfirmButton.interactable = true;
            _exitCancelButton.interactable = true;
        }

        /// <summary>
        /// パネル閉じるアニメーションイベントから呼ばれ，閉じたことを通知する
        /// </summary>
        private void RaiseClosedExitPanel()
        {
            _exitPanel.SetActive(false);
            Closed?.Invoke();
        }

        /// <summary>
        /// ゲーム終了ボタンが押された際にイベントを発火
        /// </summary>
        private void RaiseGameExitRequested()
        {
            GameExitRequested?.Invoke();
        }
    }
}
