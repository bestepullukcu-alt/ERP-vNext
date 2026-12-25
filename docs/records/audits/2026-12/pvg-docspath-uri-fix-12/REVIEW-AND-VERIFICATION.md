# Kural: docs-path URI bakım doğrulaması ve iki inceleme — 2026-12-22

Kapsam yalnız ortak DocsPathGuardTests.cs dosyasıdır:108 ekleme,0 silme. İşçi commit b8fb3a959858c3308475f1bdac5ceca134c12ff3, CT merge commit ce690e3a40c81272af92d5ea8a44abfb2006506f; ikinci ebeveyn işçi commitidir. Git ve fiziksel CT kaynak SHA256 e247020199034becd85baa1d86ac58cec3e814aadef9adca3c4259b351ea49b4 olarak eşitlendi. Yeni ürün/operasyon veya main/PR merge yoktur.

## Kanıt ve karar

İki gerçek SAP URL'si değiştirilmeden dış HTTP(S) span'ında ayrılır; aynı satırdaki ayrı yerel yol ve Combined kontrolü sürer. Eski authority/fixture/presence/contracts/nestedDocs kuralları ve kaynak manifesti/csproj değişmemiştir. Gerçek NoCodeFilePointsIntoDocsOutsideTheFiveFolders ve28 yeni case focused-final kaynakta GREEN; toplam focused77/76başarılı/1başarısız/0skip. Eski symlink testinin Windows yetki IOException'ı korunur; focused-suite PASS değildir.

Beş compiling scratch mutant: no-uri7/7RED; no-slashed10/10RED'nin7'si doğrudan matcher,3'ü presence yan etkisi; line-skip6/10RED; no-combined3/10RED; uppercase1/1RED. Özgün ve restored filtreli39/39GREEN, kaynak restore SHA e247. Bu39 case tam repo/mimari süit yerine kullanılmaz. Mutantların gerçek assertion mesajları ve byte dönüşümleri iki inceleyen tarafından bağımsız okundu/yeniden hesaplandı. İlk uzun-yol scratch hatası RED kanıtı sayılmadı.

Tam Windows mimari koşusu filtresiz261/251başarılı/10başarısız/0skip,exit1; known_failures exit1/YENİ10/DÜZELDİ2. Symlink ayrıcalığı1 ve değişmemiş CiServiceTestsGuardTests'nin python3 alt sürecine ait9 hata vardır. Bunlar allowlist'e veya kabul edilmiş bilinen hata kaydına çevrilmedi. Eşdeğer eski tam Windows baseline koşusu yapılmadığından baseline PASS iddiası yoktur. Bu host sonucu tam kabul değildir.

Resmî kaynak incelemesi /root/pvg_uri_code_review_12: KOŞULLU; engelleyici kaynak kusuru yok. Geçmişsiz HIGH son bakış /root/pvg_uri_code_high_12: KOŞULLU; kritik/engelleyici kaynak bulgusu0/0, engellemeyen orta kapsam bulgusu1. İstenen model/effort inherited; fiilî unknown/unmeasured. HIGH inceleyen önceki rapor/author görüşünü okumadı, yalnız donmuş kaynak ve ham kanıtları okudu. CT her iki sonucu kaynak ve kanıtla karşılaştırıp aşağıdaki biçimde benimsedi.

- CR-01 ve HIGH kabul koşulu kabul edildi: e247 kaynak aynı PR'nin kesin yeni revizyonunda mevcut filtresiz Ubuntu phase1 mimari süiti ve zorunlu kontroller gerçekten başarılı olmalı. Bu sonuç henüz yok; yerel RED, scratch GREEN veya önceki PR başı o koşulu kapatmaz.
- CR-02/C1 kabul edildi: IPv6 bracket host ve bazı noktalama içeren geçerli URI'ler muhafazakâr token sınırı nedeniyle yanlış pozitif kalabilir. Resmî inceleyen düşük, HIGH inceleyen orta dedi; CT orta ve engellemeyen kapsam sınırı olarak kaydeder. Karşıörnekler statik kaynak çıkarımıdır, yeni deney gibi sunulmaz. SAP düzeltmesi ve bağımsız yerel yolu gizlememe hedefini engellemiyor; tam RFC/source-language parser desteği sözü verilmez. Bu tur ilave kapsam/kod açılmadı, bulgu gizlenmedi.
- İncelemelerin ölçmediği noktalar korunur: tüm URI biçimleri ispatlanmadı, yerel symlink ret assertion'ı fixture hazırlığını aşamadı,9 skip-check davranışı Windows'ta ölçülemedi. Bunların gerçek yeni CI koşusunda koşması kapanış kapısıdır.

## Ham kayıt arşivi

VERIFICATION-20261222-01.zip SHA256 c36926d4ab53c31d2b66c496ccce09d20853cef487b6202bbdef9a4a287917c9;258606 byte, MANIFEST dahil52 üye. CT her üyenin ZIP'ten çıkan baytını özgün kaynağıyla birebir doğruladı. VERIFICATION-MANIFEST.json tüm dosya hash/size ve Git snapshot ref'lerini listeler. Baseline/final kaynak, değişmeyen csproj/SAP manifesti, exact onay/istem, gerçek baseline/focused/mutant/full TRX/log/JSON, ilk başarısız scratch ve iki incelemenin özgün raporları bulunur. Ham Windows satır sonları ZIP içinde korunur; bu arşiv yeni module-pack inceleme ZIP'i veya onay satırı değildir. Arşivler yalnız kanıt saklar; testleri CI'de atlama yolu yoktur.

## Sıradaki kapı

Kuyruk REPORTED: teknik işçi teslimi tamam, tam kabul/ACCEPTED yok. Mevcut phase1-gates.yml ubuntu-latest üzerinde run_phase1_gates.sh içindeki filtresiz Debug mimari testini, symlink ve python3 case'leri dahil yürütür. Kod veya test beklentisi değiştirilmeden desteklenen CI host'unda ölçüm yapılması seçildi. Yetki/kurulum/kural değişikliği gerekmiyor. Gizli bilgi taraması sonrası yalnız CT dalının onaylı push'u ve mevcut taslak PR568 güncellemesi yapılacak; CI başarıları gerçek yeni başa bağlanacak. DL-5 ve operasyon kapısı aynı sınırdadır.
