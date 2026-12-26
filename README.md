# LOST IN TIME - Zamanın İçinde Kaybolan

C# Windows Forms ile geliştirilmiş, hikâyeli, seviyeli ve veritabanı destekli bir bulmaca oyunu.
Her bölüm Blender'da tasarlanmış, yaşayan bir sahnedir. Oyuncu bulmacaları çözdükçe robot Tik sahnenin
içinde ilerler. Görsel Programlama dersi projesidir.

![Unutulmuş Tapınak](docs/screenshots/bolum-4-tapinak.jpg)

## Projenin amacı

Derste öğrenilen konuları tek ve gerçek bir uygulamada bir araya getirmek: nesne yönelimli programlama,
formlar arası veri aktarımı, GDI+ ile çizim, SQLite veritabanı, TXT ve JSON dosya işlemleri, Timer, MenuStrip
ve Chart. Oyun motoru kullanılmamıştır; sahneler, animasyonlar ve bulmacalar C# ile yazılmıştır.

## Hikâye

Tek gözlü küçük robot Tik'in zaman makinesi bozulmuş, parçaları beş farklı zaman dünyasına savrulmuştur.
Oyuncu bulmacaları Tik'in pili bitmeden çözer, parçaları toplar ve onu ait olduğu zamana döndürür.

| Bölüm | Bulmaca | Pil | Kazanılan parça |
|---|---|---|---|
| 1. Kayıp Kütüphane | Parlayan kitapların sırasını tekrarla, uçan kitaplar köprü olsun | 4:00 | Zaman Kristali |
| 2. Zaman Küpü | Diskleri çevirip enerjiyi bağla. Yerçekimi döner, Tik duvarlarda yürüyerek küpten kaçar | 4:30 | Boyut Anahtarı |
| 3. Geleceğin Laboratuvarı | Aynaları çevir, lazeri enerji kürelerine ulaştır | 4:30 | Enerji Çekirdeği |
| 4. Unutulmuş Tapınak | Tik'i yürüt, taş blokları mühürlerin üzerine it | 7:00 | Altın Zaman Çarkı |
| 5. Saat Kulesi | Dişlileri pimlere tak, motorun gücünü altın çarka ulaştır | 6:00 | Zamanın Kalbi |

## Kullanılan teknolojiler

- C# ve Windows Forms (.NET 8 hedefli, daha yeni .NET sürümlerinde de çalışır)
- Sahneler: GDI+ (`System.Drawing`) ile saniyede 60 kareye kadar çizim
- SQLite ve ADO.NET: `Microsoft.Data.Sqlite`
- Grafikler: `WinForms.DataVisualization` (klasik Chart kontrolünün güncel .NET sürümü)
- JSON: `System.Text.Json`
- Testler: xUnit
- Görseller ve sesler: Blender 5.3 (Python betikleri)

## Kurulum ve çalıştırma

Gerekenler: Windows 10/11 ve .NET SDK 8 veya üzeri. Veritabanı kurmaya gerek yoktur.

**Visual Studio ile**

1. Visual Studio'da ".NET masaüstü geliştirme" iş yükünün kurulu olduğundan emin ol.
2. `LostInTime.sln` dosyasını aç. NuGet paketleri kendiliğinden yüklenir.
3. `LostInTime` projesini başlangıç projesi yap ve F5'e bas.

**Komut satırı ile**

```powershell
dotnet run --project LostInTime
```

İlk açılışta `Data` klasörü, veritabanı, bölümler ve bulmacalar otomatik oluşturulur. Kayıt Ol ekranından bir
hesap açıp oynamaya başlayabilirsin.

## Oyun mekanikleri

| Kural | Değer |
|---|---|
| 1., 2. ve 3. bulmaca | 100, 150 ve 200 puan |
| Bulmacayı hedef süreden hızlı çözme | +50 puan |
| Bölüm tamamlama | +200 puan (en fazla 800) |
| İpucu | Pilden 20 saniye |
| Yanlış kitap (1. bölüm) | Pilden 10 saniye |
| Bölümü geçme koşulu | Üç bulmacayı da pil bitmeden çözmek |

