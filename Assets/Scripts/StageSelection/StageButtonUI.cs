using System;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class StageButtonUI : MonoBehaviour
{
    [SerializeField] private Image _buttonImage;  // ステージボタン画像の配置参照
    [SerializeField] private Image _rankImage;
    [SerializeField] private Button _button;
    private int _myStageIndex;
    private Action<int> _onClickCallback;

    public void Setup(Sprite stageButtonImage, Sprite pressedImage, Sprite stageClearRankImages, bool isUnlocked, int stageIndex, Action<int> onClidk)
    {
        _button.enabled = isUnlocked;

        _buttonImage.sprite = stageButtonImage;
        _rankImage.sprite = stageClearRankImages;
        _myStageIndex = stageIndex;
        _onClickCallback = onClidk;

        SpriteState state = _button.spriteState;
        state.pressedSprite = pressedImage;
        _button.spriteState = state;

        // button.onClick.RemoveAllListeners();
        _button.onClick.AddListener(() => _onClickCallback?.Invoke(_myStageIndex));
    }
}
