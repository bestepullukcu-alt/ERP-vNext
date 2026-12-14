# Şablon — kulenin sahibe raporu

Kim yazar: kule (kart T37). Ne zaman: açılışta ve durum sorulunca; rapor tek mesajdır. Raporda kule "CT", hat ya da takım "AT" diye anılır (`owner-question.md` 8 i).
Rapor yazıdır: kalın baş satır, kısa satırlar ve takım tablosu (`owner-question.md` 8); sorular ayrı, aracın kendi soru
kutusunda gelir ("Sizden istenen"). Sıra değişmez: Uyarı (yalnız aşağıdaki
dört durumda) · ad listesi komutu (yalnız kişiler açılış cevabında yazıldıysa; rapordan sayılmaz) · Baş satır · Sonuç · Biten · Çalışan
(Kule satırı; İlk açılış, yalnız kaydın kurulduğu raporda; Takımlar; MVP) · Sizden istenen · Dikkat (yalnız varsa) ·
Sonra (yalnız soru varsa) · Ayrıntı (yalnız sahip "ayrıntı" deyince). Baş satır, Sonuç, Biten, Kule satırı ve "Sizden istenen"in ilk
satırı birlikte en çok yedi satırdır; tablo, bilgi satırları, takım listesi ve Dikkat bu sayıya girmez. Takımın bir sonraki
adımı ayrı bölüm değildir, tablonun "Sıradaki iş" sütunudur.

## Doldurma kuralları
- **Sayılar elle yazılmaz, tahmin edilmez.** Takım başına sayılar takımın kayda yazdığı bildirimden aynen alınır;
  bildirilmeyen alana "bildirilmedi" yazılır. Takım sayısı ve MVP sayısı kayıttan okunur. Yaklaşık işareti (~) yok.
- **Boş bölüm yazılmaz,** başlığıyla birlikte. Tek istisna: bekleyen iş yoksa "Sizden istenen" yerine tek cümle:
  "Şu an sizden bir şey beklenmiyor." Ad listesi yok ya da boşken bu cümle yazılmaz (aşağıda "Ad listesi" kutusu). Raporun sonuna kapanış açıklaması ya da not yazılmaz: mesaj raporun son satırıyla
  biter; kurulum dökümü, depo ölçümü, öneri ya da "isterseniz…" cümlesi eklenmez.
- **Uyarı:** raporun en üst satırı, durum başına tek cümle; yalnız şu dört durumda:
  (1) kayıt kulenin dışında değişmiş: kulenin yazmadığı dosya ya da girdi, yerinde değişmiş girdi, eksik dosya; kayıtta
  12'den çok açık takım ya da iki takımda aynı modül. Uyarı DEĞİLDİR: takımın kendi hat dosyasındaki girdileri; planlama
  sohbetinin `lanes/plan.md`'deki `plan:` girdileri; istek dosyaları; kişilerin INBOX kayıtları (`inboxes/<kod>.md`,
  `inbox:` girdileri); sahibin öneksiz satırı, kule ona sorup kendi
  `teyit` notunu yazdıktan sonra; başka kule sohbetinin, kendi "yeni kule sohbeti açıldı" girdisinden sonraki satırları.
  "Teyit edildi" diyen bir satır tek başına bir şey kanıtlamaz: yalnız kulenin sorup yazdığı not sayılır;
  (2) bütün takımları durduran bir engel; (3) sır ya da kişi verisi bulgusu;
  (4) yedek kişi sahibin bir kararını değiştirmiş: "Yedek kişi şu kararınızı değiştirdi: …" (sahibe giden son rapordan
  sonraki her değişiklik).
  Bu dört durum yalnız raporun en üst satırını belirler (kritik hata: kule komutu, Rapor adımı).
