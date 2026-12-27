# Ali’ye öneri · MOD-0230 vaka kabul formundaki iki UTC alanı

**Karar bekliyor.** Formda görülen “Alınma Anı (UTC)” ile “Farkına Varma Anı (UTC)” için, ilerideki kullanıcı kılavuzunu yazacak kişiye bir sayfalık Türkçe kaynak notu hazırlanmasını öneriyorum. Not, ürünün bugün iki alan arasında nasıl davrandığını ve hangi süreç kararını hâlâ vermediğini ayıracak. Kullanıcı kılavuzunun kendisini hazırlama, yeni ekran veya test geliştirme ya da operasyonu açma önerisi değildir. Bugün yalnız bu öneri araştırıldı.

## Neden bu iş?

- Form iki zorunlu giriş gösteriyor [10]. Türkçe etiketler var [12]. Ekran yardımı sentetik veri ve kaydetme sınırını anlatıyor [11]. İki zamanın birbirine göre davranışını anlatmıyor. Kaynak kod ve mevcut test, yeni formda ikinci alanın ilkini nasıl izlediğini ve elle değiştirilince izlemenin nasıl durduğunu gösteriyor [13, 15]. Doğrulayıcı, farkına varma anının alımdan sonra olması durumunu ayrı ele alıyor [14]. Aynı işlevi veya testi yeniden yapmak için gerekçe bulunmadı.
- Pakette aynı iki zaman için belgelenmiş bir ayrım var. Formdaki varsayılan ve sıralama kuralı tanımlı. Hangi damganın güvenilir sayılacağı QPPV’nin açık kararı. Yasal son tarih ve bildirim saati MOD-0233 kapsamına bırakılmış [6]. Bu ayrım kılavuz yazarını yanlış bir süre veya prosedür yayımlamaktan korur.
- İşletim kartı, modül bittiğinde canlı doğrulamadan görüntülerle resimli tek HTML kılavuz ister [3, 4]. Bu koşullar bugün karşılanmış sayılmıyor. Şimdiden hazırlanabilecek en küçük parça kaynak notudur. Kuyruk, takip, yerel rehberler ve ilgili planlar üzerinde aynı görevi bulmadım. Ana ekran yardımının, çevirilerin veya mevcut testlerin eksik olduğu iddia edilmiyor. Taranan kapsam içinde ayrı izinle hemen başlayacak olgun bir bağımsız ürün kodu işi doğrulanamadı.

## Olası teslim ve dosya sınırı

Ali açıkça isterse sonraki yazar yalnızca bir **yeni, planlanan** dosya hazırlayabilir: `docs/roadmap/plans/pvg-mod0230-kilavuz-hazirligi/iki-utc-alani.md`. Bu dosya oluşturulmadı. İç çalışma notu, son kullanıcıya yayımlanmaz. Gelecekteki resimli kılavuzun yolu, biçimi ve kapanış koşulu [3, 4] değişmez.

Teslimde (1) iki Türkçe ekran etiketinin gerçek kaynakları, (2) varsayılan izleme, elle ayrılma ve sonralık reddinin her biri için güncel kod veya test satırı, (3) güvenilir damga, bildirim süresi ve operasyon izni için ayrı sınırlar görünür olmalı. Süreç sahibi henüz karar vermediyse “açık” yazılır. Masa başında doğrulanır. Ölçülebilir sonuç: 2/2 etiket kaynakla eşleşir, 3/3 davranış satırla desteklenir, üç sınır açık kalır, yalnız bir dosya değişir. Ekran görüntüsü, vaka örneği, klinik tavsiye, yazılım testi veya kabul sonucu üretilmez.

## Bağımsızlık ve yetki

On iki dilim [6] ve güncel takip [8, 9] karşılaştırıldı. DL-2/7’deki alanları, DL-12’deki düzenlemeyi ve rev22’nin mevcut yedi dilli yardımını yeniden teslim etmiyor. DL-1 paket değişikliği, DL-3/4/6/8/10/11 altyapısı ya da kapalı DL-9 kapsamı gerekmiyor. DL-5 denetim yükü, enum, public seam, outbox veya MOD-0021/FU03 taslağı girdi değildir [16]. Hiçbir dosya DL-5 ile paylaşılmaz. Ürün, çeviri, test, .resx, yardım, diğer modüller, pack/WP, kuyruk/ledger, SDK/Source22/Windows ACL, canlı doğrulama, gerçek hasta verisi, kayıt, dağıtım ve Git işlemleri kapsam dışıdır.

