
using System;
using UnityEngine;

namespace Korori.Title
{
    public class PanelAnimationEvents : MonoBehaviour
    {
        public event Action Opened;
        public event Action Closed;

        // タイトルのOption, Exitパネルのアニメーションイベントから呼ばれる
        public void RaiseOpened() => Opened?.Invoke();
        public void RaiseClosed() => Closed?.Invoke();
    }
}