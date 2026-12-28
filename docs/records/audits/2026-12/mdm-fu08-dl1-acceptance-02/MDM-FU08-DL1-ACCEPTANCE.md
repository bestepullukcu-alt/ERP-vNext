---
format: rep-001-v2
module: MOD-0290-FU08
work_package: MDM-FU08-DL1
queue: mdm
evidence_level: E4
required_evidence_level: E4
required_evidence_source: execution/domains/master-data-management/module-packs/MOD-0290-FU08-product-master-service-consumer-access.md@6a698f5afc05f2acd69546dc07f9eb19c855504f:591
decision: accepted
completion: WP Done
conditions: -
commit: 18c03c25fb9803bb071ae39eeb475f9891117d74
evidence: docs/records/audits/2026-12/mdm-fu08-dl1/accept-run-2/run-record-v1.json@969db3ea5709b20390e804f279bb72ef7bb198eb
acceptance_list: docs/records/audits/2026-12/mdm-fu08-dl1-acceptance-02/MDM-FU08-DL1-ACCEPTANCE-LIST.md@e903a2f968c4910a519d8b1fe6828c99501be466
date: 2026-12-21
supersedes: docs/records/audits/2026-12/mdm-fu08-dl1-acceptance-01/MDM-FU08-DL1-ACCEPTANCE.md
verifier: Claude Opus 5.5 (claude-opus-5-5), bağımsız doğrulayıcı alt ajan; kule chore/ct/mdm-ct-02 oturumundan başlatıldı, kodu, testleri, talimatı ve kabul betiğini yazmadı, test, servis ve betik koşmadı
implementer: işçi oturumu local_f7a73f65 (DTN MDM MOD-0290-FU08 Service Consumer Access (worker))
module_pack: execution/domains/master-data-management/module-packs/MOD-0290-FU08-product-master-service-consumer-access.md@6a698f5afc05f2acd69546dc07f9eb19c855504f
---

# Kabul kaydı — MDM-FU08-DL1 · 02

> **02 neden var:** Kayıt 01 (`bf6c962df`) içerik olarak aynıdır. Araç onu ENGEL ile durdurdu, çünkü paketin AC-8 alt maddelerini okuyamıyordu. Araç sahibin sözüyle düzeltildi (`5d8b4dae5`, `docs/records/audits/2026-12/mdm-fu08-dl1/arac-duzeltme-01.md`). Düzeltilmiş araç liste 01'in AC-8 hücresini paketin AC-8 satırından uzun buldu: hücre alt maddeleri de taşıyordu. Liste 02 bu hücreyi hizalar, başka her şey aynıdır. Bu kayıt 01'in yerine geçer; karar, kanıt ve doğrulayıcı ölçümü değişmedi.

**Karar: kabul (doğrulayıcının kanıt kararı). Tamamlanma: WP Done. Yalnız MOD-0290-FU08 DL-1; Module Done değildir. DL-2 (AC-17…AC-19, §23 adım 2–7) ayrı iştir.**

MOD-0290-FU08 DL-1, MDM'ye servis jetonu alıcısı ekler. Alıcı tam güvenilir başvuru tüketicisidir ve varsayılan kapalı doğar. Kapsamı:
- `MdmTrustedReferenceConsumer` şeması: RS256, iss / aud / kid denetimi, anahtar döndürme penceresi, tam claim kümesi, 300 s ömür, `actor_type=service`;
- iç yol adımı ve günlüğü;
- izin listesi (servis adı + sabit sub + uç grubu);
- kiracı ve tüzel kişi bağlamı;
- dört iç uç;
- iç tüzel kişi ucunda MDM-0220-DL1 aktarım kapısı (kule eki, sahip kararları 04/05).

Sonuç:
- DL-1'in zorunlu ölçütlerinin hepsi tek `run_record` koşusunda (`accept-run-2`) geçti: AC-1…AC-16 ve AC-20…AC-23.
- 25 sabotajın 25'i tuttu.
- Aynı koşunun süzgeçsiz TAM SÜİT adımı iki MdmService süitini yeşil verdi.

Liste: `mdm-fu08-dl1-acceptance-02/MDM-FU08-DL1-ACCEPTANCE-LIST.md`.

## Dayanak (doğrulayıcının kendi ölçümü)

- **Dal ve commit'ler.** Dal `feature/mdm/mdm-fu08-dl1-r1`, taban `6a698f5af`. Zincir:
  - `28d0d1d87`: kod commit'i.
  - `18c03c25f`: accept-run-1, kırmızı. Makine yükü ölçümüdür, kabul değildir; o koşuda FU01 koşusuyla örtüşen iki MDM-0220-DL1 zaman testi kırmızı kaldı.
  - `969db3ea5`: accept-run-2 kanıtı.
  - Koşunun ölçtüğü commit `18c03c25f`; bu commit'in kaynak ağacı kod commit'iyle aynı.
