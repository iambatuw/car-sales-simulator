# Kıyı Oto Galeri

Kıyıkent'te ikinci el araç alıp sattığın Türkçe, tek oyunculu bir Unity oyunu. 12 özgün otomobil, üç galeri, iki konut ve 19 kapılı bir liman yarışı var. Şehir, otomobiller ve karakterler oyun başlarken kodla oluşturulur.

![Galerinin önünde müşteriler](docs/gorseller/galeri.png)

## Başlangıç

Windows paketini bir klasöre tamamen çıkar ve **Kiyi.exe** dosyasını aç. Unity üzerinden oynamak için projeyi **6000.7.1f1** sürümünde aç, `Assets/Scenes/Kiyikent.unity` sahnesini seçip Play'e bas. Sahne düzenleme sırasında boş görünebilir.

1. İlk gün cuma. Merkez Galeri'de üç aracın ve 1.100.000 ₺ nakdin var. Sıranın başındaki alıcıya yaklaş ve **E** ile konuş.
2. Müşterinin teklifini ve maliyetini karşılaştır. Belge istiyorsa ekspertiz al. Üç başarısız pazarlıktan sonra alıcı ayrılır.
3. Aracın yanında **P** ile fotoğraf moduna gir, fareyle kadrajı ayarla ve sol tuşla çek. Masadaki bilgisayara **E** ile gir. **Stok ve ilanlar** bölümünden fiyat belirleyip aracını yayımla.
4. Bilgisayardaki bireysel ilanlardan, ofise gelen satıcıdan veya cumartesi pazarından stok topla. İlanlar oyun içi simülasyondur. Fotoğraflar cihazında kalır.
5. **M** ile rota çiz veya hızlı seyahat et. Aracı yıkatabilir, onarabilir, kaplatabilir veya performans kiti takabilirsin. Görünüşü değiştirince yeni fotoğraf çek.
6. Mülk önizlemesinden 5, 8 veya 12 araçlık galerilere taşın. Bilgisayardan duvar, zemin ve deseni değiştir. Satın aldığın konutta ertesi sabaha geçebilirsin.

![Ekspertiz](docs/gorseller/ekspertiz.png)

## Kontroller

| Tuş | İşlev |
|---|---|
| WASD, fare, Shift | Yürü, bak, koş |
| E, F | Etkileşime geç, araca bin veya araçtan in |
| W / S, A / D, Boşluk | Gaz / fren ve geri vites, direksiyon, el freni |
| B, L, C | Korna, farlar, arka kamera |
| R | Yürürken galeriye dön, araçtayken galeriye park et, yarışta son kapıya dön |
| P, tekerlek, sol tık | Kadraj, yakınlaştırma, çekim |
| Tab, M, H, Esc | Stok, harita, rehber, geri veya duraklat |

**Ruhsat yarışında** kazanan rakibin aracını alır. Yarıda bırakmak veya uygulamayı kapatmak mağlubiyet sayılır. Son aracını riske atamazsın. Önce antrenman yapabilirsin.

**Takvim ve hesaplar** ofis bilgisayarındadır. Galeri 08.00–21.00 arasında müşteri alır. Takvimden cumartesiye geçebilirsin. Nakit azalırsa Hesaplar bölümünden günde bir kez üç saatlik aracılık işi yaparak 65.000 ₺ kazanabilirsin.

![Liman yarışı](docs/gorseller/liman.png)

## Kayıtlar

Windows kayıt konumu `%USERPROFILE%\AppData\LocalLow\Kiyikent\Kiyi Oto Galeri\Kiyikent`. Editör ayrı `KiyikentEditor` klasörünü kullanır. Oyun, ticari işlemlerde ve serbest dolaşım sırasında düzenli kaydeder. Araçlar yeniden açılışta galeriye döner. Bozuk ana kayıt için yedek denenir. Yeni oyun eski kaydı ve fotoğrafları `Arsiv` altına taşır. Arşive dönmek için oyun kapalıyken mevcut klasörünü yedekle, ardından ilgili arşivdeki kayıt ve fotoğraf klasörünü birlikte geri kopyala.

## Geliştirme

- Oyun kuralları `Assets/Kiyi/Core`, etkileşimler `Play`, arayüz `Interface`, şehir ve sanat varlıkları `Town`, `World`, `Vehicles` ve `People` altında.
- Test Runner içinde EditMode / **Kiyi.Tests** çalıştır. Unity CLI karşılığı `unity command test run --mode editor --filter-type assembly --filter Kiyi.Tests --result-only`.
- [Çevrimdışı kod haritasını](docs/kod-haritasi.html) indirip tarayıcıda aç. Yeniden üretmek için `uv run --no-project --with graphifyy==0.9.132 python -X utf8 Tools/Graph/build.py`. Tahmini çağrıları arayüzde gizleyebilirsin.
- Ses üretim araçları `Tools/Audio` altında. [Barlow](https://github.com/google/fonts/tree/main/ofl/barlow) ve [Barlow Condensed](https://github.com/google/fonts/tree/main/ofl/barlowcondensed) yazı tiplerinin OFL lisansları `Assets/Kiyi` altında bulunur.