Ali’nin MOD-0021 sahipliği ve FU03 taslağının incelemede olduğu sohbetten aktarıldı. Taslak görülmedi. DL-5 kodu için FU03 onayı ve ayrıca PVG kod izni gerekir. Normal Windows PowerShell’de PVG restore ve Release build çıkışlarının 0 olduğu ve Source22’nin durdurulduğu zaten kayıtta [9]. Bu araştırmada yeniden çalıştırılmadılar. Mevcut paketin ready-for-dev/approved alanları dar kapsamlıdır [5, 6]. Rev23 için bağımsız inceleme satırları bulunur [7]. Bunlar bu yeni belgeyi başlatmaz.

**Ali’ye sorulacak tek soru:** “Yalnızca bu iki UTC alanı için kılavuz yazarının kullanacağı bir sayfalık kaynak notu hazırlansın mı?” Evet yalnız tarif edilen iç belge hazırlığına izin verir. Hayır veya yanıt yoksa başlanmaz. QPPV’ye süreç kararı atfedilmez. Nihai kullanıcı anlatısında güvenilir zaman veya süre gerekecekse karar QPPV’den gelir.

## İnceleme sınırı ve kaynaklar

Yerel CT ağacı `C:/Users/epenc/.codex/worktrees/pvg-ct-handoff/ERP-vNext-git`, dal `chore/ct/pvg-ct-01`, temiz HEAD `b5633e52e2a9357996c29b1a2cf7fef52c1f79e2`, yerel `origin/main` `108e6137e0315a15df46b3d09c05a277bda29a22`. İstenen model gpt-6.2-astra, effort high. Etkin model ve effort unknown/unmeasured. Bu dar, mevcut modül incelemesinde kimlik keşfi veya yeni modül açılışı yapılmadı. Blueprint yeniden doğrulanmadı. Ağ/fetch, test, ekran ve runtime çalıştırılmadı. Yerel CT kuyruğu ve takip, frontend, docs/guides ve PVG planları tarandı. Henüz paylaşılmamış veya başka çalışma ağacındaki dokümanların yokluğu doğrulanamaz. Bu nedenle belge hazırlığına başlanırsa yazar güncel kapsamı karşılaştırmalı. Hiçbir ürün, paket, karar veya kabul kaydı yazılmadı.

Aşağıda her satır `yol:satır@HEAD` biçimindedir. HEAD, yukarıda belirtilen tam commit’tir. Bire bir Git blobu ve SHA-256 değerleri yan dosyadadır.

- [1] `AGENTS.md:§§4, 6.1, 7, 9@b5633e52e2a9`
- [2] `.agents/skills/control-tower/SKILL.md:§§2, 3, 5@b5633e52e2a9`
- [3] `.antigravity/rules/docs-organization.md:14–20, 91–92, 99–112@b5633e52e2a9`
- [4] `docs/guides/operations/control-tower-operating-card.md:35–37, 729–734@b5633e52e2a9`
- [5] `execution/domains/pharmacovigilance/domain-config.md:7–9, 185–191, 352–375@b5633e52e2a9`
- [6] `execution/domains/pharmacovigilance/module-packs/MOD-0230-case-intake-triage.md:11–17, 195–202, 942, 1170, 1316, 2256, 2659, 3274, 3285–3296@b5633e52e2a9`
- [7] `execution/approvals/reviews.tsv:525–526@b5633e52e2a9`
- [8] `execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv:17–59@b5633e52e2a9`
- [9] `execution/domains/pharmacovigilance/work-packs/CT-TRACKING.md:3, 9–11, 25–42@b5633e52e2a9`
- [10] `frontend/Diten.Web/Views/Pharmacovigilance/CaseIntakeTriage/_Form.cshtml:74–79@b5633e52e2a9`
- [11] `frontend/Diten.Web/Resources/PageHelpResource.tr.resx:3129–3139@b5633e52e2a9`
- [12] `frontend/Diten.Web/Resources/Views/Pharmacovigilance/CaseIntakeTriage/CaseIntakeTriageIndex.tr.resx:47, 108@b5633e52e2a9`
- [13] `frontend/Diten.Web/wwwroot/assets/js/Pharmacovigilance/CaseIntakeTriage/form.js:169–178@b5633e52e2a9`
- [14] `services/Diten.PvgService/src/Diten.PvgService.Application/RegPvBase/PvgIntakeDraftValidator.cs:265–277@b5633e52e2a9`
- [15] `frontend/Diten.Web/tests/pvg-case-intake-triage-ui.test.js:957–964@b5633e52e2a9`
- [16] `docs/roadmap/plans/pvg-mod0230-dl5-audit-write-2026-12-07/DRAFT-02.md:17, 46, 49, 69@b5633e52e2a9`
