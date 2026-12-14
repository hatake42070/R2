using System;
using UnityEngine;
using UnityEngine.UI;

namespace Korori.Title
{
    public class OptionPanelView : MonoBehaviour
    {
        [Header("オプション類")]
        [Tooltip("オプションパネル内にある閉じるボタン")]
        [SerializeField] private Button _closeOptionButton;
        [Tooltip("オプションパネル：ミュートの On, Off を変更する")]
        [SerializeField] private GameObject _optionPanel;
        [Tooltip("ミュートの切り替えをするボタン")]
        [SerializeField] private Button _muteButton;
        [Tooltip("非ミュート中に表示するスプライト")]
        [SerializeField] private Sprite _soundOn;
        [Tooltip("ミュート中に表示するスプライト")]
        [SerializeField] private Sprite _soundOff;
        [Tooltip("オプションパネルのアニメーター")]
        [SerializeField] private Animator _optionAnimator;
        [Tooltip("オプションパネルアニメーションから通知を得るための参照")]
        [SerializeField] private PanelAnimationEvents _optionPanelEvents;

        public event Action Closed;
        public event Action MuteToggleRequested;



        private void OnEnable()
        {
            _closeOptionButton.onClick.AddListener(CloseOptionPanel);
            _optionPanelEvents.Opened += HandlerOpenedOptionPanel;
            _optionPanelEvents.Closed += RaiseClosedOptionPanel;
            _muteButton.onClick.AddListener(RaiseMuteToggleRequested);
        }

        private void OnDisable()
        {
            _closeOptionButton.onClick.RemoveListener(CloseOptionPanel);
            _muteButton.onClick.RemoveListener(RaiseMuteToggleRequested);
            _optionPanelEvents.Opened -= HandlerOpenedOptionPanel;
            _optionPanelEvents.Closed -= RaiseClosedOptionPanel;
        }

        private void Start()
        {
            _optionPanel.SetActive(false);
        }

        /// <summary>
        /// オプションパネルを開く。開いてから閉じるボタンを有効化
        /// </summary>
        public void Open()
        {
            _closeOptionButton.interactable = false;
            _optionPanel.SetActive(true);
            _optionAnimator.SetTrigger("OptionOpen");
        }

        /// <summary>
        /// オプションパネルを閉じる。閉じてから開くボタンを有効化
        /// </summary>
        private void CloseOptionPanel()
        {
            _closeOptionButton.interactable = false;
            _optionAnimator.SetTrigger("OptionClose");
        }

        /// <summary>
        /// オプションパネルが開ききった時に閉じるボタンを有効化する
        /// </summary>
        private void HandlerOpenedOptionPanel()
        {
            _closeOptionButton.interactable = true;
        }

        /// <summary>
        /// オプションパネルが閉じきった時に通知する
        /// </summary>
        private void RaiseClosedOptionPanel()
        {
            _optionPanel.SetActive(false);
            Closed?.Invoke();
        }

        /// <summary>
        /// ミュートボタンが押された際にイベントを発火
        /// </summary>
        private void RaiseMuteToggleRequested()
        {
            MuteToggleRequested?.Invoke();
        }

        /// <summary>
        /// オプションパネルのミュート状態の表示を更新する
        /// </summary>
        /// <param name="isMuted">ミュート状態</param>
        public void RefreshMuteButton(bool isMuted)
        {
            _muteButton.image.sprite = isMuted ? _soundOff : _soundOn;
        }

    }
}