- Bölümler sırayla açılır. Pili biten oyuncu bölümü tekrar oynayabilir.
- Kitap sırası, disk ve ayna yönleri her oyunda rastgele karışır ama hep çözülebilir. Tapınak ve kule sabittir.
- Oyun fareyle oynanır. Tapınakta ok tuşları veya WASD de kullanılır, hatalı itiş "Geri Al" ile düzeltilir.
- Pil yalnızca bulmaca çözülürken azalır; hikâye, animasyon ve menü sorusu sırasında durur.
- Her bulmacadan sonra ve pencere kapatılınca oyun kaydedilir. Ana menüden kalınan bulmacadan devam edilir.
- Her oyuncunun ilerlemesi, skorları ve sekiz başarımı ayrı tutulur.

Bulmacaların puanları, süreleri ve yerleşimleri [Puzzles.json](LostInTime/Data/Puzzles.json) dosyasından
değiştirilebilir. Yavaş bir bilgisayarda çizim hızı [App.config](LostInTime/App.config) içinden düşürülebilir.

## Formlar

| Form | Görevi | Aldığı veri |
|---|---|---|
| `LoginForm` | Giriş | (kayıttan sonra) kullanıcı adı |
| `RegisterForm` | Yeni hesap | - |
| `MainMenuForm` | Ana menü ve MenuStrip | `User` |
| `LevelSelectForm` | Beş bölüm kartı ve kilitler | `User` |
| `GameForm` | Hikâye kartı, sahne, pil, puan | `User` + `Level` veya `GameSession` |
| `ResultForm` | Bölüm sonucu | `GameResult` |
| `StatisticsForm` | Özet kartları ve iki grafik | `User` |
| `ProfileForm` | Bilgiler, başarımlar, oyun geçmişi | `User` |
| `SettingsForm` | Ses, bildirim ve tema | - |
| `HelpForm`, `MessageForm` | Yardım, hakkında ve mesaj kutusu | - |

Bütün formlar `BaseForm` sınıfından türer. Veriler yeni formun kurucusuna verilir:

```csharp
User? user = _authenticationService.Login(txtUsername.Text, txtPassword.Text);
NavigateTo(new MainMenuForm(user));          // LoginForm      -> MainMenuForm
NavigateTo(new GameForm(_user, level));      // LevelSelectForm -> GameForm
NavigateTo(new ResultForm(result));          // GameForm       -> ResultForm
```

## Proje yapısı

```
LostInTime.sln
LostInTime/
  Forms/      Ekranlar: yalnızca gösterir ve tıklamaları iletir
  Scenes/     Beş bölümün sahnesi, kamera, animasyonlar ve robot Tik
  Puzzles/    Bulmacaların kuralları (çizimden tamamen bağımsız)
  Services/   Puan, giriş, istatistik, dosya ve ses işlemleri
  Database/   DatabaseManager: tablolar ve bütün SQL bağlantıları
  Models/     User, Level, PuzzleDefinition, Score, GameSession...
  Controls/   Projeye özel kontroller: SceneView, LevelCard, TimerRing...
  Helpers/    Tema, görsel yükleme, parola özeti, App.config okuma
  Assets/     Görseller ve sesler
  Data/       Başlangıç bulmacaları ve ayarları
LostInTime.Tests/   Kural, sahne ve arayüz testleri
Blender/            Görselleri ve sesleri üreten betikler ile .blend sahneleri
docs/screenshots/   Ekran görüntüleri
```

Kodu okumaya `Program.cs`, `LoginForm.cs`, `GameForm.cs`, `MemoryPuzzle.cs` ve `LibraryScene.cs` sırasıyla
başlamak en kolayıdır.

### Bir sahne nasıl çalışır?

