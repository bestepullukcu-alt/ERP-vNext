# Modül paketi — kurallar (`short-v1`)

> Sahibin 25 Kasım 2026 kararları; yalnız `pack_standard: short-v1` künyeli pakete uygulanır (eski paketler
> `.antigravity/rules/module-pack-standard.md` ile). Şablonlar `.ees/templates/`'te. Örnek Legal Entity (MOD-0220);
> adım anahtarları (L-2…) uydurmadır. Her kural: **kural** — *neden*.
> **Sıra:** yaz → ön uygunluk → düzelt → bizim onay → karşı tarafa istek → kod (teknik dilimler bizim onaydan sonra).
> **Sözcükler:** ikinci araç = başka yapay zekâ aracıyla inceleme · ikinci yetkili = onaylayıcı listesinde, paketi yazdırmamış
> başka kişi · kayıt kimliği = commit · özet değeri = SHA-256 · teknik paket = bütün satırları `teknik`.

## 1. Paket nedir, kim yazar
- **MP1. Paket sözleşmedir:** neyin yapılacağını, sınırını ve neyle kabul edileceğini söyler; nasılını standartlar, altın referans ve mimari testler söyler. — *Tekrar ayrışır.*
- **MP2. Paketi takımın başlattığı paket yazarı ajanı kod yazmadan yazar,** süreç "geçerli" olduktan sonra (süreçten muaf işte — teknik iş, ek paket — beklemeden); onaydan önce üretim kodu yok. — *Kod yalnız onaylı paketle (`AGENTS.md` Çekirdek 7).*
- **MP3. İki dosya:** `<ID>-<kısa-ad>.md` sözleşme; `kararlar/<ID>-<kısa-ad>.karar.md` geçmiş, inceleme cevapları, sapmalar. Onay yalnız sözleşmeye bağlıdır; işçi karar dosyasını okumaz. — *MOD-0220'de geçmiş %74'tü.*
- **MP4. Türetilebilen yazılmaz:** katman, dosya düzeni, korunan yollar, anahtar biçimi, ürün değişmezleri, sekiz varsayılan test (kiracı 404, izinsiz 403, `[HasPermission]`, soft delete, denetim olayı, 7/2 dil, ağ geçidi, ekran doğrulayıcıları). Yalnız istisnası yazılır. — *Bilgi başka yerde.*
- **MP5. Boyut hedefi yalnız uyarıdır:** ortak kısım (künye + bölüm 1, 2, 3, 7) ≤ 8 KB; dilim başına ≤ 6 KB; işçinin okuduğu ≤ 14 KB; 8'den çok dilimde ek pakete bölmek önerilir. Aşan böler ya da nedenini karar dosyasına yazar. — *Az belge ölçülür, kimse durmaz.*
- **MP6. Küçük düzeltmede paket yok:** takım kaydına beş satır (belirti, teşhis, kapsam, yeniden üretme kanıtı, sonuç); kapsam aşılırsa pakete döner; sınır `lane.md` L27. — *Paket token'ın yarısıydı.*

