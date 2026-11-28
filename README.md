# YMH219-FlappyBird

Windows Forms üzerinde geliştirilen, zamanlayıcıyla çalışan küçük bir Flappy Bird oyunudur. Oyuncu kuşu klavyeyle yukarı kaldırır; yer çekimi, hareketli borular, çarpışma ve skor tek bir oyun durumu sınıfında yönetilir.

## Özellikler

- SPACE veya ↑ ile kanat çırpma
- İki boru engeli, hareket ve yeniden konumlandırma
- Boru geçişinde skor artışı; zemin, tavan ve boru çarpışmalarında oyun sonu
- Yeni Oyun düğmesi ve Enter ile yeniden başlatma
- En yüksek skorun kullanıcı AppData klasöründe saklanması

## Teknolojiler

- C# ve .NET 10 Windows Forms (`net10.0-windows`)
- Windows Forms Timer ile oyun döngüsü
- Özel çizim için GDI+; harici NuGet paketi yok

## Çalıştırma

Windows ve .NET 10 SDK gerekir. Visual Studio'da `FlappyBird.csproj` dosyasını açıp çalıştırın veya proje klasöründe:

```powershell
dotnet run
```

SPACE/↑ oyunu başlatır ve kuşu yükseltir. `YENİ OYUN` düğmesi veya oyun sonrasında Enter ile yeniden başlayın.

## Ekran Görüntüleri

Bu görüntüler projedeki `--capture-readme` seçeneğiyle üretildi: `dotnet run -- --capture-readme docs/screenshots`.

![Başlangıç ekranı](docs/screenshots/01-baslangic.png)

![Oyun ekranı](docs/screenshots/02-oyun.png)

## Sınırlamalar

- Yalnızca Windows masaüstünde çalışır.
- Görseller kodla çizilir; ses ve çevrimiçi skor tablosu bulunmaz.

## Öğrenci Bilgisi

- Ad Soyad: Baver Katar
- Öğrenci No: 250541052