- **Koşu kaydı.** Çıkış 0. 93 artefaktın sha256'sı ve bayt sayısı kanıt commit'iyle eşit (93/93).
- **Paket, talimat ve betik.**
  - Paket `910a0f92…` taban ve kanıt commit'inde aynı; onay satırı `approvals.tsv:128`.
  - Talimat v1.2 `7dc344a5…` kule commit'i `14f76a46b`'de.
  - Kabul betiği `03445a1e…` taban ve kanıt commit'inde aynı.
- **AC-16 (sabotajlar).**
  - Doğrulayıcı çapaları `28d0d1d87` üzerinde tek tek ölçtü: her biri tam bir kez geçiyor, plan ile satırlar eşleşiyor.
  - Her düzenleme kule tanımının en küçük gerçekleşmesi, S25 dahil.
  - Her sabotajda adlı test kırmızı, sınıf dışı kırmızı yok, denetim testleri Passed, geri alma bayt eşit.
- **TAM SÜİT, Release.** Doğrulayıcı TRX'i kendisi saydı.
  - Derleme 0 hata.
  - app: 3167 toplam, 3167 geçti, Failed 0.
  - api: 1322 toplam, 1321 geçti, Failed 0. Tek atlama `S4_Fixture_v11…` (`CONTRACT_LINE_ABSENT`, izinli).
  - known_failures dört dosyada YENİ=0.
  - Süzgeçli son koşu: app 36/36, api 168/168, mimari 7/7, gateway 12/12.
  - ENABLED kipi: app 15/15, api 138/138.
- **Kapsam.**
  - 23 kod / test / plan yolunun hepsi İzinli; silinen yok.
  - Korunan dosyalar değişmedi, `MdmHttpHost` dahil. Auth, Platform, Inventory, Manufacturing, SupplyChain, frontend, gateway, `.antigravity`, `execution`, `tests` dokunulmadı.
  - `Infrastructure.csproj`'a yalnız iki satır eklendi (JwtBearer 8.0.11 ve Security.Secrets ProjectReference); kule ekiyle birebir aynı.
  - İç tüzel kişi denetleyicisi aktarım kapısını taşıyor, iç ürün denetleyicisi taşımıyor.
- **Kod okuması.** DL-1 maddelerinin hepsi kodda; eksik ya da sapma yok.
- **Yük.** Koşu başladığında 5 dk ortalama 6,29'du. MDM sessiz penceresi Destek kararıyla verilmişti.

## Kulenin kararları (doğrulayıcının açık bıraktığı noktalar)

1. **Kanıttaki test jetonları (ORTA, kabul engeli sayılmadı).**
   - Bulgu: `sabotage-S15-api.trx`'in StdOut ve Message alanlarında 198 tam JWT var (87 ayrı jeton). Bir günlükte kesik bir `Bearer eyJ…` satırı var. accept-run-1'de de aynısı var.
   - Neden: kule sabotajı S15 tasarımı gereği Authorization başlığını günlük satırına ekler. H20 testi bu satırı hata iletisine basar, TRX de çıktıyı saklar.
   - Zararsızlık ölçümü (doğrulayıcı):
     - RS256 jetonlar saklanmayan, bellek içi test anahtarıyla imzalı; issuer `*.invalid`.
     - HS256 kullanıcı jetonları `MdmHttpHost`'un her koşuda rastgele ürettiği sırla imzalı (`MdmHttpHost.cs:145`).
     - Hepsinin süresi 2026-12-21 13:43 UTC'de doldu. Hiçbir ortamda geçerli değiller.
     - Özel anahtar 0, parola ya da sır değeri 0.
   - Karar: kanıt olduğu gibi kabul edilir. Kayıtlar değişmezdir. Koşuyu yeniden yapmak betik ve talimat sürümü ister, güvenlik kazancı yoktur.
   - Bundan sonraki kabul betikleri, sabotaj TRX'lerinde `eyJ…` biçimli jetonları commit'ten önce maskeler (DEFERRED satırı).
   - Dal push edilmeden önce gizli bilgi taraması bu bulguyu yeniden görür; sahibe açıkça yazılır.
2. **accept-run-2 dizini.** Talimatın İzinli yolları yalnız `accept-run-1/**` sayıyor. accept-run-2, kule iletisiyle verilen sözdür ("accept-run-2'yi aynı betikle ve yük kuralıyla koş"); kırmızı accept-run-1'in değişmez kalması içindir. Kanıt commit'inin konu satırı talimat şablonundan "accept-run-1" der, gövdesi "accept-run-2" der. Kabulü değiştirmez.
3. **Araç sınırı (kapandı).** Kayıt 01 yazılırken araç bu paketi okuyamıyordu: AC-8'in girintili alt maddeleri. Araç sahibin sözüyle düzeltildi (`5d8b4dae5`). Liste 02 düzeltilmiş araçla denetlenir.
4. **DÜŞÜK gözlemler.**
   - ENABLED kipinde `Enabled=true` için kanıtta doğrudan iz yok. Dolaylı kanıt: aynı ortam değişkeni düzeneği C3 testinde açıyor.
   - `DependencyInjection.cs`'te var olan eventing açıklaması yeni yöntemin araya girmesiyle yanlış yöntemin üstünde kaldı.
