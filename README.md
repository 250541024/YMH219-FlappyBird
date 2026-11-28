# Flappy Bird Benzeri Masaüstü Oyunu

**Nesne Tabanlı Programlama (YMH 219): Ek Uygulama Ödevi 1**

C# ve Windows Forms ile yazılmış, Flappy Bird benzeri bir masaüstü oyunu. Kuş, borular, bulutlar ve zemin oyun alanının içindeki **kontrollerdir** (`PictureBox` ve özel `Control` sınıfları). Oyun döngüsü bir `Timer`'dır: her karede bu kontrollerin konumu (`Location`) değiştirilerek hareket ettirilir. Klavye girişi `KeyDown`, `KeyUp` ve `PreviewKeyDown` olaylarıyla alınır. Skor, seviye, hız ve oyun durumu `GameSession` sınıfının özellikleriyle yönetilir.

| Öğrenci | Bilgi |
|---|---|
| Adı Soyadı | Berkay Tatar |
| Öğrenci No | 250541024 |

## Ekran Görüntüleri

**Başlangıç (Hazır):** kuş yerinde süzülür ve ilk tuşu bekler. Sağ panelde skor, en yüksek skor, seviye, hız, oyun durumu, zorluk seçimi ve düğmeler var.

![Hazır](docs/screenshots/01-hazir.png)

**Oyun:** borular sağdan sola kayar, geçilen her boru çifti 1 puan kazandırır.

![Oyun](docs/screenshots/02-oyun.png)

**Seviye atlama:** her 5 puanda bir seviye atlanır ve engeller hızlanır (4,0 → 4,5 piksel/kare).

![Seviye atlama](docs/screenshots/03-seviye-atlama.png)

**Game Over:** kuş bir boruya veya zemine çarpınca oyun durur. Skor, en yüksek skor ve rekor bilgisi gösterilir, **Yeniden Başlat** ile tekrar oynanır.

![Game Over](docs/screenshots/04-game-over.png)

## Kullanılan Teknolojiler

| Teknoloji | Kullanım yeri |
|---|---|
| C#, .NET 10 (`net10.0-windows`) | Dil ve çalışma ortamı |
| Windows Forms | Form, `Timer` (oyun döngüsü), `PictureBox`, `Panel`, `Label`, `Button`, `ComboBox`; klavye olayları |
| System.Drawing (GDI+) | Kuş, bulut, boru ve zemin görüntülerinin kodla üretilmesi (harici resim dosyası yok) |
| System.IO (`StreamReader` / `StreamWriter`) | En yüksek skorların dosyada saklanması |

**NuGet paketi kullanılmadı.**

## Kurulum ve Çalıştırma

