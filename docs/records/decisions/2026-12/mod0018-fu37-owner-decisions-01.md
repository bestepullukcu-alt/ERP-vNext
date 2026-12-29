# MOD-0018-FU37 — sahip kararları 01 (İzin işlem anahtarları yalnız elle; iş bölümü; sıra; yedek sıra tetiği)

Bu ilk kayıttır; commit'ten sonra değiştirilmez. Sonraki sıradan kararlar ek kayıttır (`mod0018-fu37-owner-decisions-02.md`, `…-03`).
Yedek sıra tetiği ek kayıt numarası almaz; kendi adlı dosyasına yazılır (aşağıda "Yedek sıra tetiği").

- **Kaynak:** CT · Destek (MOD-0018-FU37 paketini yazdıran sohbet), 2026-12-28.
- **Söz:** Sahip ve ikinci onaylayan bu sözleri bu sohbette doğrudan yazmadı. Sözler CT · 4Modul ve CT · Destek aracılığıyla aktarıldı;
  aşağıdaki tabloda her satırın aktaranı yazılıdır.
- **Kişi adı:** Yazılmaz; sahip = MOD-0018 sahibi (paket künyesi `owner: auth-owner`); ikinci onaylayan = onaylayıcı listesindeki ikinci
  onaylayan (K2 hesabı). Hesaplar yalnız rolle anılır (K2, K3).
- **Paket sürümü:** kararlar FU37 açıklamasına verildi (sürümden bağımsız); A-4 rev 0.3'e karşı (rev 0.3 sha256
  `6fe11a76b0ea5fef292c368a8d65000671f4b4db9163bd2cf37b044bc0f21030`). Paket bu kayıtla aynı dalda (`docs/pss/mod-0018-fu37-pack-01`):
  `execution/domains/platform-shared-services/module-packs/MOD-0018-FU37-leave-action-keys-explicit-grant-only.md`.
- **İkincil kaynak:** dört modül çalışma defteri `docs/roadmap/plans/four-modules-2027-01-10-work-ledger.md@ce2307c12` (yerel dal
  `chore/ct/mg-ct-03`; main'de yok), maddeler 669 (`:985`), 673 (`:989`), 674 (`:990`), 675 (`:991`); sahip sözünün commit'i `4003ab53`.
  Birincil kaynak bu kayıttır.

## Kararlar

| # | Karar | Söz (aktarılan) | Nerede | Zaman |
|---|---|---|---|---|
| K-1 | **Kapsam.** Beş İzin işlem anahtarı — `leave.types.manage`, `leave.settings.manage`, `leave.entitlements.manage`, `leave.admin-requests.cancel`, `leave.admin-requests.reconcile` — Auth'un `ExplicitGrantOnlyPermissions` listesine girer: yalnız elle verilir; hiçbir hazır role (SuperAdmin, Admin, Viewer) kendiliğinden gitmez. Bir anahtarı tutan rol kiracının bütün şirketlerinde çalışır; şirkete daraltılmaz. | (a) İkinci onaylayanın 28 Aralık «yayın sırası: tamam» yanıtı (PR 586'yı içeren Platform, FU37'li Auth sürümünden önce hiçbir ortama kurulmaz). (b) Sahibin 28 Aralık «Dördünü de kabul» sözü; FU37 sahibe "beş İzin yetkisi yalnız elle verilsin" diye sunuldu. (c) İkinci onaylayanın 26 Aralık kabulü — **metni alıntılanmaz, yalnız sonucu:** beş anahtar yalnız elle verilir ve kiracıdaki bütün şirketleri kapsar. | (a) defter 669 (`:985`; beş anahtarı adıyla saymaz); (b) defter 674 (`:990`), `4003ab53`, aktaran CT · 4Modul; (c) defter 675 (`:991`; beş ad burada sayılır) | 2026-12-26, 2026-12-28 |
| İB | **İş bölümü.** FU37 kodunu ikinci onaylayanın tarafı yazar; paketi CT · Destek yazar. **Kod PR'ını sahip onaylar** (paketteki A-4 kapandı: rev 0.3'teki sunuluş biçimiyle kabul edildi). Birleştirme ayrı söz ister; kod PR'ının onayı birleştirme izni değildir. | İş bölümü: sahibin 28 Aralık «Dördünü de kabul» sözü. **A-4 (aktarım):** aktaran CT · 4Modul, 2026-12-28 ('Sahibe iş bölümü bu şekilde sunuldu, kabul etti'); defter maddesi ölçülmedi. | İş bölümü: defter 674 (`:990`), `4003ab53`, aktaran CT · 4Modul. A-4: yalnız CT · 4Modul aktarımı | 2026-12-28 |
| S | **Sıra.** FU36 DL-1 main'e önce girer, FU37 DL-1 hemen arkasından. **Yedek sıra:** FU36 onay satırı (CT-APR-01) 29 Aralık akşamına kadar origin/main'de ya da S-115 dal onayıyla bir CT dalında yoksa FU37 öne geçer. Bu sıra **CT · Destek ve CT · 4Modul kararıdır, sahibin sözü değildir;** sahibin `4003ab53` sözü iş bölümünü kapsar, sırayı değil. | — (CT kararı) | Defter 673 (`:989`) | 2026-12-28 |
| K-3 | **Zaten verilmiş satırlar.** Bir ortamda PR 586'lı Platform FU37'li Auth'tan önce koştuysa oluşan `leave.*` rol satırları **sayılır ve raporlanır; otomatik silme yok.** Temizlik ayrı sahip kararıdır. Paylaşılan dev, staging ya da canlıya bakmak **ayrı sahip izni** ister (paketteki A-2); bu izin 2–5 Ocak yayınından önce sahibe sorulur. İzin yoksa o ortama PR 586'lı Platform kurulmaz. | — (CT kararı) | CT · Destek aktarımı | 2026-12-28 |
| K-2 | Kiracı izolasyonu kanıtı gerçek Mongo'dadır (FU36 kalıbı). | — (CT kararı) | CT · Destek aktarımı | 2026-12-28 |
| K-5 | `module-id-registry.md`'deki `MOD-0018-FU37` satırı paketle aynı PR'dadır. | — (CT kararı) | CT · Destek aktarımı | 2026-12-28 |
| K-7 | Anahtar adları İzin paketindeki adlarla sabittir; bir İzin dilimi adı değiştirirse FU37 satırını da günceller. | — (CT kararı) | CT · Destek aktarımı | 2026-12-28 |

