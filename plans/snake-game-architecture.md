# 🐍 Snake Oyunu — Mimari Tasarım Dökümanı

## Genel Hedef

C# ile, OOP ve SOLID prensiplerine tam uygun, SDL2'yi doğrudan `DllImport` ile çağıran, piksel piksel çizim yapan, düşük seviye bir Snake oyunu. WinForms, WPF, MonoGame veya herhangi bir wrapper kütüphane kullanılmayacak. Mümkün olan her şey elle yazılacak.

---

## Klasör / Proje Yapısı

```
SnakeGame/
├── src/
│   ├── Platform/
│   │   ├── Sdl2Native.cs        ← tüm DllImport'lar burada
│   │   └── PixelBuffer.cs       ← unsafe texture pointer yönetimi
│   ├── Rendering/
│   │   ├── IRenderer.cs
│   │   ├── Renderer2D.cs        ← FillRect, DrawRect, DrawText
│   │   └── FontRenderer.cs      ← hardcoded 8x8 bitmap glyphs
│   ├── Input/
│   │   ├── IInputReader.cs
│   │   └── InputState.cs        ← SDL_PollEvent ile tuş snapshot'ı
│   ├── Loop/
│   │   └── GameLoop.cs          ← fixed-timestep, SDL_GetTicks64
│   ├── Screens/
│   │   ├── IScreen.cs
│   │   ├── ScreenManager.cs     ← push/pop stack
│   │   ├── MenuScreen.cs
│   │   ├── GameplayScreen.cs
│   │   └── GameOverScreen.cs
│   ├── Domain/
│   │   ├── Direction.cs         ← enum + yön vektörü
│   │   ├── Point.cs             ← readonly struct
│   │   ├── Snake.cs             ← LinkedList tabanlı gövde
│   │   ├── Food.cs
│   │   ├── Board.cs             ← grid sınırları
│   │   └── CollisionDetector.cs
│   ├── Score/
│   │   ├── IHighscoreRepository.cs
│   │   ├── FileHighscoreRepository.cs ← plaintext dosya
│   │   └── ScoreService.cs
│   └── Program.cs               ← composition root
├── SnakeGame.csproj
└── highscore.txt
```

---

## Katman Mimarisi

```mermaid
graph TD
    Program[Program.cs - Composition Root] --> GameLoop
    GameLoop --> ScreenManager
    ScreenManager --> MenuScreen
    ScreenManager --> GameplayScreen
    ScreenManager --> GameOverScreen
    GameplayScreen --> Domain[Domain Layer - Snake/Food/Board]
    GameplayScreen --> ScoreService
    GameplayScreen --> Renderer2D
    GameplayScreen --> InputState
    Renderer2D --> PixelBuffer
    PixelBuffer --> Sdl2Native[Sdl2Native - DllImport]
    InputState --> Sdl2Native
    GameLoop --> Sdl2Native
    ScoreService --> FileHighscoreRepository
```

---

## Katmanların Detaylı Açıklaması

### 1. Platform Katmanı

**`Sdl2Native.cs`**
- Yalnızca `[DllImport("SDL2")]` static extern metodları içerir.
- Hiçbir sarmalama (wrapper) mantığı yoktur.
- SDL struct'ları (`SDL_Event`, `SDL_Rect`, `SDL_Color` vb.) buraya elle tanımlanır.
- `unsafe` bloklar gerektiği yerde kullanılır.

**`PixelBuffer.cs`**
- `SDL_CreateTexture` ile `SDL_TEXTUREACCESS_STREAMING` tipinde bir texture oluşturur.
- Her frame `SDL_LockTexture` → `unsafe uint*` pointer üzerinden ARGB piksel yazımı → `SDL_UnlockTexture` → `SDL_RenderCopy` akışını uygular.
- Tek sorumluluk: ham piksel tamponu yönetimi.

### 2. Rendering Katmanı

**`IRenderer.cs`**
```csharp
interface IRenderer {
    void Clear(uint color);
    void FillRect(int x, int y, int w, int h, uint color);
    void DrawRect(int x, int y, int w, int h, uint color);
    void DrawText(string text, int x, int y, uint color);
    void Present();
}
```

**`Renderer2D.cs`**
- `IRenderer` implementasyonu.
- Tüm çizim işlemleri `PixelBuffer` üzerinden yapılır, SDL'nin yüksek seviye çizim fonksiyonları (`SDL_RenderDrawRect` vb.) kullanılmaz.
- Her piksel elle hesaplanıp tampona yazılır.

**`FontRenderer.cs`**
- Her ASCII karakteri `static readonly ulong[]` içinde 8x8 bit glyph olarak tanımlıdır.
- Bir `ulong` = 8 satır × 8 bit = 64 bit = 1 karakter.
- Kütüphane sıfır. Font verisi tamamen hardcoded.

### 3. Input Katmanı

**`IInputReader.cs`**
```csharp
interface IInputReader {
    bool IsKeyDown(SDL_Keycode key);
    bool IsKeyPressed(SDL_Keycode key);  // bu frame basıldı mı
    bool QuitRequested { get; }
}
```

**`InputState.cs`**
- Her frame başında `SDL_PollEvent` döngüsü ile tüm event'ler tüketilir.
- O anki ve bir önceki frame'in tuş durumları saklanarak "pressed" (sadece bu frame) tespiti yapılır.

### 4. Game Loop Katmanı

**`GameLoop.cs`**
- Fixed-timestep pattern: `SDL_GetTicks64` ile zaman takibi.
- Snake hareket tick'i (örn. 120ms) render frame rate'inden bağımsızdır.
- `IScreen.Update(double deltaMs)` ve `IScreen.Render(IRenderer)` ayrı ayrı çağrılır.

