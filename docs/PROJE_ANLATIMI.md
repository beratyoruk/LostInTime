# LOST IN TIME: Nasıl yapıldı, nerede yapıldı?

Bu belge projenin tamamını baştan sona anlatır: hangi araç kullanıldı, hangi dosya ne iş yapar, görseller ve
sesler nasıl üretildi, oyun açılınca arka planda neler olur. Koddan alınan parçaların üstünde dosyanın adı yazar;
okurken o dosyayı yanında açık tut.

**İçindekiler**

1. [Büyük resim](#1-büyük-resim)
2. [Neyi nerede yaptık?](#2-neyi-nerede-yaptık)
3. [Hangi sırayla yaptık?](#3-hangi-sırayla-yaptık)
4. [Program açılınca ne olur?](#4-program-açılınca-ne-olur)
5. [Formlar ve formlar arası veri aktarımı](#5-formlar-ve-formlar-arası-veri-aktarımı)
6. [Veritabanı](#6-veritabanı)
7. [Servisler: oyunun kuralları](#7-servisler-oyunun-kuralları)
8. [Dosyalar: TXT ve JSON](#8-dosyalar-txt-ve-json)
9. [Bulmacalar](#9-bulmacalar)
10. [Sahne motoru](#10-sahne-motoru)
11. [Beş sahnenin kodu](#11-beş-sahnenin-kodu)
12. [Görseller: Blender'da nasıl yapıldı?](#12-görseller-blenderda-nasıl-yapıldı)
13. [Bir görselin yolculuğu: kitap](#13-bir-görselin-yolculuğu-kitap)
14. [Sesler](#14-sesler)
15. [Özel kontroller ve tema](#15-özel-kontroller-ve-tema)
16. [Testler](#16-testler)
17. [Şunu değiştirmek istersem nereye bakarım?](#17-şunu-değiştirmek-istersem-nereye-bakarım)
18. [Sunumda sorulabilecek sorular](#18-sunumda-sorulabilecek-sorular)
19. [Kodu hangi sırayla okumalıyım?](#19-kodu-hangi-sırayla-okumalıyım)

---

## 1. Büyük resim

Proje üç ayrı parçadan oluşur:

| Parça | Klasör | Dil | Görevi | Satır |
|---|---|---|---|---|
| Oyun | `LostInTime/` | C# | Ekranlar, kurallar, veritabanı, çizim | yaklaşık 10.600 |
| Testler | `LostInTime.Tests/` | C# | Oyunun doğru çalıştığını denetler | yaklaşık 1.600 |
| Görsel ve ses üretimi | `Blender/` | Python | Oyunun kullandığı resimleri ve sesleri üretir | yaklaşık 4.800 |

Blender betikleri oyunla birlikte **çalışmaz**. Bir kez çalışıp `LostInTime/Assets` klasörüne resim ve ses dosyası
yazarlar. Oyun yalnızca o dosyaları okur. Yani oyunu oynayan kişinin bilgisayarında Blender gerekmez.

```
Blender/library.py  ──►  Assets/Scenes/Library/background.jpg, book.png, scene.json
                                        │
                                        ▼
                         Oyun (C#) dosyayı okur ve ekrana çizer
```

Oyunun içi de katmanlara ayrılmıştır. Üstteki katmanlar alttakileri kullanır; kurallar ve veritabanı ise ekranı tanımaz:

```
Forms      (ekran)      tıklamayı alır, sonucu gösterir
  │
Scenes     (sahne)      animasyon ve çizim
  │
Puzzles    (bulmaca)    yalnızca kurallar, ekranı bilmez
  │
Services   (iş kuralı)  puan, pil, giriş, kayıt, istatistik
  │
Database   (veri)       bütün sorgular buradan çalıştırılır
```

Bu ayrımın faydası: bulmaca kuralında bir hata varsa `Puzzles` klasörüne, renk yanlışsa `Helpers/ThemeManager.cs`
dosyasına bakarsın. Aradığın şeyin yeri bellidir.

---

## 2. Neyi nerede yaptık?

| Ne | Nerede, hangi araçla |
|---|---|
| C# kodu | `.cs` dosyaları metin olarak yazıldı ve .NET SDK'nın `dotnet build` komutuyla derlendi |
| Form tasarımları | `*.Designer.cs` dosyaları. Visual Studio Designer'ın ürettiği biçimde yazıldı |
| Paketler | NuGet: `Microsoft.Data.Sqlite` (veritabanı), `WinForms.DataVisualization` (grafik), `xunit` (test) |
| Veritabanı | Elle oluşturulmadı. Program ilk açılışta `DatabaseManager.cs` ile kendisi oluşturur |
| Sahneler, robot, simgeler | Blender 5.3.1 içinde, Python betikleriyle modellendi ve render edildi |
| Sesler ve müzik | `Blender/sounds.py`. Kayıt yok, dalgalar matematikle hesaplandı |
| Bulmaca düzenleri | `LostInTime/Data/Puzzles.json` dosyasına yazıldı |
| Testler | `dotnet test` komutuyla çalışır |

**Dışarıdan hazır alınan görsel, model veya ses yoktur.** Modeller kodla oluşturuldu, dokular (ahşap, taş, metal)
Blender'ın gürültü düğümleriyle hesaplandı. Dışarıdan gelen yalnızca yukarıdaki NuGet paketleri ve Windows'un kendi
yazı tipleridir (Segoe UI, Georgia, Segoe simgeleri).

---

## 3. Hangi sırayla yaptık?

1. **Hazırlık.** .NET 10 SDK kuruldu, Blender'ın kurulum gerektirmeyen sürümü indirildi. Oyun .NET 8'i hedefler,
   `RollForward` ayarı sayesinde .NET 10 üzerinde de çalışır.
2. **İskelet.** Çözüm (`.sln`), klasörler, modeller, veritabanı ve servisler yazıldı.
3. **Ekranlar.** Giriş, kayıt, ana menü, bölüm seçme, oyun, sonuç, istatistik, profil, ayarlar ve yardım formları.
4. **1. sürüm.** Oyun soru-cevap şeklindeydi.
5. **Büyük değişiklik.** İsteğinle sorular tamamen kaldırıldı. Beş yaşayan sahne, on beş bulmaca ve sahnede yürüyen
   Tik tasarlandı. `Questions` tablosu gitti, `Puzzles` tablosu geldi; eski veritabanından geçiş kodu yazıldı.
6. **Bulmaca kuralları.** Önce çizimsiz olarak yazıldı ve test edildi (`Puzzles/`).
7. **Sahne motoru.** Kamera, animasyon ve çizim sınıfları (`Scenes/`).
8. **Sahnelerin kurulması.** Sahneler `live.py` ile açık duran Blender penceresinde adım adım kuruldu, kaydedildi ve
   render alındı.
9. **Hareketli parçalar.** Kitap, ayna, disk, taş, dişli ve Tik'in animasyonları kare kare çekildi.
10. **Sesler.** Efektler, kitap notaları ve müzik üretildi.
11. **Test ve temizlik.** Testler yazıldı, eski sürümün dosyaları projeden çıkarıldı, README güncellendi.

---

## 4. Program açılınca ne olur?

Her şey `LostInTime/Program.cs` içindeki `Main` metoduyla başlar:

```csharp
// Program.cs
DatabaseManager.Initialize();
AppSettings settings = FileService.LoadSettings();
ThemeManager.SetTheme(settings.Theme);
SoundService.ApplySettings(settings);

new LoginForm().Show();
Application.Run(); // son form kapanınca BaseForm, Application.Exit() çağırır
```

1. `DatabaseManager.Initialize()` veritabanını, tabloları, beş bölümü ve on beş bulmacayı hazırlar.
2. `Settings.txt` okunur; tema ve ses ayarı uygulanır.
3. Giriş ekranı açılır.
4. Program kapanırken ses ve veritabanı bağlantıları bırakılır (`finally` bloğu).

Beklenmeyen bir hata olursa program aniden kapanmaz. `Application.ThreadException` olayı hatayı yakalar ve mesaj
gösterir.

---

## 5. Formlar ve formlar arası veri aktarımı

`Forms` klasöründe her ekran iki dosyadır: `LoginForm.cs` (davranış) ve `LoginForm.Designer.cs` (kontrollerin yeri ve
özellikleri). İkisi `partial class` sayesinde tek sınıftır.

| Form | Ne yapar? | Kurucusuna ne verilir? |
|---|---|---|
| `BaseForm` | Bütün formların atası: arka plan, tema, belirme efekti, form geçişi | |
| `LoginForm` | Giriş | (kayıttan sonra) kullanıcı adı |
| `RegisterForm` | Yeni hesap | |
| `MainMenuForm` | Özet kartları, MenuStrip, devam et düğmesi | `User` |
| `LevelSelectForm` | Beş bölüm kartı, kilitler | `User` |
| `GameForm` | Hikâye, sahne, pil, puan, ipucu | `User` ve `Level`, ya da `GameSession` |
| `ResultForm` | Bölüm sonucu ve yeni başarımlar | `GameResult` |
| `StatisticsForm` | Özet kartları ve iki grafik | `User` |
| `ProfileForm` | Bilgiler, başarımlar, oyun geçmişi tablosu | `User` |
| `SettingsForm` | Ses, müzik, bildirim, tema | |
| `HelpForm` | Nasıl oynanır, hakkında | |
| `MessageForm` | Temaya uygun mesaj ve soru kutusu | |

### Veri nasıl aktarılıyor?

Yeni formun kurucusuna (constructor) nesne verilir. Giriş yapan kullanıcı global bir değişkende tutulmaz:

```csharp
// Forms/LoginForm.cs
User? user = _authenticationService.Login(txtUsername.Text, txtPassword.Text);
```

```csharp
// Forms/LoginForm.cs
NavigateTo(new MainMenuForm(user)); // giriş yapan kullanıcı sonraki forma aktarılıyor
```

Zincir şöyle ilerler:

```
LoginForm ──User──► MainMenuForm ──User──► LevelSelectForm ──User + Level──► GameForm ──GameResult──► ResultForm
```

### `NavigateTo` ne yapar?

`BaseForm.cs` içindeki bu metot yeni formu eskisinin yerinde ve boyutunda açar. Yeni form saydamdan görünür hâle
gelir, tamamen görününce eski form kapanır. Böylece geçişte ekran yanıp sönmez. `_isNavigating` değişkeni çift
tıklamada iki form açılmasını önler. Bölüm seçme ekranı da aynı bilgiye (`IsNavigating`) bakar ve çift tıklamanın
ikincisini yok sayar.

Pencere X ile kapatılırsa `_isNavigating` false kalır. `OnFormClosed` bunu görür ve `Application.Exit()` çağırır.
Mesaj kutusu gibi `ShowDialog` ile açılan pencereler (`Modal`) kapanınca program kapanmaz.

### `GameForm` nasıl çalışır?

`GameForm` bulmacayı bilmez. Sahneden iki olay (event) dinler:

```csharp
// Forms/GameForm.cs
_scene.PuzzleSolved += Scene_PuzzleSolved;
_scene.MistakeMade += Scene_MistakeMade;
```

Bulmaca çözülünce:

```csharp
// Forms/GameForm.cs
StageResult result = _gameService.SolveStage(_session);
_scene.ShowPoints(result);
UpdateHud();
await _scene.Advance(); // yol açılır, Tik sıradaki bulmacaya yürür
```

Görseller `Task.Run(_scene.Load)` ile arka planda yüklenir; o sırada hikâye ekranı açıktır ve pencere donmaz.
Ok tuşları normalde düğmeler arasında gezdirir. `ProcessCmdKey` metodu ezilerek (override) tuş önce sahneye sorulur.

---

## 6. Veritabanı

SQLite kullanıldı, çünkü sunucu kurmak gerekmez: bütün veritabanı tek dosyadır (`Data/lostintime.db`). Dosya, derlenen
programın yanındadır: `LostInTime/bin/Debug/net8.0-windows/Data/`.

Bütün bağlantılar `Database/DatabaseManager.cs` içinden geçer. `Initialize()` sırayla şunları yapar:

1. `Data` klasörünü ve eksik dosyaları oluşturur.
2. Soru-cevaplı 1. sürümün veritabanını bulursa yedeğini alır, hesapları korur, eski oyun tablolarını kaldırır.
   Sürüm numarası veritabanının içinde `PRAGMA user_version` ile tutulur.
3. Tabloları oluşturur (`CREATE TABLE IF NOT EXISTS`).
4. Beş bölümü ekler (`INSERT OR IGNORE`, bu yüzden ikinci açılışta tekrar eklenmez).
5. `Puzzles.json` içindeki bulmacaları `Puzzles` tablosuyla eşitler.
6. Eksik ilerleme satırlarını tamamlar.

2. ile 6. adımlar arasındaki tablo değişiklikleri tek bir **transaction** içindedir: biri hata verirse hiçbiri
uygulanmaz.

| Tablo | İçinde ne var? | Bağlantısı |
|---|---|---|
| `Users` | Kullanıcı adı, e-posta, şifre özeti | |
| `Levels` | Beş bölümün adı, hikâyesi, pil süresi | |
| `Puzzles` | On beş bulmacanın puanı, süresi, düzeni | `LevelId` → `Levels` |
| `Scores` | Oynanan her oyun | `UserId` → `Users`, `LevelId` → `Levels` |
| `UserProgress` | Kilitler ve en yüksek puanlar | `UserId` → `Users`, `LevelId` → `Levels` |
| `UserAchievements` | Kazanılan başarımlar | `UserId` → `Users` |

### SQL Injection nasıl önlendi?

Kullanıcının yazdığı hiçbir şey SQL metnine eklenmez. Değerler parametre olarak gönderilir:

```csharp
// Database/DatabaseManager.cs
foreach (var (name, value) in parameters)
    command.Parameters.AddWithValue(name, value ?? DBNull.Value);
```

Servisler üç kısa metot kullanır: `Query` (liste döndürür), `Scalar` (tek değer), `Execute` (ekleme, güncelleme,
silme). Bağlantılar `using` ile açıldığı için iş bitince kendiliğinden kapanır.

### Kullanıcı adında büyük/küçük harf

"Ömer" ve "ömer" aynı kullanıcıdır. SQLite'ın `COLLATE NOCASE` karşılaştırması yalnızca A-Z harflerini eşitlediği için
Türkçe harflerde yetmez. Bu yüzden `DatabaseManager`, `IsSameName` adlı bir C# metodunu SQLite'a tanıtır ve sorgular
onu kullanır:

```csharp
// Services/AuthenticationService.cs
SELECT UserId FROM Users WHERE IsSameName(Username, @name)
```

### Şifreler

`Helpers/PasswordHelper.cs` şifreyi PBKDF2-SHA512 ile özetler:

- Her kullanıcı için rastgele 16 baytlık **tuz** (salt) üretilir. Aynı şifreyi kullanan iki kişinin özeti farklı olur.
- İşlem 210.000 kez tekrarlanır. Bu, şifre denemeyi yavaşlatır.
- Veritabanına `PBKDF2$210000$tuz$özet` biçiminde yazılır. Özetten şifreye geri dönülemez.
- Girişte yazılan şifre aynı tuzla yeniden özetlenir ve sonuçlar karşılaştırılır.

---

## 7. Servisler: oyunun kuralları

`Services` klasöründeki sınıflar ekrandan habersizdir. Bu sayede form açmadan test edilebilirler.

| Servis | Görevi |
|---|---|
| `AuthenticationService` | Kayıt bilgilerini denetler, kullanıcı ekler, giriş yapar |
| `GameService` | Oyunu başlatır, pili azaltır, puan verir, kaydeder, devam ettirir, bitirir |
| `ScoreService` | Puan sabitleri ve skor kayıtları |
| `LevelService` | Bölümler, kilitler, ilerleme |
| `AchievementService` | Sekiz başarımın koşulları |
| `StatisticsService` | Toplamlar ve grafik verileri |
| `FileService` | TXT ve JSON dosyaları |
| `SoundService` | Müzik ve efektler |

Bütün puan kuralları tek yerdedir:

```csharp
// Services/ScoreService.cs
public const int FastSolvePoints = 50;
public const int LevelCompletionPoints = 200;
public const int HintCostSeconds = 20;
public const int MistakeCostSeconds = 10;
```

Bir bölümün en yüksek puanı: 100 + 150 + 200 (bulmacalar) + 3 × 50 (hız) + 200 (tamamlama) = **800**.

### Oyun sırasında durum nerede tutulur?

`Models/GameSession.cs` nesnesinde: kim oynuyor, hangi bölüm, kaçıncı bulmaca, puan, kalan pil. `GameService` bu
nesneyi değiştirir, `GameForm` ekrana yansıtır.

### Oyun bitince

`GameService.FinishGame` skoru, ilerlemeyi ve başarımları **tek transaction** içinde yazar. Yarım kalan oyun kaydı,
onaydan (`Commit`) hemen önce silinir. Kayıt silinemezse skor da yazılmaz; böylece aynı oyundan iki skor oluşmaz.

Bölüm tekrar oynanıp düşük puan alınırsa rekor silinmez, çünkü sorgu büyük olanı seçer:

```sql
-- Services/LevelService.cs
SET BestScore    = MAX(BestScore, @score),
    IsCompleted  = MAX(IsCompleted, @passed),
```

---

## 8. Dosyalar: TXT ve JSON

Hepsi çalışan programın yanındaki `Data` klasöründedir ve `Services/FileService.cs` tarafından yönetilir.

| Dosya | Biçim | İçerik |
|---|---|---|
| `Settings.txt` | `Anahtar=Değer` satırları | Ses seviyesi, müzik, tema, bildirim |
| `GameLog.txt` | Her satır bir oyun, `\|` ile ayrılmış | Biten oyunların günlüğü |
| `Puzzles.json` | JSON listesi | On beş bulmacanın tanımı |
| `SaveGame.json` | JSON listesi | Her oyuncunun en fazla bir yarım kalan oyunu |

**Güvenli yazma.** `WriteTextSafely` önce `.tmp` uzantılı geçici dosyaya yazar, sonra asıl dosyanın yerine koyar.
Yazma sırasında program kapanırsa eski dosya bozulmaz.

**Silinen dosya.** `Puzzles.json` ayrıca exe'nin içine gömülüdür (`EmbeddedResource`). Dosya silinirse veya bozulursa
gömülü kopya kullanılır.

---

## 9. Bulmacalar

`Puzzles` klasöründeki sınıflar yalnızca kuralı bilir; içlerinde fare, ekran veya çizim kodu yoktur. Hepsi `Puzzle`
soyut sınıfından türer ve şu üyeleri doldurur:

```csharp
// Puzzles/Puzzle.cs
public abstract bool IsSolved { get; }
public abstract void Reset();
public abstract void Solve();
```

`Puzzle.Create` metodu veritabanındaki `Type` alanına bakıp doğru sınıfı üretir (Memory, Path, Laser, Push, Gear).

### 9.1 Hafıza: `MemoryPuzzle` (Kayıp Kütüphane)

- Rastgele bir kitap sırası üretilir. Aynı kitap art arda gelmez, yoksa iki parlama tek parlama gibi görünürdü.
- Oyuncu sırayı doğru tekrarlarsa sıra bir kitap uzar. `EndLength` uzunluğu da bilinince bulmaca çözülür.
- `Press(kitap)` dört sonuçtan birini döndürür: `Wrong`, `Correct`, `RoundCompleted`, `Solved`.

### 9.2 Enerji yolu: `PathPuzzle` (Zaman Küpü)

- Düzen, çözülmüş hâliyle JSON'a boru karakterleriyle yazılır: `"┐─┌┘"`. Her karakter bir disk türü ve yönüdür.
- Oyun başlarken diskler rastgele çevrilir. Çözümü zaten bildiğimiz için bulmaca her zaman çözülebilir.
- Enerjinin nereye ulaştığı **BFS** (genişlik öncelikli arama) ile bulunur: girişteki diskten başlanır, birbirine
  bakan kenarları olan komşulara yayılınır.
- Dönüş, çeyrek tur sayısıdır (0-3). Yönler saat yönünde sıralandığı için döndürmek toplama işlemidir:

```csharp
// Puzzles/Puzzle.cs
public static Direction Turn(this Direction direction, int quarterTurns) =>
    (Direction)(((int)direction + quarterTurns % 4 + 4) % 4);
```

### 9.3 Lazer: `LaserPuzzle` (Geleceğin Laboratuvarı)

- Düzende `>` kaynak, `/` ve `\` ayna, `S` ve `Z` ışını ikiye bölen prizma, `O` küre, `#` engeldir.
- `Trace()` ışını kare kare izler. Aynaya gelince yönü değişir, prizmada iki ışına ayrılır, kristalde durur.
- Aynalar ışını sonsuz döngüye sokabilir. Bunu önlemek için geçilen (kare, yön) çiftleri bir `HashSet` içinde
  tutulur ve aynı çifte ikinci kez girilmez.
- Bütün küreler yanıyorsa bulmaca çözülmüştür.

### 9.4 Taş itme: `PushPuzzle` (Unutulmuş Tapınak)

- Klasik "Sokoban" kuralı: Tik taşı iter, çekemez, iki taşı birden itemez.
- Her adımdan önce durum bir `Stack` içine konur. "Geri Al" düğmesi en üsttekini geri yükler.
- İpucu için `FindSolution()` bulunulan durumdan en kısa çözümü BFS ile arar. Buradaki "durum", Tik'in yeri ve
  taşların yerlerinin tamamıdır. En fazla 200.000 duruma bakılır.
- Çözüm bulunamazsa taş köşeye sıkışmış demektir. Tik "Geri Al" önerir ve pil harcanmaz.

### 9.5 Dişliler: `GearPuzzle` (Saat Kulesi)

- Üç boy vardır: küçük (yarıçap 0,5 ve 8 diş), orta (1,0 ve 16 diş), büyük (1,5 ve 24 diş).
- İki dişlinin merkezleri arasındaki uzaklık yarıçaplarının toplamına eşitse birbirini döndürürler.
- Komşu dişli hep ters yöne döner. Hız oranı diş sayılarının oranıdır.
- Aynı yöne dönmesi gereken iki dişli birbirine değerse mekanizma kilitlenir (`Jammed`).
- Çözüm, bütün pimlere sırayla dişli deneyip olmayınca geri dönen özyinelemeli arama (backtracking) ile bulunur.

### İpucu nasıl çalışır?

Hepsinde `NextHint`, `NextBook` veya `FindSolution` vardır: çözüm ile şu anki durum karşılaştırılır, yanlış duran ilk
parça gösterilir. Yani ipucu hazır yazılmış bir metin değil, o andaki duruma göre hesaplanan sonuçtur.

---

## 10. Sahne motoru

Unity gibi bir oyun motoru kullanılmadı. Sahne, Windows Forms'un çizim kütüphanesi **GDI+** (`System.Drawing`) ile
çizilir. Motoru oluşturan sınıflar `Scenes` klasöründedir.

| Sınıf | Görevi |
|---|---|
| `Controls/SceneView` | Zamanlayıcı, fare ve klavye. Sahneyi ekrana koyan kontrol |
| `GameScene` | Bütün sahnelerin atası: kamera, çizim sırası, bulmaca akışı |
| `IslandScene` | Üç adalı sahnelerin atası: portal, köprü, yürüyüş |
| `IsoCamera`, `Point3` | 3 boyutlu noktayı ekrana, fareyi sahneye çevirir |
| `Animator`, `Ease` | Süreli hareketler |
| `ScenePack`, `SpriteSheet`, `LoopRegion` | Resimleri okur, kareleri çizer |
| `TikActor` | Robotun yürümesi ve animasyonları |
| `SceneEffects` | Işık tanecikleri, "+150" yazıları |
| `SpeechBubble` | Konuşma balonu |

### 10.1 Oyun döngüsü

`SceneView` içindeki zamanlayıcı saniyede 60 kareyi hedefler. Her karede:

```csharp
// Controls/SceneView.cs
_scene.Update(seconds);
FrameUpdated?.Invoke(this, seconds);
Invalidate();
Update(); // hemen çiz; mesaj kuyruğunda beklemesin
```

`seconds`, önceki kareden beri geçen gerçek süredir (`Stopwatch`). Hareketler bu süreyle çarpıldığı için yavaş
bilgisayarda oyun ağır çekim olmaz, yalnızca daha az kare çizilir. Çift tamponlama (`OptimizedDoubleBuffer`)
titremeyi önler: kare önce bellekte hazırlanır, sonra tek seferde ekrana konur.

### 10.2 İzometrik kamera

Sahnedeki her noktanın X, Y, Z değeri vardır. X ekranda sağ aşağı, Y sağ yukarı, Z yukarı gider. Çeviri iki satırdır:

```csharp
// Scenes/IsoCamera.cs
public static (double Right, double Up) Project(Point3 p) =>
    (Cos45 * (p.X + p.Y), UpX * (p.Y - p.X) + UpZ * p.Z);
```

Örnek: Tik X yönünde 1 kare yürürse sağa 0,7071, aşağı 0,3536 birim gider. 4K resimde 1 birim 160 pikseldir; yani
113 piksel sağa, 57 piksel aşağı.

**Projenin en önemli fikri budur:** Blender'daki kamera da (`Blender/iso.py`) aynı sayıları kullanır. Bu yüzden
Blender'da ayrı ayrı çekilen ayna, taş veya robot, C# tarafında arka planın üzerine tam oturur.

Fare için ters işlem yapılır: `ToFloor`, `ToLeftWall` ve `ToRightWall` ekrandaki noktanın zeminde veya duvarda nereye
denk geldiğini bulur.

### 10.3 Çizim sırası

`GameScene.Draw` şu sırayı izler:

1. Arka plan resmi
2. Döngüler (şelale, reaktör, saat kadranı)
3. Süsler, bulmaca parçaları ve Tik: **uzaktakinden yakındakine** sıralanarak
4. Işık tanecikleri ve puan yazıları
5. Dişli çantası ve üstteki bilgi yazısı
6. Konuşma balonu
7. Yerçekimi değişirken beyaz parlama

3. adımda her parçanın kameraya uzaklığı (`Point3.Depth`) hesaplanır ve sıralanır. Tik'in bir taşın arkasına geçince
gizlenmesi, önüne geçince görünmesi bu sıralamanın sonucudur.

### 10.4 Animasyonlar

`Animator.Run(süre, metot)` verilen metodu süre boyunca 0'dan 1'e ilerleyen bir sayıyla çağırır ve bitince `Task`
tamamlanır. Bu sayede hareketler `await` ile alt alta yazılır ve hikâye gibi okunur:

```csharp
// Scenes/IslandScene.cs
await BuildBridge(stage);
await WalkToExit(stage);
_ = MoveCamera(FocusOf(stage + 1), 3.0);
await Tik.WalkTo(StagePoint(stage + 1), TravelSpeed);
```

`_ =` ile başlayan satır beklenmez: kamera kayarken Tik aynı anda yürür. Yeni iş parçacığı açılmaz, hepsi oyun
döngüsünün içinde ilerler.

### 10.5 Sprite sayfaları

Hareketli her parçanın kareleri tek bir PNG içinde yan yana dizilidir. Satırlar türü veya yönü, sütunlar animasyon
karesini gösterir. Projede toplam 1.431 sprite karesi ve 102 döngü karesi vardır.

Hız için kareler ekrandaki boyuta **bir kez** küçültülüp saklanır. Oyun sırasında yalnızca hazır resim kopyalanır.
Ölçümde bir karenin çizimi 2,6-4,0 ms sürdü; 60 kare için sınır 16,7 ms'dir.

Resim dosyası eksikse oyun durmaz, yerine neon çerçeveli bir kutu çizilir.

### 10.6 Tik nasıl yürüyor?

`TikActor` gittiği yöne göre sprite satırını seçer (`+x`, `-x`, `+y`, `-y`). Hangi karenin gösterileceğini geçen süre
değil **alınan yol** belirler:

```csharp
// Scenes/TikActor.cs
? (int)(_walkedDistance / StrideLength * sheet.Frames) % sheet.Frames // adım, alınan yolla uyumlu
```

Böylece Tik hızlı yürüse de ayakları yerde kaymaz.

---

## 11. Beş sahnenin kodu

```
GameScene
 ├── CubeScene          (Zaman Küpü)
 └── IslandScene        (portal + üç ada + köprüler)
      ├── LibraryScene  (Kayıp Kütüphane)
      ├── LabScene      (Geleceğin Laboratuvarı)
      ├── TempleScene   (Unutulmuş Tapınak)
      └── TowerScene    (Saat Kulesi)
```

Dört sahnenin yolculuğu aynıdır: Tik portaldan çıkar, bulmaca çözülünce köprü kurulur, sıradaki adaya geçer, sonunda
çıkış portalından kaçar. Bu ortak kısım `IslandScene` içinde bir kez yazıldı. Sahneler yalnızca kendine özel kısmı
ekler.

| Sahne | Kendine özel kısmı |
|---|---|
| `LibraryScene` | Kitapların açılması ve nota çalması. Köprü için kitaplar havalanır (`BridgeArc`) |
| `CubeScene` | Yüzeye göre fare hesabı, yerçekiminin dönmesi (`TurnGravity`), Tik'in duvarda yürümesi, kapının açılması |
| `LabScene` | Işını yarım kare yarım kare çizer; böylece ışın öndeki aynanın arkasından geçer |
| `TempleScene` | Klavye, tıklanan kareye yol bulma, taş itme, geri alma, taşların mühre gömülmesi |
| `TowerScene` | Dişli çantası, sürükle bırak, dişlilerin gerçek oranlarla dönmesi, sonda büyük saatin çalışması |

### Bir tıklamanın yolculuğu (laboratuvar)

1. Fare tıklanır → `SceneView.OnMouseDown` → `LabScene.MouseDown`
2. `MirrorAt` tıklanan noktaya en yakın aynayı bulur.
3. `RotateMirror` önce **kurala** sorar: `LaserPuzzle.Rotate(cell)`
4. Işın yeniden izlenir (`Trace`), yanan küreler bulunur.
5. Aynanın ekrandaki dönüşü sonraki karelerde yumuşakça tamamlanır (`OnUpdate`).
6. Bütün küreler yandıysa `FinishPuzzle` → `PuzzleSolved` olayı → `GameForm` puanı işler → Tik yürür.

---

## 12. Görseller: Blender'da nasıl yapıldı?

### 12.1 Neden Python betiği?

Blender'da fareyle yapılan her şey Python ile de yapılabilir. Betik kullanmanın üç faydası oldu: aynı kamera bütün
sahnelerde birebir aynı, bir sayı değiştirilince sahne yeniden üretilebiliyor, yüzlerce kare elle değil döngüyle
çekiliyor.

### 12.2 Betikler

| Betik | Görevi |
|---|---|
| `common.py` | En temel araçlar: malzeme, kutu, silindir, küre, halka, boru, yazı, ışık, render ayarı |
| `iso.py` | Ortak kamera ve ışıklar, gökyüzü, kare kare çekim, sprite sayfası, ışıma efekti |
| `kit.py` | Sahnelerin ortak modelleri: dokulu malzeme, kitap, raf, fener, mum, kaya, kristal, bulut, şelale |
| `library.py`, `cube.py`, `lab.py`, `temple.py`, `tower.py` | Beş bölümün sahnesi ve hareketli parçaları |
| `tik.py` | Tik'in oyun içindeki animasyonları |
| `robot.py` | Menülerdeki büyük Tik görselleri (normal, mutlu, üzgün, düşünen) |
| `shared.py` | Bütün sahnelerde kullanılan portal ve alev |
| `icons.py` | Logo, kilit simgeleri, `app.ico` |
| `menu_background.py` | Menülerin arka planı |
| `sounds.py` | Sesler ve müzik |
| `live.py` | Canlı stüdyo: sahneyi açık pencerede adım adım kurar |
| `show_tik.py` | Tik'in yapılışını pencerede gösterir |

### 12.3 Bir model nasıl oluşuyor?

Her şey basit şekillerin birleşimidir. Malzeme ve şekil birer satırdır:

```python
# Blender/tik.py
shell = material("Shell", "#F1F3FF", rough=0.32)
purple = material("Purple", "#7C4DF0", rough=0.35)
```

```python
# Blender/tik.py
cylinder((0, 0, 0.72), 0.31, 0.62, shell, verts=20, bevel=0.07, top=0.40, parent=body, smooth=False)
ring((0, 0, 0.98), 0.395, 0.035, purple, segments=32, parent=body)
```

Birinci satır Tik'in gövdesi (alta doğru daralan silindir), ikincisi gövdedeki mor halkadır. `parent=body` parçayı
gövdeye bağlar; gövde eğilince halka da eğilir.

**Malzeme ayarları:** `rough` yüzeyin matlığı (0 ayna gibi), `metal` metal olup olmadığı, `emit` kendi ışığını yayması,
`glass` cam olmasıdır.

**Dokular:** `kit.py` içindeki `textured` iki rengi gürültü (noise) deseniyle karıştırır ve aynı deseni yüzeye hafif
kabartma olarak uygular. Raflardaki ahşap, tapınaktaki taş ve kuledeki pirinç böyle oluştu; resim dosyası
kullanılmadı.

### 12.4 Bir sahne nasıl kuruluyor?

Her sahne dosyasında bir `build()` fonksiyonu vardır. Sahneyi sırayla kurar ve her adımın adını `yield` ile bildirir:

```python
# Blender/library.py
yield "Gökyüzü ve yıldızlar"
backdrop("#0B0A2A", "#2C1F6B", "#8A3F8F", center_up=CENTER[1], stars=520, seed=3, star_color="#FFE9C9", clouds="#E07BB0")
yield "Gökyüzündeki dev saat"
sky_clock((0, 6.6), 4.3, "#FFC98A", 0.42)
```

Kayıp Kütüphane'nin adımları: ışıklar → gökyüzü → dev saat → arkadaki ışıklı kitap → her ada için dev kitap, parke,
halı, raflar, fener ve mumlar → küreler ve kitap yığınları → uzaktaki küçük adalar.

Raflardaki yüzlerce kitap elle dizilmedi. `shelf()` rafı oluştururken kitapların kalınlığını, boyunu ve rengini rastgele seçer.
Rastgele sayı üreteci sabit bir tohumla başlatıldığı için (`random.Random(12)`) sahne her seferinde aynı çıkar.

### 12.5 Canlı stüdyo: ekranda gördüğün pencere

`live.py`, `build()` fonksiyonunu 0,7 saniyede bir adım ilerletir. Bu yüzden parçaların tek tek geldiğini gördün.
Sağdaki "Stüdyo" sekmesinde dört düğme vardır: Duraklat / Devam, Gerçek ışıkla göster, Oyun kamerasına dön, Baştan kur.

Kurulum bitince sahne `Blender/scenes/` klasörüne `.blend` olarak kaydedilir. Render alınırken bu dosya açılır. Yani
Blender'da bir parçayı elle taşıyıp kaydedersen sonraki render senin değişikliğini kullanır.

### 12.6 Render: 3 boyutlu sahneden resme

- Motor: **Cycles**. Işığın yüzeylerden sekmesini hesaplar; gölgeler ve parlamalar bu yüzden gerçekçidir.
- Kamera: ortografik. Uzaktaki nesne küçülmez; izometrik görünümün şartı budur.
- Açı: 60° yatık, 45° dönük (`iso_camera`).
- Boyut: 3840 × 2160 (4K). Oyun bu resmi pencere boyutuna küçülttüğü için görüntü keskin kalır.
- Kalite: arka planda piksel başına 160 örnek ve gürültü temizleme.
- Son dokunuş: `glow()` parlak yüzeylerin çevresine ışık halesi ekler. `card.jpg` de aynı resimden küçültülür.

### 12.7 Tik'in animasyonları

`create_tik()` robotu eklemleriyle kurar: bacaklar kalçadan, kollar omuzdan döner. Hareketler sinüs dalgasıdır:

```python
# Blender/tik.py
step = math.sin(2 * math.pi * t)
parts["leg_l"].rotation_euler.x = swing * step
parts["leg_r"].rotation_euler.x = -swing * step
```

`t` 0'dan 1'e giderken bir bacak ileri, diğeri geri gider. Sinüs başladığı yere döndüğü için animasyon kesintisiz
tekrar eder.

| Animasyon | Kare | Yön |
|---|---|---|
| Bekleme (`idle`) | 36 | kameraya bakar |
| Yürüme (`walk`) | 12 | 4 yön |
| İtme (`push`) | 12 | 4 yön |
| Sevinme (`happy`) | 20 | kameraya bakar |
| Üzülme (`sad`) | 12 | kameraya bakar |
| Duvarda bekleme ve yürüme (Zaman Küpü) | 24 ve 12 | iki duvar, 4'er yön |

### 12.8 Üretilen dosyalar

| Klasör | İçerik | Boyut |
|---|---|---|
| `Assets/Scenes/Library` | arka plan, kitap, kaide, köprü, uçan kitaplar | |
| `Assets/Scenes/Cube` | arka plan, üç yüzün diskleri, kapı, küçük küpler | |
| `Assets/Scenes/Lab` | arka plan, ayna, prizma, lazer kaynağı, küre, kristal, köprü, dron, reaktör döngüsü | |
| `Assets/Scenes/Temple` | arka plan, taş, batan taş, mühür, sütun, köprü, taş parçaları, iki şelale döngüsü | |
| `Assets/Scenes/Tower` | arka plan, üç boy dişli, pim, köprü, küçük dişliler, saat döngüsü | |
| `Assets/Scenes/Shared` | portal, alev | bütün sahneler yaklaşık 47 MB |
| `Assets/Robot` | Tik'in animasyonları | yaklaşık 10 MB |
| `Assets/Characters` | menülerdeki Tik, 1000 × 1000 | yaklaşık 3 MB |
| `Assets/Backgrounds`, `Assets/Icons` | menü arka planı, logo, kilitler | yaklaşık 3 MB |
| `Assets/Sounds` | 19 ses dosyası | yaklaşık 2 MB |

---

## 13. Bir görselin yolculuğu: kitap

Bütün parçalar aynı yoldan geçer. Kütüphanedeki parlayan kitabı izleyelim.

**1. Model.** `library.py` içindeki `sprites()` iki kapak, sayfalar ve altın sırttan oluşan bir kitap kurar.

**2. Poz.** `pose_book(row, frame)` verilen kare için kitabı hazırlar. Satır rengi (5 kitap), sütun ne kadar açık
olduğunu (12 kare) belirler.

**3. Çekim.**

```python
# Blender/library.py
pack.sheet("book", [str(i) for i in range(5)], 12, pose_book, (0, 0, 0.45), 288, 256, fps=24)
```

Bu satır 5 × 12 = 60 kareyi saydam arka planla çeker ve tek resimde birleştirir: `book.png`, 3456 × 1280 piksel
(12 × 288 ve 5 × 256).

**4. Bilgi dosyası.** Aynı metot `scene.json` dosyasına karenin boyutunu, sayısını ve **çapa noktasını** yazar (kısaltılmış hâli):

```json
"book": { "File": "book.png", "Width": 288, "Height": 256, "Frames": 12, "AnchorX": 144, "AnchorY": 190, "Fps": 24 }
```

Çapa, karenin içinde "kitabın durduğu nokta"dır. Oyun bu pikseli kitabın sahnedeki yerinin üzerine getirir.

**5. Okuma.** Oyunda `ScenePack` bu dosyayı okur ve her parça için bir `SpriteSheet` oluşturur.

**6. Çizim.** `LibraryScene.AddItems` hangi karenin çizileceğini hesaplar:

```csharp
// Scenes/LibraryScene.cs
int frame = isCurrent ? (int)Math.Round(_open[book] * (bookSheet.Frames - 1)) : 0;
```

`_open[book]` 0 ise kapalı (kare 0), 1 ise tamamen açık ve parlak (kare 11).

**7. Tıklama.** `BookAt` tıklanan yerin kitaba yakın olup olmadığına bakar, `PressBook` sonucu `MemoryPuzzle` sınıfına
sorar ve `SoundService.PlayNote` kitabın notasını çalar.

---

## 14. Sesler

`Blender/sounds.py` dosyası Blender'ın içindeki Python ve NumPy ile çalışır. Ses, saniyede 22.050 sayıdan oluşan bir
listedir ve bu sayılar hesaplanır:

```python
# Blender/sounds.py
return 440.0 * 2 ** (semitone / 12)
```

Bu, bir notanın frekansıdır (440 Hz La notası, her yarım seste frekans 2'nin 12. kökü katına çıkar).

- **Nota:** sinüs dalgaları toplanır ve giderek söndürülür (`tone`).
- **Adım, taş sürtünmesi:** rastgele gürültünün belirli frekansları alınır (`noise`).
- **Portal, enerji:** frekans yükselerek kayar (`sweep`).
- **Kitap notaları:** beş nota pentatonik dizidendir; hangi sırayla çalınırsa çalınsın kulağa uyumlu gelir.
- **Müzik:** 32 saniyelik Am - F - C - G döngüsü, üzerinde çanlar ve saat tik takları. Sona taşan sesler başa eklenir;
  döngü kesintisiz duyulur.

Oyunda `Services/SoundService.cs` çalar. Windows Forms'un kendi `SoundPlayer` sınıfında ses seviyesi ayarı olmadığı
için WPF'in `MediaPlayer` sınıfı kullanıldı. Projede WPF'in açık olmasının tek sebebi budur. Her efektin ayrı
oynatıcısı vardır; iki ses üst üste gelince biri diğerini kesmez.

---

## 15. Özel kontroller ve tema

`Controls` klasöründeki kontroller standart Windows kontrollerinden türetildi ve `OnPaint` metodunda GDI+ ile çizildi:

| Kontrol | Türediği sınıf | Nerede? |
|---|---|---|
| `NeonButton` | `Button` | Bütün düğmeler |
| `NeonTextBox` | `Control` (içinde `TextBox`) | Giriş ve kayıt |
| `GlassPanel` | `Panel` | Yarı saydam kartlar |
| `LevelCard`, `StatCard`, `AchievementCard` | `GlassPanel` | Bölüm, istatistik ve başarım kartları |
| `TimerRing` | `Control` | Pil göstergesi. Azaldıkça mavi, turuncu, kırmızı |
| `NeonProgressBar`, `NeonSlider` | `Control` | İlerleme çubuğu, ses ayarı |
| `NeonSwitch` | `CheckBox` | Ayarlardaki anahtarlar |
| `FloatingPictureBox` | `PictureBox` | Menülerde süzülen Tik |
| `SceneView` | `Control` | Oyun sahnesi |

`Helpers/ThemeManager.cs` üç temanın renklerini tutar: Neon Gece, Zümrüt Orman, Antik Altın. `Apply` metodu formdaki
bütün kontrolleri özyinelemeli olarak dolaşır ve boyar. Bir rengi değiştirmek için yalnızca bu dosyayı düzenlemek
yeterlidir.

Diğer yardımcılar: `ImageHelper` (resim yükleme), `AppConfig` (App.config okuma), `Icons` (simge kodları),
`PasswordHelper` (şifre özeti).

---

## 16. Testler

`LostInTime.Tests` projesinde 81 test vardır ve son çalıştırmada hepsi geçti.

| Dosya | Test | Ne deniyor? |
|---|---|---|
| `PuzzleTests` | 6 | Bulmaca kuralları, her bulmacanın çözülebilmesi |
| `ServiceTests` | 41 | Kayıt, giriş, SQL Injection denemesi, puan, kilitler, dosyalar, eski sürümden geçiş |
| `SceneTests` | 15 | Beş bölümün baştan sona oynanması, kaldığı yerden devam, çizim hızı |
| `UiTests` | 19 | Gerçek pencereler: giriş, oyun, menüler, çift tıklama, ayarlar, grafikler, taşan yazılar |

`TestBase` her test için geçici bir klasör ve boş bir veritabanı oluşturur; gerçek hesaplara dokunulmaz.
`ScenePlayer` sahneyi pencere açmadan oynatır, `UiRunner` gerçek formları açıp düğmelere basar.

```powershell
dotnet test
```

---

## 17. Şunu değiştirmek istersem nereye bakarım?

| İstek | Dosya |
|---|---|
| Bulmaca puanı, hedef süresi, düzeni | `Data/Puzzles.json` |
| İpucu bedeli, bonus puanlar | `Services/ScoreService.cs` |
| Bölümün pil süresi, adı, hikâyesi | `Database/DatabaseManager.cs` → `SeedLevels` (*) |
| Renkler ve temalar | `Helpers/ThemeManager.cs` |
| Tik'in yürüme hızı | `Scenes/TikActor.cs` → `WalkSpeed` |
| Kitapların gösterilme hızı | `Scenes/LibraryScene.cs` → `ShowSequence` içindeki `pace` |
| Çizim hızı (yavaş bilgisayar) | `App.config` → `FramesPerSecond` |
| Bir sahnenin görünümü | `Blender/<sahne>.py`, sonra yeniden render |
| Bir ses | `Blender/sounds.py` veya aynı adla kendi `.wav` dosyan |

(*) Bölümler yalnızca ilk açılışta eklenir. Var olan veritabanında değişikliği görmek için `Levels` tablosunu
güncellemek ya da `Data/lostintime.db` dosyasını silmek gerekir. Silmek bütün hesapları ve skorları da siler.

### Görselleri yeniden üretmek

Geliştirirken kullanılan Blender bilgisayara kurulmadı, geçici bir klasörde duruyor ve silinebilir. Görselleri
yeniden üretmek istersen blender.org adresinden Blender 5.3 kur. Aşağıda `blender`, `blender.exe` dosyasının yoludur.

Sahnenin kurulmasını pencerede izlemek:

```powershell
blender --factory-startup --python Blender/live.py -- library
```

Arka planı yeniden render etmek (`Assets` içindeki resmin üzerine yazar):

```powershell
blender --background --python Blender/library.py -- background
```

Betikte (`build()`) yaptığın değişikliğin görünmesi için komuta `rebuild` ekle; yoksa kayıtlı `.blend` kullanılır. `rebuild` sahneyi sıfırdan kurup `.blend` dosyasının üzerine yazar, elle yaptığın değişiklikler kaybolur:

```powershell
blender --background --python Blender/library.py -- background rebuild
```

---

## 18. Sunumda sorulabilecek sorular

**Neden SQLite?** Kurulum gerektirmez, tek dosyadır, tek kullanıcılı masaüstü uygulaması için yeterlidir.

**Formlar arasında veri nasıl taşınıyor?** Yeni formun kurucusuna nesne verilerek. Örnek: `new MainMenuForm(user)`.

**Kalıtımı nerede kullandın?** `BaseForm` → bütün formlar, `Puzzle` → beş bulmaca, `GameScene` → `IslandScene` → dört
sahne, `GlassPanel` → kartlar.

**Çok biçimlilik (polymorphism) nerede?** `GameForm` elindeki sahnenin kütüphane mi küp mü olduğunu bilmez.
`_scene.ShowHint()` çağırır, her sahne kendi ipucunu gösterir.

**Soyut sınıf neden kullanıldı?** `Puzzle` tek başına bir anlam taşımaz; "her bulmacanın çözüldü mü bilgisi olmalı"
kuralını koyar. Alt sınıf bunu yazmazsa kod derlenmez.

**Olay (event) nerede?** Sahne `PuzzleSolved` olayını tetikler, `GameForm` dinler. Sahne formu tanımak zorunda kalmaz.

**Şifre nasıl saklanıyor?** Saklanmıyor; tuzlanmış PBKDF2 özeti saklanıyor.

**SQL Injection'a karşı ne yaptın?** Bütün sorgular parametreli. Bunu deneyen bir test de var
(`Sql_injection_denemesi_giris_yaptirmaz`).

**Transaction neden gerekli?** Oyun bitince skor, ilerleme ve başarım birlikte yazılmalı. Yarıda kalırsa veriler
birbirini tutmaz.

**Oyun motoru kullandın mı?** Hayır. Çizim GDI+ ile, döngü `Timer` ile yapılıyor.

**Neden titremiyor?** Çift tamponlama kullanılıyor ve resimler önceden ekrandaki boyuta küçültülüyor.

**Tapınaktaki ipucu nasıl hesaplanıyor?** BFS ile. Bulunulan durumdan her yöne bir adım denenir, ilk ulaşılan çözüm en
kısa olandır.

**Görseller 3 boyutlu mu?** Blender'da 3 boyutlu modellendi, oyuna 2 boyutlu resim olarak geldi. Aynı izometrik kamera
kullanıldığı için 3 boyutlu gibi görünür.

---

## 19. Kodu hangi sırayla okumalıyım?

1. `Program.cs`: başlangıç (50 satır)
2. `Forms/LoginForm.cs`: en basit form
3. `Services/AuthenticationService.cs` ve `Helpers/PasswordHelper.cs`: giriş ve şifre
4. `Database/DatabaseManager.cs`: tablolar
5. `Models/GameSession.cs` ve `Services/GameService.cs`: oyunun kuralları
6. `Puzzles/Puzzle.cs` ve `Puzzles/MemoryPuzzle.cs`: en kolay bulmaca (84 satır)
7. `Forms/GameForm.cs`: form ile sahnenin buluştuğu yer
8. `Scenes/Animator.cs`, `Scenes/IsoCamera.cs`, `Scenes/LibraryScene.cs`: sahne motoru
9. `Blender/tik.py` ve `Blender/library.py`: görsellerin kaynağı
