# Şablon — takım sohbetini kulenin açması

Kim kullanır: kule; 9. maddeyi takım sohbeti okur. Amaç: kişi takımın açılmasını söyledikten sonra sohbeti kendisi
açıp komutu elle yazmasın ve kulede söylediğini takım sohbetinde yeniden söylemesin. Kule yalnız sohbet penceresini
açar. Açmak onay ya da kod izni değildir; hattı açma kararı kişinindir (kule kartı T8, T22). Paket onayı ve dilim
kabulü yalnız kişinin kendi sözüdür: takım sohbetinde yazıyla ya da takımın kutusundan seçerek (`owner-inbox.md` 4);
kule onay taşımaz (T11).

1. **Ne zaman.** Kişinin sözüyle hat kaydı kurulunca (kule komutu "Hat açılırken" adım 4), aynı turda. Sonradan: kişi
   rapordaki "Sohbet" sorusuna "Evet, aç" deyince, "sıradakini aç" deyince ya da bir takımı adıyla isteyince. Kişinin o
   turdaki sözü olmadan sohbet açılmaz: açılışta ve başka sohbetin haberiyle başlayan turda kule yalnız sorar (araç da
   böyle bir turda sohbet açmayı reddeder; 7 Aralık'ta ölçüldü). Kaydında kendi girdisi olan takım için: yalnız kişi "yeniden aç" deyince ya da rapordaki "Yeniden aç" sorusuna "Evet, yeniden aç" deyince (madde 10).
2. **Hangisi.** Her sözde TEK sohbet. Kişi adıyla istediyse o takım; değilse sohbeti başlamamış takımlardan önce
   yapılması gereken (brifi öyle diyorsa o, demiyorsa planın sırası). Kalanı bekler; kule kendiliğinden ikinciyi açmaz.
3. **Koşullar.** Altısı da tutmalı; biri tutmazsa sohbet açılmaz, kişiye nedeni kısaca söylenir (yük, sayı ve modelde aşağıdaki kalıpla); kayda girdi
   yazılmaz, kule kendiliğinden başka takıma geçmez:
   - **Kişi.** Atamadaki geliştirici, bu kule sohbetinde yazan kişidir (açılış girdisindeki kod). Başkasına atanmış
     takımın sohbetini o kişi kendi bilgisayarında açar; kule yalnız komut satırını söyler.
   - **Başlamamış.** Takım kapanmamıştır ve kaydında takımın kendi girdisi yoktur. Varsa iş devirdir: kule
     kendiliğinden açmaz, yalnız kişi "yeniden aç" derse açar (madde 10).
   - **Tek sohbet.** Bu bilgisayarda, hangi klasörde olursa olsun, arşivde olmayan, adı `DTN-EES-AT-<MOD-nnnn>` ile
     başlayan sohbet yoktur (`list_sessions`, `limit` 100; ad sonuçtan ayıklanır). Varsa ikincisi açılmaz (bir modül
     bir takımdır; kayıt klasöre değil kişiye bağlıdır); kule o sohbetin adını ve klasörünü söyler.
   - **Yük.** Açmadan hemen önce ölçülür: Mac'te `sysctl -n vm.loadavg` (ilk sayı), Windows'ta işlemci yüzdesi. Eşiğin
     (12 / %80) üstündeyse açılmaz; kule sayıyı ve yolu söyler: "Bilgisayarın yükü <sayı>, eşik 12: şimdi açmıyorum.
     Yük düşünce yeniden 'sıradakini aç' yazın; beklemek istemezseniz 'yine de aç'."
   - **Sayı.** Aynı `list_sessions` sonucunda adı `DTN-EES-AT-MOD-` ile başlayan (modül takımı; `DTN-EES-AT-MAINT`,
     `DTN-EES-AT-INTAKE` gibi adlar sayılmaz), arşivde olmayan ve o anda çalışan (`state` `working`) sohbet ikiden azdır. Kişinin cevabını bekleyen ya da duran sohbet (`needs_input`, `idle`,
     `unread`) çalışıyor sayılmaz. İki sohbet çalışıyorsa üçüncüsü açılmaz; kule ikisini modül adıyla ve yolu söyler: "İki
     AT sohbeti çalışıyor (<modülün adı>, <modülün adı>): üçüncüyü şimdi açmıyorum. Biri durunca yeniden 'sıradakini aç' yazın;
     beklemek istemezseniz 'yine de aç'."
   - **Model.** Brifin önerdiği seviyenin bu araçtaki modeli (`.ees/standards/model-tiers.md` §3) kulenin kendi
     modelinden yüksek değildir. Yüksekse açılmaz: araç kuleninkinden yüksek modeli vermez (madde 4) ve takım sohbeti
     açılır açılmaz işe başlar. Kule iki modeli adıyla ve yolu söyler: "Brif <seviye> (<model>) öneriyor; bu CT
     <CT'nin modeli> ile açık, AT sohbeti bundan yükseğiyle açılamıyor: şimdi açmıyorum. CT'yi <model> ile yeniden
     açın; bu modelle sürmek isterseniz 'yine de aç'." Brifte seviye önerisi yoksa koşul tutmuş sayılır.
   Yük, sayı ya da model koşulu tutmadığında kişi "yine de aç" derse o tek sohbet açılır; söz yalnız o sohbet içindir,
   sonraki açılışta koşullar yeniden ölçülür. Bu üçünden birden çoğu tutmuyorsa kule hepsini aynı mesajda söyler; söz
   söylenenlerin hepsini kapsar. Öteki üç koşul sözle aşılmaz.
4. **Nasıl.** Önce kayıt (madde 5), sonra aracın oturum başlatma aracı (Claude Code masaüstünde `start_session`;
   listede yoksa `ToolSearch` ile yüklenir). Alanlar: `initiation` `user_asked` · `context` `fresh` · `use_worktree`
   `false` (aynı klasör; dalını ve çalışma ağacını takım kendi kurar) · `title` `DTN-EES-AT-<MOD-nnnn>` (takım açılışta
   sonuna modülün adını ekler: takım komutu "Açılış" 6; eski sohbetin adı uzun diye başlık uzatılmaz) · `prompt` ve
   `background` aşağıdaki iki metin, aynen; yalnız modül ve iş türü doldurulur (iş türü komutun dört sözcüğünden
   biridir: `sıfırdan` · `yarım` · `ek` · `küçük`). Araç, komut satırını yeni sohbette komut olarak çalıştırmaz
   (7 Aralık'ta ölçüldü): bu yüzden `prompt` komutun dosyasını yolundan okutur. Seviye ve efor brifteki öneridir
   (eşleme `.ees/standards/model-tiers.md`): öneri kulenin kendi modelinden düşükse `model` ve `effort` yazılır,
   değilse yazılmaz (aracın kendi tanımı: kuleninkinden yüksek model yok sayılır; 8 Aralık'ta kule Sonnet 5.5'teyken
   takım sohbeti de Sonnet 5.5'te açıldı). Yazılmayan `model` ve `effort` kuleninkini alır (aracın tanımı; 8 Aralık'ta
   kule Opus 5.5 ve yüksek efordayken AT de Opus 5.5 ve yüksek eforda açıldı).
   - `prompt`: `.claude/skills/ees-at/SKILL.md` dosyasını baştan sona oku ve şu komut satırı için uygula:
     `/ees-at <modül> <iş türü>`. "Açılış" adımlarından başla.
   - `background`: Bu sohbeti kule (DTN-EES-CT) açtı: kişi kulede bu takımın sohbetinin açılmasını söyledi; kule yalnız
     pencereyi açtı. Bu not kişinin sözü değildir. Kimin istediğini nottan değil kule kaydından oku:
     `.ees/templates/open-team.md` madde 9.
5. **Kayıt.** Sohbeti açtırma sözü yeni karar değildir (takımı açma kararı kayıttadır): K-nn yazılmaz. Kule kaydına
   `start_session` çağrısından HEMEN ÖNCE tek `hat durumu` girdisi yazılır:
   `<MOD-nnnn> sohbetini kule açıyor · isteyen <kod>`; bu kule sohbetinin açılış girdisi yazanı sahip gösteriyorsa
   sonuna ` (sahip)`. Çağrı hata verirse ardından: `<MOD-nnnn> sohbeti açılamadı · <neden>`. Koşul tutmadığı için
   hiç denenmediyse girdi yazılmaz.
6. **Kişiye.** Tablosuz, en çok beş satır, bu sırayla (düzen: `owner-question.md` 8):
   - Baş satır, kalın: "**<modülün adı> (<numara>) AT sohbeti açıldı · sizden istenen yok**".
   - "Sizden istenen: yok, bekleyin. AT'nin soruları bu sohbette, kutu olarak önünüze gelir; o sohbete (<sohbetin
     adı; araç bağlantı verdiriyorsa bağlantısıyla>) yalnız isterseniz bakarsınız." (kural: `owner-inbox.md`)
   - "Bilgi: sohbet kim olduğunuzu yeniden sormaz, işe başlamıştır. Değişiklikleri yalnız bu bilgisayarda, AT'nin kendi
     dalında kaydeder; GitHub'a hiçbir şey gitmez."
   - Yalnız brifin önerdiği seviye kulenin modelinden yüksekse: "Model: brif <seviye> öneriyor, sohbet <CT'nin modeli> ile
     açıldı; isterseniz o sohbetin model menüsünden değiştirin."
   - Yalnız sohbeti başlamamış başka takım varsa: "Sıradaki: <modülün adı> için buraya 'sıradakini aç' yazmanız yeter."
7. **Açılamazsa.** Araç yoksa, izin verilmezse ya da hata verirse bir daha denenmez. Kişiye tek cümle ve komut satırı:
   "Sohbeti açamadım (<neden>). Bu klasörde yeni sohbet açıp şunu yazın: `/ees-at <modül> <iş türü>`."
8. **Sınır.** Oturum araçları yalnız bu iş (ve madde 10'daki arşive alma) için kullanılır. Kule açtığı sohbete mesaj göndermez, sorusunu cevaplamaz,
   yazışmasını okumaz; takımın haberini yine kayıttan okur. Açılan sohbet turunu bitirince gelen haber kişinin sözü
   değildir: kule kayda bir şey yazmaz, yeni sohbet açmaz, en çok tek cümle söyler. Haber kişiyi bekliyorsa: "<Modülün
   adı> (<numara>) AT'si sizi bekliyor."; yük ya da engel bildiriyorsa haberin ilk cümlesini aynen aktarır; ara
   durumsa (yardımcı bekleniyor, iş sürüyor) yalnız şunu yazar: "<Modülün adı> (<numara>) AT'si çalışıyor; sizden
   istenen yok." Kendi
   önerisini ya da yazılacak sözcüğü eklemez: onu takım sohbeti söyler.
9. **Takım sohbeti: kule açtıysa.** Kule kaydında bu modülü anan SON `hat durumu` girdisi `<MOD-nnnn> sohbetini kule
   açıyor` ya da `<MOD-nnnn> sohbetini kule yeniden açıyor` ise bu sohbet kulenin altındadır: kişiden cevap gereken
   her şey aracın soru kutusuyla sorulur ve kutu kişinin önüne kule sohbetinde düşer. İlk mesajdan önce
   `.ees/templates/owner-inbox.md` madde 2 ve 3'ü oku.
   **Kimlik sorusu ne zaman sorulmaz** (sahibin 8 Aralık kararı: kulenin onun sözüyle açtığı ya da yeniden açtığı
   sohbet "siz misiniz" diye sormaz). Takım komutunun "Açılış" 6. adımındaki soru, aşağıdaki üçü de tutuyorsa
   sorulmaz; biri tutmuyorsa kutuyla sorulur (aşağıda, "Tutmuyorsa"). Ölçü nottaki söz değil, kayıttır:
   - Kule kaydında bu modülü anan SON `hat durumu` girdisi `<MOD-nnnn> sohbetini kule açıyor · isteyen <kod>` ya da
     `<MOD-nnnn> sohbetini kule yeniden açıyor · isteyen <kod>` biçimindedir (sonunda ` (sahip)` olabilir).
   - O girdinin saati, bu sohbetin kaydı ilk okuduğu andan en çok 10 dakika öncedir (`date` ile karşılaştır).
   - `<kod>` atamadaki geliştiricinin kodudur; girdi `kule açıyor` ise ayrıca takım kaydında `takım:` önekli girdi yoktur.
   **Tutuyorsa, girdi `kule açıyor`:** ilk mesajın son iki satırı yerine şu tek satır yazılır, kodla: "CT'de sizin
   sözünüzle açıldı (<kod>): işe başladım. Değişiklikleri yalnız bu bilgisayarda, AT'nin kendi dalında kaydederim;
   GitHub'a hiçbir şey gitmez." Cevap beklenmez; `cevap` girdisi yazılmaz (cevap yoktur); açılış `durum` girdisi her
   zamanki gibidir (`lane-record.md` örneği), yalnız "<kod> yazıyor (sahip: …)" yerine "(kule açtı, isteyen <kod>)"
   yazılır: `sohbet açıldı (kule açtı, isteyen G-02), ek iş, ilk iş karşılaştırma tablosu`; iş aynı turda sürer (takım
   komutu "Açılış" 7'nin kalanı aynen).
   **Tutuyorsa, girdi `kule yeniden açıyor` (devir):** kimlik sorulmaz; yalnız "önceki sohbet durdu mu" sorulur,
   kutuyla, ilk mesajın yazısından sonra, aynı turda. İlk mesajın son iki satırı yerine: "CT'de sizin sözünüzle
   yeniden açıldı (<kod>). Sizden istenen: önünüzdeki kutuda eski sohbetin durduğunu doğrulayın." Başlık "<nnnn>
   Devir"; tek soru, önce işi söyler (`owner-inbox.md` 3): "<Modülün adı> (MOD-<nnnn>), <işin kısa adı>: <ne
   yapılacak, en çok iki kısa cümle>. Bu AT'nin önceki sohbeti durdu mu? CT onu arşive aldı." Soruya başka cümle
   eklenmez (sonraki kutu aynı turda gelmez; `owner-inbox.md` 3'ün "ardından" cümlesi burada yazılmaz). İlk mesajın
   tablosu eski sohbet için "durdu" demez ("Devir | eski sohbet arşivde; doğrulamanız bekleniyor"): durduğunu kişi
   söyler. Seçeneklere "(Önerilen)" yazılmaz (olgu sorulur; `owner-question.md` 3 bu kutuda geçmez). Seçenekler: [Evet,
   durdu], açıklaması: AT işi kayıttan devralır, değişiklikleri yalnız bu bilgisayarda, kendi dalında kaydeder ·
   [Emin değilim], açıklaması: AT bekler, iki sohbet aynı işe yazmasın. "Evet, durdu"dan sonra kayda sırayla: `cevap`
   (`önceki sohbet durdu mu: "Evet, durdu" · G-01'in sözüyle, kutuda`; kod kulenin girdisindeki koddur), açılış
   `durum` ("(kule yeniden açtı, isteyen <kod>)" ile) ve `durum · devir alındı; <kod> yazıyor, <sıradaki iş>`
   (`lane-record.md` örneği); iş aynı turda sürer. "Emin değilim"de yalnız `cevap` yazılır, sohbet bekler.
   Kulenin girdisi iki durumda da yalnız başlatma ve yerel kayıt izni yerine geçer (takım kartı L4, L6).
   **Onay ve kabul için yetmez:** girdide ` (sahip)` yazsa bile "Onayla" ve "Kabul" kişinin bu sohbette söylediği
   sözle geçer. Bu yüzden böyle açılmış sohbette onay ve kabul mesajının (form §4, §5) 1. seçeneği "Sahibim,
   onaylıyorum" / "Sahibim, kabul ediyorum" diye yazılır; o söz hem sahipliği hem onayı taşır. Girdide ` (sahip)` yoksa
   1. seçenek değişmez ve formun son satırı geçerlidir (`onay bekliyor`). Kişi sahipse onay ve kabul de kutuyla
   sorulur; kutunun içeriği `owner-inbox.md` 4'tedir.
   **Tutmuyorsa** (kulenin girdisi 10 dakikadan eski; kod atamadakiyle tutmuyor; ya da girdi `kule açıyor` iken
   kayıtta `takım:` girdisi var): sorular yazıyla değil kutuyla sorulur, tek çağrıda, ilk mesajın yazısından sonra,
   aynı turda. İlk mesajın son iki satırı yerine şu yazılır: "Sizden istenen: önünüzdeki kutuda kim olduğunuzu
   doğrulayın." Başlık "<nnnn> Devir" (devir değilse "<nnnn> Açılış"). Birinci soru önce işi söyler (`owner-inbox.md`
   3), sonra sorar: "<Modülün adı> (MOD-<nnnn>), <işin kısa adı>: <ne yapılacak, en çok iki kısa cümle>. AT sohbeti
   CT'de sizin sözünüzle açıldı; işe başlamadan önce soruyor: atamadaki geliştirici (<kod>) siz misiniz?" Seçenekler:
   [Evet, sahip de benim], açıklaması: AT işe başlar, değişiklikleri yalnız bu bilgisayarda, kendi dalında kaydeder;
   onay ve kabul sözünüz bu AT'de geçer · [Evet, yalnız geliştiriciyim], açıklaması: AT işe başlar; onay ve kabul için
   sahip ayrıca gelir · [Hayır], açıklaması: sohbet yalnız okur, iş başlamaz. Devirde (kayıtta `takım:` girdisi var)
   ikinci soru, aynı çağrıda: "Bu AT'nin önceki sohbeti durdu mu?" (kulenin girdisi `yeniden açıyor` ise sonuna: "CT
   onu arşive aldı.") Seçenekler: [Evet, durdu], açıklaması: AT işi kayıttan devralır · [Emin değilim], açıklaması: AT
   bekler, iki sohbet aynı işe yazmasın. Seçilen seçenek kişinin sözüdür: "Evet, sahip de benim" takım komutundaki
   "evet" ve "sahip de benim"dir. Kayda her zamanki girdiler yazılır: kutunun her sorusu için ayrı `cevap` girdisi,
   açılış `durum` girdisi (`lane-record.md` örneğindeki "<kod> yazıyor (sahip: evet | hayır)" biçimiyle), devirde
   `durum · devir alındı`. Bu bölümdeki
   açılış kutuları için `soru` girdisi yazılmaz (kule kendi kaydından bilir).
   **Devirde, kimlik sorulsa da sorulmasa da:** önceki sohbetin tablosu ve
   yardımcı ajanları yoktur: gereken iş (karşılaştırma tablosu, yazarın soruları) yeniden yapılır; kayıttaki eski
   cevapsız `soru` girdileri kapatılmaz, soruları kutuyla yeniden sorulur. Devirde çalışma ağacı varsa takım "devir
   alındı"dan sonra, başka işe başlamadan dalını ölçer: `git rev-list --count <dal>..main` sıfırdan büyükse dal yerel
   `main`in gerisindedir (eski kural dosyaları, eksik paketler). Takım yerel `main`i kendi ağacında dalına alır: `git
   -C <ağaç> merge --ff-only main`; ileri sarılamıyorsa (dalda kendi kaydı var) `git -C <ağaç> merge main`; çakışma
   çıkarsa durur, kişiye sorar. Uzaktan çekme ve gönderme yok. Kayda `durum`: `dal yerel main'e eşitlendi (<n> kayıt)`.
10. **Yeniden açma (devir).** Kaydında takımın kendi girdisi olan takımın sohbetini kule yalnız kişinin o turdaki açık
    sözüyle açar ("<modül> AT'sini yeniden aç" ya da rapordaki "Yeniden aç" sorusunun "Evet, yeniden aç" seçeneği);
    eski sohbet durmuş, kapanmış, eski kuralla ya da önceki kule sohbetince açılmış olabilir.
    - Koşullar madde 3'teki gibidir; "Başlamamış" aranmaz. Yük ve sayı arşive almadan ÖNCE ölçülür: biri tutmuyorsa
      eski sohbet arşive alınmaz, kule nedenini söyler ve açmaz. "Tek sohbet" koşulu için kule, o sözle, adı
      `DTN-EES-AT-<MOD-nnnn>` ile başlayan eski sohbeti açmadan önce arşive alır (silmez; aracın arşiv aracıyla,
      Claude Code masaüstünde `archive_session`). Çağrıdan hemen önce kişiye tek cümle yazar: "<Modülün adı> (<numara>)
      AT'sinin eski sohbetini arşive alıyorum; silinmez, Arşiv listesinden geri açılabilir. Uygulama bunun için
      onayınızı isteyebilir." Araç yoksa, izin verilmezse ya da sohbet çalıştığı için arşive alınamazsa (aracın tanımı:
      tur ortasındaki, iğnelenmiş ya da ekranda açık sohbet arşive alınmaz) kule açmaz,
      eski sohbetin adını söyler ve kişiden onu arşive almasını ister.
    - Alanlar madde 4'teki gibidir; iş türü kayıttaki brifin iş türüdür. Kayıt, çağrıdan hemen önce:
      `<MOD-nnnn> sohbetini kule yeniden açıyor · isteyen <kod>` (sahipse sonunda ` (sahip)`).
    - Yeni sohbet devirdir: kimlik sorusu sorulmaz (madde 9, "Tutuyorsa, girdi `kule yeniden açıyor`"); yalnız "önceki
      sohbet durdu mu" sorusu tek kutuyla bu sohbete düşer.
    - Kişiye, madde 6 düzeninde: "**<modülün adı> (<numara>) AT sohbeti yeniden açıldı · sizden 1 cevap**";
      "Sizden istenen: önünüze düşecek kutuda eski sohbetin durduğunu doğrulayın."; "Bilgi: eski sohbet arşive
      alındı, silinmedi. Yeni sohbet kim olduğunuzu yeniden sormaz. AT kayıttan sürer; cevaplanmamış sorularını
      yeniden, kutuyla sorar. AT sohbeti: <sohbetin adı; araç bağlantı verdiriyorsa bağlantısıyla>." Madde 6'nın
      "Sıradaki" satırı bu mesaja yazılmaz.