1. `SceneView` kontrolü saniyede 60 kez sahnenin `Update` ve `Draw` metotlarını çağırır.
2. Arka plan tek bir 4K resimdir. Hareketli parçalar (Tik, aynalar, dişliler...) kareleri yan yana dizilmiş ayrı
   resimlerdir ve arkadan öne doğru sıralanarak üzerine çizilir.
3. Oyuncunun hamlesi önce bulmaca sınıfına gider (`LaserPuzzle.Rotate`). Sahne yalnızca sonucu canlandırır.
4. Bulmaca çözülünce `PuzzleSolved` olayı oluşur. `GameForm` puanı `GameService` ile işler, Tik de köprüden
   sonraki bulmacaya yürür.

| Sınıf | Türediği sınıf | Bulmacası |
|---|---|---|
| `LibraryScene` | `IslandScene` → `GameScene` | `MemoryPuzzle` |
| `CubeScene` | `GameScene` | `PathPuzzle` |
| `LabScene` | `IslandScene` → `GameScene` | `LaserPuzzle` |
| `TempleScene` | `IslandScene` → `GameScene` | `PushPuzzle` |
| `TowerScene` | `IslandScene` → `GameScene` | `GearPuzzle` |

## Veritabanı yapısı

`lostintime.db` ilk açılışta oluşturulur. Yabancı anahtarlar açıktır, bütün sorgular parametrelidir.

| Tablo | İçerik | Alanlar |
|---|---|---|
| `Users` | Hesaplar | UserId, Username (benzersiz), Email, PasswordHash, CreatedAt |
| `Levels` | Bölümler | LevelId, LevelName, Description, Difficulty, RequiredScore, IsActive, TimeLimitSeconds, PartName, StoryIntro, StoryOutro, SceneName |
| `Puzzles` | Bulmacalar | PuzzleId, LevelId, StageNumber, Type, Title, Instruction, Point, FastSeconds, Data |
| `Scores` | Oynanan her oyun | ScoreId, UserId, LevelId, Score, SolvedCount, HintCount, DurationSeconds, PlayedAt, IsCompleted |
| `UserProgress` | Kilit ve rekorlar | ProgressId, UserId, LevelId, IsUnlocked, IsCompleted, BestScore, LastPlayedAt |
| `UserAchievements` | Kazanılan başarımlar | UserId, AchievementCode, EarnedAt |

Skor, ilerleme ve başarımlar tek bir transaction içinde yazılır. Şifreler düz metin olarak tutulmaz; her
kullanıcı için rastgele tuz ile PBKDF2-SHA512 (210.000 tekrar) özeti saklanır.

Oyunun soru-cevaplı ilk sürümünün veritabanı bulunursa önce `lostintime_surum1_yedek.db` adıyla yedeklenir.
Hesaplar korunur, bölümler ve skorlar yeni oyuna göre sıfırdan başlar.

## Dosyalar

Hepsi çalışan programın yanındaki `Data` klasöründedir ve silinirse yeniden oluşturulur.

| Dosya | İçerik |
|---|---|
| `Settings.txt` | Ses seviyesi, müzik, tema ve bildirim ayarları |
| `GameLog.txt` | Biten oyunların günlüğü |
| `Puzzles.json` | Bulmaca tanımları. Her açılışta veritabanıyla eşitlenir |
| `SaveGame.json` | Oyuncuların yarım kalan oyunları |

## Görseller ve Blender

Görseller `LostInTime/Assets` klasöründedir. Eksik bir görsel oyunu durdurmaz, yerine basit bir çizim konur.

| Dosya | Boyut | İçerik |
|---|---|---|
| `Scenes/<Bölüm>/background.jpg` | 3840x2160 | Bölümün sahnesi |
| `Scenes/<Bölüm>/*.png` ve `scene.json` | değişir | Hareketli parçalar ve karelerinin yerleri |
| `Scenes/<Bölüm>/card.jpg` | 960x540 | Bölüm seçme kartı |
| `Robot/*.png` | değişir | Tik'in oyun içi animasyonları |
| `Characters/Idle, Happy, Sad, Thinking.png` | 1000x1000 | Menülerdeki Tik (saydam arka plan) |
| `Backgrounds/GameBackground.png` | 1920x1080 | Menü arka planı |
| `Icons/Logo, Locked, Unlocked.png` | değişir | Logo ve kilitler (saydam arka plan) |

