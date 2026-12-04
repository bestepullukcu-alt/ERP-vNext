# Şablon — kulenin sahibe raporu

Kim yazar: kule (kart T37). Ne zaman: açılışta ve durum sorulunca; rapor tek mesajdır. Raporda hat "takım" diye anılır.
Sıra değişmez: Uyarı (yalnız aşağıdaki dört durumda) · ad listesi komutu (yalnız kişiler açılış cevabında yazıldıysa;
rapordan sayılmaz) · Sizden beklenenler · çizgi · Kule · İlk açılış (yalnız kaydın
kurulduğu raporda) · Takımlar · MVP · Biten · Sırada · Dikkat (yalnız varsa) · Ayrıntı (yalnız sahip "ayrıntı" deyince).

## Doldurma kuralları
- **Sayılar elle yazılmaz, tahmin edilmez.** Takım başına sayılar takımın kayda yazdığı bildirimden aynen alınır;
  bildirilmeyen alana "bildirilmedi" yazılır. Takım sayısı ve MVP sayısı kayıttan okunur. Yaklaşık işareti (~) yok.
- **Boş bölüm yazılmaz,** başlığıyla birlikte. Tek istisna: bekleyen iş yoksa "Sizden beklenenler" yerine tek cümle:
  "Şu an sizden bir şey beklenmiyor." Ad listesi yok ya da boşken bu cümle yazılmaz (aşağıda "Ad listesi" kutusu). Raporun sonuna kapanış açıklaması ya da not yazılmaz: mesaj raporun son satırıyla
  biter; kurulum dökümü, depo ölçümü, öneri ya da "isterseniz…" cümlesi eklenmez.
- **Uyarı:** raporun en üst satırı, durum başına tek cümle; yalnız şu dört durumda:
  (1) kayıt kulenin dışında değişmiş: kulenin yazmadığı dosya ya da girdi, yerinde değişmiş girdi, eksik dosya; kayıtta
  12'den çok açık takım ya da iki takımda aynı modül. Uyarı DEĞİLDİR: takımın kendi hat dosyasındaki girdileri; planlama
  sohbetinin `lanes/plan.md`'deki `plan:` girdileri; istek dosyaları; sahibin öneksiz satırı, kule ona sorup kendi
  `teyit` notunu yazdıktan sonra; başka kule sohbetinin, kendi "yeni kule sohbeti açıldı" girdisinden sonraki satırları.
  "Teyit edildi" diyen bir satır tek başına bir şey kanıtlamaz: yalnız kulenin sorup yazdığı not sayılır;
  (2) bütün takımları durduran bir engel; (3) sır ya da kişi verisi bulgusu;
  (4) yedek kişi sahibin bir kararını değiştirmiş: "Yedek kişi şu kararınızı değiştirdi: …" (sahibe giden son rapordan
  sonraki her değişiklik).
  Bu dört durum yalnız raporun en üst satırını belirler (kritik hata: kule komutu, Rapor adımı).
