# Hesap Makinesi (C# Windows Forms)

Windows Forms ile yapılmış, pencereli basit bir hesap makinesi.

## Özellikler
- Toplama, çıkarma, çarpma, bölme; işlem sırası (önce * ve /) doğru çalışır
- Ondalıklı sayılar, negatif sayılar
- C (temizle) ve ⌫ (son karakteri sil) tuşları
- H tuşu ile işlem geçmişi listesi
- Hatalı girişlerde (ör. sıfıra bölme, eksik işlem) program kapanmaz, uyarı gösterir

## Çalıştırma
Visual Studio ile `HesapMakinesi.csproj` dosyasını açıp **F5**'e bas.
(.NET 8 ve "Masaüstü geliştirme / .NET desktop development" iş yükü gerekir.)

## Dosyalar
- `Form1.cs` : hesap makinesinin mantığı
- `Form1.Designer.cs` : pencere ve tuşların yerleşimi (Visual Studio üretir)
- `Program.cs` : programın başlangıç noktası

## Teknolojiler
C#, .NET 8, Windows Forms

## Ekran Görüntüsü
![Hesap Makinesi](hesap_makinası.png)
