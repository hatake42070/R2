using System;
using UnityEngine;
using UnityEngine.UI;

namespace Korori.Title
{
    /// <summary>
    /// タイトルシーンのVIewを管理する。
    /// </summary>
    public class TitleView : MonoBehaviour
    {
        [Tooltip("ステージ選択画面へ遷移するボタン")]
        [SerializeField] private Button _startButton;

        // パネルや今回はないがオプションパネル内の機能が増えたときにVIewをすべてここで管理すると肥大化してしまう可能性があるので、
        // それぞれView部分も分離したほうが良い可能性がある

        [Header("オプション類")]
        [Tooltip("オプションパネルを開くボタン")]
        [SerializeField] private Button _optionButton;

        [Header("ゲーム終了類")]
        [Tooltip("ゲーム終了パネルを開くボタン")]
        [SerializeField] private Button _exitButton;

        // 各ボタンが押されたことを知らせるイベントアクション
        public event Action StartGameRequested;

        [SerializeField] OptionPanelView _optionPanelView;
        [SerializeField] ExitPanelView _exitPanelView;

        /// <summary>
        /// ボタンのイベントリスナーを登録、パネルのイベントを購読
        /// </summary>
        private void OnEnable()
        {
            _startButton.onClick.AddListener(RaiseStartGameRequested);
            _optionButton.onClick.AddListener(OpenOptionPanel);
            _exitButton.onClick.AddListener(OpenExitPanel);

            _optionPanelView.Closed += HandlerClosedPanel;
            _exitPanelView.Closed += HandlerClosedPanel;
        }

        /// <summary>
        /// ゲームスタートボタンが押された際にイベントを発火
        /// </summary>
        private void RaiseStartGameRequested()
        {
            StartGameRequested?.Invoke();
        }

        /// <summary>
        /// メニューボタンを無効化し，オプションパネルを開く
        /// </summary>
        public void OpenOptionPanel()
        {
            SetMainMenuButtonsInteractable(false);
            _optionPanelView.Open();
        }

        /// <summary>
        /// メニューボタンを無効化し，終了パネルを開く
        /// </summary>
        private void OpenExitPanel()
        {
            SetMainMenuButtonsInteractable(false);
            _exitPanelView.Open();
        }

        /// <summary>
        /// パネルが閉じきった時にオプション・終了ボタンを有効化する
        /// </summary>
        private void HandlerClosedPanel()
        {
            SetMainMenuButtonsInteractable(true);
        }

        /// <summary>
        /// オプションボタン・終了ボタン・スタートボタンの有効化・無効化および薄暗くする処理を行う
        /// </summary>
        /// <param name="isInteractable">ボタンの有効状態(薄暗くする処理は反転するので注意)</param>
        private void SetMainMenuButtonsInteractable(bool isInteractable)
        {
            _startButton.interactable = isInteractable;
            _optionButton.interactable = isInteractable;
            _exitButton.interactable = isInteractable;
            SetDimmed(!isInteractable);
        }

        /// <summary>
        /// パネルを開いたときにオプション，終了ボタンを暗くする処理
        /// </summary>
        /// <param name="isDimmed">薄暗くするか</param>
        private void SetDimmed(bool isDimmed)
        {
            if (isDimmed)
            {
                _exitButton.image.color = new Color32(150, 150, 150, 255);
                _optionButton.image.color = new Color32(150, 150, 150, 255);
            }
            else
            {
                _exitButton.image.color = new Color32(255, 255, 255, 255);
                _optionButton.image.color = new Color32(255, 255, 255, 255);
            }

        }

        /// <summary>
        /// ボタンのイベントリスナーの登録、パネルのイベント購読を解除
        /// </summary>
        private void OnDisable()
        {
            _startButton.onClick.RemoveListener(RaiseStartGameRequested);
            _optionButton.onClick.RemoveListener(OpenOptionPanel);
            _exitButton.onClick.RemoveListener(OpenExitPanel);
            _optionPanelView.Closed -= HandlerClosedPanel;
            _exitPanelView.Closed -= HandlerClosedPanel;
        }
    }
}