Gereksinimler: Windows 10/11 ve [.NET 10 SDK](https://dotnet.microsoft.com/download) (veya Visual Studio 2026, ".NET masaüstü geliştirme" iş yükü).

```powershell
git clone https://github.com/250541024/YMH219-FlappyBird.git
cd YMH219-FlappyBird
dotnet run --project FlappyBird
```

Visual Studio ile çalıştırmak için `FlappyBird.sln` dosyasını açıp **F5** tuşuna basmak yeterlidir.

### Kontroller

| Tuş / Düğme | İşlev |
|---|---|
| SPACE veya ↑ | Zıpla (Hazır ekranında oyunu başlatır) |
| P / **Duraklat** | Duraklat / devam et |
| N / **Yeni Oyun** | Zorluk listesinde seçili seviye ile yeni oyun |
| R / **Yeniden Başlat** | Aynı zorlukla oyunu baştan başlat (Game Over panelinde de var) |
| **Zorluk** listesi | Kolay / Normal / Zor |

## Temel Özellikler

### Föydeki asgari gereksinimler

| Gereksinim | Uygulamadaki karşılığı |
|---|---|
| Kuş klavye ile yukarı hareket etmeli, yer çekimiyle aşağı inmeli | `KeyDown`'da SPACE/↑ → `Bird.Flap()` kuşa yukarı hız verir. `Bird.Update()` her karede düşüş hızına `Gravity` ekler ve `PictureBox`'ın konumunu günceller. |
| En az iki engel sağdan sola hareket etmeli; ekran dışına çıkanlar yeniden konumlandırılmalı | Aynı anda **3** engel (`PipePair`) var. Her karede `MoveLeft(Speed)` ile sola kayar. Soldan çıkan engel silinmez, `Reposition()` ile en sağdaki engelin arkasına taşınır ve boşluğu yeniden seçilir. Oyun boyunca hep aynı 3 engel nesnesi kullanılır. |
| Engel veya zemine çarpınca oyun durmalı, Game Over gösterilmeli | `FlappyGame.CheckCollision()` kuşun çarpışma alanını engellerle ve zeminle (`ICollidable`) karşılaştırır. Çarpışmada `GameSession.EndGame()` çağrılır, Timer'daki hareket durur ve **GAME OVER** paneli açılır. |
| Engeller geçildikçe skor artmalı | `Obstacle.TryPass()` kuş engelin sağ kenarını geçince bir kez `true` döner → `GameSession.AddPoint()` |
| Yeni Oyun / Yeniden Başlat | **Yeni Oyun** ve **Yeniden Başlat** düğmeleri, Game Over panelindeki **Yeniden Başlat** düğmesi ve N / R tuşları |
| Hız, skor ve durum bilgileri sınıf alanları/özellikleri ile yönetilmeli | `GameSession`: `Score`, `HighScore`, `Level`, `Speed`, `State`, `Difficulty`, `IsNewRecord`. Set'leri `private`'tır; değerler yalnızca `AddPoint()`, `Reset()`, `TogglePause()`, `EndGame()` gibi metotlarla değişir ve her değişiklikte olay (`ScoreChanged`, `LevelChanged`, `StateChanged`) tetiklenir. |

### Kullanılan ders kavramları

| Kavram | Koddaki yeri |
|---|---|
| `KeyDown` / `KeyUp` / `PreviewKeyDown` | `KeyDown` zıplama, duraklatma, yeni oyun. `KeyUp` gelene kadar tekrar zıplanmaz: tuşu basılı tutunca Windows'un gönderdiği tekrar eden `KeyDown`'lar yok sayılır. ↑ tuşu normalde odak değiştirmek için kullanılır, `PreviewKeyDown`'da `IsInputKey = true` yapılarak oyuna verilir. |
| `Timer` ile oyun döngüsü | `gameTimer` (20 ms ≈ saniyede 50 kare). `GameTimer_Tick` oyun durumuna göre (`switch (session.State)`) kuşu, engelleri ve arka planı günceller. |
| Görsel bileşenlerin çalışma zamanında hareketi | Kuş bir `PictureBox`, her boru bir `PipeControl`, zemin bir `GroundControl`, bulutlar `PictureBox`. Hepsi `Location` değiştirilerek hareket eder. |
| Koşullar, sayaçlar, çarpışma | `Rectangle.IntersectsWith` ile çarpışma; skor ve seviye sayaçları; durum geçişleri için koşullar |

### İsteğe bağlı geliştirmeler (föyde önerilen)

- **En yüksek skoru dosyada saklama:** `HighScoreStore`, her zorluk için ayrı en yüksek skoru `%LOCALAPPDATA%\YMH219-FlappyBird\en-yuksek-skor.txt` dosyasına yazar (`Kolay=12` biçiminde). Dosya yoksa skorlar 0 kabul edilir. Bozuk satırlar atlanır ve kullanıcıya bildirilir. Okuma/yazma hatası oyunu kapatmaz, uyarı olarak gösterilir.
- **Seviye ilerledikçe hızın artması:** her 5 puanda bir seviye atlanır. Hız `Difficulty.SpeedForLevel(level)` ile artar ve zorluğa göre bir üst sınırda durur. Seviye atlanınca ekranda "SEVİYE 2! Hız arttı" yazısı çıkar.
- **Farklı zorluk seviyeleri:** Kolay / Normal / Zor. Boşluk yüksekliği, başlangıç hızı, seviye başına hız artışı, en yüksek hız ve engel aralığı zorluğa göre değişir.

| Zorluk | Boşluk | Başlangıç hızı | Seviye başına artış | En yüksek hız | Engel aralığı |
|---|---|---|---|---|---|
| Kolay | 185 px | 3,2 | +0,35 | 6 | 240 px |
| Normal | 160 px | 4,0 | +0,5 | 8 | 220 px |
| Zor | 138 px | 5,0 | +0,6 | 10 | 205 px |

### Ek olarak

- **Duraklatma (P):** duraklatılınca hiçbir şey hareket etmez. Durum paneli turuncu "DURAKLATILDI" gösterir.
- **Durum göstergesi:** HAZIR (gri), OYUNDA (yeşil), DURAKLATILDI (turuncu), OYUN BİTTİ (kırmızı).
- **Adil engel yerleşimi:** art arda gelen iki engelin boşlukları arasında en fazla 120 piksel fark olur. Böylece kuşun yetişemeyeceği bir yükseklik farkı çıkmaz.
- Kuşun çarpışma alanı resmin kenarlarındaki boşlukları saymaz. Kuş yükselirken yukarı, düşerken aşağı bakar.

## Proje Yapısı

```
FlappyBird/
├── Program.cs
├── MainForm.cs                Timer döngüsü, klavye olayları, düğmeler, ekran güncelleme
├── MainForm.Designer.cs       Form düzeni (oyun alanı, yan panel, Game Over paneli)
├── Core/
│   ├── GameSettings.cs        Sabit ayarlar (alan boyutu, yer çekimi, zıplama hızı…)
│   ├── GameState.cs           enum: Ready, Playing, Paused, GameOver
│   ├── GameSession.cs         Skor, en yüksek skor, seviye, hız, durum + olaylar
│   ├── Difficulty.cs          Kolay / Normal / Zor
│   └── FlappyGame.cs          Oyun dünyası: kuş, engeller, zemin, bulutlar; çarpışma ve puan
├── Entities/
│   ├── GameObject.cs          Soyut temel sınıf: bir kontrolü yöneten oyun nesnesi
│   ├── Bird.cs                Kuş (PictureBox)
│   ├── Cloud.cs               Bulut (PictureBox)
│   ├── Ground.cs              Zemin (GroundControl), ICollidable
│   ├── ICollidable.cs         Çarpılabilir nesneler arayüzü
│   ├── Obstacle.cs            Soyut engel sınıfı: sola kayma, geçilme, ekran dışı kontrolü
│   └── PipePair.cs            Üst + alt boru (iki PipeControl)
├── Controls/
│   ├── GameCanvas.cs          Oyun alanı paneli (gökyüzü, çift tamponlu, klavye odağı alır)
│   ├── PipeControl.cs         Boru kontrolü
│   └── GroundControl.cs       Kayan çimen desenli zemin kontrolü
├── Rendering/
│   └── Sprites.cs             Kuş ve bulut resimlerini kodla üretir
└── Services/
    └── HighScoreStore.cs      En yüksek skor dosyası (StreamReader/StreamWriter), HighScoreException
```

### Sınıf hiyerarşisi

```
GameObject (abstract)               Obstacle (abstract) : ICollidable
├── Bird                            └── PipePair
├── Cloud
└── Ground : ICollidable

Control                             Panel
├── PipeControl                     └── GameCanvas
└── GroundControl
```

## Kullanılan OOP Kavramları

| Kavram | Koddaki örneği |
|---|---|
| **Kapsülleme** | `GameSession`'ın tüm özellikleri `private set`'tir; skor yalnızca `AddPoint()` ile artar. `Bird.VelocityY` dışarıdan okunur, yalnızca `Flap()` ve `Update()` değiştirir. |
| **Kalıtım** | `Bird`, `Cloud`, `Ground` → `GameObject`; `PipePair` → `Obstacle`; `PipeControl`, `GroundControl` → `Control`; `GameCanvas` → `Panel` |
| **Soyutlama** | `GameObject` ve `Obstacle` soyut sınıflardır. `Obstacle.UpdateView()` ve `CollidesWith()` soyut metotlardır. |
| **Çok biçimlilik** | `CheckCollision()` engelleri `ICollidable` olarak sorgular. `Bird.HitBox`, `GameObject.HitBox`'ı ezer (override). |
| **Arayüz** | `ICollidable`: `PipePair` (Obstacle üzerinden) ve `Ground` |
| **Olay (event)** | `GameSession.ScoreChanged / LevelChanged / StateChanged` → form yan paneli günceller |
| **Enum** | `GameState` |
| **İstisna (exception)** | `HighScoreException`: dosya hatası anlaşılır bir mesajla forma iletilir |
| **IDisposable** | `Bird`, `Cloud` ve `FlappyGame` ürettikleri `Bitmap`'leri serbest bırakır |

## Bilinen Sınırlamalar / Geliştirme Notları

- Yalnızca Windows'ta çalışır (Windows Forms). Pencere boyutu sabittir.
- Windows Forms'ta saydam (`Transparent`) bir kontrol yalnızca üst kontrolün (oyun alanının) arka planını gösterir, kardeş kontrolleri göstermez. Bu yüzden kuş bir borunun önüne geldiğinde etrafında küçük bir gökyüzü renkli köşe görünebilir. Bu an zaten çarpışma anı olduğu için oyunu etkilemez.
- Hareket kare başına sabit piksel olarak hesaplanır. Bilgisayar çok yavaşlarsa oyun da yavaşlar.
- Çarpışma dikdörtgenlerle hesaplanır. Kuşun çarpışma alanı resimden biraz küçük tutularak bu durum dengelenmiştir.
- Ses efekti yok. Föydeki "ses efekti veya farklı zorluk seviyeleri" maddesi zorluk seviyeleriyle karşılanmıştır.
- **Geçmiş:** Depodaki ilk sürüm (Eylül 2026) ödev verilmeden önce yazılmıştı. Bu sürüm her şeyi tek bir yüzeye GDI+ ile çiziyordu. 28.11.2026'da föydeki isterlere göre (görsel bileşenlerin hareketi, `KeyDown/KeyUp/PreviewKeyDown`, Yeni Oyun / Yeniden Başlat düğmeleri, `GameSession` ile durum yönetimi) aşamalı commit'lerle yeniden yazıldı. Eski sürüm Git geçmişinde duruyor.