- **Sizden beklenenler:** sahibi bekleyen işlerin hepsi; sayı sınırı yok, en eski üstte; tablo değil, her iş ayrı bir kutu:
  - üst satır (soluk): tür (Soru · Karar · Teyit · İstek · Onay · Kabul · Teslim) · MVP (varsa) · modül numarası ve adı · kim için
    (ad ve kod) · ne zamandan beri; ardından neden beklediği ve varsa öneri, kimin önerisi olduğuyla. Neden ve takımın
    önerisi yalnız kayıttan alınır, kule uydurmaz; takım yazmadıysa aynen "Takım neden ya da öneri yazmadı." yazılır;
  - soru cümlesi;
  - iki buton (önerilen ilk ve vurgulu) ve sahibin başka bir cevap yazabileceği bir yazı alanı ile "Gönder".
  Buton ya da yazı alanından gelen metin sahibin sohbetteki mesajıdır ve onun sözü sayılır; kule kayda "sahibin sözüyle"
  yazar. Butonun gönderdiği metin üzerinde yazanla aynı anlamı taşır ve işi adıyla anar; gizli metin yoktur.
  - **Öneri kuralı:** koordinasyon kararında (sıra, öncelik, kapasite, teyit) kule önerir ve dayandığı ölçümü tek cümleyle
    yazar. Belge teyidinde ("… geçerli dediniz mi?") kule önermez: soru kişinin kendi sözünü sorar, ilk buton
    vurgusuzdur. Takımın iş sorusunda kule önermez, takımın önerisini aktarır ("takımın önerisi: …"). Onay ve Kabul işinde öneri
    de buton da yoktur: kutu yalnız neyin kontrol edildiğini ve onayın nerede verileceğini söyler (denemede takımın
    sohbetinde; canlı biçim `.ees/standards/github-form.md` G2'de). Kule onay taşımaz (kart T10, T11, T14).
  - Takımı belli olmayan istek de bir kutudur: "Bu istek hangi takıma gitsin?"; kulenin önerdiği takım ilk buton.
  - Gelen kutusundaki yeni paket (`.ees/standards/inbox.md` IB11) bir Teslim kutusudur; üst satırı `Teslim · gelen
    kutusu · <paket> · <n> dosya` (ad ve sayı aracın çıktısından; süre yazılmaz), gövdesi "Giriş sohbetinde işlenir:
    `/ees-plan` açıp 'gelen kutusuna bak' deyin."; öneri de buton da yoktur. Paket olmayan satır (zip, bağlantı, sınır)
    aracın yazdığı sözle aynı kutuda aktarılır.
  - Ad listesi (`people.md`) yok ya da boşsa ve kişi açılış mesajında yazmadıysa ilk kutu budur, türü İstek, buton yok
    (üst satırı: İstek · ad listesi · kim için · ne zamandan beri): "Kişileri adlarıyla yazın, önce kendiniz
    (örnek: Ad Soyad, Ad Soyad): belgelerde ya da atamada adı geçebilecek herkes. Kodları ben veririm (sizinki G-01). Size tek satırlık bir komut vereceğim; onu çalıştırınca liste yalnız bu bilgisayarda, depo
    dışında kurulur. Liste olmadan planlama sohbeti belgelerde kişi adı tarayamaz ve hiçbir belge kayda giremez."
    (kayıt şablonu §5). Dikkat (e) o raporda ayrıca yazılmaz. Kişi adları açılış cevabında yazdıysa kutu çizilmez, Dikkat (e) de yazılmaz: raporun
    üstünde (Uyarı varsa onun hemen altında) tek cümle ("Ad listesi için bu satırı çalıştırın, 'çalıştırdım' yazın.") ve
    `bash` etiketli komut bloğu gider; bu ikisi rapordan sayılmaz, "Şu an sizden bir şey beklenmiyor." o raporda yazılmaz.
  - Başka takıma sorulmuş soru yalnız süresi geçince kutu olur; üst satırında "süresi geçti" yazar (kule komutu).
  - Süreç ve plan (kule komutu), Karar kutuları, kule önermez, ilk buton vurgusuzdur: belgenin eksiği ("Eksik diğer
    birimden mi istensin, tamamlatılsın mı?"); (a) planda olan modüle ek ya da var olan modüle (planda olsun olmasın)
    yeni kapsam, istenen kapsamın planda ya da süreçte karşılığı yok: [Küçük ek iş] [Plan dışı da olsa açılsın] (yazı
    alanına "plan sahibine gitsin" de yazılabilir); (b) hiçbir planda olmayan yeni modül: [Plan sahibine götürülsün]
    [Plan dışı da olsa açılsın]; geçerli plan hiç yoksa (kule kaydında `MVP` girdisi yok) (a) ve (b) kutularının ilk
    butonunun yerine [Önce süreç ve plan] geçer (ikinci buton kalır; kutuda iki buton olur): seçilince kule "`/ees-plan` sohbetini açın; plan geçerli olunca bu isteğe
    dönülür" der, istek `bekliyor` karar kalır; yeni sürümden sonra farklar TEK kutuda madde madde sayılır: [Yeni sürümdeki kalsın]
    [Bizim ek ve cevaplar kalsın] ve yazı alanı (ayrı ayrı karar için: "1 yeni, 2 bizimki"). "Geçerli" sözcüğü yalnız
    teyit sorusundadır ve yalnız sahibe sorulur (kule komutu "Geçerlilik"): bekleyen bütün geçerlilik girdileri tek
    sorudur, belgeleri adı ve sürümüyle düz sözle sayar ("Kurullar süreci, sürüm 1; MVP-1 planı, sürüm 2: geçerli
    dediniz mi?"); "evet" hepsini kapsar, yazıyla biri dışarıda bırakılır; SHA-256 değeri yazılmaz. Sohbet açılırken
    bekleyen girdi varsa soru ayrı durak olmaz: "Bu sohbette kim yazıyor?" sorusuyla aynı mesajda, "Sahipseniz:" diye
    başlar. Cevap yalnız kimliği söylüyorsa ("Sahip.") teyit yazılmaz: geçerlilik için açık söz gerekir, soru ilk
    raporda Teyit kutusu olarak yeniden gelir. Sohbet sürerken gelen girdi raporda TEK Teyit kutusudur. Yazan sahip değilse (yedek dahil) sorulmaz, teyit
    yazılmaz: "Kule" satırının altında "Sahibin teyidi bekleniyor: <belgeler>" yazar. "Sahip geçerli dedi mi?" diye
    başkasına sorulmaz: aktarılan söz geçmez (kart T11).
  - Atama kutusu (kule komutu "Hat açılırken" adım 2), türü Karar: açılabilecek bütün takımlar tek kutuda, takım başına
    bir satır: modül numarası ve adı · geliştirici (ad ve kod; planda kodla yazılı değilse "kim?" ve kişi yazı alanına yazar; düğmeyle gelen
    cevapta geliştirici eksik kalırsa kule yalnız onu sorar) · iş
    türü · geliştiricinin açık işleri ve onay bekleyenleri · eksikler ya da "eksik yok". Eksik iki şey olabilir, kutuda
    düz sözle yazılır: "takımın kimlik kartı yok" (envanter satırı) ve "takımı sınayacak örnek görevler yazılmamış".
    Altında açık takım sayısı. Sınıra takılan takım kutuya girmez, altında nedeniyle yazılır ("12 açık takım sınırı",
    "modül başka takımda"); düğme onu açmaz. Yer adaydan azsa önce plandaki takımlar planın sırasıyla, sonra öbürleri
    karar numarasıyla girer. Butonlar: hiçbir satırda eksik yoksa [Hepsi açılsın] [Şimdi değil];
    eksikli satır varsa [Yalnız eksiksizler açılsın] [Eksikleriyle birlikte hepsi açılsın] [Şimdi değil] (eksiksiz satır
    hiç yoksa ilk düğme gösterilmez). Yazı alanıyla biri dışarıda bırakılır ya da geliştirici değiştirilir. Kişi kutuda
    olmayan bir takımı yazıyla isterse kule önce o takımın satırını (açık işler, eksikler) gösterir; eksikliyse
    "eksikleriyle açılsın" sözü ancak o satır gösterildikten sonra geçer. Planın aynı modüle düşen sıraları sorusu
    (kule komutu "Kimlik geçişi") ayrı rapor beklemez: aynı raporda, atama kutusunun hemen üstünde ayrı kutudur; kişi
    ikisini tek cevapla verebilir, ama sıra sorusunun cevabı açık yazılır: atama düğmesi onu cevaplamaz, cevabı bekleyen
    sıraların takımı o söz gelmeden açılmaz. Kutuda "hat" değil "takım" denir.
  - Kutunun çizimi: Claude Code'da gömülü pencere (`show_widget`; önce aracın kılavuzu okunur), buton `sendPrompt` ile
    sahibin mesajını gönderir; kutu çizgi resmiyle metin olarak yazılmaz.
  - Araç kutu ve buton sunmuyorsa: aynı içerik düz metin, işler arasında çizgi; her seçeneğin cevap metni butonun
    yazısıyla birebir aynıdır ve kendini açıklar (ör. "Masraf formu (KURGU-02): öne alınsın"); `owner-question.md`
    madde 4'ün kısa sözcüğü yerine budur.
- **Kule:** tek satır: "N takım açık (en çok 12) · kayıt SS:DD'de okundu"; N kapanmamış her takımdır (tanımı kule komutunda), durdurulmuş dahil.
- **İlk açılış:** yalnız kaydın kurulduğu raporda, "Kule" satırının hemen altında tek satır: "İlk açılış: kayıt kuruldu ·
  sessizlik süresi N saat". Ne kurulduğunun dökümü ve klasör ya da dosya yolu yazılmaz; yalnız sahip "ayrıntı" deyince
  Ayrıntı'da görünür. Sonraki raporlarda bu satır yoktur.
- **Takımlar tablosu:** sütunlar tam olarak MVP | Modül | Kimde | İlerleme | Durum | Son haber.
  - MVP: takımın MVP'si; yoksa "—". Modül: "MOD-0359 · Kurullar ve komiteler" biçiminde, numara ve ad.
  - Kimde: "Ad (G-02)"; ad özel yerdeki kod–kişi listesinden okunur; liste yoksa ya da kod listede yoksa yalnız kod.
  - İlerleme: 8 kutulu çubuk ve "n/N parça", takımın bildirdiği gibi; bildirmediyse "bildirilmedi".
  - Durum (birden çoğu uyarsa bu sıradaki ilki yazılır, kule komutu adım 7): ⏸ durdurma istendi (teyit yok; teyit =
    durduranın "durduruldu" girdisi ya da sahibin aktarımıyla kulenin notu) ya da ⏸ durduruldu · ✅ bitti, kabule hazır
    (kabulü adı belli kişi verir) · 🟡 sizi bekliyor (takım sizin cevabınızı bekliyor) · 🟡 onay bekliyor · 🟡 bekliyor
    (sizi değil başka bir şeyi bekliyor) · 🟡 cevap verildi, takım okumadı (cevap takımın kaydında, takım o zamandan beri
    yazmadı) · 🟢 çalışıyor. Kayıttaki süre aşılınca durdurma ve bekleme durumları (durdurma istendi; durduruldu;
    bitti, kabule hazır; sizi bekliyor; onay bekliyor; bekliyor) sözünü korur, 🔴 ve "(N saattir)" alır (ör. "🔴 bekliyor
    (5 saattir)"; durduruldu 🔴 almaz, çünkü durması beklenir); öteki her durum, "cevap verildi, takım okumadı" dahil, 🔴 haber alınamadı olur.
  - Son haber: takımın son girdisinin saati.
- **MVP:** yalnız MVP varsa, MVP başına bir satır, kayıttaki son `MVP` girdisinin (bölünmüşse aynı sürümün bütün parçalarının) plan adı ve sürümüyle ("MVP-1 · plan
  sürüm 2: 3 modülden 0'ı bitti").
- **Biten:** kayıttaki son rapor saatinden beri bitenler, saatiyle; yoksa satır yazılmaz.
- **Sırada:** takım başına bir sonraki adım, tek satır.
- **Dikkat:** yalnız varsa: (a) kayıtta `dal` girdisi olmayan `lane/` dalı: dal adı, son kayıtlı değişikliği kimin ne zaman
  yaptığı, "kendisine sorulmalı"; (b) devir: sohbet uzadı, devir önerisi; ya da yedek kişi kendi kule sohbetini açtı (kodu, saati); (c) bakım denetiminin zamanı geldi (son denetimin
  tarihi kule kaydındaki bakım denetimi `karar` girdisinden, hiç yoksa kulenin başlangıç tarihinden; denetimi sahip başlatır; `.ees/standards/ees-change.md` EC11): kule modül kapanışında ve 14 günden sonra hatırlatır; (d) kulenin çalıştığı kopya ana dalın gerisinde: kule
  eski kural dosyalarıyla çalışıyor olabilir (kaç kayıtlı değişiklik geride olduğu bir kez); (e) ad listesi
  (`people.md`) yok ya da boş: planlama sohbetinin ad taraması koşamaz, belge kayda giremez (kayıt şablonu §5).
- **Ayrıntı:** yalnız sahip "ayrıntı" deyince; varsayılan raporda yoktur. Takım başına biten iş · hata · süre · token ·
  maliyet, bildirimin dosya yoluyla; kulenin kendi oturumunun süresi ve token'ı (ölçüm aracından); kaydın kurulduğu raporda
  kurulanların dökümü; pilot hedefleri: dilim
  (modülün bir iş parçası) ≤5 iş günü · ≤3 dokunuş (insanın araya girdiği an) · otomatik kontroller (CI) ilk denemede
  yeşil (denemede CI yok: bu hedefe "denemede yok" yazılır); her takım için "tuttu", "tutmadı: <hangisi>" ya da
  "bildirilmedi".
- **Eski bilgi:** bu turda okunmayan bilgiye, geçtiği her yerde aynı biçimde "eski bilgi, <saat>" yazılır.
- **Dil ve ad:** sade Türkçe; kısaltma ilk geçtiği yerde açılır; hiçbir kod tek başına yazılmaz: modül, iş, karar ya da
  kural numarası ilk geçtiği yerde ne olduğuyla yazılır (ör. "MOD-0220 Tüzel kişi"); aşağıdaki sözlük kullanılır. Teknik ad (dal adı, kayıtlı
  değişikliğin kimliği, dosya yolu) yalnız "Ayrıntı"da ya da sahibin yazması ya da iletmesi gerektiğinde görünür (ör.
  Dikkat'teki kayıtsız dalın adı). "Kayıt" yalnız ortak kayıt içindir; commit için "kayıtlı değişiklik" yazılır. Ad
  yalnız sohbetteki raporda görünür; kayda, depoya ve paylaşılan sayfaya yazılmaz.

## Sözlük
| Teknik sözcük | Raporda |
|---|---|
| commit | kayıtlı değişiklik |
| PR | birleştirme isteği |
| Blueprint | ana plan |
| branch | dal (bir işin ayrı çalışma kolu) |

## Biçim

```
⚠ <uyarı, durum başına tek cümle>                              (yalnız dört durumda)

Sizden beklenenler
┌ <tür> · <MVP> · <MOD-nnnn ad> · <Ad (kod)> için · <ne zamandan beri>
│ <neden bekliyor>. <kimin önerisi>: <öneri>.
│ <soru cümlesi>
└ [<önerilen seçenek>]  [<öteki seçenek>]   [ başka bir cevap yazın … ] [Gönder]
──────────
Kule: <N> takım açık (en çok 12) · kayıt <SS:DD>'de okundu
İlk açılış: kayıt kuruldu · sessizlik süresi <N> saat             (yalnız kaydın kurulduğu raporda)

| MVP | Modül | Kimde | İlerleme | Durum | Son haber |
|---|---|---|---|---|---|

MVP-… · plan sürüm <s>: <N> modülden <n>'i bitti
Biten: <iş> (<saat>)
Sırada:
- <takım>: <bir sonraki adım>
Dikkat: <yalnız varsa>
```

## Örnek (uydurma değerler; kişi adları uydurmadır)

```
⚠ Yedek kişi (G-06) şu kararınızı değiştirdi: Duyurular önce bildirim ekranını yapacak (sizin kararınız: raporlama ekranı; dün 16:40).

Sizden beklenenler
┌ Karar · — · KURGU-03 Ziyaretçi kaydı · Tuna (G-03) için · dünden beri
│ Tuna'nın kayıtta 2 açık takımı ve 1 bekleyen onayı var. Kulenin önerisi: Duyurular bitince açılsın.
│ Ziyaretçi kaydı takımı şimdi açılsın mı?
└ [Duyurular bitince açılsın]  [Şimdi açılsın]   [ başka bir cevap yazın … ] [Gönder]
┌ Onay · MVP-Örnek (MVP: birlikte teslim edilen modül grubu) · KURGU-01 İzin talepleri · Lale (G-01) için · 3 saattir
│ Kontrol edilen: modül planının taslağı; yazarın gerekçesini görmeyen bağımsız bir denetçi baktı, sorun bulmadı.
└ Onay takımın sohbetinde, sizin kendi cümlenizle verilir.
┌ Soru · MVP-Örnek · MOD-0359 Kurullar ve komiteler · Lale (G-01) için · 2 saattir
│ Takımın yazdığı neden: tutanak kuralı belli olmadan ekran bitmiyor. Takımın önerisi: tutanak zorunlu olsun (denetim izi için).
│ Toplantı tutanağı zorunlu olsun mu?
└ [Evet, zorunlu]  [Hayır, isteğe bağlı]   [ başka bir cevap yazın … ] [Gönder]
  (ilk buton şunu gönderir: "Kurullar ve komiteler: toplantı tutanağı zorunlu olsun")
┌ Teslim · gelen kutusu · ornek-teslim_v1.0_2026-12-01 · 4 dosya
└ Giriş sohbetinde işlenir: `/ees-plan` açıp "gelen kutusuna bak" deyin.
┌ İstek · — · takımı belli değil · Ilgaz (G-04)'den · 40 dakikadır
│ Masraf formuna dosya ekleme isteniyor. Kulenin önerisi: Masraf formu takımı (modül onun).
│ Bu istek hangi takıma gitsin?
└ [Masraf formu]  [Duyurular]   [ başka bir cevap yazın … ] [Gönder]
──────────
Kule: 5 takım açık (en çok 12) · kayıt 14:20'de okundu

| MVP | Modül | Kimde | İlerleme | Durum | Son haber |
|---|---|---|---|---|---|
| MVP-Örnek | MOD-0359 · Kurullar ve komiteler | Lale (G-01) | ▓▓░░░░░░ 1/4 parça | 🟡 sizi bekliyor | 12:20 |
| MVP-Örnek | KURGU-01 · İzin talepleri | Lale (G-01) | ▓▓▓▓▓░░░ 5/8 parça | 🟡 onay bekliyor | 11:20 |
| MVP-Örnek | KURGU-05 · Toplantı salonu | Ilgaz (G-04) | ▓▓▓▓▓▓▓▓ 4/4 parça | ✅ bitti, kabule hazır | 12:30 |
| — | KURGU-02 · Masraf formu | Tuna (G-03) | bildirilmedi | 🔴 haber alınamadı | dün 22:10 |
| — | KURGU-04 · Duyurular | Tuna (G-03) | ▓▓▓▓▓▓░░ 6/8 parça | 🔴 bekliyor (5 saattir) | 09:05 |

MVP-Örnek · plan sürüm 1: 3 modülden 0'ı bitti
Biten: Toplantı salonu: son parça bitti (12:30).
Sırada:
- Kurullar ve komiteler: cevaptan sonra modül planının taslağı.
- İzin talepleri: onaydan sonra ilk parçanın kodu.
- Toplantı salonu: kabulünüz.
- Masraf formu: geliştiriciye durum sorulur.
- Duyurular: beklediği deneme ortamı açılınca bildirim ekranı.
Dikkat: `lane/kurgu-06-anket` dalının (bir işin ayrı çalışma kolu) ataması yok; son kayıtlı değişikliği Tuna (G-03), bugün 08:50 — kendisine sorulmalı.
```
