---
format: rep-001-v2
module: MOD-0021-FU03
work_package: AUDIT-FU03-DL3
queue: audit
evidence_level: E4
required_evidence_level: E4
required_evidence_source: execution/domains/platform-shared-services/module-packs/MOD-0021-FU03-central-audit-forwarder-extensions.md@7f26560d6d72df40d5a75da5b61c945f7bbff701:859
decision: accepted
completion: WP Done
conditions: -
commit: c241340ebad29bc2045dae998e72af24b9c3950c
evidence: docs/records/audits/2026-12/mod-0021-fu03-dl3/kabul-02/kanit-03/run-record-v1.json@ddfa8a9518e5d019e4eae21a142956805f355dcc
acceptance_list: docs/records/audits/2026-12/mod-0021-fu03-dl3/kabul-02/LISTE-02.md@e966ecc1c98a102cfa18c17294ed42dd34a2b358
date: 2026-12-24
supersedes: docs/records/audits/2026-12/mod-0021-fu03-dl3/kabul-01/KABUL.md
verifier: bağımsız doğrulama alt ajanları (ipucusuz, salt okunur, işi yazmayan; kabul-01/dogrulama-01.md KOŞULLU — ORTA bulgu c08a8b851 ile düzeltildi; kabul-01/dogrulama-02.md düzeltme UYGUN; kabul-02/dogrulama-03.md main birleştirmesi UYGUN) + CT · Denetim kayıtlı koşuları kabul-02/kanit-03 (22/22, birleşik ağaç; CT sabotajları S-A…S-G) ve kabul-01/kanit-e4-01 (dev örnek host, §18)
implementer: işçi oturumu local_27320227 (Claude Opus 5.5; prompt AUDIT-FU03-DL3 v1.2, sha256 b97536b9…; kod commit'leri 1d284cb4d + düzeltme c08a8b851)
module_pack: execution/domains/platform-shared-services/module-packs/MOD-0021-FU03-central-audit-forwarder-extensions.md@7f26560d6d72df40d5a75da5b61c945f7bbff701
---

# Kabul kaydı 02 — AUDIT-FU03-DL3 (MOD-0021-FU03 DL-3)

> **Neden ikinci kayıt (2026-12-24):** kabul-01 dalı taban `5e0fa0f0a` üzerinde ölçtü. DL-4 (#573) main'e girdikten sonra
> (`023c868f6`) main DL-3 dalına birleştirildi (`20506f3e1`); iki çakışma (`CentralAuditOutboxRecord.IsV2`,
> `CentralAuditAppendMongoTests.cs`) iki tarafı da koruyarak çözüldü. Kanıt birleşik ağaçta yeniden koşuldu. Bu kayıt kabul-01'in
> yerine geçer; kabul-01'in kararları, açık kalemleri ve §18 dev kanıtı aynen geçerlidir (DL-3 kodu birleştirmede değişmedi).

> **CT kararı (2026-12-24):** `accepted`, `WP Done`, kanıt seviyesi E4 (paket :859). DL-3 pakete ve prompt v1.2'ye uygun: değişen
> alan adları yalnız ad olarak (`CentralAuditChangedFields`, `ICentralAuditFieldCatalog`), işlem içi yolda aynı işlemde yazım,
> çok işlemli komutta tek `$set` ile birleştirme (tekil, ordinal, kapanmış satırı yeniden açmadan, 100 sınırı), Platform yükünde
> `Metadata["changedFields"]`, CT kararı 1 (DeclareNoChange + EnlistAsync → işlem dışı `Failed` satırı) ve DL-2'nin iki düşük
> bulgusu (sınıflandırıcı istisnası, yeniden denemede bayrak). DL-3 satırının ölçütleri (AC-10, AC-11, AC-12, AC-34, AC-39 CT kararı 1
> olgusu, AC-4, AC-24) kanıtla geçti; öteki dilimlerin ölçütleri N/A. Bu kayıt push, PR, birleştirme ya da dağıtım izni değildir;
> modülü "Module Done" yapmaz.

## Kanıt

- **İşçi kodu:** `1d284cb4d` + düzeltme `c08a8b851`; koşunun commit'i `42daa5cb4` = kod + kabul girdileri + kanit-e4-01 (dal `feature/pss/mod-0021-fu03-dl3`, taban `5e0fa0f0a`). 11 dosya değişti,
  hepsi izinli yollarda (`kabul-01/izinli-yollar-01.txt`); düzeltme yalnız `CentralAuditCommandRunner.cs` ve
  `CentralAuditChangedFieldsTests.cs`'e dokundu.
- **Birleştirme `20506f3e1`:** `IsV2` artık DL-3 adlarını ve DL-4 okuma işlemini birlikte V2 sayar; Platform test dosyasında iki
  yeni olgu (DL-4 okuma, DL-3 adlar) yan yana. Bağımsız `kabul-02/dogrulama-03.md`: iki çözüm doğru, otomatik birleşen dosyalarda
  yanlış etkileşim yok, main'e göre fark yalnız DL-3 (hiçbir DL-4 değişikliği geri alınmadı) — UYGUN.
- **Koşu `kabul-02/kanit-03`** (betik `kabul-02/audit-fu03-dl3-kanit-02.py` = kanit-01 betiği, taban main `023c868f6`; koşunun
  kod ağacı = birleşik ağaç + kabul girdileri). 22 adımın 22'si geçti (kütüphane 116/116, Platform `~Audit` 779/779, CRM 3622/3622,
  Inventory 2214/2214): kapsam ve onay kapısı; kütüphane tam takım (düzeltmenin iki yeni olgusu dahil), mimari, çapraz veritabanı; CRM,
  Inventory, SupplyChain, Procurement; Platform `~Audit` (AC-12 Platform olgusu); dört API Release derlemesi; yedi CT sabotajı
  (S-A AC-34 durum süzgeci, S-B AC-12 istemci eşlemesi, S-C AC-11 biçim, S-D AC-11 katalog, S-E AC-34 tekilleştirme, S-F CT kararı 1
  Failed satırı, S-G DL-2 düşük bulgusu yeniden deneme): her birinde adı verilen test kırmızı oldu, geri alınınca yeşile döndü,
  ağaç temiz kaldı.
- **Önceki koşu `kabul-02/kanit-02`** (aynı ağaç): 21/22; Inventory'de iki zamanlama testi (`AC71_ii_a`,
  `RecallCustomerDirectoryTests.Budget_on_the_host_screen…`) yük 31 altında düştü. DL-3 Inventory'ye dokunmaz; AC71_ii_a DL-2 ve
  DL-4 kabullerinde de yük altında düşmüş, tek başına 10/10 geçmişti (`dl4/kabul-01/kanit-02`). Ham çıkışı 1 olan kayıt kanıt
  sayılmadığı için tam koşu `kanit-03` olarak tekrarlandı.
