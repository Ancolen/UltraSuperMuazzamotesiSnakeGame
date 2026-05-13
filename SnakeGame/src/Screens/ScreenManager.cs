using System.Collections.Generic;

namespace SnakeGame.Screens
{
    /// <summary>
    /// Push/pop stack tabanlı ekran yöneticisi.
    /// Stack boşaldığında GameLoop döngüsü sona erer.
    /// </summary>
    internal sealed class ScreenManager
    {
        private readonly Stack<IScreen> _stack = new Stack<IScreen>();

        public IScreen? Current => _stack.Count > 0 ? _stack.Peek() : null;
        public bool IsEmpty     => _stack.Count == 0;

        /// <summary>Yeni ekranı aktif yapar; altındaki duraklatılır.</summary>
        public void Push(IScreen screen)
        {
            screen.OnEnter();
            _stack.Push(screen);
        }

        /// <summary>Üstteki ekranı kapatır; alttaki aktif olur.</summary>
        public void Pop()
        {
            if (_stack.Count == 0) return;
            IScreen top = _stack.Pop();
            top.OnExit();
        }

        /// <summary>Üstteki ekranı kapatıp yenisini açar (geçmiş korunur).</summary>
        public void Replace(IScreen screen)
        {
            Pop();
            Push(screen);
        }

        /// <summary>Tüm stack'i temizler (uygulama çıkışı).</summary>
        public void Clear()
        {
            while (_stack.Count > 0) Pop();
        }
    }
}
