# MOD-0251 sürüm 7 eki, ikinci hâl — bağımsız inceleme

hedef: execution/domains/human-capital-management/work-packs/hcm-employee/PACK-REV7-ADDENDUM-DRAFT.md @ fe049db7587ce2a075387d78b6a329034d1e955310f2aab4e9c95def72e4c541
dayandığı paket: execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md @ c6cfa1f89a778a40b0c4976413a3b6b95604e83fc6f8f0770e54b3777c8bbc8d
bakılan taslak: docs/roadmap/plans/four-modules-prereq-drafts/o4-people-directory.md @ a7dc12ff35d2c6496fbcaf76bf0a3eb20a5c43dd9239f9130b51aad23e33ac66
yazar: CT · mg-ct-02 (oturum kimliği verilemiyor)
inceleyen: bağımsız alt ajan · claude-opus-5-6 (oturum kimliği verilemiyor)
tarih: 2026-12-25

# Sonuç

**UYGUN (metin).** R-1…R-5 ekte kapandı, saatler doğru. Ekin sırası ile planın takvimi çelişiyor (S-1); sürüm 7 takvime bağlanmadan önce çözülmelidir. Bu kayıt onay değildir.

Kapsam: yalnız R-1…R-5'in kapanışı, `changeInProgress` koşulu ve saatler. Yöntem: salt okuma. Ek, betikle geçici bir kopyaya uygulandı; paket dosyası değişmedi. Test ve servis koşulmadı.

## Ölçüm

- Sürüm 7'ye giren 19 "Eski" metin sürüm 6'da birebir, birer kez ve beyan edilen satırda. Dört ekleme çapası da (M-1f, M-3d, M-3e, M-6e) birer kez var.
- Ertelenen M-5a'nın eski metni ve M-5c'nin çapası da birer kez var. M-5b artık AC-82'den sonra ekleniyor; önceki sıra kusuru AC-83 için giderildi.

## Bulguların kapanışı

| Bulgu | Durum | Kanıt |
|---|---|---|
| R-1 `ApplyStage` boşaltma | Kapandı | M-4a kesinleştirme işleminde, M-4b telafi dönüşünde, M-3b başlangıçtaki kural reddinde boşaltır. AC-45 kilit koşuları ve üç ayrı sabotaj var |
| R-2 dış işi olmayan onay | Kapandı | `Checking` kalır; başlangıç `AppliedPersonPriorState` doluluğundan anlaşılır, yinelemede `DeclareNoChange`. Eski değerler niyet yazılırken boşalır, `AppliedPersonId` kalır. Yazma koşulu ve ret kararı yazılı; AC-82'nin beşinci koşusu ölçer |
| R-3 kişi açıldıktan sonra arama sınırı | Kapandı (metin), 10 Ocak sonrasına bırakıldı | M-5a kalıcı ret ve telafi der, AC-83 koşusu ve sabotajı var. O güne dek istek bekler, çalışan oluşmaz; S-3'e bakın |
| R-4 paket özeti ve DL-3 | Kapandı | Paket DL-3 inmeden değişmez; DL-1…DL-3 sürüm 6 ile dağıtılır ve kabul edilir. Takvim etkisi S-1'de |
| R-5 `changeInProgress` yoksa | Kapandı | Yanıt bozuk sayılır, istek bekler, uyarı çıkar; AC-82'nin dördüncü koşusu ve sabotajı var |

## `changeInProgress` baştan var mı

**Evet, sözleşmede.** `o4-people-directory.md` satır 51: alan 4a'dan başlayarak her zaman vardır, 4c gelene dek `false` döner, yoksa yanıt bozuktur. Ekin koşuluyla aynı.
**Ölçen kabul maddesi yok:** S-2.

## Saatler

Tablolar yeniden toplandı, **ikisi de doğru**.

- Öncesi, alt: 0,5 + 0 + 0,25 + 0,5 + 0,25 + 1,75 + 0,5 + 0,5 = **4,25**. Üst: 1 + 0 + 0,5 + 0,75 + 0,25 + 3 + 0,75 + 1 = **7,25**.
- Dilimler: DL-4 8,5–12,5; DL-5 9,25–14,75; DL-6 4,5–7; toplam 22,25–34,25. Tutuyor.
- Sonrası yalnız M-5: **0,25–0,75**. İkisi birlikte 4,5–8.
- Doğrulanan toplamdır; satırların kendisi tahmindir. Sürüm 7'nin yazımı ve incelemesi içinde değildir.

## Açık bulgular

### S-1 | ORTA | Ekin sırası planın takvimine sığmıyor

- Kanıt: ek, sürüm 7'nin DL-3 kabul edildikten **sonra** yazılıp inceleneceğini ve onaya sunulacağını söylüyor. Plan §3.7 ise 27–28 Aralık'ta yazım, 31 Aralık'ta sunum der. Planda DL-3'ün kabulü ile DL-4'ün başlaması aynı gündür (2 Ocak).
- Sonuç: ekin sırasıyla yazım, inceleme ve onay 2 Ocak'a sığmazsa DL-4 kayar; plana göre onaydaki her gün gecikme bitişi bir gün kaydırır.
- Düzeltme: sürüm 7'nin tam metni ayrı dalda şimdiden yazılsın, incelensin ve o metnin özetiyle «onayla» istensin. DL-3 kabulünü yalnız paket dosyasının **çalışılan dala alınması** beklesin. Ek ve plan aynı sırayı yazsın.
- Plan ayrıca eski metni gösteriyor: `12cabbf6…`, "+4–7", DL-5 "9–14,5". Yenileri `fe049db7…`, "+4,25–7,25", "9,25–14,75".

### S-2 | DÜŞÜK | Alanın varlığını Ö-4a tarafında ölçen madde yok

- Kanıt: 4a'nın yedi kabul maddesinde ve bozma tablosunda alan geçmiyor; ilk ölçüm 4c'dedir (20–23).
- Sonuç: alan unutulursa 4a kabul edilir, sonra DL-5'te her onay bekler.
- Düzeltme: Ö-4a paketine "pozisyon ve birim yanıtında `changeInProgress` vardır, değeri `false`'tur" maddesi ve "alanı yanıttan çıkar" bozması.

### S-3 | DÜŞÜK | M-5 gelene dek iki belge ayrı davranış yazıyor

- Kanıt: `o4-people-directory.md` satır 60, sınır karar anında aşılırsa isteğin taslağa döneceğini söylüyor. Sürüm 7'de istek bekler. Ek bedel olarak pozisyon ve birim kilidini yazıyor; kişi açıldıktan sonra beklenirse **etkin ama çalışanı olmayan kişi** kalacağını yazmıyor.
- İşletimin sınırı yükseltmesi gerekiyor, ama ona haber veren cümle M-5a ile birlikte ertelendi. Uzayan bekleme uyarısı AC-45'te yalnız "dizin yanıtsız" hâli için ölçülüyor.
- Düzeltme: ek bu bedeli yazsın; uzayan bekleme uyarısı nedeni (sınır aşıldı) de göstersin; Ö-4a paketi "M-5 gelene dek bekler" desin.
