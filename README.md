# Lisan · Çok Dilli Sözlük ve Çeviri

Lisan, kelimeleri ve kısa metinleri seçilen iki dil arasında çeviren bir Windows Forms uygulamasıdır. Çeviri yapılırken pencere kullanılabilir ve bekleyen istek iptal edilebilir.

**Ahmed Kannavi** · **240541603** · YMH219 Nesne Tabanlı Programlama · Ek Ödev 8

## Kurulum ve çalıştırma

Windows 10 veya 11 üzerinde Git ve [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) kurun. Çeviri yapmak için internet bağlantısı gerekir.

```powershell
git clone https://github.com/Ahmetkannavi/YMH219-Translator.git
cd YMH219-Translator
dotnet restore Translator.csproj
dotnet run --project Translator.csproj -c Release
```

Visual Studio'da .NET 10 desteğini ve **.NET masaüstü geliştirme** iş yükünü kurduktan sonra `Translator.csproj` dosyasını açıp F5 ile çalıştırabilirsiniz.

## Kullanım

1. Kaynak ve hedef dili seçin. Türkçe, İngilizce, Arapça, Almanca, Fransızca, İspanyolca, İtalyanca, Portekizce, Rusça ve Japonca listelenir. Arapça alanı sağdan sola yazılır.
2. Kaynak alana bir kelime veya cümle girin. **Çevir** düğmesine basın veya **Ctrl + Enter** kullanın. Beklerken aynı düğme **İptal** işlevini görür.
3. **Kopyala** sonucu panoya alır. **Dilleri değiştir** çeviri varsa sonucu yeni kaynak metin yapar. **Temizle** iki metin alanını boşaltır.
4. **Geçmiş** son 50 başarılı çeviriyi oturum boyunca bellekte tutar. Bir satırı çift tıklayarak yeniden açabilir, geçmişi silebilir veya **TXT kaydet** ile UTF-8 olarak dışa aktarabilirsiniz.

## Teknolojiler ve servis seçimi

C#, .NET 10, Windows Forms, HttpClient, async/await, CancellationToken ve System.Text.Json kullanılır. Harici NuGet paketi gerekmez.

Çeviri için MyMemory'nin anahtarsız GET çağrısı kullanılır. Metin, çevirmeyi başlattığınızda HTTPS üzerinden MyMemory'ye gönderilir. Girdi UTF-8 olarak en fazla 500 bayt olabilir. Sayaç bu nedenle bazı harfleri birden çok bayt olarak sayar. [MyMemory API belgeleri](https://mymemory.translated.net/doc/spec.php)

| Sınıf | Sorumluluk |
|---|---|
| Language | Dil kodunu, görünen adı ve yazı yönünü belirler. |
| TranslationService | Girdiyi kontrol eder, sorgu alanlarını kodlar, HTTP yanıtını ve JSON içindeki servis durumunu denetler, çevrilmiş metni döndürür. |
| MainForm | Kullanıcı olaylarını, istek durumunu ve sonuç alanını yönetir. |
| HistoryForm / HistoryItem | Oturum kayıtlarını listeler, seçimi geri yükler ve TXT aktarımını yapar. |

## Ekran görüntüleri

### Türkçeden İngilizceye

![Gerçek MyMemory yanıtıyla Türkçe ve İngilizce metinler](docs/ekranlar/01-turkce-ingilizce.png)

### Arapçadan Türkçeye

![Sağdan sola yazılan Arapça soru ve Türkçe sonuç](docs/ekranlar/02-arapca-turkce.png)

### Bağlantı hatası

![Servise erişilemediğinde kaynak metni koruyan hata bildirimi](docs/ekranlar/03-baglanti-hatasi.png)

## Doğrulama

Masaüstünde Türkçe → İngilizce ve Arapça → Türkçe çeviriler gerçek servisle denendi. Boş giriş, aynı dili seçme, dil takası, kopyalama, geçmişten geri yükleme ve TXT aktarımı kontrol edildi. Bağlantı hatası için yalnızca test sürecinde erişilemeyen bir HTTPS proxy adresi kullanıldı. Uyarı görüldü, kaynak metin korundu ve temizleme düğmesi çalıştı.

Aşağıdaki komut servis kotasını kullanmadan sahte HTTP yanıtlarıyla giriş sınırlarını, URL kodlamasını, JSON çözümlemeyi, kota ve ağ hatalarını, zaman aşımını ve kullanıcı iptalini sınar.

```powershell
dotnet run --project Kontroller -c Release
```

GitHub Actions, Windows üzerinde Release derlemesini ve bu kontrolleri çalıştırır, ardından uygulamanın ana penceresini açmayı dener.

## Bilinen sınırlamalar

- Çeviri kalitesi ve dil çiftlerinin kullanılabilirliği MyMemory'ye bağlıdır. Servis kullanım kotası dolduğunda daha sonra yeniden denemek gerekir.
- İstek süresi 15 saniyeyle sınırlıdır. Çevrimdışı durumda bağlantı uyarısı gösterilir.
- Uygulama kapandığında oturum geçmişi silinir. Kalıcı kopya için kapatmadan önce TXT aktarımını kullanın.