- **Sizden istenen:** sahibi bekleyen işler, en eski üstte. İlk satır sayıyı söyler ("Sizden istenen: 3 karar, aşağıda").
  Bu bölümde iki tür iş vardır:
  - **Soru** (Soru · Karar · Teyit · takımı belli olmayan İstek): aracın soru kutusunda sorulur, soru başına bir kutu. Bir
    raporda en çok üç soru sorulur (en eskiler); kalanı ilk satırda "N iş daha bekliyor" diye yazılır, cevaplardan sonraki
    raporda sorulur. Kutunun başlığı konunun adıdır, en çok 12 karakter ("AT'ler", "Teyit"). Soru tek cümledir, en çok 25
    sözcük, ve TEK somut örnek taşır (hangi iş, hangi sıra, hangi belge); sayım ve liste soruya girmez, raporun yazısında
    durur (belge teyidi hariç: belgeleri soru sayar). Modül önce adıyla, numarası parantezde yazılır ("çalışan kaydı
    (MOD-0251)"). Neden beklediği ve varsa öneri, kimin önerisi olduğuyla, en çok 20 sözcüklük ikinci cümleye ya da
    seçeneğin açıklamasına girer. Neden ve takımın önerisi yalnız kayıttan alınır, kule uydurmaz; takım yazmadıysa aynen "Takım
    neden ya da öneri yazmadı." yazılır. Seçeneğin yazısı kısadır, en çok altı sözcük; açıklaması seçilince ne olacağını
    ve hangi takımı ya da işi kapsadığını adıyla söyler. Kulenin önerdiği seçenek ilk sıradadır ve "(Önerilen)" taşır
    (Öneri kuralı); başka bir cevap aracın "başka" yoluyla yazılır.
  - **Bilgi satırı** (Onay · Kabul · Teslim · Sohbet · ad listesi isteği): soru değildir, kutusu yoktur; ilk satırın altında düz
    satırdır: tür · neyin beklediği · nerede yapılacağı · ne zamandan beri. Metni aşağıda aynen verilen satırlar
    (Sohbet; gelen kutusu sohbetine gönderen Soru satırları) verildiği gibi yazılır. Onay ve kabulde takımın girdisi ` · kutuda`
    ile bitiyorsa ve sohbet kişinin şimdiki INBOX sohbetininse (`owner-inbox.md` 4, 5; ölçüsü aşağıda) "nerede
    yapılacağı" "kutusu gelen kutusu sohbetinizde"dir; tabloda "Sıradaki iş" hücresi de öyle yazılır. Kule o kutuyu
    çizmez, görmez, cevabını yazmaz.
  - **Takımın kutuyla sorduğu soru** (`owner-inbox.md` 5; yazan kişiye atanmış, kaydında cevapsız `soru` girdisi olan
    takım; onay ve kabul için yukarıdaki bilgi satırı). Kule takım sohbeti açmaz; INBOX'un açtığı takımın kutusu kuleye düşmez.
    Girdi ` · kutuda` ile bitiyorsa ve takımın sohbetini kişinin şimdiki INBOX sohbeti açtıysa (ölçüsü aşağıda,
    "Sohbeti gelen kutusu sohbetinden açılmamış takım") kutu kişinin gelen kutusu sohbetindedir: kule yeniden sormaz,
    kutu çizmez, cevabını kayda yazmaz. Takımın satırı "🟡 sizi bekliyor", "Sıradaki iş" hücresi "kutusu gelen kutusu
    sohbetinizde" olur; iş "Sizden istenen"in sayısına girer ve ilk satırın altında tek bilgi satırıdır: "Soru ·
    <modülün adı> · kutusu gelen kutusu sohbetinizde bekliyor (DTN-EES-INBOX)".
  - **Gelen kutusu sohbetinde yapılacak iş** (takımın açık bir taşınacak metni varsa: ` · gelen kutusu sohbetinde ·
    carry/<dosya>` ile biten `soru` girdisinden sonra ` · carry/<dosya>` ile biten başka girdi yok; `owner-inbox.md` 2,
    5; sohbet kişinin şimdiki gelen kutusu sohbetinin değilse "Sohbeti gelen kutusu sohbetinden açılmamış takım"
    geçer): kule soru kurmaz, kutu çizmez, cevap yazmaz, metni göstermez. Takımın satırı
    "🟡 sizi bekliyor", "Sıradaki iş" hücresi "gelen kutusu sohbetinizde: <girdideki iş>" olur (parantez içi, yani paket ve
    kayıt kimliği yazılmaz); iş sayıya girer ve tek bilgi satırıdır: "Soru · <modülün adı> · <girdideki iş> · gelen
    kutusu sohbetinizde yapılır".
  - **Takım sohbetinde yapılacak iş** (takımın cevapsız `soru` girdisi ` · takım sohbetinde` ile bitiyorsa;
    `owner-inbox.md` 2, 5): kutuya sığmayan iştir (ör. ikinci aracın metni). Kule soru kurmaz, kutu çizmez, cevap
    yazmaz. Takımın satırı "🟡 sizi bekliyor", "Sıradaki iş" hücresi "AT sohbetinde: <girdideki iş>" olur; iş
    sayıya girer ve tek bilgi satırıdır: "Soru · <modülün adı> · <girdideki iş> · AT sohbetinde yapılır
    (<sohbetin adı; araç bağlantı verdiriyorsa bağlantısıyla>)". "Girdideki iş" işin adıdır ("ikinci aracın cevabı");
    paket ve kayıt kimliği rapora taşınmaz.
  - **Sohbeti gelen kutusu sohbetinden açılmamış takım** (`owner-inbox.md` 5): ölçü INBOX'unkidir; kule kişinin INBOX
    kaydını (`inboxes/<kod, küçük harf>.md`) yalnız okur. O dosya yoksa, dosyada modülün böyle bir girdisi yoksa ya da modülün son `sohbetini INBOX açıyor` /
    `sohbetini INBOX yeniden açıyor` girdisi son `yeni INBOX sohbeti açıldı` girdisinden önceyse, kişiyi bekleyen
    takımın (cevapsız `soru`, `onay bekliyor`, kabul bekleyen `bitti`) kutusu gelen kutusu sohbetinde değildir. Kule
    "Yeniden aç" diye sormaz, o takımın sorularını kayıttan sormaz, sohbet açmaz (o soruyu INBOX sorar: `open-team.md`
    11). Takımın satırı "🟡 sizi bekliyor", "Sıradaki iş" hücresi "soruları eski sohbetinde" olur ve iş tek bilgi
    satırıdır: "Soru · <modülün adı> · soruları eski sohbetinde; gelen kutusu sohbetinizde yeniden açtırın
    (DTN-EES-INBOX; o sohbet yoksa bu klasörde yeni sohbet açıp `/ees-inbox` yazın)".
  - **Kutusuz soru** (`owner-inbox.md` 6): girdi ` · kutuda`, ` · gelen kutusu sohbetinde` ya da ` · takım sohbetinde` taşımıyorsa soru yukarıdaki "Soru"
    kurallarıyla sorulur. Girdi sorunun kendisini taşımıyorsa ("paket yazarının 4 sorusu soruldu" gibi) kule soru
    kurmaz: bilgi satırı, "Soru · <modülün adı> · <girdideki söz> · AT sohbetinde cevaplanır".
  Aşağıdaki kurallarda "kutu" sorulan işte soru kutusunu, bilgi satırında o satırı; "buton" seçeneği; "yazı alanı" aracın
  "başka" yolunu; "üst satır" bilgi satırının başını anlatır. Soru kutusunda ve bu bölümün satırlarında kişi adı yazılmaz:
  yazan kişi "siz", başkası koduyla anılır. Seçenekten ya da "başka" yolundan gelen metin sahibin sohbetteki mesajıdır ve
  onun sözü sayılır; kule kayda "sahibin sözüyle" yazar. Seçenek işi adıyla anar (yazısında ya da açıklamasında); gizli
  metin yoktur.
  - **Öneri kuralı:** koordinasyon kararında (sıra, öncelik, kapasite, teyit) kule önerir ve dayandığı ölçümü tek cümleyle
    yazar. Belge teyidinde ("… geçerli dediniz mi?") kule önermez: soru kişinin kendi sözünü sorar, ilk buton
    vurgusuzdur. Eksikli takımı açan seçenekte de kule önermez: seçenek "(Önerilen)" taşımaz, açıklaması neyin eksik
    olduğunu ve kararın kişide olduğunu söyler (kule komutu "Hat açılırken" adım 3). Kişinin adıyla ya da numarasıyla istediği tek takımın seçeneğinde de önermez: istek kişinindir. Takımın iş sorusunda kule önermez, takımın önerisini aktarır ("AT'nin önerisi: …"). Onay ve Kabul işinde öneri
    de buton da yoktur: kutu yalnız neyin kontrol edildiğini ve onayın nerede verileceğini söyler (denemede takımın
    sohbetinde ya da takımın bu sohbete düşen kendi kutusunda; canlı biçim `.ees/standards/github-form.md` G2'de). Kule onay taşımaz (kart T10, T11, T14).
  - Takımı belli olmayan istek de bir kutudur: "Bu istek hangi AT'ye gitsin?"; kulenin önerdiği takım ilk buton.
  - Gelen kutusundaki yeni paket (`.ees/standards/inbox.md` IB11) bir Teslim bilgi satırıdır (soru kutusu yoktur); üst satırı `Teslim · gelen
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
  - Atama (kule komutu "Hat açılırken" adım 2), türü Karar. Açılabilecek bütün takımlar raporda, "Sizden istenen" satırının
    altında, "Açılabilecek AT'ler" başlığıyla, takım başına bir satır yazılır: modül adı ve numarası · iş türü düz sözle ("yarım kalmış modül", "var olan
    modüle ek") · geliştirici (kod; planda kodla yazılı değilse yazılmaz) · geliştiricinin açık işleri ve onay bekleyenleri ·
    eksikler ya da "eksik yok". Eksik iki şey olabilir, düz sözle yazılır: "AT'nin kimlik kartı yok" (envanter satırı) ve
    "AT'yi sınayacak örnek görevler yazılmamış"; bütün satırlarda aynıysa bir kez, listenin altında yazılır. Açık takım
    sayısı "Çalışan" satırındadır, listenin altında yinelenmez. Sınıra takılan takım listeye girmez, altında nedeniyle
    yazılır ("12 açık AT sınırı", "modül başka AT'de"); seçenek onu açmaz. Yer adaydan azsa önce plandaki takımlar planın sırasıyla, sonra öbürleri karar
    numarasıyla girer. Soru "AT'ler" başlıklı tek kutudur; seçenekler: hiçbir satırda eksik yoksa [Hepsi açılsın] [Şimdi
    değil]; eksikli satır varsa [Yalnız eksiksizler açılsın] [Eksikleriyle birlikte hepsi açılsın] [Şimdi değil] (eksiksiz
    satır hiç yoksa ilk seçenek gösterilmez). Kişi bu kutuya yol açan isteğinde TEK bir takımı adıyla ya da numarasıyla
    istediyse (araya araştırma ya da başka bir soru girmiş olsa da), o takım listedeyse ve listede başka takım da varsa
    ilk seçenek odur: [Yalnız MOD-nnnn] (eksikliyse [Yalnız MOD-nnnn, eksikleriyle]). İki etikette de yalnız numara yazılır (kayda geçen söz
    takımı göstersin diye); açıklaması takımı adıyla söyler,
    öbür takımların açılmadığını ve listede beklediğini yazar. Seçenek öneri taşımaz (Öneri kuralı); bu seçenek varken
    plan alt kümesi seçeneği gösterilmez. Sınıra takıldığı için listeye girmeyen takımın seçeneği olmaz; kişi birden çok
    takım istediyse de bu seçenek gösterilmez (ayırmak isterse "başka" yoluyla yazar). Plan ilk teslim için bir alt küme gösteriyorsa o alt küme ilk seçenektir:
    yazısı kısadır ("İlk iki AT"; eksikliyse "İlk iki AT, eksikleriyle"), açıklaması takımları adıyla sayar ve
    planın ilk teslimi olduğunu söyler. Bu seçenek eksikli takım açmıyorsa "(Önerilen)" taşır, açıyorsa taşımaz (Öneri
    kuralı); eksikli takımı açan her seçeneğin açıklaması neyin eksik olduğunu ve kararın kayda yazılacağını söyler.
    Geliştirici planda kodla yazılı değilse ayrı bir "Kimde" sorusu sorulur, önerisiz: [Hepsi bende] [Başka birine
    vereceğim] (ikincide kule takım başına kimde olacağını sorar). "Başka" yoluyla biri dışarıda bırakılır ya da geliştirici
    değiştirilir. Kişi listede olmayan bir takımı yazıyla isterse kule önce o takımın satırını (açık işler, eksikler)
    gösterir; eksikliyse "eksikleriyle açılsın" sözü ancak o satır gösterildikten sonra geçer. Planın aynı modüle düşen
    sıraları sorusu (kule komutu "Kimlik geçişi") ayrı rapor beklemez: aynı raporda, "AT'ler" sorusundan önce,
    "Sıralar" başlıklı ayrı sorudur (üç soru sınırı yine geçer: dördüncü soru sonraki rapora kalır). Hangi modülün kaç sırada geçtiği ve sıraların işi "Açılabilecek AT'ler" listesinde
    o takımın satırına yazılır ("planda 4 sırada: işe giriş, atama değişikliği, toplu yükleme, ayrılış"); soru tek modülü
    örnek verir ("Çalışan kaydı (MOD-0251) planda 4 sırada geçiyor: hepsini o modülün tek AT'si mi yapsın?").
    Seçenekler: [Evet, tek AT (Önerilen)], açıklaması: her modülün sıralarını o modülün tek AT'si planın sırasıyla
    yapar, çünkü bir modül bir AT'dir; [Plan sahibine sorulsun], açıklaması: o modüllerin AT'si cevap gelene dek
    açılmaz. Kişi soruların hepsini tek seferde cevaplar, ama sıra sorusunun cevabı açık verilir: "AT'ler"
    seçeneği onu cevaplamaz, cevabı bekleyen sıraların takımı o söz gelmeden açılmaz. Raporda "hat" ya da "takım" değil "AT", "kule" değil "CT" denir.
  - Sohbet (`.ees/templates/open-team.md`): kule takım sohbeti açmaz ve açmayı sormaz; kişinin gelen kutusu sohbeti
    (INBOX, `/ees-inbox`) açar. Yazan kişiye atanmış, sohbeti başlamamış takım varsa (kaydında takımın kendi girdisi
    yok; kişinin INBOX kaydında o modülün açma girdisi de yok) yalnız önce yapılması gereken (o şablonun 2. maddesi) için tek bilgi satırı yazılır: "Sohbet · <modülün adı> ·
    AT sohbeti başlamadı; gelen kutusu sohbetinizde 'sıradakini aç' yazın (DTN-EES-INBOX; o sohbet yoksa bu klasörde
    yeni sohbet açıp `/ees-inbox` yazın)". Öbür başlamamış takımlar yalnız tabloda görünür. Bu satır "Soru" satırlarından sonra yazılır (önce kişiyi bekleyen
    takım). Atama cevabından sonraki
    mesaj da bu satırla biter (kule sohbeti kendisi açmaz). O cevap yazan kişiye atanmış bir takımı kayda açtıysa satır o
    takım içindir ve onu numarasıyla açtırır: "Sohbet · <modülün adı> · AT kayda açıldı; gelen kutusu sohbetinizde
    '<MOD-nnnn> AT'sini aç' yazın (DTN-EES-INBOX; o sohbet yoksa bu klasörde yeni sohbet açıp `/ees-inbox` yazın)";
    'sıradakini aç' planın sırasındaki başka bir takımı açabilir. Böyle birden çok takım açıldıysa satır, onlardan önce
    yapılması gereken içindir. Cevap yazan kişiye atanmış takım açmadıysa ("Şimdi değil"; takım başkasına atandı) satır
    yukarıdaki genel kurala göre yazılır.
  - Kutunun çizimi: aracın kendi soru kutusu (Claude Code'da `AskUserQuestion`), rapordan hemen sonra, aynı turda,
    raporun bütün soruları TEK çağrıda (araç bir çağrıda en çok dört soru alır); seçenek
    seçilince cevap sahibin mesajı olarak gider. Önce yazı, sonra kutu (`owner-question.md` 8 e): raporun yazısı (baş
    satırdan "Sonra"ya) mesaja yazılmadan kutu çağrılmaz; kutu raporun yerini tutmaz. "Son rapor saati" girdisi (kule
    komutu "Rapor") yalnız raporun yazısı o turda yazıldıysa yazılır; yalnız kutu açıldıysa rapor gitmiş sayılmaz. Gömülü pencere (`show_widget`) soru için kullanılmaz: düğmesi cevabı
    göndermez, yalnız mesaj kutusuna yazar. Kutu çizgi resmiyle metin olarak da yazılmaz.
  - Araç kutu ve buton sunmuyorsa: aynı içerik düz metin, işler arasında çizgi; her seçeneğin cevap metni butonun
    yazısıyla birebir aynıdır ve kendini açıklar (ör. "Masraf formu (KURGU-02): öne alınsın"); `owner-question.md`
    madde 4'ün kısa sözcüğü yerine budur.
- **Baş satır:** raporun ilk satırı (Uyarı ve ad listesi komutu varsa onların altında), kalın, tek satır: "**CT raporu ·
  SS:DD · sizden N karar**". Saat kaydın okunduğu saattir. N, "Sizden istenen"in ilk satırındaki sayıdır (bu raporda
  sorulan sorular). Soru yok ama bilgi satırı varsa "sizden N iş" (bilgi satırlarının sayısı); ikisi de yoksa "sizden
  istenen yok" yazılır.
- **Sonuç:** baş satırın altındaki ilk cümle; raporun neyin üstüne geldiğini ve kulenin ne yaptığını söyler ("Teyidiniz kayda geçti; iki
  belgeyi okudum."). Açılış raporunda: "CT açıldı; kaydı okudum."
- **Sonra:** yalnız soru varsa, raporun son satırı; cevaplardan sonra kulenin ne yapacağı, tek cümle ("Sonra: atamaları
  kayda yazarım; AT sohbetlerini gelen kutusu sohbetinizde siz açtırırsınız.").
- **Çalışan (Kule satırı):** tek satır: "Çalışan: N AT açık (en çok 12) · kayıt SS:DD'de okundu"; N kapanmamış her takımdır (tanımı kule komutunda), durdurulmuş dahil.
- **İlk açılış:** yalnız kaydın kurulduğu raporda, "Kule" satırının hemen altında tek satır: "İlk açılış: kayıt kuruldu ·
  sessizlik süresi N saat". Ne kurulduğunun dökümü ve klasör ya da dosya yolu yazılmaz; yalnız sahip "ayrıntı" deyince
  Ayrıntı'da görünür. Sonraki raporlarda bu satır yoktur.
- **Takımlar tablosu:** sütunlar tam olarak AT | Durum | Sıradaki iş | Son haber. Açık takımların geliştiricisi birden
  çoksa "AT"den sonra "Kimde" sütunu eklenir; tek geliştirici varsa eklenmez.
  - AT: modülün adı, numarası parantezde ("Kurullar ve komiteler (MOD-0359)"). Kayıttaki ad parantezli bir ek
    taşıyorsa ek yazılmaz, raporun her yerinde ("Workflow Designer (Approvals/SLAs/Escalations)" → "Workflow Designer
    (MOD-0023)"). Kayıtta birden çok MVP varsa hücrenin sonuna takımın MVP'si eklenir ("… · MVP-2").
  - Kimde: "Ad (G-02)"; ad özel yerdeki kod–kişi listesinden okunur; liste yoksa ya da kod listede yoksa yalnız kod.
  - İlerleme ayrı sütun değildir: takım bildirdiyse Durum sözünün ardından yazılır ("🟢 çalışıyor · 5/8 parça");
    bildirmediyse yazılmaz.
  - Sıradaki iş: takımın bir sonraki adımı, en çok sekiz sözcük ("cevaptan sonra modül planının taslağı"); takım kişiyi
    bekliyorsa kişinin yapacağı iş ("sorularını cevaplamanız", "kabulünüz").
  - Durum (birden çoğu uyarsa bu sıradaki ilki yazılır, kule komutu adım 7): ⏸ durdurma istendi (teyit yok; teyit =
    durduranın "durduruldu" girdisi ya da sahibin aktarımıyla kulenin notu) ya da ⏸ durduruldu · ✅ bitti, kabule hazır
    (kabulü adı belli kişi verir) · 🟡 sizi bekliyor (takım sizin cevabınızı bekliyor) · 🟡 onay bekliyor · 🟡 bekliyor
    (sizi değil başka bir şeyi bekliyor) · 🟡 cevap verildi, AT okumadı (cevap takımın kaydında, takım o zamandan beri
    yazmadı) · 🟢 çalışıyor. Kayıttaki süre aşılınca durdurma ve bekleme durumları (durdurma istendi; durduruldu;
    bitti, kabule hazır; sizi bekliyor; onay bekliyor; bekliyor) sözünü korur, 🔴 ve "(N saattir)" alır (ör. "🔴 bekliyor
    (5 saattir)"; durduruldu 🔴 almaz, çünkü durması beklenir); öteki her durum, "cevap verildi, AT okumadı" dahil, 🔴 haber alınamadı olur.
  - Son haber: takımın son girdisinin saati.
  - Takımın kaydında kendi girdisi hiç yoksa bu sıraya bakılmaz: Durum "⚪ sohbeti başlamadı", Son haber "—" yazılır,
    Sıradaki iş brifteki ilk iştir; süre aşımı işlemez. Kişinin INBOX kaydında o modülün açma girdisi varsa Durum
    "⚪ sohbeti açıldı, ilk haberi bekleniyor" yazılır (Son haber o girdinin saati).
- **MVP:** yalnız MVP varsa, MVP başına bir satır, kayıttaki son `MVP` girdisinin (bölünmüşse aynı sürümün bütün parçalarının) plan adı ve sürümüyle ("MVP-1 · plan
  sürüm 2: 3 modülden 0'ı bitti").
- **Biten:** kayıttaki son rapor saatinden beri bitenler, saatiyle; kulenin bu turda bitirdiği iş de (ör. "plan okundu: 3 modül, numaraları ana planla tutuyor"); yoksa satır yazılmaz.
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

**CT raporu · <SS:DD> · sizden <N> karar**                     (bekleyen iş yoksa: "sizden istenen yok")
<Sonuç: tek cümle>
Biten: <iş> (<saat>)
Çalışan: <N> AT açık (en çok 12) · kayıt <SS:DD>'de okundu
İlk açılış: kayıt kuruldu · sessizlik süresi <N> saat             (yalnız kaydın kurulduğu raporda)

| AT | Durum | Sıradaki iş | Son haber |                     (geliştirici birden çoksa: AT | Kimde | Durum | …)
|---|---|---|---|

MVP-… · plan sürüm <s>: <N> modülden <n>'i bitti
Sizden istenen: <n> karar, aşağıda · <N> iş daha bekliyor       (yoksa: "Şu an sizden bir şey beklenmiyor.")
- <tür> · <neyin beklediği> · <nerede yapılacağı> · <ne zamandan beri>      (bilgi satırı)
Dikkat: <yalnız varsa>
Sonra: <cevaplardan sonra kulenin yapacağı>                     (yalnız soru varsa)

Soru kutusu (aracın kendi kutusu; yukarıdaki yazı mesaja yazıldıktan sonra, aynı turda; en çok üç soru):
  <başlık, en çok 12 karakter>
  <soru: tek cümle, en çok 25 sözcük, tek somut örnek; modül adı (numara)>
  ( ) <kulenin önerdiği seçenek, en çok altı sözcük> (Önerilen) — <seçilince ne olur, hangi AT ya da iş>
  ( ) <öteki seçenek> — <seçilince ne olur>
  ( ) başka bir cevap (aracın kendi yolu)
```

## Örnek (uydurma değerler; kişi adları uydurmadır)

```
⚠ Yedek kişi (G-06) şu kararınızı değiştirdi: Duyurular önce bildirim ekranını yapacak (sizin kararınız: raporlama ekranı; dün 16:40).

**CT raporu · 14:20 · sizden 3 karar**
Kaydı okudum; son rapordan beri bir parça bitti.
Biten: Toplantı salonu: son parça bitti (12:30).
Çalışan: 5 AT açık (en çok 12) · kayıt 14:20'de okundu

| AT | Kimde | Durum | Sıradaki iş | Son haber |
|---|---|---|---|---|
| Kurullar ve komiteler (MOD-0359) | Lale (G-01) | 🟡 sizi bekliyor · 1/4 parça | tutanak sorusuna cevabınız | 12:20 |
| İzin talepleri (KURGU-01) | Lale (G-01) | 🟡 onay bekliyor · 5/8 parça | onayınız, AT sohbetinde | 11:20 |
| Toplantı salonu (KURGU-05) | Ilgaz (G-04) | ✅ bitti, kabule hazır · 4/4 parça | kabulünüz | 12:30 |
| Masraf formu (KURGU-02) | Tuna (G-03) | 🔴 haber alınamadı | geliştiriciye durum sorulur | dün 22:10 |
| Duyurular (KURGU-04) | Tuna (G-03) | 🔴 bekliyor (5 saattir) · 6/8 parça | deneme ortamı açılınca bildirim ekranı | 09:05 |

MVP-Örnek (MVP: birlikte teslim edilen modül grubu) · plan sürüm 1: 3 modülden 0'ı bitti
Sizden istenen: 3 karar, aşağıda
- Onay · İzin talepleri (KURGU-01) modül planının taslağı; yazarın gerekçesini görmeyen bağımsız bir denetçi baktı, sorun bulmadı · onay takımın sohbetinde, sizin kendi cümlenizle verilir · 3 saattir
- Teslim · gelen kutusu · ornek-teslim_v1.0_2026-12-01 · 4 dosya · giriş sohbetinde işlenir: `/ees-plan` açıp "gelen kutusuna bak" deyin
Dikkat: `lane/kurgu-06-anket` dalının (bir işin ayrı çalışma kolu) ataması yok; son kayıtlı değişikliği Tuna (G-03), bugün 08:50 — kendisine sorulmalı.
Sonra: cevaplarınızı kayda yazar, ilgili takımlara iletirim.

Soru kutusu:
  Ziyaretçi
  Ziyaretçi kaydı (KURGU-03) takımı şimdi açılsın mı? Geliştiricisinin (G-03) kayıtta 2 açık takımı ve 1 bekleyen onayı var.
  ( ) Duyurular bitince açılsın (Önerilen) — geliştiricinin yükü azalınca açılır
  ( ) Şimdi açılsın — geliştiricinin üçüncü açık takımı olur

  Tutanak
  Kurullar ve komiteler (MOD-0359): toplantı tutanağı zorunlu olsun mu? Takımın yazdığı neden: tutanak kuralı belli olmadan ekran bitmiyor.
  ( ) Evet, zorunlu — takımın önerisi (denetim izi için)
  ( ) Hayır, isteğe bağlı — ekran tutanaksız kapanabilir

  Hangi takım
  Masraf formuna dosya ekleme isteniyor (G-04'ten, 40 dakikadır). Bu istek hangi takıma gitsin?
  ( ) Masraf formu (Önerilen) — modül onun
  ( ) Duyurular — istek o takımın kaydına yazılır
```
