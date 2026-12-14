using System;
using VContainer.Unity;

namespace Korori.Title
{
    public class TitlePresenter : IStartable, IDisposable
    {
        private readonly SequenceManager _sequenceManager;
        private readonly AudioManager _audioManager;
        private readonly TitleView _view;
        private readonly OptionPanelView _optionPanelView;
        private readonly ExitPanelView _exitPanelView;

        public TitlePresenter(SequenceManager sequenceManager, AudioManager audioManager,
            TitleView view, OptionPanelView optionPanelView, ExitPanelView exitPanelView)
        {
            _sequenceManager = sequenceManager;
            _audioManager = audioManager;
            _view = view;
            _optionPanelView = optionPanelView;
            _exitPanelView = exitPanelView;
        }

        // イベント購読処理。MonoBehaviourのStart()の直前に呼ばれる
        public void Start()
        {
            _view.StartGameRequested += HandleGameStart;
            _exitPanelView.GameExitRequested += HandleGameExit;
            _optionPanelView.MuteToggleRequested += HandleMuteToggleRequested;
            // ミュートボタンの状態を現在のセーブデータの状況と合わせる
            _optionPanelView.RefreshMuteButton(_audioManager.IsMuted);
        }

        /// <summary>
        /// イベント購読の解除
        /// </summary>
        public void Dispose()
        {
            _view.StartGameRequested -= HandleGameStart;
            _exitPanelView.GameExitRequested -= HandleGameExit;
            _optionPanelView.MuteToggleRequested -= HandleMuteToggleRequested;
        }

        /// <summary>
        /// スタートボタンが押されたときシーン遷移（シーケンスマネージャーに移動？）
        /// </summary>
        private void HandleGameStart()
        {
            _sequenceManager.ChangeScene("StageSelectScene");
        }

        /// <summary>
        /// ミュートボタンが押されたときに現在の状態と切り替える
        /// </summary>
        private void HandleMuteToggleRequested()
        {
            // 現在のミュート状態を反転してセット
            _audioManager.SetMuted(!_audioManager.IsMuted);
            // ミュート表示を反転後の状態を参照して更新
            _optionPanelView.RefreshMuteButton(_audioManager.IsMuted);
        }

        // ゲーム終了処理（Unityエディタとビルド後で処理を変える）
        // ゲーム終了処理はTitleに置く必要はないので、どちらかというとゲームシーケンスで管理するべきかも
        private void HandleGameExit()
        {
            _sequenceManager.GameEnd();
        }
    }
}