```
while (running)
{
    input.Poll();
    accumulated += elapsed;
    while (accumulated >= tickMs)
    {
        screen.Update(tickMs);
        accumulated -= tickMs;
    }
    renderer.Clear(...);
    screen.Render(renderer);
    renderer.Present();
}
```

### 5. Screens Katmanı (Durum Makinesi)

**`IScreen.cs`**
```csharp
interface IScreen {
    void OnEnter();
    void OnExit();
    void Update(double deltaMs);
    void Render(IRenderer renderer);
}
```

**`ScreenManager.cs`**
- `Stack<IScreen>` tabanlı push/pop navigasyon.
- `Push(screen)` → üstteki aktif olur.
- `Pop()` → bir öncekine dönülür.
- `Replace(screen)` → mevcut screen değiştirilir.

**Ekranlar:**
| Ekran | Görev |
|---|---|
| `MenuScreen` | Başlat / Highscore Gör / Çık menüsü |
| `GameplayScreen` | Oyun döngüsünü snake domain'i ile birleştirir |
| `GameOverScreen` | Skor, highscore, tekrar oyna / menüye dön |

### 6. Domain Katmanı (Saf Oyun Mantığı)

SDL'den tamamen bağımsız. Test edilebilir pure C# nesneleri.

**`Point.cs`** — `readonly record struct Point(int X, int Y)`

**`Direction.cs`**
```csharp
enum Direction { Up, Down, Left, Right }
// Extension: Direction.ToVector() → Point
```

**`Snake.cs`**
- `LinkedList<Point>` ile gövde temsil edilir.
- `Move(Direction)`: baş ekle, kuyruk çıkar.
- `Grow()`: sonraki `Move`'da kuyruk çıkartılmaz.
- Kendi kendine çarpma kontrolü için `HashSet<Point>` tutulur.

**`Food.cs`** — pozisyon ve değer (skor için).

**`Board.cs`** — genişlik, yükseklik, sınır kontrolü.

**`CollisionDetector.cs`**
- `CheckWall(Snake, Board) → bool`
- `CheckSelf(Snake) → bool`
- `CheckFood(Snake, Food) → bool`

### 7. Score Katmanı

**`IHighscoreRepository.cs`**
```csharp
interface IHighscoreRepository {
    int Load();
    void Save(int score);
}
```

**`FileHighscoreRepository.cs`**
- `highscore.txt` dosyasına plaintext integer yazar/okur.
- Dosya yoksa 0 döner.

**`ScoreService.cs`**
- Anlık skoru tutar.
- Food yenildiğinde skor artırır.
- Oyun bitiminde highscore güncellemesini koordine eder.

---

## SOLID Uyum Analizi

| Prensip | Nasıl Sağlandı |
|---|---|
| **SRP** | Her sınıf tek bir iş yapar: `FontRenderer` sadece font çizer, `CollisionDetector` sadece çarpışma kontrol eder |
| **OCP** | Yeni screen eklemek için `ScreenManager` değiştirilmez; `IScreen` implemente edilir |
| **LSP** | `IRenderer` implementasyonları birbirinin yerine geçebilir (test renderer yazılabilir) |
| **ISP** | `IInputReader`, `IRenderer`, `IHighscoreRepository` küçük ve odaklı interface'ler |
| **DIP** | `GameplayScreen` somut sınıflara değil `IRenderer`, `IInputReader`, `IHighscoreRepository` arayüzlerine bağlıdır |

---

## Bağımlılık Enjeksiyonu (Composition Root)

`Program.cs` içinde tüm bağımlılıklar elle oluşturulup enjekte edilir. Service locator, IoC container veya reflection kullanılmaz.

```csharp
// Program.cs — tüm wiring burada
var sdl     = new Sdl2Native(/* init */);
var buffer  = new PixelBuffer(sdl, width, height);
var font    = new FontRenderer();
var renderer = new Renderer2D(buffer, font);
var input   = new InputState(sdl);
var repo    = new FileHighscoreRepository("highscore.txt");
var score   = new ScoreService(repo);
var screens = new ScreenManager();
var loop    = new GameLoop(sdl, screens, renderer, input);

screens.Push(new MenuScreen(screens, score));
loop.Run();
```

---

## Teknik Notlar

- Proje `.csproj`'da `<AllowUnsafeBlocks>true</AllowUnsafeBlocks>` gerektirir.
- SDL2 native binary (`SDL2.dll` / `libSDL2.so`) proje çıktı dizininde olmalıdır.
- Target framework: `net8.0` (veya `net9.0`), platform-agnostic.
- `unsafe` kod yalnızca `PixelBuffer.cs` içinde kalır; domain katmanı hiç unsafe içermez.

---

## Uygulama Sırası (Todo)

1. SDL2 P/Invoke binding katmanını yaz (`Sdl2Native.cs`)
2. Ham piksel yazma altyapısını kur (`PixelBuffer.cs`)
3. 8x8 bitmap font tanımla (`FontRenderer.cs`)
4. Çizim primitiflerini yaz (`Renderer2D.cs`)
5. Game loop + zamanlama (`GameLoop.cs`)
6. Input sistemi (`InputState.cs`)
7. Screen / durum makinesi (`IScreen`, `ScreenManager`)
8. Snake domain mantığı (Domain katmanı)
9. Skor ve highscore sistemi
10. `MenuScreen`, `GameplayScreen`, `GameOverScreen`
11. `Program.cs` composition root
12. Test ve derleme doğrulaması