- **kabul-01 kanıtı** (`kabul-01/kanit-01`, 22/22, taban `5e0fa0f0a`) geçmiş olarak durur.
- **Düzeltme (dogrulama-01 ORTA):** bitiş adlarının katalog denetimi katılım denetiminden önce koşuyordu; katılmış ve commit olmuş
  komut katalog dışı ad verirse satırı `Abandoned` oluyor, düzenlenmiş komutun `not-enlisted` satırı atlanıyordu. İşçi `c08a8b851`
  ile denetimi katılım ve CT kararı 1 denetimlerinin sonrasına ve yalnız işlem dışı yola aldı; yeni gerçek-Mongo teorisi
  `Enlisted_command_with_an_uncatalogued_ending_name_keeps_its_committed_record` iki olguyla (işçi sabotajı: eski sıra → kırmızı).
  Bağımsız `dogrulama-02.md` tüm yolları okudu: UYGUN.
- **Çalıştırılmış kanıt (paket §18), ortam: `dev`** (yerel geliştirme yığını; Platform 5057 DL-3 dalının koduyla — Platform
  kaynağı tabanla aynı —, mongod 27017, veritabanı `diten_personalization_dev`). audit-owner'ın sözüyle (CT · Destek aktardı,
  2026-12-24: «Evet, yazılsın»), yalnız bu tek koşu. `kanit-e4-01` (`42daa5cb4`): repoya girmeyen örnek konsol hostu (kaynak
  sha256'ları `001-identity`) işaretsiz bir komutu işlem dışında çalıştırdı; bitiş adları `["Status","Name"]`. Satır koşunun kendi
  geçici mongod'unda `PendingV2`, adlar ordinal `[Name, Status]`; tek dağıtıcı geçişi gönderdi, satır `Delivered`. §8 sorgusu
  (TenantId UUID + EntityType + `Metadata.eventId`): `audit_events`'te **tam bir** kayıt, `Metadata.changedFields = ["Name","Status"]`;
  dev'de bu test türünden toplam kayıt 1. Test işaretleri: uydurma test kiracısı `f003d130-e4e4-4e4e-8e4e-00000000e4e4`,
  `EntityType = Fu03Dl3E4Sample`, `SourceService = fu03-dl3-e4-sample-host`, aktör adı "(TEST)". Başka dev verisi yazılmadı,
  silinmedi. Platform süreci bu koşu için başlatıldı ve PID ile durduruldu. İşlem içi yol (replica set) dev'de değil, kütüphanenin
  gerçek-Mongo testlerinde ölçüldü (AC-12 çökme testi).

## CT teknik kararları (2026-12-24)

1. **CT kararı 1'in neden kodu:** `not-enlisted` kalır. Gerekçe: iki yol da "düzenlenmiş komut işlemine doğru katılmadı" anlamında
   aynı programlama hatasıdır; kütüphane kodu katalogdan muaftır, ayrı kod Platform tarafında yeni bir anlam açmaz.
2. **Katılmış komutun bitişte verdiği adlar:** yazılmaz, yalnız hata logu (paket adları zorunlu tutmaz, kanalları ayırır, G-d).
   Kapalı-başarısız yapılması ya da testle sabitlenmesi açık kalemdir (aşağıda).

## Bilinen, kapsam dışı kalanlar (DL-3'e yüklenmedi)

- **İşlem dışı yolda geçersiz ad:** gövde yazdıktan sonra reddedilir; güvence yalnız "kayıt yok + başarı dönmez" (prompt v1.2 NE (4)
  CT yorumu). Düzenlenmiş komut bu yola giremez (gövdeden önce ret). Gerekirse audit-owner'a "işlem dışı yolda ad kullanılabilir mi"
  sorulur.
- **Düşük bulgular, bir sonraki kütüphane dilimi (DL-6) prompt'unda değerlendirilir:** katılmış komutun bitiş adlarının sessiz düşmesi
  (test ya da ret); commit anında gelen geçici hata sonrası yeniden denemede bayrak davranışı (sürücü 2.27 ölçülmedi); düzeltmenin
  test edilmemiş iki yan yolu (katıldı + DeclareNoChange + geçersiz ad; işaretsiz + katılmış + geçersiz ad) ve iki güncel olmayan
  belge yorumu (`CentralAuditCommandRunner.cs:25-27`, `CentralAuditRecorder.cs:287-290`); `Changed_field_not_in_the_catalog…`
  içindeki anlamsız `DoesNotContain("Name,")` iddiası.
- **Sahip sorusu (DL-2'den açık):** kiracı kapsamı çözülmemiş düzenlenmiş komut (paket :372/:377) bu dilimde değişmedi.
- **Birleştirme sırası:** DL-4 (#573) önce birleşti; çakışma bu kayıtta çözüldü ve kanıt birleşik ağaçta yeniden koşuldu.

Bu kayıt commit'ten sonra değiştirilmez.
