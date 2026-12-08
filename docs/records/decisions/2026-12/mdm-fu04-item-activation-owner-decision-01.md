# MOD-0290-FU04 — ürün etkinleştirme (ITEM-ACTIVATION) yönü (sahip kararı, aktarılan söz)

tarih: 2026-12-01
karar veren: sahip, CT · Destek ve koordinasyon sohbetinde; söz o oturum tarafından aktarıldı: "Evet, öyle olsun"
kayıt eden: CT · Ürün ana verisi (mdm-ct-02)
kapsam: yalnız tasarım yönü. Paket onayı, push, PR ya da dağıtım izni değildir; FU04'ün ilk onay satırı ayrıca sahipten / Beste'den gelir.

## Soru

"Beste'nin önerisi kabul edilsin ve ara yol açılmasın mı?"

## Dayanak

Kule ölçümü (origin/main @2cea20b67, 2026-12-01; Destek'e iletilen rapor): ürün yalnız ITEM-ACTIVATION onay akışıyla etkinleşir; `ItemActivationWorkflow:Enabled`, şablon ve `ApproverPositionId` servis genelinde tek değerdir; şablonu olmayan kiracıda gönderim işlem kaydı açar ve taslağı `ActivationSubmitOperationId` ile kilitler, Platform 404/409'da geri alma yoktur (terk yolu yalnız 400/403), iptal ve zaman aşımı yoktur. Platform'da servis kimliğiyle şablon / yayım okuyan uç yoktur.

## Karar

1. Ara yol açılmaz: yayında akış servis genelinde açılmaz (`ItemActivationWorkflow:Enabled` canlıda kapalı kalır).
2. Doğru yol MOD-0290-FU04 (item-material-master) revizyonudur; pakete iki koşul girer:
   (a) şablonu olmayan kiracıda gönderim kayıt açılmadan reddedilir; yarış durumunda Platform 404/409 (DefinitionNotReady) kilidi bırakan vazgeçme yoluna gider;
   (b) onaylayıcı servis genelinden kaldırılıp kiracının ITEM-ACTIVATION şablonundaki atamaya taşınır.
3. Platform tarafı (servis kimliğiyle şablon/yayım okuma ucu) MOD-0023'ün işidir (XMC-001); FU04'te bağımlılık olarak yazılır, MDM kulesi Platform koduna dokunmaz.
4. Hedef (kule tahmini, aktarılan): FU04 onaya 2026-12-04, MDM kodu 2026-12-09.

FU04'ün main'de onay satırı yoktur; bu revizyon fiilen ilk onaydır.
