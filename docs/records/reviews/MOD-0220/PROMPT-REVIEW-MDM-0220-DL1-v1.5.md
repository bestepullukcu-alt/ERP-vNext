PROMPT İNCELEME KAYDI v1
wp: MDM-0220-DL1
prompt: MDM-0220-DL1-P v1.5
prompt-sha256: c9ced1ea130531b430e7be9fcc156d6a98b18d344ccdccf81cd36557808d9695
kaynak-paketi-sha256: ölçülemedi (Expected HEAD yer tutucu; dolunca yeniden ölçülecek)
yazar: CT · Ürün ana verisi
inceleyen: Claude Opus 5.5 (claude-opus-5-5) · S-54 bağımsız inceleme alt ajanı a701a08d2203e820e, talimatın yazarı değil (tur 1 / 2)
tarih: 2026-11-30
ölçüm tabanı: chore/ct/mdm-ct-02 @ d06fbf7c3; paket sha256 0227b308…; betik sha256 ee61b586…; salt okunur, hiçbir şey koşulmadı

kontrol sözleşme: tamam — execution/domains/master-data-management/module-packs/MOD-0220-legal-entity-foundation.md izinli yollar ve AC-T1…T13 alıntıları talimatla bayt bayt aynı; kod atıfları tutuyor.
kontrol dosyalar: tamam — okuma listesindeki dosyalar var; services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/ProductLegalEntityScopeWriteAdmissionContractTests.cs ve scripts/run_record.py dahil.
kontrol ct-onayı: eksik — execution/approvals/approvals.tsv'de 0227b308 satırı yok (beklenen); talimat bu durumda işçiyi durduruyor.
kontrol kabul: eksik — execution/domains/master-data-management/work-packs/scripts/mdm_0220_dl1_accept.py listeleri paketle bire bir, tanımsız ad yok; mimari testlerdeki kayıtlı bilinen kırmızılar ve M3'ün Release çıktısı kabulü belirlenimci olarak kırmızıya çeviriyor.
kontrol durma: eksik — execution/domains/master-data-management/module-packs/MOD-0220-legal-entity-foundation.md §22.5 tutuş kaldırma beyanı için durma koşulu yok.
kontrol risk: tamam — HIGH; .antigravity/rules/multi-tenancy.md ve .antigravity/rules/audit-trail-standard.md ile uyumlu; Platform okuyucusu istisnası karar kaydına bağlı.

bulgu: engelleyici · açık · Mimari projede tests/known-failures.tsv'de kayıtlı iki AuditTrailStandardTests kırmızısı hesaba katılmamış; işçi tabanda durur, kabul yeşil olamaz.
bulgu: kritik · açık · AC-T7 M3 emsali Release DLL'ini koşuyor; derleme Debug; sabotaj Release'e girmez.
bulgu: kritik · açık · Tutuşun kalkması bu sürüme bağlı kayıtlı değil; başlangıç bu beyanı aramıyor.
bulgu: diğer · açık · Onay kontrolü yalnız sha arıyor; paket yolu, sha ve approve birlikte denetlenmeli.
bulgu: diğer · açık · AC-T9(c) köprüsünde ham BSON türleri açıkça doğrulanmıyor.
bulgu: diğer · açık · Betik theory satırlarının tam kümesini denetlemiyor.
bulgu: diğer · açık · Kapsam tabanı türetiliyor; --base ile Expected HEAD'e sabitlenmeli.
bulgu: diğer · açık · T9c gerekçesi koda birebir uymuyor.
kritik-açık: 2
engelleyici-açık: 1
sonuç: DÜZELT — açık engelleyici 1, kritik 2; dağıtım yok
