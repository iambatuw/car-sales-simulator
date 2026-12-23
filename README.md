# Kıyı Oto Galeri

Kıyıkent'te ikinci el araç alıp sattığın Türkçe, tek oyunculu bir Unity oyunu. 12 özgün otomobil, üç galeri, iki konut ve 19 kapılı bir liman yarışı var. Şehir, otomobiller ve karakterler oyun başlarken kodla oluşturulur.

![Boş galeri ve ofis girişi](docs/gorseller/galeri.png)

## Başlangıç

Windows paketini bir klasöre tamamen çıkar ve **Kiyi.exe** dosyasını aç. Unity üzerinden oynamak için projeyi **6000.7.1f1** sürümünde aç, `Assets/Scenes/Kiyikent.unity` sahnesini seçip Play'e bas. Sahne düzenleme sırasında boş görünebilir.

1. İlk gün cuma. Merkez Galeri boş, kasanda 420.000 ₺ var. Ortadaki kapıdan geç, soldaki bilgisayara yaklaş ve **E** ile masaüstünü açıp **Bireysel ilanlar** simgesini seç. Monitöre sol tıklamak da masaüstünü açar. Masadan kalkmak için herhangi bir uygulamada **E** tuşuna veya kumandanın üst yüz düğmesine bas. Esc bir önceki ekrana döner. İlk ilan en fazla 360.000 ₺. **Raporu incele** ile durumu kontrol et, ardından teklif ver. İlk aracının teslimatını Esc ile atlayabilirsin.
2. Araç galeride park halindeyken ilk alıcı, açık saatlerde 30–49 oyun dakikası sonra gelir. Her saniye yaklaşık bir oyun dakikası geçer. Beklerken fotoğraf ve ilan hazırlayabilirsin. Sıranın başındaki alıcıyla **E** üzerinden görüş. Belge istiyorsa ekspertiz al. Üç başarısız pazarlıktan sonra alıcı ayrılır.
3. Aracın yanında **P** ile fotoğraf moduna gir, fareyle kadrajı ayarla ve sol tuşla çek. Masadaki bilgisayara **E** ile gir. **Stok ve ilanlar** bölümünden fiyat belirleyip aracını yayımla.
4. Bilgisayardaki bireysel ilanlardan, ilk alışından sonraki sabah 09.00’da ofise gelen satıcıdan veya cumartesi pazarından stok topla. İlanlar oyun içi simülasyondur. Fotoğraflar cihazında kalır.
5. **M** ile rota çiz veya hızlı seyahat et. Aracı yıkatabilir, onarabilir, kaplatabilir veya performans kiti takabilirsin. Görünüşü değiştirince yeni fotoğraf çek.
6. Mülk önizlemesinden 5, 8 veya 12 araçlık galerilere taşın. Bilgisayardan duvar, zemin ve deseni değiştir. Satın aldığın konutta ertesi sabaha geçebilirsin.

![İlk araç teslimatı](docs/gorseller/teslimat.png)

![İlk müşteriyle buluşma](docs/gorseller/musteri.png)

![Ekspertiz](docs/gorseller/ekspertiz.png)

![Galeri tasarımı](docs/gorseller/tasarim.png)

## Kontroller

[Şehir haritasında](docs/gorseller/harita.png) bir yer adına veya simgeye tıklayarak rotayı önizle. Sağdaki mesafeler kuş uçuşudur. **Rota çiz** ile mini haritada yolu takip et veya **Hızlı seyahat** ile girişe git. [Piston](docs/gorseller/servis.png) onarım ve modifiye, [Köpük](docs/gorseller/yikama.png) yıkama hizmeti verir.

Yaya durumdayken haritada kendi galerini seçip **Ofise git** ile masanın yanına geçebilirsin. Sağ tık mola menüsünü açar. Buradan haritaya, yaya durumdayken stoka ve yakınındaki etkileşime ulaşabilirsin. Menülerde sağ tık önceki ekrana döner.

Menülerde yön tuşları ve Enter ile seçim yapabilirsin. Esc ile önceki ekrana dön. Masaüstündeki beş uygulama arasında yön tuşları veya fareyle gez. İlanlar açıldığında ilk araç seçilir. Araç incelemesinden geri döndüğünde seçimin korunur.

Teklif veya ilan fiyatını rakamlarla yaz. Backspace son rakamı, Delete tutarı siler. Tutarı yeniden yazmak için üzerine tıkla. Artı ve eksi düğmelerinin adımını alttaki tutardan değiştirebilirsin. Satın almak için **Teklif et ve al** düğmesini kullan.

![Ofis bilgisayarı](docs/gorseller/masaustu.png)

![Bireysel araç ilanları](docs/gorseller/ilanlar.png)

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

Önceki sürümden gelen **Devam et** seçeneği mevcut ilerlemeni korur. Boş galeri için **Yeni oyun** seç. Menüdeki örnek araçlar başlangıç stokuna eklenmez.

Ayrı bir kayıtla oynamak için Windows EXE’sini `-kiyi-practice` seçeneğiyle açabilirsin. Bu profil aynı dizinde `KiyikentPractice` klasörünü kullanır.

