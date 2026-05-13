using SnakeGame.Input;
using SnakeGame.Rendering;

namespace SnakeGame.Screens
{
    /// <summary>
    /// Bir oyun ekranının yaşam döngüsünü tanımlar.
    /// Tüm ekranlar (Menu, Gameplay, GameOver) bu arayüzü implemente eder.
    /// </summary>
    internal interface IScreen
    {
        /// <summary>Ekran stack'e push'landığında çağrılır.</summary>
        void OnEnter();

        /// <summary>Ekran stack'ten pop'landığında veya Replace edildiğinde çağrılır.</summary>
        void OnExit();

        /// <summary>Fixed-timestep güncelleme. deltaMs = TickMs (sabit).</summary>
        void Update(double deltaMs, IInputReader input);

        /// <summary>Her frame çizim.</summary>
        void Render(IRenderer renderer);
    }
}
