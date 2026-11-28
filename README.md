# YMH219 Not Defteri Uygulaması

Başlık ve içerik taşıyan notları JSON dosyasında kalıcı saklayan Windows Forms masaüstü uygulaması. Not ekleme, düzenleme, silme ve TXT dışa aktarma işlevleri içerir.

## Öğrenci Bilgileri

- **Ad Soyad:** Mustafa Murat Hilaloğlu
- **Öğrenci No:** 240541025
- **Ders:** Nesne Tabanlı Programlama (YMH 219)

## Teknoloji

- C# 12, .NET 10, Windows Forms
- JSON serileştirme için `System.Text.Json`
- Ek NuGet paketi kullanılmaz.

## Özellikler

- Not oluşturma, listeleme, düzenleme ve silme
- Not başlığı, içeriği ve oluşturulma/düzenlenme tarihleri
- Açılışta JSON notlarını otomatik yükleme; kaydet düğmesinde ve uygulama kapanırken kaydetme
- TXT dosyası olarak dışa aktarma
- Bozuk JSON, dosya erişimi ve yazma hatalarında kullanıcıya bildirim
- Not dosyasını geçici dosyaya yazıp sonra değiştirme; yarım yazım riskini azaltma

## Kurulum ve Çalıştırma

Windows 10/11 ve .NET 10 SDK gerekir.

```powershell
dotnet restore
dotnet run
```

Visual Studio’da `YMH219-NotepadApp.csproj` dosyasını açıp F5 ile de çalıştırabilirsiniz.

Notlar `%LOCALAPPDATA%\YMH219-NotepadApp\notes.json` konumunda saklanır. Bu konum repo dışındadır.

## Ekran Görüntüleri

Bu görüntüler uygulamanın gerçek WinForms denetim çiziminden alınmış örnek ekran yerleşimleridir; düzenleme ve kaydetme davranışını canlı etkileşim olarak göstermez.

### Not listesi ve içerik düzenleme

![Not düzenleyici ekranı](screenshots/not-duzenleme.png)

### Kaydedilmiş not ve tarih bilgisi

![Kaydedilmiş not ekranı](screenshots/not-kaydedildi.png)

## Bilinen Sınırlamalar

- Notlar cihazdaki yerel JSON dosyasında tutulur; bulut eşitlemesi yoktur.
- Zengin metin denetimi düz metin içerik saklar; biçimlendirme serileştirilmez.
- JSON dosyası elle bozulursa uygulama uyarı verir ve kaynak dosyayı otomatik silmez.