Windows kayıt konumu `%USERPROFILE%\AppData\LocalLow\Kiyikent\Kiyi Oto Galeri\Kiyikent`. Editör ayrı `KiyikentEditor` klasörünü kullanır. Oyun, ticari işlemlerde ve serbest dolaşım sırasında düzenli kaydeder. Araçlar yeniden açılışta galeriye döner. Bozuk ana kayıt için yedek denenir. Yeni oyun eski kaydı ve fotoğrafları `Arsiv` altına taşır. Arşive dönmek için oyun kapalıyken mevcut klasörünü yedekle, ardından ilgili arşivdeki kayıt ve fotoğraf klasörünü birlikte geri kopyala.

## Geliştirme

- [Ofis koltuğu ve kanepe](docs/modeller/Kiyi-Koltuk.blend) ile [yıkama ve servis ekipmanları](docs/modeller/Kiyi-Servis.blend) Blender 5.3 modelleridir. Üretim betikleri `Tools/Models/seating.py` ve `Tools/Models/workshops.py` altında. Her birini ayrı bir Blender arka plan oturumunda `--factory-startup -P` ile çalıştır.
- [Kıyı yol tabelası](docs/modeller/Kiyi-Tabela.blend) için Blender arka planında `blender -b -P Tools/Models/pylon.py` çalıştır. Oyun çift taraflı emaye gövdeyi `Pylon.bytes` dosyasından okur. Mülkün durumunu ve rengini çalışma sırasında ekler.
- Windows geliştirme derlemesini `Kiyi.exe -kiyi-tour -screen-fullscreen 0 -logFile tur.log` ile açarak otomatik oyun turunu çalıştırabilirsin. Ayrı bir geçici kayıt kullanır. Görüntü klasörü logdaki ilk `TOUR` satırındadır. Başarılı tur `TOUR PASS` yazar ve kapanır. Mülklerin satın alma kontrolü için kayıt doğrulamasından sonra yalnızca test kasasına bakiye eklenir.
- Windows simgesi ve masaüstü resmi için özgün vektör kaynakları `Tools/Art` içinde. PNG dosyaları resvg-py ile oluşturuldu.

- [Önce ve sonra](docs/karsilastirma.html) sayfasını yerel tarayıcıda aç. Ana menü, ilanlar, cepheler ve otomobillerdeki değişiklikleri kaydırarak karşılaştır. Sayfa yanındaki `gorseller` klasörünü kullanır.
- [Galeri ve araçlar](docs/modeller/Kiyi-Galeri.blend) Unity’deki tanıtım sahnesinden Blender’a aktarıldı. Katı görünümde renk kaynağı olarak Vertex kullan. Bu dosya düzenlenebilir bir kopyadır. Oyundaki geometri `World`, `Vehicles` ve `Town` altındaki C# kodundan üretilir. Blender’daki değişiklikler kendiliğinden oyuna aktarılmaz.
- [Fidanlık](docs/modeller/Kiyi-Fidanlik.blend) yedi bitki modelini içerir. Zeytin, servi ve erguvanın yakın, orta ve uzak modelleri vardır. [Zeytin yapraklarını](docs/gorseller/zeytin.png), [servi sürgünlerini](docs/gorseller/servi.png) ve [erguvan çiçeklerini](docs/gorseller/erguvan.png) yakından inceleyebilirsin. Oyundaki modelleri üretmek için Blender Python ortamında `OUTPUT_PATH` değerini `Assets/Kiyi/Resources/Grove.bytes` dosyasının tam yoluna ayarla ve `Tools/Models/grove.py` çalıştır.

- Oyun kuralları `Assets/Kiyi/Core`, etkileşimler `Play`, arayüz `Interface`, şehir ve sanat varlıkları `Town`, `World`, `Vehicles` ve `People` altında.
- Test Runner içinde EditMode / **Kiyi.Tests** çalıştır. Unity CLI karşılığı `unity command test run --mode editor --filter-type assembly --filter Kiyi.Tests --result-only`.
- [Çevrimdışı kod haritasını](docs/kod-haritasi.html) indirip tarayıcıda aç. Yeniden üretmek için `uv run --no-project --with graphifyy==0.9.132 python -X utf8 Tools/Graph/build.py`. Tahmini çağrıları arayüzde gizleyebilirsin.
- Blender ile üretilen teras takımı `Assets/Kiyi/Resources/Patio.bytes` içinde. Blender Python ortamında `OUTPUT_PATH` değişkenini bu dosyanın tam yolu olarak tanımlayıp `Tools/Models/patio.py` çalıştırılarak yeniden üretilebilir. Açık sahneyi değiştirmez.
- Ses üretim araçları `Tools/Audio` altında. [Barlow](https://github.com/google/fonts/tree/main/ofl/barlow) ve [Barlow Condensed](https://github.com/google/fonts/tree/main/ofl/barlowcondensed) yazı tiplerinin OFL lisansları `Assets/Kiyi` altında bulunur.