## 2. Biçim
- **MP7. Yedi sabit bölüm, bu başlık ve sırayla:** `## 1. Ne ve neden` · `## 2. Kapsam` · `## 3. Bağlar` · `## 4. Sözleşme` · `## 5. Acceptance Criteria` · `## 6. Teslim dilimleri` · `## 7. Açık kararlar`. Son koşul, yasak iş, insandan gerekenler için başlık yok (yasak iş "Kapsam dışı"nda, gerekenler brifte). — *Okuyucular bunları okuyor.*
- **MP8. Koşullu bölüm yalnız işin türü gerektirince açılır** (künyede `conditional:`, bölüm 7'den sonra `## K-<ad>. <Ad>`). — *Eksik alan kuralı.*
- **MP9. Künye:** bugünkü alanlar aynen, dört alan eklenir: `pack_standard: short-v1` · `plan_row: <mvp>/plan · sürüm N · MUST|SHOULD|COULD` · `business_process: <mvp>/process-<ad> · sürüm N · adım X-a–X-b` · `conditional: [...]`. Yol `execution/portfolio/inputs/` altındandır. Değer uydurulmaz: `plan satırı yok — <neden>`, `yok — teknik — <gerekçe>`, `yok — ek paket — <üst paket kimliği>`. Bizim onaydan sonra takım `status: ready-for-dev` yazar. — *Sürüm metni sabitler.*
- **MP10. İşlem tablosu:** bölüm 4'ün izin tablosu "İşlemler" olur (`Adım · İşlem (iş diliyle) · Kim (rol) · Uç nokta · İzin anahtarı · Dilim`); ayrı tablo yok. Adımı olmayan satır `teknik` yazar; teknik pakette hepsi `teknik`tir. — *Rol olmadan listenin 2. maddesi sınanamaz.*
- **MP11. Her işlemin izin anahtarı yazılır;** ajanlar yalnız yazılı anahtarlardan seçer, yeni anahtar doğmaz, ajan adına çalıştığı kişinin yetkisini aşamaz. — *MOD-0220'de paket ile kod ayrıştı.*
- **MP12. Kabul ölçütü tek sınanabilir cümledir** ("… olduğunda sistem … yapar"), okunan biçimde: `- [ ] AC-<n> (zorunlu|isteğe bağlı) — <cümle> · adım: <anahtar, aralık ya da liste | teknik> · dilim: DL-<n> · test: <tür>`; `test` en sonda (türler şablonda). Bölümde başka madde yok; kimlik tekil, kalıcı; beklenen her hata (409, 503 …) ölçüttür; ölçüt tek dilimde. — *Okuyucular bu satırı okuyor.*
- **MP13. Dilim tablosu** eski onay aracının okuduğu biçimdedir (sütunlar şablonda); hücre boş, `—` ya da tek başına `yok` olmaz; "kapsadığı bölümler" paketin başlık adlarıdır. "Neden çok ajan" varsayılan `tek işçi`; değilse tek cümle neden. — *Çok ajan ~15 kat token.*
- **MP14. Tek belirsizlik işareti `[AÇIK SORU: …]`;** tahminle doldurulmaz; her işaret bölüm 7'de bir dilime bağlı satırdır, satırsız işaret onaya gitmez. Yazar yazmadan önce sahibe tek mesajda en çok beş soru gönderir, seçenekli ve önerili. — *Üç işaret karışıyordu.*
- **MP15. Kural dosya ve bölüm adıyla anılır** (ör. `core.md` Ç28), satır numarasıyla değil. — *Numara kayar.*
- **MP16. Kullanılan ortak ön yüz parçası Bağlar'da adıyla yazılır** (ör. `_ListShell`); kuralı `lane.md` L35. — *Tekrar yazılmasın.*

## 3. Süreçle birebir
- **MP17. Birebir uyum:** süreçteki her adım pakette geçer; her işlem, izin ve ölçüt bir adım anahtarı ya da `teknik` taşır. Süreç sonucunu etkileyen alan kuralı ve ek bölüm satırı ayrıca adım taşıyan bir ölçüt olarak yazılır. Bu bakış araç gelene dek elle. Teknik paket karşı tarafa gitmez. — *Karşı taraf bu ölçüyle onaylar.*
- **MP18. Paket her adımı bölüm 1'de kendi sözüyle tek cümlede anlatır;** süreç metnini kopyalamaz. — *Kopya iki sürüm doğurur.*
- **MP19. Kapsanmayan adım uydurulmaz:** Bağlar'ın "Girmeyen" sütununda gittiği modül ya da ek paket yazılır; sahibi yoksa süreç sahibine soru olur. — *Boşluk görünür kalır.*
- **MP20. Adım anahtarı değişmez;** değişirse paket künyedeki süreç sürümüyle anar, kule eşleşmeyi tek soruyla getirir. — *Onay adım taşıyan satırlara bağlı.*
- **MP21. Paket sürecin dört asgari şeyine atıf yapar:** adım anahtarı, senaryo, kaydın sahibi modül (Bağlar'ın süreç satırı), sürüm ve sınıf; sürüm yalnız künyede yazılır, Bağlar satırı yinelemez. Teknik modül ve süreçten muaf ek paket muaftır; modülü ajanlara açan ek paket muaf değildir, süreci anar. — *İşlem tablosu adım ister.*
- **MP22. Yazma düzeyi ve onay durağı süreçte kalır;** paket her durak için sunucunun onu zorladığını söyleyen bir ölçüt yazar. — *Zorlama kodda.*
- **MP23. Süreçteki her açık senaryo bir ölçüttür** (adımları teslim edilen ilk dilimde, `test: uçtan uca`); bağımsız değerlendiricinin gizli test kümesi pakete girmez. — *Görünen sınav olmaz.*
- **MP24. Nöbetçi ajana ayrı bölüm yok;** tetikleyici, günlük sınır, taslağın kime düştüğü süreçtedir. — *Süreç kuralı.*
- **MP25. Veri erişimi süreçteki sahiplik kısmına uyar;** çıkarımla hak yazılmaz. — *Tek yer.*
- **MP26. Paket ile süreç çelişirse** işçi onaylı paketi izler; kimse sessizce düzeltmez; fark sahibe, onun notuyla süreç mühendisliğine gider. — *Sessiz düzeltme sözleşmeyi bozar.*

## 4. Yazım ve değişiklik
- **MP27. İşçi paketi değiştiremez,** kendisini yargılayan ölçütü gevşetemez; değişiklik yeni paket sürümüdür (MP35). — *Üreten denetlemez (Ç7).*
- **MP28. Yazar önce sık çıkan bulgular listesini okur** (`module-pack-findings.md`). — *Bulgular tekrardı.*

## 5. Ön uygunluk ve onay
- **MP29. Her pakette ön uygunluk:** paket bizden çıkmadan önce onu yazmamış, ipucu almamış bir alt ajan sabit listeye göre denetler; paket metnine, süreç belgesine ve ek bölüm koşullarına bakar, koda değil; karar dosyasını okumaz. — *Bir paket 16 tur sürdü.*
- **MP30. Sabit liste sekiz maddedir:** 1 her süreç adımı pakette geçiyor mu, her işlem ve ölçüt bir adıma ya da `teknik`e bağlı mı; 2 her işlemin izin anahtarı yazılı mı, süreçteki role ve yazma düzeyine uyuyor mu; 3 her onay durağının (onay verilmezse ne olacağı dahil), her açık senaryonun, süreçte yazılı her istisnanın ve süreç sonucunu etkileyen her alan ya da ek bölüm kuralının kabul ölçütü var mı; 4 açık soru kaldı mı, kalan her sorunun sahibi ve beklettiği dilim yazılı mı; 5 kapsam dışı yazılı mı, başka modüle dokunuyor mu; 6 kiracı, yetki, dil kuralına istisna var mı; 7 modül kimliği doğrulandı mı, kişi adı ya da sır var mı; 8 ek bölüm listesi içerikle uyuşuyor mu. İlk dördü karşı tarafa da sorulur, cevabıyla kesinleşir. — *Süzülmeyen bulgu döngüdür.*
- **MP31. Engel ne zaman:** 1 pakette olmayan süreç adımı ya da adımı ve `teknik`i olmayan işlem ya da ölçüt; 2 eksik anahtar ya da rol, süreçteki role ya da yazma düzeyine uymayan anahtar; 3 ölçütü olmayan durak, senaryo, istisna ya da süreç sonucunu etkileyen kural; 4 sahibi ya da dilimi yazılmamış açık soru; 5 "Kapsam dışı" satırı yok ya da sahip onayı bağlantısı olmayan "Başka modül" satırı; 6 dayanağı pakette yazılı olmayan istisna; 7 denetçinin koştuğu kimlik aracı geçmiyor ya da ad ve sır taraması sıfır değil; 8 işin türü gerektirdiği hâlde açılmamış ek bölüm. Gerisi "not": durdurmaz, onay mesajında gösterilir, karar dosyasına yazılır. — *Tur kısalır.*
- **MP32. Bir denetim, bir düzeltme.** İkinci bakış yalnız yazılmış engellerin kapandığına bakar; engel kalırsa karar kişinin; üçüncü tur yalnız insan sözüyle. — *Eski paketler ortalama 9 tur.*
- **MP33. Riskli paket** kule kartı `ct.md` T30'daki yüksek risktir; paketten şöyle anlaşılır: `conditional` listesinde `para`, `veri-degisikligi`, `sozlesme-degisikligi`, `rota` ya da `hassas-veri` var; ya da Bağlar'da başka modüle yazan ya da ekleyen satır var; ya da kiracı ya da yetki kuralına istisna yazılmış; ya da brifteki risk etiketi yüksek (T29). İkinci araç yalnız onda, onay mesajından önce kendiliğinden çalışır. Onay mesajında üç seçenek: Onayla · İkinci araca baktır · Geri gönder (biçimi `lane.md` L15). — *Tek risk sözlüğü.*
- **MP34. Bizde onaylayan** takımı yürüten geliştiricidir; riskli pakette ikinci yetkili de onaylar; denemede onaylayan sahiptir. Ajan onaylamaz; onay biçimi `lane.md` L16, canlıda `github-form.md`. — *Tek onaylayıcı darboğazdı.*
- **MP35. Onay özet değerine bağlıdır; araç iki değer hesaplar, kesin okuyamadığı pakette değer vermez.**
  - *Onaya bağlı kısım* (bizim onayımız): sözleşmenin tamamı; hariç: bölüm 1, bölüm 7 ve künyenin yönetim alanları (`status`, `branch`, `started`, `target`). Süreç kısmı da içindedir.
  - *Süreç kısmı* (süreç mühendisliğinin onayı): künyedeki `business_process` satırı; "Adım" hücresi `teknik` olmayan İşlemler satırları; `adım:` eki `teknik` olmayan ölçütler; Bağlar'ın süreç satırı (kapsanmayan adım orada). `teknik` satırlar süreç kısmında değildir.
  - SHA-256; sayılmayan: satır başı ve sonu boşlukları, art arda boşluk ve sekme (tek boşluk), boş satır, hücre kenar boşlukları, tablo çizgisi satırı; başka her karakter (büyük-küçük harf, noktalama) ve satır sırası sayılır.
  - Değer aynıysa kimseye sorulmaz; değiştiyse onaylayana değişen satırlar, süreç kısmında değişen adımın bütün satırları ve ölçütleriyle gider; süreç sürümü değişirse süreç kısmının tamamı gider. Adım taşıyan satırdaki yazım değişikliği de gider; "küçük" ya da "anlam değişmedi" kararını ajan vermez. Hariç kısımdaki değişiklik kimseye sorulmaz.
  - Süreç kısmına bağ karşı tarafın kabulünü bekler; kabule dek her yeni sürüm onlara gider. — *Bir harf için yeniden onay kayıptı.*
- **MP36. Bizim onaydan sonra, süreç mühendisliğinin onayı beklenirken** yalnız adım taşımayan ve doğrudan ya da dolaylı hiçbir bekleyen dilime bağlı olmayan teknik dilimler başlar. — *Takım boş beklemez.*

## 6. Karşı tarafa gidiş
- **MP37. Paket, bizim onaydan sonra süreç mühendisliğine GitHub bağlantısı ve prompt ile gider:** dal yüklenir (Ç23); birleştirme ya da PR onayı beklenmez. Prompt `pack-review-request.md` biçimindedir; uyum dökümü paketin o kayıt kimliğindeki hâlinden araçla üretilir, isteğin içine kendi özet değeriyle yazılır. Takım sohbeti hazırlar; sahip gönderir, cevabı geri yapıştırır; "Süreç ve plan" sohbetine yeni izin, sabit teslim günü yok. — *Döküm paketle ayrışmasın.*
- **MP38. Karşı taraf bu yolu kabul edene dek izinli tek yol** `.ees/skills/plan/SKILL.md` "Notlar ve teslim"deki teslim listesi ve zip'tir; takım sohbeti aynı komutu koşar. Paket teslim klasörüne kayıt kimliğinin ilk yedi karakterini taşıyan adla kopyalanır (verilmiş dosya yerinde değişmez); istekte "Depo ve dal" ile "Kayıt kimliği" satırlarının yerine zip içindeki dosya adı ve teslim listesinin adı yazılır. — *Karşı tarafın kuralı.*

## 7. Eski paketler ve kimlik
- **MP39. Eski paketler taşınmaz,** geriye dönük süreç ve plan bağı yazılmaz. Dokunulan eski paket (yeni dilim, yeni kapsam ya da modülün ajanlara açılması) büyütülmez, çevrilmez: yanına kısa ek paket açılır; ajanlara açılıyorsa işlem tablosu ek pakettedir ve ek paket süreci anar (MP21). — *Çevirme kodsuz belge işidir.*
- **MP40. Modül kimliği uydurulmaz:** paket açılmadan önce `python3 .antigravity/scripts/verify_module_id.py . --check-id <ID> --name "<ad>"` koşar, sıfır dışı çıkış durdurur. Ek paketin numarası klasöre bakılarak seçilir, sonra doğrulanır (`--check-id <ID>-FU<nn> --parent <ID> --name "<ad>"`); araç numara vermez. — *Uydurma kimlik çakıştı.*

## 8. Başka yerde
- `scripts/pack_contract_check.py` yalnız uyarır. Ajan: `agents/`; eski düzen: `old-system-map.md`; Ç3, Ç23: `core.md`. Sonraya: eski süreç sürümünü anan paket listesi; iz kaydında "kimin adına" ve adım alanı; ölçütü test adına bağlamak, ayrı kabul dosyası.