## Yedek sıra tetiği

- **Koşul (tek tanım):** FU36 onay satırı (CT-APR-01) 29 Aralık akşamına kadar origin/main'de ya da S-115 dal onayıyla bir CT dalında yoksa
  FU37 öne geçer.
- **Tetik kanıtı ayrı adlı bir dosyadır:** `docs/records/decisions/2026-12/mod0018-fu37-fallback-order-trigger.md`. Koşul gerçekleşirse
  CT · 4Modul bu dosyayı yazar; bu kayda ya da `…-02` ve sonraki sıradan ek kayıtlara yazmaz.
- **Tetik işlemiş sayılması için ikisi birden gerekir:** (1) dosya vardır; (2) dosyada ölçüm vardır: 29 Aralık akşamı itibarıyla ölçümün
  tarih-saati (saat dilimiyle), o anki origin/main commit'i ve origin/main'deki `execution/approvals/approvals.tsv`'de FU36 paket yolunun
  (`execution/domains/platform-shared-services/module-packs/MOD-0018-FU36-employee-explicit-grant-permission-keys.md`) onay satırının
  yokluğunu gösteren komut ve çıktısı; örnek:
  `git show origin/main:execution/approvals/approvals.tsv | grep -c -F 'execution/domains/platform-shared-services/module-packs/MOD-0018-FU36-employee-explicit-grant-permission-keys.md'`
  → `0`. Koşulun ikinci yarısı için dosya, S-115 dal onayıyla FU36 onay satırını taşıyan bir CT dalının bulunmadığını da yazar.
- Dosya ayrıca yeni sırayı (FU37 DL-1 önce) ve FU37 sayı kuralının yedek değerini (taban 17, yeni değer 22) yazar.
- **Tetik dosyasının yokluğu = tetik işlemedi.** Dosya var ama ölçüm yoksa da tetik işlememiştir; kodu yazan taraf FU37'yi FU36'nın ardından
  yazar. Dört modül defterindeki madde ikincildir; tek başına tetik kanıtı değildir.
- FU37 teslim kaydı, yedek sıra işlediyse tetik dosyasının yolunu taşır.

## Sınırlar

- Kapsam yalnız MOD-0018-FU37'dir: beş anahtar, iş bölümü, sıra ve dağıtım kuralı. Başka anahtar, başka paket ya da MOD-0280-FU02 paketinin
  metni bu kayıtla değişmez (`MOD-0280-FU02…md:842` düzeltmesi İzin tarafının sonraki sürümündedir).
- Bu söz paket onayı, birleştirme ya da canlı izni değildir.
- Bu kayıt işçi başlatma, push ya da PR izni değildir. Kod için paketin kendi kapıları gerekir (CT-APR-02 incelemesi, sahibin «onayla»
  sözü, CT-APR-01 satırı).

Bu kayıt commit'ten sonra değiştirilmez.
