# EES metinleri nasıl değişir

> Kapsam: kartlar, ajanlar, komutlar, şablonlar, standartlar, dağıtım listesi (`.ees/adapters.json`) ve EES araçları.
> Her kural: **kural** — *neden*.

- **EC1.** Değişikliği düzenin sahibi onaylar (`.ees/cards/ct.md` T9); ajan kendi kartını ya da tanımını değiştirmez
  (çekirdek Ç7), önerisini `istek` yazar. — *Kendi kuralını yazan denetlenemez.*
- **EC2.** Yeni bir hata sınıfı denetçinin listesine yalnız bu yoldan girer. — *Liste sessizce büyürse döngü olur.*
- **EC3.** Birleştirmeden önce yazarın gerekçesini görmemiş bir alt ajan değişikliği denetler. — *Gerekçeyi okuyan onaylamaya
  eğilir.*
- **EC4.** İkinci araca giden metin korunan özellik ve tur bütçesiyle başlar (düşük riskli araçta 2 tur; yüksek riskte ikinci araç uygun diyene dek); her ikinci araç
  turundan önce ipucusuz alt ajan; bütçe dolunca yeni tur ya da kapatma düzenin sahibinin sözüyle. — *Turlar
  sınırsız uzadı.*
- **EC5.** Kural kısaltılır ya da taşınırsa her kuralın yeni yerini gösteren numaralı tablo yazılır (değişikliğin karar kaydında durur); kaybolan kural
  engeldir. — *Kısaltmada kural düşebilir.*
- **EC6.** Koruma (test, kontrol) yalnız bozma kanıtıyla sayılır (`AGENTS.md` Çekirdek 10). — *Yeşil kalan koruma
  korumaz.*
- **EC7.** Yeni ya da değişen her kontrolün hata metni nasıl düzeltileceğini de söyler. — *Yalnız "hata" diyen kontrol
  yeniden iş doğurur.*
- **EC8.** Sınırlar `.ees/adapters.json`'dadır; bir sınırı büyütmek düzenin sahibinin kararıdır. — *Sınır sessizce
  gevşemesin.*
- **EC9.** Her değişiklikten sonra `python3 scripts/ees/sync_adapters.py`, ardından `--check` ve testler koşulur. —
  *Kopya kaynaktan ayrışmasın.*
- **EC10.** Yeni bir kırmızı çizgi yazılırken önce sorulur: bunu bir araç (fren, izin kuralı, test) zorlayabilir mi?
  Zorlanıyorsa kart onu tek satırla anar; zorlanmıyorsa kart "yalnız cümle" olduğunu söyler. — *Kart bağlamdır, zorlama
  değildir.*