Aşağıdaki komutlarda `blender`, Blender 5.3'ün `blender.exe` dosyasının yoludur.

**Bir sahnenin kuruluşunu canlı izlemek ve elle değiştirmek için** aşağıdaki komut Blender penceresini açar ve
parçaları tek tek yerleştirir. Sağdaki "Stüdyo" sekmesinden duraklatılabilir. Parçalar taşınıp dosya
kaydedilirse sonraki render bu hâli kullanır.

```powershell
blender --factory-startup --python Blender/live.py -- library
```

**Sahneyi yeniden render etmek için** (`background` arka plan, `loops` ve `sprites` hareketli parçalar):

```powershell
blender --background --python Blender/library.py -- background
```

| Betik | Ürettiği |
|---|---|
| `library.py`, `cube.py`, `lab.py`, `temple.py`, `tower.py` | Beş bölümün sahnesi ve parçaları |
| `tik.py`, `shared.py` | Tik'in animasyonları, portal ve alev |
| `robot.py`, `menu_background.py`, `icons.py` | Menü görselleri, logo ve kilitler |
| `sounds.py` | Bütün sesler ve müzik |

Betikler görselleri doğrudan `Assets` klasörüne yazar, eskisinin yerine geçer.

## Testler

```powershell
dotnet test
```

Testler geçici bir klasörde çalışır, gerçek oyuncu verilerine dokunmaz. Arayüz testleri gerçek formları açtığı
için çalışırken ekranda pencereler görünür. Denenen başlıca durumlar:

- Beş bölümün baştan sona oynanması ve bütün bulmacaların rastgele başlangıçlarda çözülebilmesi
- Kayıt ve giriş, puan, pil ve ipucu kuralları, bölüm kilitleri, kaydedip yeniden açma
- Eski sürümün veritabanından geçiş, bozuk veya kilitli dosyalar, eksik görseller
- Fare ve klavye, menüler, grafik verileri, ekrandan taşan yazılar ve çizim hızı

## Ekran görüntüleri

| | |
|---|---|
| **1. Kayıp Kütüphane** ![Kayıp Kütüphane](docs/screenshots/bolum-1-kutuphane.jpg) | **2. Zaman Küpü** ![Zaman Küpü](docs/screenshots/bolum-2-kup.jpg) |
| **3. Geleceğin Laboratuvarı** ![Geleceğin Laboratuvarı](docs/screenshots/bolum-3-laboratuvar.jpg) | **5. Saat Kulesi** ![Saat Kulesi](docs/screenshots/bolum-5-kule.jpg) |
| **Giriş** ![Giriş](docs/screenshots/01-giris.jpg) | **Kayıt** ![Kayıt](docs/screenshots/02-kayit.jpg) |
| **Ana menü** ![Ana menü](docs/screenshots/03-ana-menu.jpg) | **Bölüm seçme** ![Bölüm seçme](docs/screenshots/04-bolum-secme.jpg) |
| **Bölüm hikâyesi** ![Bölüm hikâyesi](docs/screenshots/05-hikaye.jpg) | **Sonuç** ![Sonuç](docs/screenshots/06-sonuc.jpg) |
| **İstatistikler** ![İstatistikler](docs/screenshots/07-istatistikler.jpg) | **Profil** ![Profil](docs/screenshots/08-profil.jpg) |
| **Ayarlar** ![Ayarlar](docs/screenshots/09-ayarlar.jpg) | **Antik Altın teması** ![Antik Altın teması](docs/screenshots/10-antik-altin-temasi.jpg) |
