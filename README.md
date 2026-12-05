# AutoClicker

[Windows](https://github.com/oakin03/autoclicker/releases/latest/download/AutoClicker_windows.exe) · [Linux AppImage](https://github.com/oakin03/autoclicker/releases/latest/download/AutoClicker_linux.AppImage) · [Linux Mint DEB](https://github.com/oakin03/autoclicker/releases/latest/download/AutoClicker_linux.deb) · [macOS](https://github.com/oakin03/autoclicker/releases/latest/download/AutoClicker_macos.dmg)

> Download links work once the first `v*` GitHub Release has been published.

General-purpose desktop click automation for **Windows 10/11, Linux Mint Cinnamon (X11) and macOS Tahoe**, built with C# and .NET.

## Features
- Create multiple click points and preview all of them on screen at once
- Drag crosshair markers to set coordinates, or edit X, Y and delay directly in the list
- Delay units in milliseconds, seconds or minutes (minimum interval: 100 ms)
- Save and open click plans; the last used plan loads automatically
- Global start/stop hotkey (default **F6**), changeable from inside the app
- Only one click loop at a time, with cancellable waits
- Validation of plan files (size and value limits)
- Turkish / English interface, chosen automatically from the system language

## Supported platforms
Windows 10/11 x64 · Linux Mint Cinnamon x64 (X11/Xorg) · macOS Tahoe (Apple Silicon and Intel)

Linux Wayland sessions are not supported. On macOS the app is not notarised, so Gatekeeper may warn on first launch, and Accessibility permission is required.

## Usage
1. Click `+ Add` and drag the numbered crosshair to the target position
2. Click `Confirm` and choose the delay and its unit
3. Add more points the same way
4. Press `Start` or the global hotkey

## Building from source
Requires the .NET 10 SDK:

```bash
dotnet restore
dotnet run --project AutoClicker/AutoClicker.csproj
```

Pushing a `v*` tag builds the Windows, Linux and macOS packages with GitHub Actions and attaches them to a GitHub Release (see [`RELEASING.md`](RELEASING.md)).

## Disclaimer
This is a general-purpose automation tool. Users are responsible for complying with the terms of service of any third-party platform.

---

# AutoClicker (Türkçe)

> İndirme bağlantıları ilk `v*` GitHub Release oluşturulduktan sonra çalışır.

Windows 10/11, Linux Mint Cinnamon (X11) ve macOS Tahoe için genel amaçlı masaüstü tıklama otomasyonu.

## Özellikler

- Birden fazla tıklama noktası oluşturma ve ekranda aynı anda önizleme
- Crosshair işaretçilerini sürükleyerek koordinat değiştirme
- Liste satırına çift tıklayarak X, Y, süre ve birim düzenleme
- Bekleme birimleri: ms / saniye / dakika
- Minimum interval: 100 ms / 1 saniye / 1 dakika
- Plan kaydetme, açma ve son kullanılan planı otomatik yükleme
- Varsayılan F6 global başlat/durdur tuşu
- Uygulama içinden global tuşu değiştirme; bastığınız ilk desteklenen tuş yeni kısayol olur
- Seçilen global tuş uygulama ayarlarında korunur
- Aynı anda tek click-loop ve iptal edilebilir bekleme
- Plan dosyası boyut/değer doğrulaması
- Alt durum çubuğundaki `Detaylar / Details` penceresinde güvenlik korumalarının açıklaması
- Türkçe / English arayüz seçimi; ilk açılışta sistem dili Türkçeyse TR, diğer dillerde EN seçilir ve kullanıcı seçimi kaydedilir

## Desteklenen sistemler

- Windows 10 x64
- Windows 11 x64
- Linux Mint Cinnamon x64, X11/Xorg oturumu
- macOS Tahoe Apple Silicon (arm64)
- macOS Tahoe Intel (x64) için ayrı build üretilebilir

> Linux Wayland oturumları bu sürümde desteklenmez. Linux Mint giriş ekranında Cinnamon/X11 oturumu kullanılmalıdır.


## Uygulama logosu

Kendi kare PNG logonuzu şu dosyanın üzerine yazın:

```text
AutoClicker/Assets/logo.png
```

Dosya adı **tam olarak `logo.png`** olmalıdır. Tercihen 512×512 veya 1024×1024, kare ve şeffaf arka planlı PNG kullanın. Bu tek dosya uygulama başlığında, pencere ikonlarında ve GitHub build sırasında Windows/Linux/macOS dağıtım ikonlarında kullanılır. Depoda yalnızca yer tutucu bir `logo.png` bulunur; yayınlamadan önce kendi logonuzla değiştirin.

## Dağıtım dosyaları

GitHub Actions workflow'u aşağıdaki son kullanıcı paketlerini üretmek üzere hazırlanmıştır:

- `AutoClicker_windows.exe`
- `AutoClicker_linux.deb` — Linux Mint için önerilen, çift tıklayıp grafik kurucuyla kurulabilen paket
- `AutoClicker_linux.AppImage` — portable alternatif
- `AutoClicker_macos.dmg` — aynı DMG içinde Apple Silicon ve Intel için ayrı `.app` dosyaları bulunur

Windows çıktısı self-contained tek EXE'dir. Linux DEB/AppImage ve macOS uygulaması da son kullanıcıdan Visual Studio, VS Code veya .NET SDK kurulumu istemez.

GitHub deposuna bir `v*` etiketi (ör. `v1.0.0`) gönderildiğinde `.github/workflows/build-release.yml` üç platformun paketlerini otomatik derler ve GitHub Release dosyalarına ekler. Workflow elle de `workflow_dispatch` ile çalıştırılabilir.

İlk yükleme ve sonraki release adımları için [`RELEASING.md`](RELEASING.md) dosyasına bakın.

## Kullanım

1. `+ Ekle` düğmesine basın.
2. Ekranın ortasında çıkan numaralı crosshair'i hedef konuma sürükleyin.
3. `Onayla` düğmesine basın.
4. Bekleme süresini ve birimini seçin.
5. Diğer noktaları aynı şekilde ekleyin.
6. `Başlat` düğmesine veya atanmış global tuşa basın.

Varsayılan global tuş `F6`'dır. Çalıştırma kartındaki `Değiştir` düğmesine basıp klavyeden ilk desteklenen tuşa basarak değiştirebilirsiniz.

## Güvenlik sınırları

- Aynı anda yalnızca bir click-loop çalışabilir.
- Interval doğrulaması motor başlamadan önce tekrar yapılır.
- En düşük interval 100 ms'dir.
- Nokta koordinatları ve tekrar sayısı limitlidir.
- 5 MB üzerindeki veya limit dışı değer içeren plan dosyaları reddedilir.
- Beklemeler iptal edilebilir `Task.Delay` ile yapılır; uzun sürelerde binlerce küçük `Thread.Sleep` çağrısı biriktirilmez.
- Uygulama kodunda ağ bağlantısı veya uzaktan komut alma özelliği bulunmaz.

## macOS notu

0 maliyet hedefi nedeniyle macOS paketi Developer ID ile imzalanmaz/notarize edilmez. Bu nedenle macOS ilk açılışta Gatekeeper uyarısı gösterebilir. Ayrıca AutoClicker'ın mouse ve global klavye durumunu kullanabilmesi için macOS Accessibility izni gerekir.

## Sorumluluk Reddi

> Bu yazılım genel bir otomasyon aracıdır. Kullanıcıların üçüncü taraf platformların kullanım koşullarını ihlal edecek şekilde kullanımından doğacak sorumluluk kullanıcıya aittir.

Aynı metin dağıtım paketlerindeki `DISCLAIMER.txt` dosyasında da bulunur.

## Geliştirici için çalıştırma

.NET 10 SDK ile:

```bash
dotnet restore
dotnet run --project AutoClicker/AutoClicker.csproj
```
