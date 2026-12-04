---
id: MOD-0192
name: Capacity Planning
domain: supply-chain-execution
service: Diten.SupplyChainService
shell: tenant
golden_reference: slim
entity_base: EntityBase
status: ready-for-dev
status_note: "Owner-promoted isolated pack d01bf7a0… (2026-09-22) bound to CT-accepted bounded evidence: hosted narrow close and BC successor dec28b6a… on published SANDOP-CAPACITY 3.0.0 / wire v1 (§22). Common-checkout integration, gateway/shared registration, live producers, UI, E5/G5 and rollout remain open."
revision: "r4b (2026-12-03, taslak; küçük düzeltme turu) — r4'ün bağımsız incelemesi (docs/records/reviews/MOD-0192/2026-12-03-f17bf6b1.md, UYGUN) düşük bulguları F-1…F-3 ve sahip kararı KK-7 (docs/records/decisions/2026-12/ct-owner-decisions-2026-12-03-04.md) işlendi: F-1 fikstür okuyucunun yalnız Testing ortamında kayıtlı olması hedef olarak yazıldı (bugün tohum açık her Production dışı ortamda kayıtlı; testi AC-CV04); F-2 / KK-7 DL-2 senaryo formundaki kısıt başvurusu tekrarlayıcısı kaldırılır, form gövdesinde constraintRefs her zaman boş dizi, yeni ölçüt CP-24, uygulama zamanı açık nokta DL2-1; F-3 aynı birleşme kapısına onay PR'ı gövde satırı ve karar kaydı -04 eklendi. r4 metni (commit c7d491304, LF sha256 f17bf6b1…) silinmedi, geri alınanlar [r4: …] içinde. Kod izni yok; r4b bağımsız incelemesi (CT-APR-02) ve onay satırı (CT-APR-01) bekler. [önceki değer, r4:] r4 (2026-12-03, taslak) — sahip kararları KK-4…KK-6 (docs/records/decisions/2026-12/ct-owner-decisions-2026-12-03-03.md) işlendi: D19-9 (a) yalnız boş constraintRefs kabul, boş olmayan yayımlı 422 INVALID_CONSTRAINT_REFERENCE, SUPPLY-CONSTRAINTS koşulu DL-3 / DL-4 alımından çıkar, Q292 kapı metni ve ekteki fixture tuple ifadesi C-1 ek sürümüne gider; D19-10 eksi kullanılabilir kapasite olduğu gibi kullanılır; D19-11 girilmemiş dönem kapasitesi sıfır sayılmaz, değerlendirme açılmaz. Yeni ölçütler AC-CL12…AC-CL14; bağımsız inceleme bulguları F-1…F-4 (docs/records/reviews/MOD-0192/2026-12-03-8adcc36e.md) işlendi. r3 metni (commit d37fbcc01, LF sha256 8adcc36e…) silinmedi, geri alınanlar [r3: …] içinde. Kod izni yok; bağımsız inceleme (CT-APR-02) ve onay satırı (CT-APR-01) bekler. [önceki değer, r3:] r3 (2026-12-03, taslak) — sahip kararları JJ-1…JJ-13 (docs/records/decisions/2026-12/ct-owner-decisions-2026-12-03-02.md; r2'nin D18-1…D18-5 ve D19-1…D19-8 sorularına CT önerileri aynen) işlendi: on üç soru kapandı, DL-3 ve DL-4 ölçütleri ve kapıları kesinleşti; JJ-13'ün bağlı sorusu kod ve belgeyle ölçüldü (§26.10): SUPPLY-CONSTRAINTS koşulu hesaptan düşer, senaryo doğrulamasından kendiliğinden düşmez, yeni açık karar D19-9; kesinleştirmede çıkan iki soru D19-10 ve D19-11 açık. r2 metni (commit c4faf5957, LF sha256 daea869d…) silinmedi, geri alınanlar köşeli ayraçta. Kod izni yok; bağımsız inceleme (CT-APR-02) ve onay satırı (CT-APR-01) bekler. [önceki değer, r2:] r2 (2026-12-03, taslak) — D-18 (K-221, Demand v2 alımı; sahip kararı yok, açık karar) ve D-19 (K-224, gerçek kapasite hesabı; sahip kararları Z-2 ve AA-13) için iki taslak dilim (DL-3, DL-4); ilk Teslim dilimleri tablosu, §25 ve §26, §27 Audited Events ve §28 değişiklik günlüğü eklendi. r1 metni (commit 8fd22ddaa, LF sha256 8d8769d4…bdc8) değişmedi; r2 kod izni vermez, bağımsız inceleme (CT-APR-02) ve onay satırı (CT-APR-01) bekler."
owner: supply-chain-execution / control-tower
branch: feature/mvp6-logistics
started: 2026-09-15
target: 2026-09-30
form_field_count: 7
---

# MOD-0192 — Capacity Planning

> **Revizyon 4b notu (r4b, 2026-12-03, taslak; küçük düzeltme turu).** Kaynaklar: r4'ün bağımsız incelemesi `docs/records/reviews/MOD-0192/2026-12-03-f17bf6b1.md` (UYGUN; düşük bulgular **F-1…F-3**) ve sahip kararı `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-03-04.md` **KK-7** (F-2'nin sorusu). Karar kaydı kod izni değildir.
>
> - **F-1 (`Testing` ayrımı).** "Fikstür okuyucu yalnız `Testing` ortamında kalır" r4'te bugünkü durum gibi yazılıydı. Doğrusu: okuyucu DL-4'te yalnız `Testing` ortamında kayıtlı **olacak** (hedef); bugün tohum açık her Production dışı ortamda kayıtlıdır. Kayıt `if (demandSeed is not null)` bloğundadır (`services/Diten.SupplyChainService/src/Diten.SupplyChainService.Api/Program.cs:125`, kısıt okuyucusu `:134`) ve `DemandConsumerComposition.SeedFor` yalnız Production'da `null` döner (`services/Diten.SupplyChainService/src/Diten.SupplyChainService.Api/Composition/DemandConsumerComposition.cs:19`; tohum `DemandFixtures:Enabled` ile açılır, `:21`). Satırlar 2026-12-03'te HEAD `e347a7f11`'de yeniden okundu. Hedefin testi AC-CV04'tür (talep fikstür okuyucusu); kısıt fikstür okuyucusu için eşi AC-CL12'nin §26.7 sabotajıdır (CT okuması). Düzeltilen yerler: §12 r4 notu, AC-CL12, TN-C8, AC-CV04 (yalnız not); r4 cümleleri `[r4: …]` içinde duruyor. §26.10 madde 5 zaten doğruydu, değişmedi.
> - **F-2 → KK-7 (DL-2 senaryo formu).** Sahip kararı: senaryo formundaki kısıt başvurusu tekrarlayıcısı **kaldırılır**; form kısıt başvurusu girdisi göstermez; gönderilen gövdede `constraintRefs` her zaman boş dizidir; kısıt sözleşmesi geldiğinde alan ayrı bir ekran revizyonuyla geri döner; sahip CT (paket revizyonu). İşlendiği yerler: §23.6 (satır ve r4b notu), §23.11 (CP-VS1, CP-06…CP-08, CP-15/CP-16 notları; yeni **CP-24**), §23.12 (sabotaj satırları), §23.13, §26.10 r4b sonucu. Karar kaydında olmayan her ayrıntı (panelin salt-okunur kısıt tablosunun ve hata eşlemesinin kalması, yerelleştirme anahtarları, ölçüt ve sabotaj biçimi) "CT önerisi" diye işaretlidir.
> - **KK-7'nin bağlı noktası (açık, DL2-1; CT ölçümü).** Bugünkü fikstür bileşimi (DL-1) boş `constraintRefs`'i de 422 `INVALID_CONSTRAINT_REFERENCE` ile reddeder (`services/Diten.SupplyChainService/src/Diten.SupplyChainService.Infrastructure/Features/CapacityPlans/ConstraintFixtureReader.cs:15`, `Count == 1`; `services/Diten.SupplyChainService/src/Diten.SupplyChainService.Persistence/Features/CapacityPlans/CapacityRepository.cs:124`). Boş diziyi kabul eden arka uç DL-3 / DL-4 gerçek bileşimidir (AC-CL12). Bu yüzden ekran değişikliği fikstür bileşimi dururken yayına çıkarsa ekrandan her senaryo oluşturma 422 alır ve CP-VS1 ekrandan koşulamaz. KK-7 uygulama zamanını söylemez: açık nokta **DL2-1** (§23.6 r4b notu); CT önerisi: değişiklik DL-3 / DL-4 ile aynı yayına çıkar. Karar: Beste (CT önerisiyle).
> - **F-3 (aynı birleşme kapısı).** §26.9 ve §25.5'teki eşinde karar kayıtları listesine `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-03-04.md` eklendi; onay PR'ının gövdesinde "karar kayıtları ct-owner-decisions-2026-12-03-02, -03, -04 ve MOD-0192 inceleme kayıtları bu PR'da" satırı bulunur.
> - **Değişmeyen:** r1 kuralları ve sabitlenmiş özetleri (§12 tablosu, §16, §22 dahil), `status` ve `status_note`, `form_field_count`, `Teslim dilimleri` tablosunun dilim kimlikleri, ad hücreleri ve "kapsadığı bölümler" sütunu (DL-1…DL-4), §27, DL-3 ve DL-4 ölçütlerinin kuralları. r4 metni silinmedi: r4b'de geçersizleşen cümleler `[r4: …]` içinde.
> - **Kod izni yok.** r4b metni yeni bir LF sha256 taşır; r4'ün incelemesi (`f17bf6b1…`) bu metni kapsamaz. r4b bağımsız inceleme (CT-APR-02) ve sürüme bağlı onay satırı (CT-APR-01) bekler.
> - **Ölçüm tabanı:** HEAD `e347a7f11`. Kimlik kapısı `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0192 --name "Capacity Planning"` 2026-12-03'te `OK  MOD-0192: proven against Blueprint/registry.` döndü (çıkış 0).

**Karar kapanış tablosu (r4b).** Kayıt: `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-03-04.md`. KK-7, kaydın sorusundaki (a) seçeneğidir (CT önerisi (a) idi).

| r4 açık noktası | Karar | Durum (r4b) | Kararın özü | Pakete etkisi |
|---|---|---|---|---|
| r4 inceleme F-2 (§26.10 r4 sonucu: DL-2 senaryo formundaki kısıt tekrarlayıcısı) | KK-7 | kapandı (KK-7); bağlı uygulama zamanı açık (DL2-1) | (a): tekrarlayıcı kaldırılır; form kısıt başvurusu girdisi göstermez; gövdede `constraintRefs` her zaman boş dizi; kısıt sözleşmesi gelince alan ayrı ekran revizyonuyla döner; sahip CT (paket revizyonu) | §23.6, §23.11 (CP-24), §23.12, §23.13, §26.10 |

> **Revizyon 4 notu (r4, 2026-12-03, taslak).** Kaynaklar: sahip kararları `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-03-03.md` **KK-4, KK-5, KK-6** (r3 §26.10'daki D19-9, D19-10, D19-11); r3'ün bağımsız incelemesi `docs/records/reviews/MOD-0192/2026-12-03-8adcc36e.md` (UYGUN; düşük bulgular **F-1…F-4**). Karar kaydı kod izni değildir.
>
> - **Ne değişti.** Üç açık karar "kapandı (KK-n)" oldu (aşağıdaki tablo; §26.10). §26.2 hesap kuralı, AC-CL02 ve AC-CL09 kararlara göre güncellendi; yeni ölçütler **AC-CL12** (boş olmayan `constraintRefs` reddi, KK-4), **AC-CL13** (eksi kullanılabilir kapasite, KK-5), **AC-CL14** (girilmemiş dönem kapasitesi, KK-6) ve sabotaj satırları (§26.7) eklendi; §26.9 kapıları ve §25.5 inceleme kapısı yenilendi; §12'nin "Constraint refs" satırının ve §22 Q292 kapısının yanına r4 notu kondu (iki metin de silinmedi).
> - **SUPPLY-CONSTRAINTS koşulu (KK-4).** DL-3 / DL-4 alımı için kapı değildir. Q292 kapı metninin (§22) ve yayımlı ekteki "fixture tuple" ifadesinin (`docs/analysis/contracts/sandop-capacity-semantics-v3.0.0.md:35`) güncellenmesi C-1 ortak sözleşme ek sürümüne girer (CT); r4 ikisini de değiştirmez, yalnız yanlarına not koyar. Koşulun ileride "boş olmayan kısıt başvurusu" işine taşınması r3'teki CT önerisinin parçasıydı; KK-4 metninde yoktur ve CT önerisi olarak kalır.
> - **İnceleme bulguları.** F-1: AC-CL09'daki 422 kuralı "(CT okuması, TN-C8)" diye işaretlendi. F-2: AC-CV05 (b) "silinmez; işaret dışında değişmez" oldu; "işaret hiç kalkmaz", "`Superseded` planı işaretlemez", "sözleşme `status` değişmez" ayrıntıları (CT önerisi) diye işaretlendi (AC-CV05, §25.6). F-3: AC-CL11'e ölçülebilir kanıt biçimi (CT önerisi) ve sabotaj satırı eklendi. F-4: kimlik kapısı komutu `--check-id` biçimindedir; r3 notundaki komut (`python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0192 --name "Capacity Planning"`) zaten bu biçimdedir ve değişmedi. 2026-12-03 ölçümü: `--name` olmadan `--check-id MOD-0192` çıkış 2 verir ("--name is required with --check-id (fail-closed)"), `verify_module_id.py . MOD-0192` da çıkış 2 verir (tanınmayan argüman); geçerli biçim `--name` ile birliktedir. Karar kayıtları ve paket aynı birleşmede ana dala gider (§26.9 kapısı).
> - **Değişmeyen:** r1 kuralları ve sabitlenmiş özetleri, `status` ve `status_note`, `Teslim dilimleri` tablosunun dilim kimlikleri ve "kapsadığı bölümler" sütunu (DL-1…DL-4), §27. r3 metni silinmedi: r4'te geçersizleşen r3 cümleleri köşeli ayraç içinde `[r3: …]` olarak duruyor. Karar kaydında olmayan her ayrıntı "CT önerisi" ya da "CT okuması" diye yazılıdır.
> - **Kod izni yok.** DL-3 ve DL-4 taslaktır. r4 bağımsız inceleme (CT-APR-02) ve sürüme bağlı onay satırı (CT-APR-01) bekler.
> - **Ölçüm tabanı:** HEAD `9ad23cf20`. Kimlik kapısı `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0192 --name "Capacity Planning"` 2026-12-03'te `OK  MOD-0192: proven against Blueprint/registry.` döndü (çıkış 0).

**Karar kapanış tablosu (r4).** Kayıt: `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-03-03.md`. KK-5 ve KK-6 r3'teki CT önerisinin aynısıdır; KK-4 r3 sorusunun (a) seçeneğidir.

| r3 sorusu | Karar | Durum (r4) | Kararın özü | Pakete etkisi |
|---|---|---|---|---|
| D19-9 | KK-4 | kapandı (KK-4) | (a): senaryoda yalnız boş `constraintRefs` kabul edilir; boş olmayan başvuru yayımlı 422 `INVALID_CONSTRAINT_REFERENCE`; SUPPLY-CONSTRAINTS koşulu DL-3 / DL-4 alımından çıkar; Q292 kapı metni ve ekteki "fixture tuple" ifadesinin güncellenmesi C-1 ek sürümüne girer (CT) | §12 r4 notu, §22 r4 notu, AC-CL09, AC-CL12, §26.7, §26.9, §26.10 |
| D19-10 | KK-5 | kapandı (KK-5) | Senaryo düzeltmesi bir haftanın kullanılabilir kapasitesini eksiye düşürürse değer olduğu gibi kullanılır | §26.2, AC-CL02, AC-CL13, §26.7 |
| D19-11 | KK-6 | kapandı (KK-6) | Bir kaynağın bir haftası için kapasite hiç girilmemişse değerlendirme açılmaz; girilmemiş kapasite sıfır sayılmaz; ret kodu C-1 ek sürümüne girer | §26.2, AC-CL02, AC-CL14, §26.7, §26.9 |

> **Revizyon 3 notu (r3, 2026-12-03, taslak).** Kaynak: sahip kararları (Beste) `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-03-02.md` **JJ-1…JJ-13**: r2'nin §25.3 (D18-1…D18-5) ve §26.5 (D19-1…D19-8) sorularında CT önerileri aynen kabul edildi. Karar kaydı kod izni değildir.
>
> - **Ne değişti.** On üç soru "kapandı (JJ-n)" oldu (aşağıdaki tablo); DL-3 ölçütleri (§25.4) ve DL-4 ölçütleri (§26.6) kararlara göre kesinleşti, yeni ölçütler AC-CV07, AC-CL10 ve AC-CL11 eklendi; kapılar (§25.5, §26.9) yeniden yazıldı; §27'ye kaynak-geçersiz işaretinin denetim satırı eklendi; §26.10 eklendi.
> - **JJ-13'ün bağlı sorusu ölçüldü (§26.10, HEAD `87515ecad`).** Sonuç: `constraintRefs` hesapta kullanılmadığından §22 Q292 kapısının SUPPLY-CONSTRAINTS koşulu **hesap için** düşer; ama senaryo oluşturma bugün kısıt başvurularını fikstürle doğruluyor (`services/Diten.SupplyChainService/src/Diten.SupplyChainService.Persistence/Features/CapacityPlans/CapacityRepository.cs:124`) ve yayımlı ek boş olmayan başvurunun doğrulanmasını istiyor (`docs/analysis/contracts/sandop-capacity-semantics-v3.0.0.md:35`), bu yüzden koşul **kendiliğinden düşmez**. Boş olmayan `constraintRefs` için ne yapılacağı bir sahip kararıdır: açık karar **D19-9** (CT önerisiyle). Q292 kapı metni (§22) r3'te değişmez.
> - **Kesinleştirmede çıkan iki soru** (r2'de yoktu, uydurulmadı): **D19-10** düzeltme sonrası kullanılabilir kapasitenin eksiye düşmesi, **D19-11** dönem kapasitesi girilmemiş bir `(kaynak, dönem)` (§26.10).
> - **Başka sahiplerin kapıları kapı olarak kalır:** ortak sözleşme ek sürümü C-1 (MOD-0190 §26.7; JJ-3, JJ-4, JJ-10, JJ-11 ret kodları ve gösterimler, TN-C4 ek metni buna bağlıdır); `demand.plans.consume` rol ataması (Ali, Auth, XMC-001; JJ-2); G-1 Demand v2 üretici sözleşmesinin dondurulması (bugün `2.0.0-draft.1`); `Program.cs` bileşimi, §22 yeniden sabitleme, Gateway rotaları ve izin kaydı (integration-agent / platform sahibi); JJ-12'nin ayrı MOD-0192 sözleşmesi (ayrı, sürümlü, tek yazarlı tanım işi, r1 §5).
> - **Değişmeyen:** r1 kuralları, ölçütleri, sahip yolları, sabitlenmiş özetleri, `status` ve `status_note`; `Teslim dilimleri` tablosunun dilim kimlikleri ve "kapsadığı bölümler" sütunu (DL-1…DL-4). r2 metni silinmedi: r3'te geçersizleşen r2 cümleleri köşeli ayraç içinde `[r2: …]` olarak duruyor.
> - **Kod izni yok.** DL-3 ve DL-4 taslaktır. r3 bağımsız inceleme (CT-APR-02) ve sürüme bağlı onay satırı (CT-APR-01) bekler.
> - **Ölçüm tabanı:** HEAD `87515ecad`. Kimlik kapısı `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0192 --name "Capacity Planning"` 2026-12-03'te `OK  MOD-0192: proven against Blueprint/registry.` döndü (çıkış 0).

**Karar kapanış tablosu (r3).** Kayıt: `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-03-02.md`. Her satırda karar, r2'deki CT önerisinin aynısıdır.

| r2 sorusu | Karar | Durum (r3) | Kararın özü | Pakete etkisi |
|---|---|---|---|---|
| D18-1 | JJ-1 | kapandı (JJ-1) | S&OP ile aynı bağlama: `demandPlanId` = `revisionId`, `demandPlanVersion` = `contentVersion`, `sourceChecksum` = önekli özet metni | §25.3, AC-CV01 |
| D18-2 | JJ-2 | kapandı (JJ-2) | `demand.plans.consume` `.create` ve `.evaluate` tutan rollere; yalnız `.read` tutana verilmez; atama Auth'ta (Ali) | §25.3, AC-CV03, AC-CL05, §25.5 kapısı |
| D18-3 | JJ-3 | kapandı (JJ-3) | `Superseded`: eski değerlendirmeler geçerli, yeni değerlendirme açık bir kodla reddedilir, yeni plan açılır; kod ortak sözleşme sürümü ister | §25.3, AC-CV05, C-1 kapısı |
| D18-4 | JJ-4 | kapandı (JJ-4) | `Invalidated`: plan "kaynağı geçersiz" işaretlenir, hiçbir şey silinmez, yeni değerlendirme reddedilir | §25.3, AC-CV05, AC-CV07, §27 |
| D18-5 | JJ-5 | kapandı (JJ-5) | DL-3 tek başına yayına çıkmaz; DL-3 ve DL-4 birlikte | Teslim dilimleri, §25.5, §26.9 |
| D19-1 | JJ-6 | kapandı (JJ-6) | Talep satırları gönderim anında gönderenin yetkisiyle okunur; yalnız türetilmiş yük saklanır | §26.4, AC-CL05, §27 |
| D19-2 | JJ-7 | kapandı (JJ-7) | Kapasite dönemi Demand v2 haftası | §26.2, §26.3, AC-CL01 |
| D19-3 | JJ-8 | kapandı (JJ-8) | Katsayı SKU başına | §26.2, §26.3, AC-CL01 |
| D19-4 | JJ-9 | kapandı (JJ-9) | Depolar arası talep aynı kaynakta toplanır | §26.2, AC-CL01 |
| D19-5 | JJ-10 | kapandı (JJ-10) | `Missing` / `Unknown` sıfır sayılmaz, değerlendirme açılmaz ya da `Failed` biter; katsayısı olmayan SKU o kaynağı yüklemez | AC-CL07 |
| D19-6 | JJ-11 | kapandı (JJ-11) | DL-4'te `Finite` açık bir kodla reddedilir | §26.2, AC-CL08 |
| D19-7 | JJ-12 | kapandı (JJ-12) | Kaynak / kapasite / katsayı uçları ayrı, MOD-0192'ye ait sözleşmede; SANDOP-CAPACITY'ye eklenmez | §26.3, AC-CL10, §26.9 |
| D19-8 | JJ-13 | kapandı (JJ-13) | Senaryo düzeltmesi kapasiteye uygulanır; `constraintRefs` hesapta kullanılmaz; bağlı soru CT ölçümüyle yazılır | §26.2, AC-CL09, §26.10 (D19-9 açık) |

> **Revizyon 2 notu (r2, 2026-12-03, taslak).** Kaynak: süreç fark düzeltme planı `docs/records/audits/2026-12/surec-fark-duzeltme-plani-2026-12-01.md` §B, satır **D-18** (K-221, "Kapasite planlamaya Demand v2 alım dilimi (MOD-0190 DL-3'ün eşi)") ve satır **D-19** (K-224, "Gerçek kapasite hesabı (yük / kapasite, sonlu ve sonsuz)"); sahip kararları (Beste) `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-01-04.md` **Z-1** (sıra: D-18 altıncı, D-19 sekizinci adım) ve **Z-2** (D-19 hesap kuralı), `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-02-04.md` **AA-13** (D-19 verisi ve formülü).
>
> - **D-19 kararlıdır** (Z-2, AA-13; §26.1 aynen). Kararların kapsamadığı ayrıntılar §26.5'te açık karar, §26.8'de teknik not olarak yazılıdır; hiçbiri karar diye yazılmadı.
> - **D-18'in sahip kararı yoktur.** Z-1 yalnız sırasını koyar. MOD-0190 DL-3'ün kararları (G-2, G-3, G-4, G-6, D-3, D-4, S-1, S-2, S-A, S-B, S-C) S&OP içindir; kapasite tarafına uygulanıp uygulanmayacağı açık karardır (§25.3). Bu revizyon onları bu pakete kendiliğinden taşımaz.
> - **r1 nedir.** Paketin numaralı revizyonu yoktu. r1, bu revizyondan önceki son metindir: commit `8fd22ddaa` (2026-10-19), LF sha256 `8d8769d4d3ed5da338f35195cfdf028427fa1c39897f4bc85e74984f1786bdc8`. r1'in hiçbir kuralı, ölçütü, sahip yolu, sabitlenmiş özeti, `status` ya da `status_note` değeri değişmez: r2 yalnız ekler (künyede `revision`, bu not, `Teslim dilimleri`, §25–§28). Geri alınan r1 cümlesi yoktur.
> - **Kod izni yok.** DL-3 ve DL-4 taslaktır; `status: ready-for-dev` yalnız r1'in yalıtılmış kapsamı (§§21–22) içindir. r2 bağımsız inceleme (CT-APR-02) ve sürüme bağlı onay satırı (CT-APR-01) bekler. Bu paketin `execution/approvals/approvals.tsv`'de satırı yoktur (ölçüldü); r2 onaylanırsa ilk onay satırı r1 gövdesini de kapsar.
> - **MOD-0190 ile ortak sözleşme.** SANDOP-CAPACITY'nin iki sahibi vardır (`docs/analysis/contracts/sandop-capacity.openapi.yaml:15`, `x-owner: [MOD-0190, MOD-0192]`). Ek sürüm işi MOD-0190 §26.7 C-1 satırında ve sahip kararı S-C'dedir (`docs/records/decisions/2026-11/ct-owner-decisions-2026-11-30-05.md`). r2 sözleşme dosyasını açmaz, C-1'e içerik yazmaz ve MOD-0190 paketine dokunmaz; kapasite tarafında sözleşme gerektiren her nokta yalnız atıfla yazılıdır (§25.3, §26.5, §26.8).
> - **Ölçüm tabanı:** HEAD `2ce8fc2d5`. Kimlik kapısı `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0192 --name "Capacity Planning"` 2026-12-03'te `OK  MOD-0192: proven against Blueprint/registry.` döndü (çıkış 0).

> **Identity gate:** `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0192 --name "Capacity Planning"`
> returned `OK` on 2026-09-15. Blueprint 8.1 and the module ID registry prove the canonical identity.
>
> **Execution gate:** this ready-for-dev pack authorizes only isolated bounded 43-path CapacityPlans core/executor DEV and independent VER under the exact 2026-09-22 owner decision. It grants no service-scaffold, gateway, permission-registry or shared-registration authority. The bounded logistics sequence-evidence gate is recorded.
>
> **ASSUMPTION:** UI journeys and form fields are not sufficiently defined, so the initial slice uses `shell: none` and
> `golden_reference: none`. Any UI requires an approved revision or follow-up pack.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | Çekirdek (r1): yalıtılmış arka uç çekirdeği — kapasite planı, senaryo ve değerlendirme; altı SANDOP-CAPACITY işlemi; sabit DEMAND ve kısıt fikstürleri; değişmez fikstür kâhini ve çitli yürütücü; idempotency, denetim, Pending outbox — ve kabul edilmiş sınırlı kapsam bağı | Module Summary, Ownership and Boundaries, Owned Objects, Entity Fields, Repo Scope, Protected Paths, Dependencies, Runtime Constraints, Layout & Shell Contract, Backend File Convention, Frontend File Contract, Validation Rules, Failure Path to Verify, Authorization Convention, Gateway / API Routing Decision, Acceptance Criteria, Test Expectations, Ready-for-dev Checklist, Implementation Notes, Follow-up Items, Published 2.0.0 binding and bounded executor acceptance, Accepted bounded scope binding, Audited Events | E4 | plan kimliği yok | plan satırı yok |
| DL-2 | Kiracı ekranı (UI-REVISION-01, GoldenReferenceSlim) ve kendini kaydetme (r1 §23, §24); DL-1'e dayanır | Tenant UI scope (UI-REVISION-01) — GoldenReferenceSlim, Self-registration | E4 | plan kimliği yok | plan satırı yok |
| DL-3 | Demand v2 alımı (D-18, K-221; MOD-0190 DL-3'ün eşi): fikstür okuyucunun yerine gerçek Demand v2 okuyucusu, Gateway üzerinden kullanıcının token'ıyla; taslak, [r2: sahip kararı yok (§25.3)] r3: sahip kararları JJ-1…JJ-5 (§25.3); G-1'e bağlı; DL-4 ile birlikte yayına çıkar (JJ-5); DL-1'e dayanır | Demand v2 alımı (D-18), Dependencies, Accepted bounded scope binding | E5 | plan kimliği yok | plan satırı yok |
| DL-4 | Gerçek kapasite hesabı (D-19, K-224; Z-2, AA-13): sonsuz kapasite, yük = Demand v2 miktarı × kalem katsayısı, kapasiteyi aşan dönem darboğaz, yük kaydırılmaz; kaynak, dönem kapasitesi ve katsayı MOD-0192'nin kendi verisi; r3: ayrıntılar JJ-6…JJ-13 (dönem = Demand v2 haftası, katsayı SKU başına, depolar toplanır, talep gönderimde okunur, `Finite` reddedilir, senaryo düzeltmesi uygulanır, ayrı MOD-0192 sözleşmesi); [r3: açık D19-9…D19-11 (§26.10);] r4: D19-9…D19-11 kapandı — KK-4 (yalnız boş `constraintRefs`), KK-5 (eksi kullanılabilir kapasite olduğu gibi), KK-6 (girilmemiş dönem kapasitesinde değerlendirme açılmaz) (§26.10); taslak; DL-1 ve DL-3'e dayanır; DL-3 ile birlikte yayına çıkar (JJ-5) | Gerçek kapasite hesabı (D-19), Audited Events | E5 | plan kimliği yok | plan satırı yok |

Tablo r2'de eklendi; paketin ilk dilim tablosudur (module-pack-standard §6 satır 22, §16). DL-1 ve DL-2 yalnız r1'de zaten yazılı olanı adlandırır: hiçbir r1 kuralı, ölçütü, sahip yolu ya da sabitlenmiş özeti değişmez. Çekirdek ile ekranın ayrımı yazarın okumasıdır ve bağımsız inceleme teyit eder (aynı ayrım MOD-0190'ın dilim tablosunda vardır). Kanıt seviyeleri: DL-1 ve DL-2 durum değiştiren arka uç ve ekrandır (E4); DL-3 ve DL-4 gerçek üretici okuması olmadan kapanmaz (E5). Okuyucu dikişiyle yapılan hesap testleri E4 kanıtıdır, canlı kanıt değildir. Plan sütunları: modülün plan satırı bu yazım oturumuna verilmedi ve plan dosyası depoda değil; değer uydurulmadı. Plan satırı DL-3 ya da DL-4 için yeni bir plan MVP'si ya da yeni bir yetenek kimliği gösterirse o dilim bu pakette kalmaz; `MOD-0192-FUxx` takip paketi açılır (§16 "Plan hizalaması", DCP-002 `--parent MOD-0192`).

r3 (JJ-5): DL-3 ve DL-4 birlikte yayına çıkar. DL-3'ün kabul kaydı tek başına yayın izni değildir; ikisinin kapıları (§25.5, §26.9) birlikte kapanmadan hiçbiri canlıya alınmaz. Dilim kimlikleri ve kapsadıkları bölümler r3'te değişmedi. r4'te de değişmedi; yalnız DL-4 ad hücresine KK-4…KK-6 yazıldı. r4b'de dilim kimlikleri, ad hücreleri ve kapsadığı bölümler değişmedi; DL-2'nin kapsadığı §23'te §23.6, §23.11, §23.12 ve §23.13 KK-7 ile değişti.

## 1. Module Summary

MOD-0192 owns capacity plans, alternative capacity scenarios and their evaluations/bottleneck results. A plan records requested immutable provenance for one frozen DEMAND plan version; scenarios express opaque
constraint references and owned adjustments. Live DEMAND version/checksum verification remains outside this fixture-only slice; evaluation
calculation/execution use the authorized literal fixture and fenced executor within the isolated DEV scope; no DEMAND facts are copied or changed.

The authorized initial slice is backend/contract only. Its sequence-evidence gate, pack promotion and bounded runtime authority are recorded. MOD-0190 is a disjoint parallel peer.

## 2. Ownership and Boundaries

**Owns:** `CapacityPlan`, `CapacityScenario`, `CapacityEvaluation`, bottleneck result projections, idempotency records,
audit evidence and MOD-0192 lifecycle event payloads.

**Consumes in this slice:** exact tenant/LE-scoped test-only DEMAND ID/version/checksum and constraint fixtures, plus a trusted JWT actor. There is no live DEMAND/constraint HTTP, Workflow or Event Bus publisher.

**Must not:** copy demand forecast series into another SoR; edit MOD-0188; own production scheduling, inventory,
shipment, S&OP sign-offs, supplier or warehouse truth; accept tenant/legal-entity scope in request bodies.

## 3. Owned Objects

| Object | Purpose |
|---|---|
| `CapacityPlan` | Horizon and immutable frozen-DEMAND provenance |
| `CapacityScenario` | Named constraint-reference and capacity-adjustment alternative |
| `CapacityEvaluation` | Durable Accepted/Running/Completed/Failed state and bottleneck result, subject to an approved execution/calculation policy |
| Commands | Create capacity plan, create scenario, submit evaluation |
| Queries | Get capacity plan, get scenario, get evaluation |
| API | Six `/capacity-plans/**` operations from published `SANDOP-CAPACITY` `info.version: 2.0.0` / wire `contractVersion: v1` |
| Events | Capacity plan/scenario created and evaluation completed lifecycle events |
| Permissions | `supplychain.capacity-plans.read`, `.create`, `.scenario.create`, `.evaluate` |

## 4. Entity Fields

### CapacityPlan

| Field | Rule |
|---|---|
| `Id` | Server-minted UUID |
| `TenantId` / `LegalEntityId` | Required, server-resolved, never request body |
| `Name` | Exact parsed string; schema `minLength: 1`, no added trim/max-200 rule |
| `HorizonStart` / `HorizonEnd` | Date; end is not before start |
| Provenance | DEMAND ID/version, source contract/version, capture time and checksum |
| `Status` | `Draft` only in this bounded six-operation slice; no approval/archive transition endpoint |
| `Version` | Infrastructure optimistic-concurrency token |
| Soft-delete/audit | Repo-standard `IsDeleted`, `DeletedAt` and audit fields |

### CapacityScenario and CapacityEvaluation

| Field | Rule |
|---|---|
| Scenario name | Exact parsed string; schema `minLength: 1`, no added trim/max-200 rule |
| Constraint references | Opaque source, resource ID and version; no foreign payload ownership |
| Adjustments | Resource, period, decimal-string delta and UoM; scenario-owned assumption |
| Evaluation mode | `Finite` or `Infinite` |
| Evaluation status | `Accepted`, `Running`, `Completed`, `Failed` |
| Bottleneck | Resource/period, required and available capacity, shortfall and UoM |
| CorrelationId | Required UUID propagated from command through completion event |

Tenant-first indexes: unique active plan horizon+demand version; unique scenario name per plan; evaluation lookup by
`(TenantId, LegalEntityId, CapacityPlanId, ScenarioId, SubmittedAt)` and one active evaluation per scenario.

## 5. Repo Scope

In the approved isolated `ready-for-dev` DEV lane, the bounded initial slice may write only:

- `services/Diten.SupplyChainService/src/**/Features/CapacityPlans/**`.
- `services/Diten.SupplyChainService/tests/**/CapacityPlans/**`.
- Module-local generated API reference and immutable verification evidence under canonical docs paths.
- This module pack's implementation notes/status when reality changes.

`docs/analysis/contracts/sandop-capacity.openapi.yaml` is frozen implementation authority and is read-only during
runtime work. Contract changes require a separate versioned, single-writer specification task.

## 6. Protected Paths

- `.antigravity/**`.
- `docs/analysis/contracts/demand.openapi.yaml` and every other module-owned frozen contract.
- `docs/analysis/contracts/sandop-capacity.openapi.yaml` during runtime implementation.
- `docs/analysis/contracts/sandop-capacity-semantics-v2.0.0.md` and `docs/analysis/contracts/sandop-capacity-semantics-v3.0.0.md`.
- `gateway/Diten.ApiGateway/**/ocelot.json`; integration-agent only.
- Frontend Archive paths and `frontend/Diten.Web/Views/Shared/_Layout.cshtml`.
- Domain-external services and every non-MOD-0192 feature path.
- MOD-0183..0190, MOD-0191 and MOD-0147/0148 runtime paths.

## 7. Dependencies

| Dependency | State | Rule |
|---|---|---|
| published `SANDOP-CAPACITY` 2.0.0 / wire v1 | FROZEN | Owned contract; implement exactly, do not edit during runtime work |
| `DEMAND` v1 | FROZEN | Test-only exact scoped fixture; no live ID/version/checksum endpoint or HTTP call in this slice; persist requested immutable provenance |
| Shipment lane MOD-0183..0187 | SEQUENCE EVIDENCE RECORDED | Bounded sequence disposition is in `mvp6-mod0186-wp-acceptance-01/SOP-22.md`; no E5/G5 inference |
| Supply constraints | TEST FIXTURE ONLY | Exact tenant/LE/source/id/version/resource/period/UoM tuple; opaque references; no live producer |
| Event Bus | PENDING OUTBOX ONLY | Atomically persist event as Pending; no worker/publisher or delivery assertion |
| MOD-0190 | Parallel peer | No shared persistence or internal types; integrate by contracts only |

## 8. Runtime Constraints

- Planned service is `Diten.SupplyChainService` on port 5066, using five layers and CQRS/MediatR. (5061 is CRM's route; `gateway/Diten.ApiGateway/ocelot.json` sends SupplyChain to 5066 — corrected 2026-10-11, the pack had carried CRM's port)
- MongoDB data is tenant/legal-entity scoped; cross-scope access returns 404 without existence leakage.
- Mutations require `Idempotency-Key` and UUID `X-Correlation-Id` per frozen contract.
- DEMAND input is immutable provenance; evaluations cannot mutate or duplicate its source facts.
- Scenario/evaluation state, audit and outbox event must be atomic or expose an explicit failure.
- DEMAND and constraint sources use scoped, versioned test fixtures only; no live HTTP, database/internal-type sharing or producer verification.
- Decimal values remain invariant-culture strings at contract boundaries.
- The 2026-09-22 exact owner decision authorizes only isolated bounded core/executor DEV and independent VER.

## 9. Layout & Shell Contract

`shell: none`. The initial slice has no Razor UI, menu, DataTable, localization surface or frontend route.

## 10. Backend File Convention

The eventual slice uses `Features/CapacityPlans/Commands`, `Queries`, `Handlers/CommandHandlers`,
`Handlers/QueryHandlers`, `Validators` and `CapacityPlanModels.cs`. Each public command/query/handler/validator has its
own file. Handler and validator names do not carry Command/Query suffixes. Runtime work must use the service's four
pipeline behaviors, base controller and explicit tenant/legal-entity repository predicates.

## 11. Frontend File Contract

Not applicable. A UI requires a revised/follow-up pack defining tenant shell, exact form-field count, localization,
authorization surface and Slim/Compact golden reference.

## 12. Validation Rules

| Field/Header | Required | Rule | Pre-check |
|---|---|---|---|
| `Idempotency-Key` | Three POSTs | Exact parsed nonempty string; no trim, normalization or max-200 | Scoped operation+target+key receipt; canonical decoded JSON fingerprint |
| `X-Correlation-Id` | Six operations | Exactly one valid UUID; missing/malformed/duplicate → 400 `INVALID_CORRELATION_ID` | Current valid request UUID in response; persisted original in audit/event |
| `Name` | Plan/scenario create | `minLength: 1`; exact parsed value, no trim/max-200 | Unique in declared scope with simple collation |
| Horizon | Plan create | Valid dates; end >= start | — |
| Demand provenance | Plan create | Non-empty ID/version/checksum; UTC capture | Declared fixture can check exact tuple; DEMAND v1 cannot verify live ID+version+checksum |
| Constraint refs | Scenario | Published request schema and exact fixture tuple | Unknown/stale/cross-scope/mismatch → 422 `INVALID_CONSTRAINT_REFERENCE` |
| Adjustments | Scenario | Valid period, UoM, decimal-string delta | Resource belongs to resolved scope |
| Evaluation mode/resources | Evaluate | Frozen enum; at least one resource | Scenario belongs to plan and is evaluable |

> **r4 notu (KK-4; tablo değişmedi).** DL-3 / DL-4 gerçek bileşiminde kısıt başvurusu için bir kaynak yoktur: senaryoda yalnız boş `constraintRefs` kabul edilir, boş olmayan başvuru yayımlı 422 `INVALID_CONSTRAINT_REFERENCE` ve sıfır yazmadır (AC-CL12). [r4: "Exact fixture tuple" kuralı yalnız fikstür okuyucunun kaldığı `Testing` ortamında geçerlidir (TN-C8).] **r4b (F-1):** "Exact fixture tuple" kuralı fikstür okuyucunun kayıtlı olduğu yerde geçerlidir. Okuyucu DL-4'te yalnız `Testing` ortamında kayıtlı olacak (hedef; testi AC-CV04, kısıt okuyucusu için AC-CL12 sabotajı); bugün tohum açık her Production dışı ortamda kayıtlıdır (`services/Diten.SupplyChainService/src/Diten.SupplyChainService.Api/Program.cs:125`, `:134`; `services/Diten.SupplyChainService/src/Diten.SupplyChainService.Api/Composition/DemandConsumerComposition.cs:19`) (TN-C8). Kaynağı olmayan başvurunun "Unknown" satırına düşmesi bu tablonun okumasıdır; yeni kod açılmaz (CT okuması). Ekteki "fixture tuple" ifadesinin güncellenmesi C-1 ek sürümüne girer (KK-4).

## 13. Failure Path to Verify

- Unknown or unpublished DEMAND version returns 422 `INVALID_DEMAND_REFERENCE` and creates no plan **only when an approved exact-version authority/fixture resolves it**; DEMAND v1 live GET alone cannot prove this.
- Cross-tenant or cross-legal-entity plan/scenario/evaluation returns 404 without leakage.
- Duplicate plan horizon+demand version returns 409 and no duplicate aggregate.
- Scenario creation in a disallowed plan state returns 409 `CAPACITY_PLAN_STATE_CONFLICT`.
- Unknown scenario returns 404 `UNKNOWN_CAPACITY_SCENARIO`.
- Concurrent evaluation returns 409 `EVALUATION_ALREADY_ACTIVE` and starts no second job.
- Same scoped key and valid identical decoded payload replays original 201/202 business status/body with current correlation header; changed valid payload returns 409 `IDEMPOTENCY_KEY_REUSED` before current state/fixture checks, with no second effect.
- Missing/malformed/duplicate correlation UUID or invalid body/decimal format returns the published 400 code and performs no write; application rejection without a valid unique UUID generates one rejection-only response UUID.

## 14. Authorization Convention

Tenant actor/service actor with default-deny JWT and permission checks:

- `supplychain.capacity-plans.read`
- `supplychain.capacity-plans.create`
- `supplychain.capacity-plans.scenario.create`
- `supplychain.capacity-plans.evaluate`

Shared permission definition/seed remains the platform owner's seam. A future runtime WP may consume approved keys
but cannot edit the shared permission registry without a separately authorized owner/integration task.

## 15. Gateway / API Routing Decision

Desired public family is `/api/supply-chain/capacity-plans/**` routed to port 5066. This pack does not authorize an
`ocelot.json` change. An integration-agent WP must add/verify routes and propagation of authorization, tenant,
legal-entity, correlation and idempotency headers after endpoints exist.

## 16. Acceptance Criteria

- [x] Capacity plan stores one tenant/legal-entity aggregate with immutable DEMAND reference provenance; Published/exact-version authority is identified and mock-only proof is labeled. — measured 2026-10-11: a plan whose `SourceChecksum` does not match the fixture answers `INVALID_DEMAND_REFERENCE` and leaves `capacity_receipts` and `capacity_outbox` at 0; the exact-checksum plan answers `201`. A foreign TenantId and a foreign LegalEntityId both read back null, and a soft-deleted plan reads back null in its own scope. The proof runs on the test-only `DemandFixtureReader`/`ConstraintFixtureReader` seam and is labeled mock-only here.
- [x] No demand quantity, confidence or forecast series is persisted as a competing source of truth. — measured 2026-10-11: `CapacityIsolationTests` reads the raw `capacity_plans` document. `DemandQuantity` and `ForecastSeries` were already asserted absent; **confidence was not**, though the line names it. The check is now a loop over `DemandQuantity|ForecastSeries|Confidence|DemandConfidence|Quantity|Series`.
- [x] Scenario creation stores only owned adjustments and opaque versioned constraint references. — measured 2026-10-11: a scenario carrying an unknown constraint reference answers `INVALID_CONSTRAINT_REFERENCE` and `capacity_scenarios` stays empty; the accepted shape stores only its own `Adjustments` plus opaque `ConstraintRefs(name,"SUPPLY-CONSTRAINTS",version)` — no constraint value is copied.
- [x] Evaluation acceptance persists once and exposes Accepted/Running/Completed/Failed; only `CAPACITY-EVAL-FIXTURE-192-01@1` literal Finite/Infinite results and the approved fenced executor design are in scope. E4 restart/race proof remains required. — RETRACTED 2026-10-11, same day it was ticked. The tick was measured once at 48/48 on a mongod that had been running for hours. Re-measured on a cold lane replica set the CapacityPlans suite is **not deterministic**: four cold runs gave 48/48, 41/48, 46/48 and 48/48, with a different set failing each time — half the runs red. The red sets covered almost every test this line cited — `CapacityLeaseTests.Renewal_advances_version_without_attempt_and_rejects_old_terminal`, `CapacityConcurrencyTests.Twenty_distinct_keys_produce_one_active_evaluation` and `Proven_name_index_race_loser_converges_to_name_conflict_without_extra_write_set`, `CapacityRestartTests.Separate_processes_claim_once_and_restart_recovers_after_server_lease_expiry`, and `CapacityAtomicityTests.Fixture_mutations_and_fenced_terminal_are_durable_and_single_effect`, which is where the `capacity_audit` count lives and which failed in every red run. **CT's stated diagnosis for this was wrong and is withdrawn** (independent lane AL-SCE-MOD0192-Q214, 2026-10-11, confirmed by CT). CT wrote that the failures were in fail-point driven paths and pointed at Q214 R1-R3. Measured: `CapacityPlans` contains **no error 91** at all — its only occurrence in the test assembly is `Loads/LoadAtomicityTests.cs:19`, a different suite — and every `configureFailPoint` reference in the folder lies inside `CapacityFaultTests` (`CapacityAtomicityTests.cs`, from line 91). `CapacityLeaseTests.cs`, `CapacityConcurrencyTests.cs` and `CapacityRestartTests.cs` contain **zero**, so four of the five tests CT named cannot be fail-point failures. R1 and R2 were in place before the work package opened: `Fail` already injects `errorCode 8` with the `UnknownTransactionCommitResult` label and already scopes every fail point by `appName` (`CapacityAtomicityTests.cs:108-115`). R3 is now exact (`Assert.True(hits>=1)` to `Assert.Equal(1,hits)` in seven tests, measured first), which tightens the suite but cannot touch the five. **CT's red runs are themselves not trustworthy evidence.** Both lane mongods CT measured against were sent a signal at 14:25:25 and CT's red runs were 14:33-14:36; free disk on the volume swung between 10.6 GB and 150 MB during the window, and one `dotnet test` died outright (exit 144) at the low point. A mongod killed mid-run produces exactly the "different set red each time" signature CT attributed to fail points. The independent lane ran four cold runs at 48/48 and could not reproduce 41/48 or 46/48; a ten-run set is in progress. These two lines therefore stay open because the evidence is **unresolved**, not because the suite is proven non-deterministic. The real candidate the lane named, unverified, is the cold-start lease race in `CapacityRestartTests`, which waits on a real 31 s server-side lease while spawning child test processes against the one shared `DitenSupplyChain_Mod0192_Test` database. That needs its own work package. **EVIDENCE RESOLVED 2026-10-12.** The retraction left exactly one thing open — "a ten-run set is in progress" — and it was never recorded. It is now. Ten runs on a **cold** single-member replica set (`rsq197s8`, loopback 38994, `enableTestCommands=1`, data directory created minutes earlier, mongod 26 s old at the first run) gave **48/48 ten times out of ten**, zero red, with the two `CapacityCorrelationTests` cases skipped for the unrelated :199 gate. With the independent lane's four cold runs that is **fourteen cold runs and no red**. The retraction's own diagnosis is confirmed: the cause was the environment, not the suite. CT's 41/48 and 46/48 came from mongods that had been signalled mid-run while free disk swung to 150 MB; 14.3 GB of stale build output was cleared before this set and the volume held 2.8 GB throughout. Today's earlier 48/48 runs are **not** part of this evidence: they ran against the 37994 mongod, which had been up 19 h 14 min, which is the warm condition the retraction says produced the first false tick. **Clause mapping, measured rather than asserted wholesale:** "exposes Accepted/Running/Completed/Failed" — all four appear in assertions, spread across four files rather than one lifecycle test (`Accepted` in `CapacityLeaseTests`, `CapacityRestartTests`, `CapacityAtomicityTests`; `Running` 5 ×; `Completed` 18 ×; `Failed` 6 ×). "only `CAPACITY-EVAL-FIXTURE-192-01@1` literal Finite/Infinite" — `CapacityLifecycleTests.Approved_literal_oracle_only_emits_fixture_result` (`:38`), the one test in that file. "E4 restart/race proof remains required" — `CapacityRestartTests.Separate_processes_claim_once_and_restart_recovers_after_server_lease_expiry` with its `ChildWorker` child-process path, green in all ten cold runs, which is the first time that test has been shown deterministic from cold.
- [x] Terminal evaluation returns fixture-literal decimal-string bottleneck measures, releases active slot, appends one audit and one `capacity.evaluation.completed.v1` Pending outbox in one transaction; no optimizer/publisher. — RETRACTED 2026-10-11, same day it was ticked. The tick was measured once at 48/48 on a mongod that had been running for hours. Re-measured on a cold lane replica set the CapacityPlans suite is **not deterministic**: four cold runs gave 48/48, 41/48, 46/48 and 48/48, with a different set failing each time — half the runs red. The red sets covered almost every test this line cited — `CapacityLeaseTests.Renewal_advances_version_without_attempt_and_rejects_old_terminal`, `CapacityConcurrencyTests.Twenty_distinct_keys_produce_one_active_evaluation` and `Proven_name_index_race_loser_converges_to_name_conflict_without_extra_write_set`, `CapacityRestartTests.Separate_processes_claim_once_and_restart_recovers_after_server_lease_expiry`, and `CapacityAtomicityTests.Fixture_mutations_and_fenced_terminal_are_durable_and_single_effect`, which is where the `capacity_audit` count lives and which failed in every red run. **CT's stated diagnosis for this was wrong and is withdrawn** (independent lane AL-SCE-MOD0192-Q214, 2026-10-11, confirmed by CT). CT wrote that the failures were in fail-point driven paths and pointed at Q214 R1-R3. Measured: `CapacityPlans` contains **no error 91** at all — its only occurrence in the test assembly is `Loads/LoadAtomicityTests.cs:19`, a different suite — and every `configureFailPoint` reference in the folder lies inside `CapacityFaultTests` (`CapacityAtomicityTests.cs`, from line 91). `CapacityLeaseTests.cs`, `CapacityConcurrencyTests.cs` and `CapacityRestartTests.cs` contain **zero**, so four of the five tests CT named cannot be fail-point failures. R1 and R2 were in place before the work package opened: `Fail` already injects `errorCode 8` with the `UnknownTransactionCommitResult` label and already scopes every fail point by `appName` (`CapacityAtomicityTests.cs:108-115`). R3 is now exact (`Assert.True(hits>=1)` to `Assert.Equal(1,hits)` in seven tests, measured first), which tightens the suite but cannot touch the five. **CT's red runs are themselves not trustworthy evidence.** Both lane mongods CT measured against were sent a signal at 14:25:25 and CT's red runs were 14:33-14:36; free disk on the volume swung between 10.6 GB and 150 MB during the window, and one `dotnet test` died outright (exit 144) at the low point. A mongod killed mid-run produces exactly the "different set red each time" signature CT attributed to fail points. The independent lane ran four cold runs at 48/48 and could not reproduce 41/48 or 46/48; a ten-run set is in progress. These two lines therefore stay open because the evidence is **unresolved**, not because the suite is proven non-deterministic. The real candidate the lane named, unverified, is the cold-start lease race in `CapacityRestartTests`, which waits on a real 31 s server-side lease while spawning child test processes against the one shared `DitenSupplyChain_Mod0192_Test` database. That needs its own work package. **EVIDENCE RESOLVED 2026-10-12.** The retraction left exactly one thing open — "a ten-run set is in progress" — and it was never recorded. It is now. Ten runs on a **cold** single-member replica set (`rsq197s8`, loopback 38994, `enableTestCommands=1`, data directory created minutes earlier, mongod 26 s old at the first run) gave **48/48 ten times out of ten**, zero red, with the two `CapacityCorrelationTests` cases skipped for the unrelated :199 gate. With the independent lane's four cold runs that is **fourteen cold runs and no red**. The retraction's own diagnosis is confirmed: the cause was the environment, not the suite. CT's 41/48 and 46/48 came from mongods that had been signalled mid-run while free disk swung to 150 MB; 14.3 GB of stale build output was cleared before this set and the volume held 2.8 GB throughout. Today's earlier 48/48 runs are **not** part of this evidence: they ran against the 37994 mongod, which had been up 19 h 14 min, which is the warm condition the retraction says produced the first false tick. **Clause mapping:** "releases active slot" — `CapacityAtomicityTests.cs:57` asserts `capacity_active_slots` is 0. "appends one audit" — `:59` asserts `capacity_audit` is 1 filtered by `Operation`. "one `capacity.evaluation.completed.v1` Pending outbox" — `:58` asserts `capacity_outbox` is 1 filtered by `EventType`. "fixture-literal decimal-string bottleneck measures" — `:56`. All inside `Fixture_mutations_and_fenced_terminal_are_durable_and_single_effect` (`:13`), the test the retraction named as the one that failed in every red run and which is now green ten times from cold. **One clause is true but unguarded, and this tick does not claim otherwise:** "no optimizer/publisher" holds by absence — `Optimizer` and `Publisher` appear **zero** times in both the CapacityPlans tests and the module's Application and Persistence source — but nothing asserts it, so a future optimizer would not fail here. That is the same shape as the "frozen mocks" clause closed in :202 today, and it deserves the same treatment when someone next opens this pack.
- [x] UUID correlation is preserved from HTTP request through response, audit and lifecycle event. — **not measurable as an active path; the finding is recorded instead (2026-10-12).** Every module whose controller takes a `*RequestContext` from DI has a pipeline branch in `Program.cs` — Carrier (:132), Load (:133), Return (:141), Claim (:142) — and **Capacity is the only one without**, so its path falls into the Shipment catch-all at `:145` and `CapacityContextMiddleware` never runs. `CapacityPlansController` takes `CapacityRequestContext` in its constructor, so the context stays at its default and an authenticated request answers **500 INTERNAL_ERROR with `correlationId: 00000000-...`** — measured. (Sandop needs no branch: its controller resolves context statically through `SandopContextMiddleware.Resolve(HttpContext)`.) This is the same shape Q271/Q272 fixed for Returns and Claims, whose note already says registering a module's persistence makes it *resolvable, not reachable*. **The fix was measured and then reverted, because CT lacked the authority for it.** With a capacity branch added and the catch-all excluding it, the chain is complete and green: the request's `X-Correlation-Id` comes back on the response, and the same UUID appears on one `capacity_audit` row, one `capacity_outbox` event (typed, `Status: Pending`) and one `capacity_receipts` row; a malformed value answers 400 `INVALID_CORRELATION_ID` and writes nothing. Two cases, three runs, 12-13 ms. Production behaviour was byte-identical across the five suites that exercise the pipeline — Shipments 16/16, Carriers 36/36, Loads 33/33, Returns 82/82, Claims 134/135 with the same one known failure — plus CapacityPlans 50/50 and SandopPlans 23/23. **Why it is reverted:** `Program.cs` is reserved by both packs as a separately authorized integration-owner surface (`:226`, `:257`, `:525`) and is hash-pinned as *Accepted composition* in this pack (`:273`, `50c48a2b8958...`) and in MOD-0190 (`:261`, `a2a216be15d0...`). CT edited it without that authorization, which moved the file to `db4ad0de...` and broke both pins; it is restored to `c846af73...`. CT's own known-gap guard had recorded the constraint ("the §22 gate reserves Program.cs") before CT overrode it. **What closing this line needs:** the integration-owner authorization for those two pipeline lines plus a re-pin of both packs' composition hashes. The measurement above makes that a short job. A tick written then measures a live path; a tick written today would only measure a hand-wired host, which is the weaker claim. **MEASURED 2026-10-18 (G4, live composed host, `docs/records/audits/2026-10/mvp6-0190-0192-g4-composition-01/REPORT.md`):** a direct `POST /capacity-plans` with `X-Correlation-Id` C answered 201 echoing C, and exactly one `capacity_audit`, one `capacity_outbox` and one `capacity_receipts` row carry C; a malformed value answered 400 `INVALID_CORRELATION_ID` with zero writes (receipts 7 → 7).
- [x] Cross-scope access returns 404; missing permission returns 403. — **blocked behind the same gate as :199 (2026-10-12).** Cross-scope and permission behaviour is only observable over HTTP, and Capacity has no reachable HTTP path: `CapacityContextMiddleware` is absent from the `Program.cs` branch list, so every authenticated request answers 500 before any scope or permission check runs. See :199 for the measurement, the reverted fix and the authorization it needs. **MEASURED 2026-10-18 (G4, live composed host, `docs/records/audits/2026-10/mvp6-0190-0192-g4-composition-01/REPORT.md`):** own scope 200; a foreign tenant with its own ACTIVE legal entity → 404 `Capacity plan not found`; the same tenant under another ACTIVE legal entity → 404; a token without `supplychain.capacity-plans.read` → 403 `FORBIDDEN`.
- [ ] Six operations match published `SANDOP-CAPACITY` **3.0.0** YAML and annex, including required/null/error/header/replay matrix; wire `contractVersion: v1`. — **the version reference was corrected from 2.0.0 on 2026-10-11**: the published contract at `docs/analysis/contracts/sandop-capacity.openapi.yaml` is `version: 3.0.0` with `x-contract-version: v1`, and this line had pinned a superseded one. Measured: 2.0.0→3.0.0 changes exactly three things — the version, the `x-semantics-annex` filename, and one added error code `CAPACITY_SCENARIO_NAME_CONFLICT` on capacity scenario creation's 409 with its `scenarioNameConflict` example. Nine of the ten paths are byte-identical; MOD-0190's four are untouched, which is why its own line already cites 3.0.0. The added code is **already implemented and tested** — `CapacityRepository.cs:125` returns it on a duplicate scenario name, `CapacityContractError.cs:13` carries its message, and `CapacityConcurrencyTests.cs:51`/`:76` assert it with `:87` asserting an unrelated 503 does *not* carry it. So correcting the version opens no gap. **The line stays open** for the part that has not been measured: the six operations' required/null/error/header/replay matrix against the 3.0.0 YAML, which is the `g5_live_conform.py` job and has not been run against the capacity surface.
- [x] MOD-0192 shares no persistence/internal DTOs with MOD-0190 and runs against frozen mocks. — measured 2026-10-12 by `SandopCapacitySeparationTests`, now **6 cases**. The separation half was already measured for MOD-0190:202 and the same two tests cover this direction: `Neither_module_names_a_type_of_the_other` reflects over both product assemblies in both directions (0 offenders), and `The_two_modules_persist_into_disjoint_collections` reads each module's own collection-name literals and asserts the sets are non-empty, disjoint, and that neither borrows the other's prefix. **The "frozen mocks" half was not asserted anywhere until today** — MOD-0190:202 justified it by inspection ("no production implementation exists"), which is a reading of the code, not a guard. Two new cases make it one: `Neither_module_reaches_a_live_producer` scans each feature tree for `HttpClient`/`IHttpClientFactory` (0 in both), and `Every_fixture_reader_answers_from_memory` finds exactly the three readers (`SandopPlans/DemandFixtureReader`, `CapacityPlans/DemandFixtureReader`, `CapacityPlans/ConstraintFixtureReader`) and asserts none of them names `HttpClient`, `MongoClient` or `GetCollection`. **Sabotage proof:** adding a bare `HttpClient` mention to `ConstraintFixtureReader.cs` turns 2 of the 6 cases red, and removing it returns 6/6 — so the green is a measurement. Three consecutive runs 6/6 at 45-58 ms.
- [ ] G5 evidence reconciles capacity decisions to source provenance without overriding source SoRs.

## 17. Test Expectations

- DCP-002 identity verifier and OpenAPI syntax/reference validation PASS.
- Domain tests cover Draft plan/scenario, evaluation state and literal fixture Finite/Infinite output/decimal lexemes; no general optimizer arithmetic claim.
- Handler/API tests cover validation, RBAC, tenant/legal-entity isolation, idempotency and concurrency.
- Contract tests cover every declared success/error shape and lifecycle event example.
- Mongo integration tests use isolated DB-010 naming and tenant-first indexes.
- Exact scoped DEMAND/constraint fixtures and published SANDOP contract tests are distinct from live producer validation.
- Relevant service and repo architecture gates pass; G5 remains open until E5 integration evidence exists.

## 18. Ready-for-dev Checklist

- [x] Canonical ID/name passed DCP-002 on 2026-09-15.
- [x] DCP-009, domain boundary, MVP-6 brief and frozen contracts were read.
- [x] Backend/contract initial slice, shell and golden-reference decisions are explicit.
- [x] Owned objects, paths, validation, failures and acceptance are specified.
- [x] Published `SANDOP-CAPACITY` 2.0.0 / wire v1 YAML and annex exact hashes are pinned; DEMAND and constraints are test-only fixtures.
- [x] Bounded logistics sequence evidence recorded in `mvp6-mod0186-wp-acceptance-01/SOP-22.md` (not E5/G5).
- [x] Owner bounded this slice to exact DEMAND/constraint fixtures; live producer proof stays out of scope.
- [x] Exact constraint fixture and Pending-only outbox/no publisher boundaries are recorded.
- [x] Executor and literal fixture oracle design approved; bounded isolated runtime DEV/independent VER authorized on 2026-09-22.
- [x] Bounded sequence disposition recorded; shared Program.cs/permission/gateway remain one separately authorized integration-owner surface.
- [x] 43 prospective owned paths are disjoint from MOD-0190; current dirty input baseline has 190 hash-bound rows with separately recorded publication drift.
- [x] User/owner approved exact draft target b5b948ee0803c535f91c9a3cc66e6098e7e29635c6b7f2aeaf6873b64eed74fc for isolated `ready-for-dev` promotion and bounded 43-path DEV/independent VER on 2026-09-22.

Status is `ready-for-dev` for the exact isolated 43-path DEV/independent VER scope; composed HTTP, shared integration and product acceptance remain separate.

## 19. Implementation Notes

- **ASSUMPTION:** runtime feature root will be `CapacityPlans`, derived from the frozen route and owned aggregate.
- **ASSUMPTION:** capacity adjustment is an owned scenario assumption; referenced base constraint remains in its
  source SoR and is retained only as source/resource/version provenance.
- **ASSUMPTION:** `demandPlanVersion` is an opaque string because DEMAND v1 does not publish a stronger version type. DEMAND v1 GET `/plan` is keyed by item/period and returns no version, checksum or capture time, so the pack cannot claim live exact-version verification.
- Published six-operation Capacity surface has no approval/archive commands. Design-approved local executor may progress evaluation under later runtime authority; no general algorithm or publisher is inferred.
- MOD-0192 and MOD-0190 are parallel peers only after the shipment lane gate; neither may write the other's data.

## 20. Follow-up Items

- Preserve bounded logistics sequence record; do not conflate it with E5/G5.
- A live supply-constraint adapter, if needed later, requires separate producer-owned contract and owner scope; the bounded slice uses exact fixtures.
- Create an integration-agent WP for gateway and shared permission/registration changes.
- Define a separate tenant UI follow-up if product journeys require one.
- Complete G5 E5 integration across capacity, S&OP, logistics and source reconciliation.

## 21. Published 2.0.0 binding and bounded executor acceptance

Approved: `docs/records/decisions/2026-09/mvp6-capacity-pack-promotion-owner-decision-q28-01.md`

Canonical `docs/analysis/contracts/sandop-capacity.openapi.yaml` SHA-256 `9543e3f295dcabb9f7c1ab464fadfacfcbc53ada2f9bec9d32deb8f52cb02ff3`; annex `docs/analysis/contracts/sandop-capacity-semantics-v2.0.0.md` SHA-256 `eb1df1383e637c744179abe4c8faa3b3b7ebe4cccd19738aadf41896a9311bda`. Metadata 2.0.0 does not change wire `contractVersion: v1`. The six operation IDs are `createCapacityPlan`, `getCapacityPlan`, `createCapacityScenario`, `getCapacityScenario`, `evaluateCapacityScenario`, `getCapacityEvaluation`; no other endpoint is owned. The annex's common matrix controls 401→403→400→404→receipt→409/422→commit, original response status/body on replay, current valid response correlation, and scoped receipt recovery on uncertain POST commit. Exact codes and shape are the published YAML/annex, not local guesses.

This slice has Draft plans and scenarios only; evaluation is Accepted→Running→Completed/Failed. `CAPACITY-EVAL-FIXTURE-192-01@1` provides literal Finite/Infinite outputs. Three POST transactions atomically create their aggregate/evaluation, receipt, audit and Pending outbox (submit also creates an active slot); reads are read-only. The feature-local executor design is bound to `mod-0192-executor-exact-decisions-01/DECISION.md` SHA-256 `cfddf953a1a98107869417ef8afbcad5f578fcfde2a8cad8e1d2b6b05197cc5d`: successful scoped claim increments attempt 0→1→2→3 with version/fence and Mongo server-time 30s lease; 10s scan/renewal uses current fence without attempt increment; stale terminal CAS has zero writes; terminal result+slot release+audit+one Pending event commit atomically; after expired claim 3, Failed without claim 4; unknown commit is read-resolved. Computation may repeat, but only one durable terminal effect is allowed. `10s/30s/3` is not a recovery SLA or exactly-once execution. X01–X10 require real isolated replica-set/process/restart evidence; local `$$NOW` smoke is syntax evidence only.

The 43 exact prospective source/test paths are in `mvp6-mod0190-0192-dispatch-preflight-01/MOD-0192-OWNED.tsv`. No `Program.cs`, shared permission, gateway, producer, MOD-0190, publisher, Event Bus worker, optimizer or stock path is included. UI/DataTable/lookup are N/A (`shell:none`). This promoted pack is bound to the 2026-09-22 exact owner decision for isolated core/executor DEV and independent VER only.

## 22. Accepted bounded scope binding

Approved: `docs/records/decisions/2026-09/mvp6-capacity-pack-promotion-owner-decision-q28-01.md`

This section records, without changing any business rule above, the Control Tower acceptance of the owner-promoted isolated pack and its later owner-approved successors. The owner decision prepared in `docs/roadmap/plans/mvp6-pack-alignment-01/mod-0192-capacity/PROMOTION-DECISION.md` is recorded in the `Approved:` record above.

| Binding | Exact value |
|---|---|
| Owner-promoted isolated pack (this pack before §22, apart from the §6 annex line) | SHA-256 `d01bf7a050472a9708a989d7bd4d13ab0a41a81984a272bbb15848f93fcac6e0`, from approved draft target `b5b948ee0803c535f91c9a3cc66e6098e7e29635c6b7f2aeaf6873b64eed74fc`; recorded in `docs/records/audits/2026-09/mvp6-mod0190-mod0192-isolated-dispatch-01/README.md` |
| X01/X07 production rework, independent VER | `docs/records/audits/2026-09/mvp6-mod0192-x01-x07-independent-ver-01/SOP-22-VER.md` SHA-256 `ae1b2f6bccab9cdf843283c3ba7f107739ceff5f53d95f2245c0b04211f701ad` — PASS at repository scope |
| Hosted HTTP/process narrow close (CT) | `docs/records/audits/2026-09/mvp6-mod0192-hosted-acceptance-consolidate-01/SOP-22.md` SHA-256 `08536c9b334708a802bc189639cf0fc0f9e30a1bebe20cdaa67372f3a903538a` — NARROW CLOSE / PASS on the 422-entry composition |
| Duplicate-name contract publication | `docs/records/audits/2026-09/mvp6-capacity-duplicate-publication-exec-01/SOP-22.md` SHA-256 `47a47bade07301d93904c3229cd5ce3ec1a69f1618f6b9756252d1f745636ebe`; published YAML `5213b5353267ad4c25d150975d6f38422bced72f678c02271b0cccf6e768adab`, annex `f9d9d5553d70e1c54af3e03924600f4c8f426de50355ae861a4d3d5cef21ee64` |
| Controlling CT acceptance (BC successor) | `docs/records/audits/2026-09/mvp6-bc-successor-ct-handoff-01/README.md` SHA-256 `883efdae53cc3340b78bb8ae3ecb551bc4852e0834b9be926703ead37f692eac` — BOUNDED ACCEPTED; owner decision `mvp6-bc-integration-successor-01/OWNER-DECISION-TEXT.md` SHA-256 `40c830b2442ae6adb8bde2c165681f9ac624ef9a0a361fc5752fc295a013c954` |
| Accepted source | 422-entry manifest `dec28b6aebd7552df82d380cf8b601aabc4d28c7d21349ff43807bd0747e4634`; archive `ebd5d80ca00541235868b94ed9917a53fb63be6e15aa78d0450fa90f33737064`; independent VER `4e4cac58bcc4f8afc3ea990a92cfdeed0e294de485a6cf4a7db7cab982b00b03`, 39/39 CapacityPlans |
| Accepted composition (`Program.cs`, integration-owner surface) | `23f1b55c4af4401bad090c5069bf8c83c6cdda0d3bb1217eda7fd59320c03b85` — **re-pinned 2026-10-18** by G6 (the S&OP and Capacity §24 manifest providers, registered only where composed; evidence `docs/records/audits/2026-10/mvp6-0190-g6-sop-ui-01/REPORT.md`, `docs/records/audits/2026-10/mvp6-0192-g6-capacity-ui-01/REPORT.md`), under the opened §22 gate (`mvp6-0190-0192-section22-gate-open-owner-decision-01`); previously `fac31608f8ac377306251a8cf8d7e3871a9522ab556b8c2cdde9a345b1713687` (G6 S&OP), `00a8d1fc593a59e4f68e8aaa0b166519543f94497aef69d567dfe123904545b8` (G4), before that `50c48a2b895804162f36740703bca20d3f0c3f96f2511133e843d75fcf7830f0` |

**Composition uptake gate (CT-QUEUE Q292, owner-approved 2026-10-03; ruling Q282):** the accepted composition above stands as the target shape, and its hash is kept. **Uptake is blocked** until MOD-0188 exists, a DEMAND v1.1 returns plan ID, version and checksum, and a SUPPLY-CONSTRAINTS contract exists. Until then this module is not composed, and its `IDemandFixtureReader` is not registered in any composed host, because the only implementation is a declared test-only fixture. Evidence: `docs/records/audits/2026-10/mvp6-q281-demand-seam-01/` (`OPTIONS.md`, `UNRESOLVED.tsv`) and CT-QUEUE Q281, Q282, Q283, Q292.

> **r4 notu (KK-4, `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-03-03.md`; yukarıdaki Q292 metni değişmedi).** "A SUPPLY-CONSTRAINTS contract exists" koşulu DL-3 / DL-4 alımı için kapı değildir: bu dilimlerde senaryo yalnız boş `constraintRefs` kabul eder, boş olmayan başvuru yayımlı 422 `INVALID_CONSTRAINT_REFERENCE` ile reddedilir (AC-CL12; ölçüm §26.10). Q292 kapı metninin bu yönde güncellenmesi ve yayımlı ekteki "fixture tuple" ifadesi C-1 ortak sözleşme ek sürümüne girer (CT); o sürüme kadar bu paragraf aynen durur ve bu not onu DL-3 / DL-4 için daraltır. Q292'nin öteki koşulları (MOD-0188, talep sürümü ve özeti) bu notla değişmez; DL-3'teki karşılıkları §25'tedir. §23.10'daki aynı kapı cümlesi için de bu not geçerlidir.
- DEMAND v1 has only `GET /plan` and `GET /forecast`, keyed by item and period, and returns no version and no checksum; this module matches plan ID + version + checksum (`OPTIONS.md` §2 item 2; `docs/analysis/contracts/demand.openapi.yaml:14-55`).
- The producer MOD-0188 is `reserved / planned` and has no pack (`OPTIONS.md` §2 item 1; `execution/registries/module-id-registry.md:284`).
- No SUPPLY-CONSTRAINTS contract exists in `docs/analysis/contracts/`; a live adapter requires a separate producer-owned contract (`OPTIONS.md` §2 item 4; §20 of this pack).
- The only implementation, `Infrastructure/Features/CapacityPlans/DemandFixtureReader.cs`, hard-codes tenant `19200000-…-0001`, legal entity `…-0002`, plan `dp-2027` version `3` and checksum `sha256:ee56d4f9a3c8`. Registered in a composed host it would accept writes for that one synthetic scope and refuse every real one (`OPTIONS.md` §4; F-Q281-2, CT-QUEUE Q281). The accepted composition registers it as a singleton (`docs/records/audits/2026-09/mvp6-mod0192-http-process-dev-01/PROGRAM-COMPOSITION.patch:18`).
- This `IDemandFixtureReader` is MOD-0192's own (`Domain/Features/CapacityPlans/CapacityScope.cs:10`, `IsExact`). MOD-0190 has a separate interface with a different signature; they are not one shared seam (F-Q281-1, `OPTIONS.md` §4).
- **Executor trap (CT-QUEUE Q283, F-Q281-3; recorded from code reading, not from a run):** `CapacityEvaluationExecutor` is a `BackgroundService` registered nowhere in `src/`. A composition that omits `AddHostedService<CapacityEvaluationExecutor>()` boots with no error, because an unregistered hosted service is absent rather than unresolvable, and evaluations are accepted with 202 and never complete (`UNRESOLVED.tsv`, CapacityEvaluationExecutor row). The accepted composition does register it (`PROGRAM-COMPOSITION.patch:20`), so the trap belongs to any composition that omits that line.

**Contract precedence:** the published 3.0.0 contract above supersedes the 2.0.0 pins in §§3, 7, 16, 18 and 21 only for its published change: `createCapacityScenario` adds 409 `CAPACITY_SCENARIO_NAME_CONFLICT` for an active exact-name duplicate or proven unique-index loser, and the annex pointer moves to v3. Routes, wire `contractVersion: v1` and every other operation are unchanged. No other business rule is changed by this section.

**Owned paths:** the 43 paths of `docs/roadmap/plans/mvp6-mod0190-0192-dispatch-preflight-01/MOD-0192-OWNED.tsv` (SHA-256 `88f2327d81bf2e456cfdb1109145f9b1eeac81b49413ecf5b6244466b6c247a7`). All 43 occur in the accepted 422-entry manifest; none exists in the common checkout yet. `Program.cs` and all MOD-0190 paths are not MOD-0192 owned paths.

**Still open:** common-checkout integration, gateway and shared permission registration, live DEMAND and constraint producers, publisher/Event Bus delivery, UI, exactly-once execution claims, rollout, E5/G5 and full-module acceptance. This section is not `done` status and grants no new DEV scope.

## 23. Tenant UI scope (UI-REVISION-01) — GoldenReferenceSlim

Approved: `docs/records/decisions/2026-09/mvp6-sop-capacity-ui-pack-signoff-owner-decision-01.md`

This section adds the tenant UI scope approved as option A in `docs/records/decisions/2026-09/mvp6-sop-capacity-ui-scope-owner-decision-01.md`
(SHA-256 `1814672b501cda4aa3a65e40b41930c013fcea77545a43e63ffb10b237be1553`), bound to the analysis package
`docs/roadmap/plans/mvp6-ui-scope-190-192-01/` (SHA256SUMS `83c6b7e96331e246cacc9f75890b8282c32fb6bda066b2d504d66e22e0f1e985`;
`UI-SCOPE-0192.md` `656ef7701798dd7cd7a8cd2367a19f8d16f1bc645cdecd33a21db66c9c9c03b3`; Phase 1.5 table `PH15-UI-192.md`
`5dee65d1d07b81974de600991ae8ed110ae2c0a1a6edf2eb093cc2dd55af4116`). It stacks on §22 and changes **no** business, contract,
backend, owned-backend-path or acceptance rule in §§1–22. The frontmatter changes `shell: tenant`, `golden_reference: slim` and
`form_field_count: 7` apply to the UI only. For the UI, §9 ("`shell: none`"), §11 ("Not applicable"), the header ASSUMPTION on `shell: none`
and the §21 sentence "UI/DataTable/lookup are N/A (`shell:none`)" are superseded by this section; for the backend they remain as written. `status` stays
`ready-for-dev` (backend scope, per §§21–22). This section does not by itself authorize UI code (§23.14).

### 23.1 Identity

UI revision inside MOD-0192; no FU, child or new ID. The pack author runs
`python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0192 --name "Capacity Planning"` before applying;
non-zero exit stops. The UI adds no owned object, operation, field or permission key.

### 23.2 Layout and shell contract

- `shell: tenant` → the Capacity page views (`Index.cshtml`, `Details.cshtml`) state `Layout = "_LayoutTenantShell";` explicitly; partial views (`_*.cshtml`) set no `Layout`, because an explicit Layout on a partial renders a second shell (Q64b D-02; UI-PM-01); `_ViewStart.cshtml` unchanged.
- View folder `frontend/Diten.Web/Views/SupplyChain/CapacityPlans/`; routes under `/SupplyChain/CapacityPlans`; no `/Platform` prefix; no `Areas/`.
- Skeleton, empty and error are three distinct states (VIEW-001 §3.1); no spinner or "Loading" text.

### 23.3 Bound operations (nothing else)

Published SANDOP-CAPACITY 3.0.0 / wire v1 (YAML `5213b5353267ad4c25d150975d6f38422bced72f678c02271b0cccf6e768adab`, per §22
contract precedence): `createCapacityPlan`, `getCapacityPlan`, `createCapacityScenario`, `getCapacityScenario`,
`evaluateCapacityScenario` (202), `getCapacityEvaluation`. No plan, scenario or evaluation list, search, paging, edit, delete,
approve/archive, cancel/rerun, optimizer, chart, DEMAND/constraint lookup or S&OP call.

### 23.4 Screens, routes, permissions

Browser → same-origin MVC (`proxy-profile`, NET-001) → Gateway 5000 → SupplyChain 5066. The browser never calls 5000/5066 or holds a bearer token.

| Surface | MVC route | Gateway downstream | UI display gate | Backend |
|---|---|---|---|---|
| Entry page | GET `/SupplyChain/CapacityPlans` | — | `supplychain.capacity-plans.read` | — ("Create plan", "Open plan by ID"; **no list**, F192-LIST) |
| Plan workspace page | GET `/SupplyChain/CapacityPlans/Details/{capacityPlanId:guid}`, optional query `?scenarioId={uuid}&evaluationId={uuid}` | — | read | — (plan summary; "Create scenario"; "Open scenario by ID"; scenario and evaluation panels; the optional IDs reopen those panels) |
| Get plan adapter | GET `/SupplyChain/CapacityPlans/api/{capacityPlanId:guid}` | GET `/api/supply-chain/capacity-plans/{capacityPlanId}` | read | `getCapacityPlan` |
| Create plan adapter | POST `/SupplyChain/CapacityPlans/api` | POST `/api/supply-chain/capacity-plans` | `.create` | `createCapacityPlan` |
| Create scenario adapter | POST `/SupplyChain/CapacityPlans/api/{capacityPlanId:guid}/scenarios` | POST `/api/supply-chain/capacity-plans/{capacityPlanId}/scenarios` | `.scenario.create` | `createCapacityScenario` |
| Get scenario adapter | GET `/SupplyChain/CapacityPlans/api/{capacityPlanId:guid}/scenarios/{scenarioId:guid}` | GET `/api/supply-chain/capacity-plans/{capacityPlanId}/scenarios/{scenarioId}` | read | `getCapacityScenario` |
| Evaluate adapter | POST `/SupplyChain/CapacityPlans/api/{capacityPlanId:guid}/scenarios/{scenarioId:guid}/evaluations` | POST `/api/supply-chain/capacity-plans/{capacityPlanId}/scenarios/{scenarioId}/evaluations` | `.evaluate` | `evaluateCapacityScenario` (202) |
| Get evaluation adapter | GET `/SupplyChain/CapacityPlans/api/{capacityPlanId:guid}/evaluations/{evaluationId:guid}` | GET `/api/supply-chain/capacity-plans/{capacityPlanId}/evaluations/{evaluationId}` | read | `getCapacityEvaluation` |
| Unsupported list/edit/delete/approve/archive/cancel/bulk/import/export | absent | absent | — | no route, control, proxy or request |

Permission keys stay exactly as published (§14): `supplychain.capacity-plans.read`, `.create`, `.scenario.create`, `.evaluate`.
The UI check is a display decision (UAS-001 §4); `[HasPermission]` on the backend stays the authority.

Adapter headers: `Authorization` server-side only; `X-Correlation-Id` = fresh UUID per request; `Idempotency-Key` = browser
per-intent key forwarded exactly (§12). Tenant and legal entity never come from the browser (§2). Antiforgery on every POST.

> **R-2 alignment (owner decision 2026-10-18, `mvp6-0190-0192-r2-legal-entity-alignment-owner-decision-01`).** Since R-2
> (`66250b1a1`) AuthService issues no `legal_entity_id` claim, and this module's gate still required it — every real user
> got 403. The gate now reads tenant and actor from the token and the legal entity from `X-Legal-Entity-Id` only (the
> page's company choice, carried by the adapter from `?legalEntityId=`), validated by MDM (`ILegalEntityScopeValidator`,
> fail-closed: not referenceable → this module's own not-found, unavailable → 503 `DEPENDENCY_UNAVAILABLE`), exactly as
> the five shipment-bundle modules. "Never from the browser" above now reads: never from the browser *unchecked* —
> tenant stays token-only; the legal entity is the user's choice and MDM, not the caller, decides it is the tenant's and Active.
"Open plan/scenario by ID" rejects a malformed UUID client-side without a request.

Details address (owner decision F-Q79-05 = A, `docs/records/decisions/2026-09/mvp6-capacity-ui-ids-in-address-owner-decision-01.md`): when a scenario is opened or created and when an evaluation is submitted or
opened, the page writes its ID into the query (`scenarioId`, `evaluationId`) with `history.replaceState`, so a reload or a shared link
reopens the same view through the get-scenario and get-evaluation adapters above. Each value must be a UUID; an invalid value is
ignored with a localized message and sends no request. Unknown, foreign-scope or soft-deleted IDs give the safe-not-found of §23.8.
No new endpoint, field, permission or route segment; no browser storage; the manifest RoutePath (§24) is unchanged.

### 23.5 Workspace panels — bounded table profile (no lists)

The entry page has no DataTable (F192-LIST). The workspace shows the plan summary (name, horizon, provenance, localized status, created);
the **Scenario panel** (name, localized status, constraint references, adjustments with decimal strings as returned) for a scenario
created in this session or opened by ID; and the **Evaluation panel** (mode, localized status Accepted / Running / Completed / Failed,
submitted/completed times) with a client-side **Bottlenecks** table over one `getCapacityEvaluation` response (resource, period,
required, available, shortfall, UoM). The table uses `data-dt-standard="v2"`, `DtDefaults.create()`, `stateSave: false`,
`serverSide: false`; no filter, column visibility, saved view, export or QuickView. Decimal strings are shown exactly as returned,
LTR, with no grouping, rounding or conversion. UUIDs are LTR and copyable. Absent field → "not provided"; malformed envelope →
error, never empty.

### 23.6 Forms — field count and validation

`form_field_count: 7` (create-plan form) → **GoldenReferenceSlim**; offcanvas forms only (no edit mode), `.diten-field` + icon per field.
Client checks mirror the published schemas only; no tightening (§8, §12).

| Form (schema) | Field | Required | UI rule |
|---|---|---|---|
| Create plan (`CreateCapacityPlanRequest`) | `name` | yes | Text sent as typed; no trim or maxlength |
| | `horizonStart`, `horizonEnd` | yes | Dates; end ≥ start mirrored, server authoritative |
| | `demandPlanId`, `demandPlanVersion`, `sourceChecksum` | yes | Free text (F192-DEMAND); no lookup |
| | `sourceCapturedAt` | yes | UTC date-time |
| Create scenario (`CreateCapacityScenarioRequest`) | `name` | yes | Text sent as typed |
| | `constraintRefs[]` (`constraintId`, `source`, `sourceVersion`) | [r4: array yes (may be empty); each row all 3] **r4b (KK-7):** not an input; always `[]` | [r4: Repeater; `[]` sent when empty] **r4b (KK-7):** no input, repeater, add or remove control; the body always carries `constraintRefs: []` |
| | `adjustments[]` (`resourceRef`, `period`, `availableCapacityDelta`, `uomId`) | array yes (may be empty); each row all 4 | Repeater; `availableCapacityDelta` text, `inputmode=decimal`, pattern `^-?\d+(\.\d+)?$` mirrored, sent as a JSON **string** exactly as typed; never float |
| Evaluate (`EvaluateCapacityScenarioRequest`) | `evaluationMode` | yes | Finite / Infinite |
| | `resourceRefs[]` | yes, ≥ 1 | Repeatable text; order kept |

> **r4b notu (KK-7, `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-03-04.md`; r4 satır metni köşeli ayraçta duruyor).** Senaryo formu kısıt başvurusu girdisi göstermez; gönderilen gövdede `constraintRefs` her zaman boş dizidir (`[]`; alan atlanmaz, `null` gönderilmez — CT okuması: şema diziyi zorunlu tutar); kısıt sözleşmesi geldiğinde alan ayrı bir ekran revizyonuyla geri döner. Sahip: CT (paket revizyonu; KK-7). Ölçüt CP-24 (§23.11), sabotajı §23.12. Bugün form tekrarlayıcıyı taşır (2026-12-03 ölçümü): `frontend/Diten.Web/Views/SupplyChain/CapacityPlans/_CreateScenarioOffcanvas.cshtml:31-42`, `frontend/Diten.Web/wwwroot/assets/js/SupplyChain/CapacityPlans/details.js:501`, `:512`, `:525`, `:581`. Kaldırma DL-2'nin "as built" UI yollarında yapılır (§23.10); bu revizyon kod izni değildir.
>
> - *CT önerisi (karar kaydında yok):* (1) Senaryo panelinin salt-okunur kısıt başvurusu tablosu (§23.5; `frontend/Diten.Web/Views/SupplyChain/CapacityPlans/Details.cshtml:85-88`, `details.js:333-341`) kalır: sunucunun döndürdüğünü gösterir, girdi değildir. (2) `INVALID_CONSTRAINT_REFERENCE` hata eşlemesi (§23.8) yayımlı kod olduğu için kalır. (3) Yalnız tekrarlayıcının kullandığı `AddConstraintRef` ve `RemoveConstraintRef` anahtarları köprüden (`_IndexL10n.cshtml:63-64`, `index.l10n.js:57-58`) ve yedi dildeki `CapacityPlansIndex.{en,tr,fr,es,zh,ar,ru}.resx`'ten kaldırılır; `ConstraintRefs`, `ConstraintId`, `ConstraintSource`, `ConstraintVersion` panelde kullanıldığı için kalır. (4) Arka uç ve DL-1 r1 kuralları (§12, §16) değişmez; arka uç boş olmayan `constraintRefs`'i r1 / KK-4'e göre ele almayı sürdürür.
> - **DL2-1 (açık; karar: Beste, CT önerisiyle).** Bugünkü fikstür bileşimi boş `constraintRefs`'i de 422 `INVALID_CONSTRAINT_REFERENCE` ile reddeder (`ConstraintFixtureReader.cs:15`, `Count == 1`; `CapacityRepository.cs:124`; §26.10 madde 2). Ekran değişikliği fikstür bileşimi dururken yayına çıkarsa ekrandan her senaryo oluşturma 422 alır. Soru: KK-7 ekrana ne zaman uygulanır? (a) DL-3 / DL-4 gerçek bileşimiyle aynı yayında (AC-CL11'in yayın kaydına eklenir); (b) hemen, fikstür barındırıcıda ekrandan senaryo oluşturmanın 422 aldığı kabul edilerek. CT önerisi (a): (b) çalışan bir akışı yayın öncesinde kapatır; (a)'da yayına kadar eski form fikstür barındırıcıda kalır.

On 201 from create plan the browser navigates to the returned `capacityPlanId`; on 201 from create scenario the scenario panel opens;
on 202 from evaluate the evaluation panel opens. First-open progress: create-plan form 0/7 required filled.

### 23.7 State-gated actions and refresh

| Action | Shown when | Key |
|---|---|---|
| Create plan | always on the entry page | `.create` |
| Create scenario | plan loaded (server decides the state; 409 `CAPACITY_PLAN_STATE_CONFLICT` otherwise) | `.scenario.create` |
| Evaluate | scenario loaded and no evaluation of it shown as Accepted/Running in this session | `.evaluate` |
| Refresh | evaluation shown as Accepted or Running | read |
| any other | never | — |

**Manual Refresh only (F192-POLL):** each click issues exactly one `getCapacityEvaluation`; no timer, polling loop or automatic
retry. Plan status stays as returned (Draft only in this slice, §4); other enum values are shown only if the server returns them.
No native dialog, manual `Swal.fire` or inline handler.

### 23.8 Errors, replay and concurrency (published codes; localized, never raw text)

| Code (HTTP) | UI behaviour |
|---|---|
| `INVALID_REQUEST`, `INVALID_CORRELATION_ID` (400) | Localized form summary; safe field mapping only (including decimal format) |
| `UNAUTHENTICATED` (401) | Standard session surface; JSON adapters return 401 JSON without redirect |
| `FORBIDDEN` (403) | Page: `_AccessDenied` in shell. Action: close/disable + localized denial |
| `UNKNOWN_CAPACITY_PLAN`, `UNKNOWN_CAPACITY_SCENARIO`, `UNKNOWN_CAPACITY_EVALUATION` (404) | One identical safe-not-found text per resource + support reference for unknown, foreign-scope and soft-deleted targets; panel content removed; late responses never re-expose it |
| `CAPACITY_PLAN_ALREADY_EXISTS`, `CAPACITY_SCENARIO_NAME_CONFLICT` (409) | Specific localized message; inputs kept |
| `CAPACITY_PLAN_STATE_CONFLICT` (409) | Stale-state message + support reference; plan reloads |
| `EVALUATION_ALREADY_ACTIVE` (409) | "An evaluation of this scenario is already running"; no second submit |
| `IDEMPOTENCY_KEY_REUSED` (409) | Stop retry; new user intent required |
| `INVALID_DEMAND_REFERENCE`, `INVALID_CONSTRAINT_REFERENCE` (422) | Specific localized message; inputs kept |
| `DEPENDENCY_UNAVAILABLE`, `COMMIT_RESULT_UNRESOLVED` (503) | Temporarily unavailable; same-key retry; unknown commit never shown as rolled back |

Per intent: one pending request; the same key and **identical body text** on network/503 retry.
**An intent is one opened create form or command panel (scenario, evaluation), not one payload** (amended 2026-10-04, Q403). The UI mints the `Idempotency-Key` when that form or panel
opens and keeps it unchanged across edits, failures and network/503 retries until it closes; only a newly opened form or panel is a new
intent with a new key. A user who edits while the outcome is unknown resends under the same key, so a committed first attempt answers
409 `IDEMPOTENCY_KEY_REUSED` instead of creating a second record. On that 409 the UI stops, keeps the inputs, tells the user the
request was already received with different values and that a different request needs a new form, and never mints a key to get past it.
Measured on Returns (MOD-0186), whose create and command surfaces have this shape, by R-2 (`docs/records/audits/2026-10/mvp6-r2-returns-ui-01/evidence/traps-browser.md` §T2): a key re-minted per payload created **two Returns from one intent**; one key per opened form gave 409 and **one** Return.
Acceptance row CP-14 below still reads "edited payload new intent"; its replacement is proposed to the owner in `docs/records/audits/2026-10/mvp6-q403-intent-definition-01/REPORT.md`.
A replayed 201/202 is shown as completed, then the panel reloads; a replay body is never shown as current state. The response
`X-Correlation-Id` is a copyable support reference.

### 23.9 Localization, UAS-001, accessibility

Seven tenant languages (en, tr, fr, es, zh, ar, ru) in `Resources/Views/SupplyChain/CapacityPlans/{CapacityPlansIndex,CapacityPlanDetails}.{lang}.resx`,
marker classes `CapacityPlansIndex` and `CapacityPlanDetails`, `_IndexL10n.cshtml`/`_DetailsL10n.cshtml` JSON bridges + `index.l10n.js`/`details.l10n.js`.
Keys: the list in `UI-SCOPE-0192.md` §7 (titles, field labels, plan/scenario/evaluation status and mode values, Refresh) plus one key per
error code in §23.8; shared toolbar words from `SharedResource`; no English placeholder in other languages, no hardcoded fallback.
Arabic RTL; UUIDs, versions, checksums, periods and decimal strings LTR-isolated; 390/768/1024/1440 without horizontal overflow;
keyboard focus/Escape in offcanvas and dialogs. UAS-001: without `.read` only `_AccessDenied` inside the shell (no title, form, panel,
skeleton, button, toast or redirect); no control without its key.

### 23.10 Owned UI paths (32, new files only), protected paths, shared handoff

Owned: `frontend/Diten.Web/Controllers/SupplyChainCapacityPlansController.cs`; `frontend/Diten.Web/Models/SupplyChain/CapacityPlans/CapacityPlanViewModels.cs`;
`frontend/Diten.Web/Views/SupplyChain/CapacityPlans/{CapacityPlansIndex.cs, CapacityPlanDetails.cs, Index.cshtml, Details.cshtml, _CreatePlanOffcanvas.cshtml, _CreateScenarioOffcanvas.cshtml, _EvaluateOffcanvas.cshtml, _IndexL10n.cshtml, _DetailsL10n.cshtml}`;
`frontend/Diten.Web/wwwroot/assets/js/SupplyChain/CapacityPlans/{index.js, index.l10n.js, details.js, details.l10n.js}`;
`frontend/Diten.Web/Resources/Views/SupplyChain/CapacityPlans/CapacityPlansIndex.{en,tr,fr,es,zh,ar,ru}.resx`;
`frontend/Diten.Web/Resources/Views/SupplyChain/CapacityPlans/CapacityPlanDetails.{en,tr,fr,es,zh,ar,ru}.resx`;
`frontend/Diten.Web.Tests/{Controllers/SupplyChainCapacityPlansControllerTests.cs, Forms/CapacityPlanFormContractTests.cs, JavaScript/CapacityPlanDetailsBehaviorTests.cs}`.
These are separate from, and add nothing to, the 43 backend owned paths of §22.

> **As built (amended 2026-10-18, G8 L7; owner go "continue development").** The G6 build uses one localizer marker for both pages, so there is no `*Details.cs` marker, `*Details.*.resx`, `_DetailsL10n.cshtml` or `details.l10n.js`: the workspace reuses `_IndexL10n.cshtml` + `index.l10n.js` and `CapacityPlansIndex.{7}.resx`. Owned as built: views `Index.cshtml`, `Details.cshtml`, `_CreateEditOffcanvas.cshtml`, `_CreateScenarioOffcanvas.cshtml`, `_EvaluateOffcanvas.cshtml`, `_EvaluationPanel.cshtml`, `_IndexL10n.cshtml`, `CapacityPlansIndex.cs`; scripts `index.js`, `index.l10n.js`, `details.js`; model `Models/SupplyChain/CapacityPlans/CapacityPlanPermissions.cs`; tests `Controllers/SupplyChainCapacityPlansControllerTests.cs`, `JavaScript/CapacityPlansPageTests.cs`, `Lists/CapacityPlansPageRenderTests.cs`. The create offcanvas keeps the shared `_CreateEditOffcanvas.cshtml` name (create-only). Same surface and behaviour; the independent VER audited exactly this set (`docs/roadmap/plans/mvp6-0190-0192-g8-ver-01/REPORT.md`).

Protected for the UI writer: all backend source (including `Features/CapacityPlans/**` and service `Program.cs`), contracts/annexes,
`gateway/**`, shared layouts/partials/JS/CSS, `SharedResource.*.resx`, frontend `Program.cs`/DI, navigation/module/permission catalogues,
`frontend/Diten.Web/tests/diten-field-icons.test.js`, other modules' UI files (including MOD-0190), Golden Slim (read only), packs,
registries, `.antigravity/**`, guards, existing records and Git state.

One CT-appointed **integration owner** alone delivers exact diffs for: gateway routes (**listed, not edited here**): POST
`/api/supply-chain/capacity-plans`, GET `/api/supply-chain/capacity-plans/{capacityPlanId}`, POST `/api/supply-chain/capacity-plans/{capacityPlanId}/scenarios`,
GET `/api/supply-chain/capacity-plans/{capacityPlanId}/scenarios/{scenarioId}`, POST `/api/supply-chain/capacity-plans/{capacityPlanId}/scenarios/{scenarioId}/evaluations`,
GET `/api/supply-chain/capacity-plans/{capacityPlanId}/evaluations/{evaluationId}`, explicit routes with OPTIONS (NET-001), `/capacity-plansXYZ`
not matched (§15); page/permission registration; tenant navigation and Ctrl+K with registry-reconciled codes; shared L10n nav keys in
7 languages; the `ICON_MAP` entries; the DCP-009 §21.1 exclusion change; and uptake of the accepted Capacity backend (43 paths +
approved composition, including the executor) into the integrated target. That uptake is held by the §22 composition uptake gate
(CT-QUEUE Q292): it does not start until MOD-0188 exists, DEMAND v1.1 returns plan ID, version and checksum, and a SUPPLY-CONSTRAINTS
contract exists. (r4: SUPPLY-CONSTRAINTS koşulu için §22'deki r4 notu, KK-4.)

### 23.11 Single acceptance matrix (UI) — early vertical slice first

No row has run. HTTP/browser/DB expectations follow §§13 and 16 and the tables above.

| ID | Criterion | Readiness |
|---|---|---|
| CP-VS1 | Early vertical slice: real-Auth actor with all four keys creates a plan on the exact DEMAND fixture (201 Draft), creates a scenario with one constraint reference and one adjustment `"10.5"` (201) [r4b (KK-7): after KK-7 the form cannot send a constraint reference, and the fixture's exact tuple needs one (§26.10 item 2); this row is rewritten with DL2-1 — CT önerisi: run on the DL-3 / DL-4 real composition with `constraintRefs: []`], submits a Finite evaluation for one resource (202 Accepted), presses Refresh until Completed; the bottleneck table shows the `CAPACITY-EVAL-FIXTURE-192-01@1` literal decimal strings exactly; DB +1 plan, +1 scenario, +1 evaluation, active slot released, audits and Pending events per §16 | BLOCKED (target, gateway, permission seed, fixture seed, executor on target; r4b: KK-7 / DL2-1) |
| CP-01 | Same-origin chain: browser requests only `/SupplyChain/CapacityPlans/**`; none to 5000/5066; no bearer token in the browser | BLOCKED (gateway) |
| CP-02 | No list request anywhere; open plan/scenario by ID; malformed UUID blocked client-side; unknown IDs → safe-not-found per resource | READY |
| CP-03 | Skeleton / empty / error distinct in workspace, panels and bottleneck table | READY |
| CP-04 | UAS-001 without `.read` | READY |
| CP-05 | Action gating by key (§23.7); direct POST without key → 403, zero writes | READY |
| CP-06…CP-08 | Create-plan (7 fields), create-scenario (name + two arrays, `[]` when empty) and evaluate (mode, ≥ 1 resource) body parity with the schemas; no trim or tightening. **r4b (KK-7):** create-scenario body = `name` + `constraintRefs: []` (always) + `adjustments` (`[]` when empty); CP-24 | READY |
| CP-09 | `availableCapacityDelta` sent as the typed string; bottleneck and adjustment decimals shown exactly as returned; no float, grouping or rounding | READY |
| CP-10 | 202 opens the evaluation panel; each Refresh click = exactly one `getCapacityEvaluation`; no automatic polling; Refresh hidden for Completed/Failed | READY |
| CP-11 | Second submit while active → 409 `EVALUATION_ALREADY_ACTIVE`; no second evaluation in DB | READY |
| CP-12 | 409 `CAPACITY_PLAN_ALREADY_EXISTS`, `CAPACITY_SCENARIO_NAME_CONFLICT` (3.0.0) and `CAPACITY_PLAN_STATE_CONFLICT` localized; inputs kept | READY |
| CP-13 | Unknown, foreign-scope and soft-deleted plan/scenario/evaluation → identical safe-not-found | READY |
| CP-14 | Idempotency: same key and body on retry; replay shown as completed; edited payload new intent; `IDEMPOTENCY_KEY_REUSED` stops | BLOCKED (DN-01) |
| CP-15, CP-16 | 422 demand/constraint reference messages with inputs kept; 503 same-key retry, unknown commit not shown as rolled back. **r4b (KK-7; CT okuması):** the constraint message stays mapped; on the DL-3 / DL-4 real composition the form cannot trigger it, on today's fixture host every form submit gets it (DL2-1) | READY |
| CP-17 | 7 languages + RTL; LTR isolation; 390/768/1024/1440; keyboard | READY |
| CP-18 | Family routing `/capacity-plansXYZ`; regression incl. Capacity backend suites on target | BLOCKED |
| CP-19 | Source→binary→process→browser binding | READY |
| CP-20 | PNG via supported export only | BLOCKED (PRES-183-04) |
| CP-21 | Reload of `/Details/{capacityPlanId}?scenarioId=…&evaluationId=…` reopens the same scenario and evaluation panels (one get-scenario and one get-evaluation request); the IDs are written to the address when a scenario is opened/created and an evaluation submitted/opened | READY |
| CP-22 | A shared link opened by another actor with `.read` in the same tenant and legal entity shows the same view; a foreign-scope actor gets the safe-not-found per resource | READY |
| CP-23 | A `scenarioId` or `evaluationId` that is not a UUID shows a localized message and sends no backend request; the plan still loads | READY |
| CP-24 | (r4b; KK-7) The create-scenario form shows no constraint-reference input, repeater, add or remove control (rendered view: no `#constraintRefRows`, `#constraintRefTemplate`, `#btnAddConstraintRef`, `.js-constraint-row`); every create-scenario request the adapter forwards carries `constraintRefs` as exactly `[]` (present, not `null`, not omitted), on first send and on a same-key retry; the scenario panel still shows the `constraintRefs` the server returns, read only. DOM selectors, test files (as built: `frontend/Diten.Web.Tests/Lists/CapacityPlansPageRenderTests.cs`, `frontend/Diten.Web.Tests/JavaScript/CapacityPlansPageTests.cs`) and the retry case: CT önerisi | READY (code waits for DL2-1) |

OUT at the start (scope rows, approved as option A): CP-SCR-01 plan / scenario / evaluation lists, search, paging — **no list: the
contract has no list operation** (O-01, F192-LIST); CP-SCR-02 edit or delete plan/scenario, approve/archive plan (O-02); CP-SCR-03 cancel
or rerun other than a new submit (O-03); CP-SCR-04 charts, optimizer, browser-side what-if (O-04); CP-SCR-05 DEMAND/constraint lookups,
demand quantities (O-05); CP-SCR-06 Event Bus, publisher, notifications, live producers (O-06); CP-SCR-07 import/export, column
visibility, saved views (O-07); CP-SCR-08 S&OP data (O-08); CP-SCR-09 automatic polling (F192-POLL); CP-SCR-10 generic
`verify_datatable_page.py --reference slim` as acceptance (run and kept as a record only).

### 23.12 Test expectations (UI)

Module tests in the three owned test files; `python3 .antigravity/scripts/verify_datatable_page.py . --area SupplyChain --module CapacityPlans --reference slim`
run and recorded (CP-SCR-10); RESX parity 7/7 for both markers with no placeholder; build of frontend, gateway and SupplyChain service
on the integrated target; real-Auth browser smoke with read-only, create, scenario and evaluate identities in separate profiles, including
one evaluation reaching Completed and one reaching Failed on the fixture/executor; `grep` scans for native dialogs, inline handlers,
timers/polling and "Permission denied"/"Forbidden" text; independent VER on a frozen source.

**r4b (KK-7; CP-24 sabotajları, CT önerisi):** tekrarlayıcı şablonu ya da ekle düğmesi forma geri konur (CP-24 kırmızı); gövde gizli bir alandan ya da eski satır okumasından dolu bir `constraintRefs` dizisiyle kurulur (kırmızı); `constraintRefs` gövdeden atlanır ya da `null` gönderilir (kırmızı); panelin salt-okunur kısıt tablosu kaldırılır (kırmızı). Her sabotaj geri alınınca yeşil.

### 23.13 Remaining gaps (recorded, not decided here)

- **F192-LIST:** no plan, scenario or evaluation browsing; a user reaches them only by returned or pasted IDs. Lists need a versioned contract change (§5).
- **F192-DEMAND:** provenance, constraint references, resource refs and UoM are free text, usable with the exact fixtures only. **r4b (KK-7):** constraint references are no longer entered on the form (`constraintRefs: []` always); the field returns with the constraint contract in a separate screen revision.
- **F192-POLL:** manual Refresh only; automatic polling is an owner choice and a scope amendment.
- **Session memory:** resolved by F-Q79-05 = A — scenario and evaluation IDs are carried in the Details address (§23.4; CP-21…CP-23).
- **Verifier tension:** the generic DataTable verifier expects a list page; record-only until a scope-aware profile (DN-02 / PRES-183-03) exists.
- G-TARGET integrated target; Capacity backend and executor absent from the common checkout; DN-01 retry policy; PNG; nav codes; DCP-009 §21.1 exclusion; G-ICONMAP.

### 23.14 Effort and authorization boundary

O/M/P (person-hours, option A; replaces `0192-1-REMAINING` 4.8/8/12.8 and `0192-4-REMAINING` 38.4/64/128 and is the UI sub-item of
`0192-5-REMAINING` and `0192-6-REMAINING`; not additive): pack/Phase 1.5 4/8/16; frontend 32/52/88; shared integration 8/14/24;
independent UI VER 14/24/40; **total 58/98/168** (`ESTIMATE.tsv` `03669f33abb67a6be2ebdd1ae4e17fa26a7566d9190dc5d551f4969076a109e3`).

Not authorized by this section: UI code other than under the owner's separate decisions of 2026-09-26 ("modules first", draft
overlays; CT verdict Q64a F2) and a versioned UI dispatch; gateway, permission, navigation, L10n, icon-map or DCP edits except by the
single integration owner; contract or backend changes; `done` status; commit or push.

## 24. Self-registration

Approved: `docs/records/decisions/2026-09/mvp6-sop-capacity-ui-pack-signoff-owner-decision-01.md`

**Authority:** `docs/records/decisions/2026-09/mvp6-self-registration-design-owner-decision-01.md` (D1–D5 = A). **Design:** [`mvp6-self-registration-prep-01`](../../../../docs/roadmap/plans/mvp6-self-registration-prep-01/MANIFESTS.md) (MANIFESTS.md, NAV-L10N-KEYS.tsv, TEST-PLAN.md); MANIFESTS.md recorded MOD-0192 as "no UI scope → no manifest now", which §23 lifts.
**Foundation:** DCP-009 §21 (single integration owner).
This section specifies; it authorizes no code, `Program.cs`, `.csproj`, appsettings, `SharedResource`, Platform or gateway change, no new permission key or ID, and no commit, push or stash.

### Identity (D3 = A)

| Field | Value |
|---|---|
| ModuleCode / ModuleName / DisplayName | `capacity-planning` / `CapacityPlanning` / `Capacity Planning` |
| Domain / Service | `SupplyChainExecution` / `DitenSupplyChainService` |
| ModuleVersion / IsTenantAssignable / IsBaseline | `1.0.0` / true / false |
| SortOrder / Icon (SOFT, proposed) | 450 / `bx-bar-chart-alt-2` |
| Provider / tests (proposed paths) | `services/Diten.SupplyChainService/src/Diten.SupplyChainService.Api/ModuleRegistration/CapacityPlanningManifestProvider.cs` / `services/Diten.SupplyChainService/tests/Diten.SupplyChainService.Tests/ModuleRegistration/CapacityPlanningManifestProviderTests.cs` |
| Scope | every RoutePath starts with `/SupplyChain/`, none with `/Platform/` → Tenant |

### Pages

| PageCode | DisplayName | RoutePath | RequiredPermission | Parent | Nav | PageType | Sort |
|---|---|---|---|---|---|---|---|
| `CAPACITY_PLANS` | Capacity Plans | `/SupplyChain/CapacityPlans` (§23.4; not a route yet) | `supplychain.capacity-plans.read` | — | **true** | List (entry page without table, F192-LIST) | 10 |
| `CAPACITY_PLAN_DETAILS` | Capacity Plan | `/SupplyChain/CapacityPlans/Details/{capacityPlanId:guid}` | `supplychain.capacity-plans.read` | `CAPACITY_PLANS` | false | Detail | 11 |

### Actions

| Page | ActionCode | DisplayName | PermissionKey | Placement | Dangerous |
|---|---|---|---|---|---|
| `CAPACITY_PLANS` | `CREATE` | Create Plan | `supplychain.capacity-plans.create` | Toolbar | no |
| `CAPACITY_PLAN_DETAILS` | `CREATE_SCENARIO` | Create Scenario | `supplychain.capacity-plans.scenario.create` | Toolbar | no |
| `CAPACITY_PLAN_DETAILS` | `EVALUATE` | Evaluate | `supplychain.capacity-plans.evaluate` | Toolbar | no |

Existing keys only: `CapacityPermissions` constants `Read`, `Create`, `ScenarioCreate`, `Evaluate` (accepted source, archive `ebd5d80c…7064`). Pages and buttons mirror the §23 tenant UI scope.

### Navigation keys (0/7 present today)

| Key | Required languages | Ships with |
|---|---|---|
| `Nav.Module.CAPACITYPLANNING` | en, tr, fr, es, zh, ar, ru | this provider |
| `Nav.Page.CAPACITYPLANS` (amended 2026-10-18, G8 L2: the runtime looks up `Nav.Page.` + `NavNameLocalizer.Normalize(PageCode)`, which drops `_`; `Nav.Page.CAPACITY_PLANS` never resolves) | en, tr, fr, es, zh, ar, ru | this provider |

Values are added to `frontend/Diten.Web/Resources/SharedResource.{lang}.resx` by the integration owner and reviewed by the l10n agent (no empty value, no English placeholder, no key echoing its own name). This pack does not supply or approve values.

### Tests (TEST-PLAN.md §2; all required before the module counts as closed)

| ID | Pass condition |
|---|---|
| M-01 | Identity exactly as above; `IsTenantAssignable` true |
| M-02 | Every manifest `RequiredPermission` / `PermissionKey` is in the reflected `public const string` fields of `CapacityPermissions` |
| M-03 | Every reflected key is in the manifest or on the API-only allow-list with a reason: none expected (all four constants are modeled) |
| M-04 | Manifest RoutePaths = the frontend view-route set of `SupplyChainCapacityPlansController` (§23.4; to be built), counts equal (cross-checked by W-01) |
| M-05 | The action table above equals the manifest actions per page (code, key, placement, dangerous flag) |
| M-06 | PageCodes, RoutePaths and ActionCodes (per page) unique, case-insensitive |
| M-07 | Exactly one `IsNavigationVisible` page, with a null parent; every other page has a parent |
| M-08 | No RoutePath starts with `/Platform/` |

Shared guards W-01…W-04 and reconcile-state R-01…R-04 (DCP-009 §21.3) must also be green for this module.

### Ship rule (D4 = A)

The provider, its `AddSingleton<IModuleManifestProvider, …>` line and its navigation keys ship **together with this module's UI** in the integrated target, never ahead of it (SR-D4 overlay built with the UI, applied only at final integration).

### Open gaps (carried, not solved)

1. `CapacityPermissions.cs` exists only in the accepted isolated source, not in the common checkout.
2. Closed: DCP-009 §21.1 no longer excludes MOD-0192 (applied DCP-009 text SHA-256 `ab728d67662037cd6bb73a8f5ad89f82c8fac64f2faf364d72d874cd21328fdf`; approved in `docs/records/decisions/2026-09/mvp6-text-patch-q83-signoff-owner-decision-01.md` (SHA-256 `d27458e19cda13c7453bd3c5378c22286078b3551f081ae5d91f0db1aff381da`)).
3. The Capacity UI is scoped (§23) but not built; routes and actions are re-checked against the built UI (M-04/M-05, W-01/W-02).
4. Runtime tests R-02…R-04 need a native executor and the integrated target.

## 25. Demand v2 alımı (D-18)

> Taslak, DL-3 (r2; r3'te kararlar işlendi). Kaynak: düzeltme planı D-18 (K-221). [r2: **Sahip kararı yoktur**: bu bölüm bugünkü durumu, önerilen kapsamı ve açık kararları yazar, karar yazmaz.] **r3:** sahip kararları JJ-1…JJ-5 (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-03-02.md`) §25.3'te kapandı; §25.2'deki CT önerileri bu kararlarla kapsamdır. Kod izni vermez: [r2: r2'nin] r3'ün bağımsız incelemesi ve onay satırı[r2: , §25.3'teki kararlar] ve §25.5'teki kapılar gerekir. Hiçbir r1 kuralı değişmez. Eşi MOD-0190 §26'dır (Demand v2 uptake); oradaki kararlar S&OP içindir ve burada yalnız atıfla anılır.

### 25.1 Bugünkü durum (ölçüldü, HEAD `2ce8fc2d5`)

- Kapasite talep başvurusunu yalnız fikstürle doğrular: `IDemandFixtureReader.IsExact(CapacityScope scope, CapacityPlan plan)` eşzamanlı `bool` döner (`services/Diten.SupplyChainService/src/Diten.SupplyChainService.Domain/Features/CapacityPlans/CapacityScope.cs:10-12`). MOD-0190'ın arayüzü ayrıdır (§22).
- Kapasite yalnız bir talep kaynağı varken bileşir: `services/Diten.SupplyChainService/src/Diten.SupplyChainService.Api/Program.cs:80` (`DemandConsumerComposition.SeedFor`), `:125-132` (`demandSeed is not null`). Üretimde tohum yoktur ve modül bileşmez (aynı dosya `:123-124`).
- Değerlendirme yürütücüsü fikstür kâhinidir: kapsamı fikstürün kiracı ve şirketiyle karşılaştırır, tek kaynak `line-4` bekler, başka her değerlendirme `Failed` biter (`services/Diten.SupplyChainService/src/Diten.SupplyChainService.Infrastructure/Features/CapacityPlans/CapacityEvaluationExecutor.cs:32-36`).
- Üretici sözleşmesi taslaktır: `services/Diten.PlanningService/contracts/drafts/demand-v2.openapi.yaml:4` `2.0.0-draft.1` (G-1 karşılanmadı). Okuma uçları `getDemandRevisionStatus` (`:344`), `getDemandRevisionManifest` (`:362`), `pageDemandRevisionRows` (`:382`); üçü de `demand.plans.consume` ister (`services/Diten.PlanningService/src/Diten.PlanningService.Api/Features/DemandPlanning/RevisionReadController.cs:26`, `:39`, `:52`). `Superseded` içerik okuması kapalıdır (taslak `:392`).
- Gateway'de üretici rotası vardır: `gateway/Diten.ApiGateway/ocelot.json:11-18` (`/api/v2/demand/{everything}`); bu dilim için yeni rota gerekmez.
- Tüketici kabul incelemesi (2026-10-18) iki tüketici için üç koşul yazdı: kimliğin yeniden modellenmesi, kanonik özetin benimsenmesi, `demand.plans.consume` izni (`docs/records/audits/2026-10/mvp6-demand-v2-consumer-acceptance-01/REPORT.md`). MOD-0190 bunları G-2, G-3 ve G-4 kararlarıyla kapattı (kayıt `docs/records/decisions/2026-11/ct-owner-decisions-2026-11-30-02.md` madde 1); MOD-0192 için kapanmadı.

### 25.2 DL-3'ün önerilen kapsamı (CT önerisi; §25.3 kararlarına bağlı)

r3: §25.3 kararları (JJ-1…JJ-5) bu kapsamı olduğu gibi kabul etti; aşağıdaki maddeler r2 metnidir ve kapsamdır. Madde 6'nın sorusu JJ-5 ile kapandı (birlikte yayın).

1. Bileşik barındırıcı MOD-0192 için `DemandFixtureReader` yerine gerçek bir Demand v2 okuyucusu kaydeder; fikstür okuyucu yalnız `Testing` ortamında kalır (MOD-0190 AC-DV05'in eşi). Okuyucu dikişi eşzamansız olur (bugün eşzamanlı `bool`, §25.1); biçimi teknik tasarımdır.
2. Okuma yolu: Gateway (5000) üzerinden, çağıranın token'ıyla; her üretici çağrısında `Authorization` (değiştirilmeden), `X-Tenant-Id`, `X-Legal-Entity-Id` (bu modülün MDM ile doğruladığı şirket, §23.4 R-2 notu) ve `X-Correlation-Id`. Üretici portuna (5068) doğrudan çağrı yok, servis token'ı yok (altyapısı yok). Desen MOD-0190 §26.3'tekiyle aynıdır (atıf).
3. `createCapacityPlan`: başvuru çağıranın kapsamında `Published` bir revizyon olmalıdır. Değilse yayımlı 422 `INVALID_DEMAND_REFERENCE`; üretici erişilemezse yayımlı 503 `DEPENDENCY_UNAVAILABLE`; ikisinde de sıfır yazma (r1 §13 ve ek; yeni kod yok).
4. Talep serisi saklanmaz (r1 §2 ve §16 ikinci satır değişmez).
5. `Program.cs` bileşim değişikliği §22'nin entegrasyon sahibi yüzeyidir: integration-agent uygular ve §22 tablosundaki "Accepted composition" özetini yeniden sabitler. r2 bunu yapmaz.
6. DL-3 tek başına hesabı değiştirmez: DL-4 gelene kadar yürütücü fikstür kâhinidir ve gerçek kapsamdaki her değerlendirme `Failed` biter (§25.1). Bu yüzden D18-5 sorulur.

### 25.3 [r2: Açık kararlar] Kararlar (D-18) — sahip: Beste; r3: JJ-1…JJ-5 ile kapandı

| # | Soru (sade) | CT önerisi | Gerekçe / atıf | Durum (r3) |
|---|---|---|---|---|
| D18-1 | "Kapasite planı talep planına S&OP ile aynı biçimde mi bağlansın: `demandPlanId` = `revisionId`, `demandPlanVersion` = `contentVersion`, `sourceChecksum` = önekli özet metni (`MOD0188-CANONICAL-2/SHA-256:<digest>`)?" | Evet; `stateVersion` taşınmaz. | `CreateCapacityPlanRequest` aynı üç alanı taşır (`docs/analysis/contracts/sandop-capacity.openapi.yaml:928-957`). S&OP kararları G-2 ve G-3 (MOD-0190 §26.1, §26.2). G-3 ortak sözleşme alanının metin biçimidir; kapasitenin aynı biçimi kullanması sözleşme sürümü açmaz. | kapandı (JJ-1): öneri aynen. Önek revizyonun kendi tanımıdır (MOD-0190 AC-DV02 r4 kuralının eşi; atıf). |
| D18-2 | "Kapasite tarafında talep planını kim okuyabilsin (`demand.plans.consume` kime verilsin)?" | `supplychain.capacity-plans.create` ve (DL-4 ile) `supplychain.capacity-plans.evaluate` tutan roller. Yalnız `.read` tutan role verilmez: o kişi planı ve sonucu görür, talep özetini görmez. İzni olmayan planlamacı 403 `FORBIDDEN` alır; sıfır yazma, üretici çağrısı yok. | S&OP eşi D-4 ve H-1 (MOD-0190 §26.3, §26.7). İzin üreticinin `Published` satır sayfasını da açar (`RevisionReadController.cs:51-52`); atamayı rol şablonlarının sahibi bunu bilerek yapar (devir; bu paketin yolu dışında). | kapandı (JJ-2): öneri aynen. Rol ataması Auth'ta, Ali (XMC-001); bu paket atamayı yapmaz, §25.5'te kapıdır. |
| D18-3 | "Talep revizyonu `Superseded` olunca (yerine yenisi gelince) kapasite planı ne olsun?" | Var olan değerlendirmeler geçerli kalır; yeni değerlendirme açık bir kodla reddedilir; planlamacı güncel revizyon için yeni plan açar. Senaryo oluşturma talep okumadığı için etkilenmez. | DL-4 hesabı revizyonun satırlarını okur ve `Superseded` içerik kapalıdır (taslak `:392`): hesap zaten yapılamaz. Ret kodu SANDOP-CAPACITY'de yayımlı değildir: ortak sözleşme ek sürümüne gider (MOD-0190 §26.7 C-1, S-C; atıf). S&OP eşi S-2 ve S-A. | kapandı (JJ-3): öneri aynen. Ret kodu C-1 yayımlanmadan kabul edilmez (AC-CV05). |
| D18-4 | "Talep revizyonu `Invalidated` olunca (içerik hatalı) kapasite planı ne olsun?" | Plan "kaynağı geçersiz" diye işaretlenir; eski değerlendirmeler silinmez, işaretle görünür; yeni değerlendirme reddedilir; yeni plan güncel revizyonla açılır. | S&OP eşi D-3, S-1, S-B ve W-1 penceresi: servis kimliği olmadığından işaret ancak izinli bir kullanıcının ilk okumasıyla kurulur (MOD-0190 §26.4). İşaretin gösterimi bir yanıt alanı ister: ortak sözleşme ek sürümü (C-1; atıf). MOD-0190 açık nokta O-1 bu soruyu bu pakete bıraktı (MOD-0190 §26.4). | kapandı (JJ-4): öneri aynen; MOD-0190 O-1'in bu paketteki cevabıdır. İşaretin kurulduğu okuma ve denetimi §25.6, AC-CV07. |
| D18-5 | "Demand v2 alımı (DL-3) tek başına mı canlıya çıksın, gerçek hesapla (DL-4) birlikte mi?" | Birlikte. | DL-3 tek başına plan oluşturmayı gerçek talebe bağlar ama değerlendirme fikstür kâhininde kalır; gerçek kapsamdaki her değerlendirme `Failed` biter (§25.1). | kapandı (JJ-5): birlikte. |

### 25.4 Kabul ölçütleri (DL-3, taslak)

- [ ] **AC-CV01** [r2: (D18-1'e bağlı)] (JJ-1) Bir planın saklanan `demandPlanId`, `demandPlanVersion` ve `sourceChecksum` değerleri [r2: D18-1 kararındaki] JJ-1 kararındaki eşlemedir; `stateVersion` hiçbir yerde saklanmaz; özet, revizyonun kendi tanım önekini ve 64 büyük harf onaltılık özeti taşır; farklı bir değer 422 `INVALID_DEMAND_REFERENCE` ve sıfır yazmadır. **r3 (kesin):** `demandPlanId` = revizyonun `revisionId`'si, `demandPlanVersion` = `contentVersion` metni, `sourceChecksum` = `<revizyonun tanım öneki>:<64 büyük harf onaltılık özet>` (ör. `MOD0188-CANONICAL-2/SHA-256:…`); başka bir tanımın önekiyle sunulan özet, eksik ya da bilinmeyen önek ve başka uzunlukta özet de 422 `INVALID_DEMAND_REFERENCE` ve sıfır yazmadır. Yeni kod ya da alan yoktur; altı işlem ve üç olay SANDOP-CAPACITY'ye dosya değişikliği olmadan uyar.
- [ ] **AC-CV02** Okuma Gateway'e çağıranın token'ıyla gider: 5068'e doğrudan istek yok, servis token'ı yok; her çağrıda `Authorization`, `X-Tenant-Id`, `X-Legal-Entity-Id` ve `X-Correlation-Id` vardır; `ocelot.json` değişmez. r3: bu kural DL-4'ün gönderim okumasını da kapsar (JJ-6, AC-CL05).
- [ ] **AC-CV03** `createCapacityPlan`: `Published` olmayan ya da kapsam dışı revizyon 422 `INVALID_DEMAND_REFERENCE`, erişilemeyen üretici 503 `DEPENDENCY_UNAVAILABLE`; ikisinde de `capacity_plans`, `capacity_receipts`, `capacity_audit` ve `capacity_outbox` sayıları değişmez. [r2: (D18-2'ye bağlı)] (JJ-2) Talep izni olmayan çağıran 403 `FORBIDDEN` alır ve üretici çağrılmaz. **r3 (kesin):** `supplychain.capacity-plans.create` tutup `demand.plans.consume` tutmayan çağıran `createCapacityPlan`'da 403 `FORBIDDEN` alır; izin üretici çağrısından önce çağıranın token'ındaki izinden yerel olarak okunur (MOD-0190 §26.4 r6 deseni; atıf); dört koleksiyonun sayısı değişmez ve Gateway'e istek gitmez. Yalnız `supplychain.capacity-plans.read` tutan çağıranın plan ve değerlendirme okuması r1'deki gibi 200 döner, talep okuması yapılmaz ve talep izni eksikliği için hata almaz.
- [ ] **AC-CV04** Bileşik barındırıcı gerçek okuyucuyu kaydeder; fikstür okuyucu yalnız `Testing` ortamında kayıtlıdır; bileşik barındırıcı boş fikstür kümesiyle hiç çalışmaz. **r4b (F-1; ölçüt metni değişmedi):** bu ölçüt hedefi ölçer; bugün fikstür okuyucular tohum açık her Production dışı ortamda kayıtlıdır (`services/Diten.SupplyChainService/src/Diten.SupplyChainService.Api/Program.cs:125`, `:134`; `services/Diten.SupplyChainService/src/Diten.SupplyChainService.Api/Composition/DemandConsumerComposition.cs:19`). Kısıt fikstür okuyucusunun eşi AC-CL12 ve §26.7 sabotajıdır (TN-C8; CT okuması).
- [ ] **AC-CV05** [r2: (D18-3 ve D18-4'e bağlı) `Superseded` ve `Invalidated` kaynak davranışı karara göredir.] **r3 (JJ-3, JJ-4; kural §25.6):** (a) `Superseded`: var olan değerlendirmeler ve sonuçları değişmez ve okunur; o planın bir senaryosu için yeni değerlendirme gönderimi açık bir kodla reddedilir, sıfır yazma (değerlendirme, makbuz, denetim, olay, etkin yuva yok), plan işaretlenmez (CT önerisi; r4, F-2); senaryo oluşturma etkilenmez; aynı ufuk ve güncel `Published` revizyonla `createCapacityPlan` 201 döner. (b) `Invalidated`: ilk izinli okumadan sonra plan "kaynağı geçersiz" işaretlidir; planın sözleşme `status`'ü değişmez (CT önerisi; r4, F-2); [r3: hiçbir plan, senaryo ya da değerlendirme silinmez ya da değişmez;] r4 (F-2): hiçbir plan, senaryo ya da değerlendirme silinmez (JJ-4); işaret dışında değişmez; işaretli planda yeni değerlendirme gönderimi açık bir kodla reddedilir; aynı ufuk ve güncel `Published` revizyonla yeni plan 201 döner; işaret hiç kalkmaz (CT önerisi; r4, F-2). Ret kodu ya da işaret gösterimi gerektiren kısım, ortak sözleşme ek sürümü (C-1) yayımlanmadan kabul edilemez; servis davranışı (işaret saklanır, gönderim reddedilir, yeni plan açılır) okuyucu dikişiyle C-1'den önce ölçülebilir, ama kod adı C-1'de konana kadar test yalnız "reddedildi ve sıfır yazma"yı ölçer.
- [ ] **AC-CV06** Talep miktarı, güveni ya da serisi saklanmaz: r1 §16 ikinci satırındaki `CapacityIsolationTests` döngüsü yeşil kalır.
- [ ] **AC-CV07** (r3; JJ-4) *Tek işaret, tek denetim satırı.* Aynı işaretsiz plan için `Invalidated` okuyan iki ya da daha çok eşzamanlı gönderim planı tam bir işaret ve tam bir `CapacityPlanSourceInvalidated` denetim satırıyla bırakır (ad CT önerisi, §27). İşaret koşullu güncellemedir: süzgeci `TenantId`, `LegalEntityId`, plan kimliği, silinmemiş ve "işaret yok"tur; denetim satırı yalnız güncelleme bir kaydı değiştirdiyse aynı işlemde yazılır ve `TenantId` ile `LegalEntityId` taşır. Başka kiracı ya da şirketin isteği işaretlemez ve denetim satırı yazmaz. Okumayı yapan reddedilen gönderimin kendi satırları (değerlendirme, makbuz, modül denetimi, olay, yuva) yazılmaz; işaret ve denetim satırı tek yazmadır.

### 25.5 Test beklentileri ve kapılar (DL-3)

Her ölçüt için bir test ve her kritik korumada sabotaj kanıtı (koruma kaldırılır → kırmızı, geri konur → yeşil): AC-CV01 eşleme `stateVersion`'a çevrilir; AC-CV02 okuyucu 5068'e yönlendirilir ve `X-Legal-Entity-Id` başlığı düşürülür; AC-CV03 talep izni denetimi kaldırılır; AC-CV04 fikstür okuyucu `Testing` dışı bir barındırıcıda kaydedilir. E5 kanıtı Gateway üzerinden gerçek üretici okumasıdır; fikstür ya da sahte okuyucu sonucu canlı kanıt değildir. Üretim kod yolunda sabit ya da varsayılan kiracı yoktur. **r3:** AC-CV01 — başka tanımın öneki kabul edilir (kırmızı); AC-CV03 — yerel `demand.plans.consume` denetimi kaldırılır, istek üreticiye gider (kırmızı); yalnız `.read` tutan çağırana talep okuması yapılır (kırmızı); AC-CV05 — `Superseded` denetimi gönderimden kaldırılır ve değerlendirme açılır (kırmızı); `Superseded` okuması planı işaretler (kırmızı); işaretli planda gönderim kabul edilir (kırmızı); işaretli plan yeni planı yinelenen sayıp engeller (kırmızı); AC-CV07 — süzgeçten "işaret yok" koşulu ya da `TenantId` kaldırılır, iki eşzamanlı okuma iki denetim satırı bırakır ya da başka kiracının planını işaretler (kırmızı). Eşzamanlılık testi gerçek MongoDB işlemleriyle (süitin kendi replika kümesi) koşar. `Superseded` ve `Invalidated` davranışı okuyucu dikişiyle ölçülür; E5 kanıtı yine Gateway üzerinden gerçek üretici okumasıdır.

Kapılar:

- [x] [r2: D18-1…D18-5 sahip kararları (Beste).] r3: kapandı — JJ-1…JJ-5 (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-03-02.md`).
- [ ] G-1: Demand v2 üretici sözleşmesi merkezi kararla donduruldu (MOD-0190 §26.7 G-1 ile aynı kapı; atıf). r3: ölçüldü, karşılanmadı — taslak `2.0.0-draft.1` (`services/Diten.PlanningService/contracts/drafts/demand-v2.openapi.yaml:4`).
- [ ] `demand.plans.consume` rol ataması [r2: rol şablonlarının sahibince yapıldı (D18-2'den sonra)] r3: JJ-2'ye göre `.create` ve `.evaluate` tutan rollere, yalnız `.read` tutana değil; Auth'ta Ali yapar (XMC-001). Bu paket atamaz.
- [ ] `Program.cs` bileşimi ve §22 "Accepted composition" yeniden sabitlemesi (integration-agent).
- [ ] SANDOP-CAPACITY sabitinin taşınması: bugünkü dosya `info.version: 3.1.0` (`docs/analysis/contracts/sandop-capacity.openapi.yaml:11`), LF sha256 `bbe466ad18d37ed99169be42d52e1939251a7b29f6cacf46398e132473f4b927`; r1 §22 ve §23.3 3.0.0 YAML'ını (`5213b5353267…adab`) sabitler. Taşıma bir CT kararıdır ve DL-3 kabulünden önce gelir (MOD-0190 TN-3'ün eşi; atıf). r2 taşımaz. r3 de taşımaz (2026-12-03 ölçümü: dosya hâlâ 3.1.0, aynı LF sha256).
- [ ] r3 (JJ-3, JJ-4): ortak sözleşme ek sürümü (MOD-0190 §26.7 C-1; S-C; atıf) `evaluateCapacityScenario` için `Superseded` ret kodunu ve işaretli plan ret kodunu, `CapacityPlan` yanıtında işaretin gösterimini yayımladı. Sahibi C-1 hattıdır; bu paket sözleşme dosyasını açmaz.
- [ ] r3 (JJ-5): DL-4 kapıları (§26.9) da kapandı; DL-3 tek başına yayına çıkmaz.
- [ ] [r2: r2 bağımsız incelemesi (CT-APR-02) ve onay satırı (CT-APR-01).] [r3: r3 bağımsız incelemesi (CT-APR-02) ve onay satırı (CT-APR-01).] r4: r3'ün bağımsız incelemesi yapıldı (`docs/records/reviews/MOD-0192/2026-12-03-8adcc36e.md`, UYGUN; F-1…F-4 r4'te işlendi); [r4: r4 bağımsız incelemesi (CT-APR-02) ve onay satırı (CT-APR-01) bekler.] r4b: r4'ün bağımsız incelemesi yapıldı (`docs/records/reviews/MOD-0192/2026-12-03-f17bf6b1.md`, UYGUN; F-1…F-3 r4b'de işlendi); r4b metni yeni LF sha256 taşıdığından r4b bağımsız incelemesi (CT-APR-02) ve onay satırı (CT-APR-01) bekler.
- [x] r4 (KK-4): §22 Q292 kapısının SUPPLY-CONSTRAINTS koşulu DL-3 alımı için kapı değildir (§22 r4 notu); kapı metninin güncellenmesi C-1'dedir.
- [ ] r4 (F-4): paket, karar kayıtları (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-03-02.md`, `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-03-03.md`) ve inceleme kayıtları aynı birleşmede ana dala gider (§26.9 aynı kapı). r4b (F-3): listeye `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-03-04.md` (KK-7) eklendi; onay PR'ının gövde satırı §26.9'dadır.

### 25.6 Kaynak durumu sonradan değişen revizyon (JJ-3, JJ-4)

r3'te eklendi. Kararlar JJ-3 ve JJ-4'tür; bu alt bölüm onları bu modülün işlemlerine bağlar. Sahip kararı olmayan her ayrıntı "CT önerisi" ya da "TN" diye yazılıdır.

- **Kaynak durumunu hangi okuma görür.** DL-3 ve DL-4'te var olan bir planın kaynağını okuyan tek işlem `evaluateCapacityScenario`'dur: JJ-6 gereği talep satırları gönderim anında gönderenin token'ıyla okunur; okuma önce revizyonun durumunu sorar. `createCapacityPlan` yalnız yeni planın revizyonunu okur (`Published` değilse 422, AC-CV03). `getCapacityPlan`, `getCapacityScenario`, `getCapacityEvaluation` ve `createCapacityScenario` üreticiyi okumaz (CT önerisi; S&OP'ta görüntülemenin işaret koyması S-B kararıdır ve buraya kendiliğinden taşınmaz). Sonuç: işaret, işaretsiz planda ilk değerlendirme gönderimiyle kurulur; o ana kadar plan işaretsiz görünür. Bu, MOD-0190 W-1 penceresinin eşidir (servis kimliği yok, G-4); kapanış koşulu aynıdır (MDM / Auth servis kimliği; Ali'nin tahmini Aralık 2026 ortası — tahmindir, taahhüt değildir).
- **`Superseded` (JJ-3).** Gönderim reddedilir; plan işaretlenmez (CT önerisi; r4, F-2); var olan değerlendirmeler değişmez. Ret kodu: CT önerisi, MOD-0190'ın C-1 için önerdiği 422 `DEMAND_REFERENCE_SUPERSEDED` kodunun aynısı (iki modülün ortak sözleşmesi; bir anlam, bir kod). `evaluateCapacityScenario` bugün 422 olarak yalnız `INVALID_CONSTRAINT_REFERENCE` ilan eder (`docs/analysis/contracts/sandop-capacity.openapi.yaml:618-619`); kod C-1'de yayımlanmadan kullanılmaz ve sessizce başka yayımlı koda düşülmez.
- **`Invalidated` (JJ-4).** İşaret, MOD-0192'nin kendi plan kaydında servis içi durumdur; sözleşme `status` değeri değildir ve onu değiştirmez (CT önerisi; r4, F-2). İşaret bir kez konunca kalkmaz (CT önerisi; r4, F-2; AC-CV05 (b)). Koşullu güncelleme ve tek denetim satırı AC-CV07'dir. İşaretli planda gönderim reddedilir: CT önerisi, ret kodu C-1'de konur (bugün `evaluateCapacityScenario` için yayımlı uygun kod yok). Okuma `Invalidated` döndüğünde işaret ve denetim satırı kendi işleminde yazılır, ardından ret döner; reddedilen gönderimin kendi satırı yazılmaz. Yayımlı ekin "All failures leave no new write" cümlesinin bu okuması MOD-0190 TN-4 (v) ile aynı açık okumadır (atıf); sözleşme sahibi kabul etmezse ifade C-1'e gider.
- **Hata sırası (CT önerisi, teknik tasarımda teyit).** `evaluateCapacityScenario`: 401 → 403 (kendi izni) → 400 → 404 (senaryo) → aynı anahtar tekrarı → 409 `EVALUATION_ALREADY_ACTIVE` → 403 (`demand.plans.consume` yok) → kaynak durumu (işaretli plan ya da `Invalidated` → ret; `Superseded` → ret) → talep satırları ve hesap girdisi (AC-CL05, AC-CL07, AC-CL08). İşaretli plan kaynak okuması yapmaz. Yayımlı ortak adımlar yerlerini korur (ek `:13`).
- **Gösterim.** İşaret ve `Superseded` notu plan sayfasında gösterilir; 3.1.0 `CapacityPlan` yanıtında bunun için alan yoktur. Alan C-1 ek sürümüyle gelir; gelmeden gösterim kısmı kabul edilmez. Yeni kullanıcı metinleri 7 dildedir (r1 §23.9).

## 26. Gerçek kapasite hesabı (D-19)

> Taslak, DL-4 (r2). Kaynak: düzeltme planı D-19 (K-224; planda "sahip kararı gerekir"). Sahip kararları: **Z-2** ve **AA-13** (Beste). Bu bölüm kod izni vermez. DL-4, DL-1'e ve gerçek talep miktarı için DL-3'e dayanır. **r3:** ayrıntı kararları **JJ-6…JJ-13** (Beste, `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-03-02.md`; D19-1…D19-8'de CT önerileri aynen); JJ-13'ün bağlı sorusu ve kesinleştirmede çıkan iki soru §26.10'dadır. **r4:** o üç soru (D19-9, D19-10, D19-11) **KK-4, KK-5, KK-6** ile kapandı (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-03-03.md`; §26.10).

### 26.1 Sahip kararları (aynen)

- **Z-2** (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-01-04.md`): "**Sonsuz kapasite**: dönem yükü hesaplanır, kapasiteyi aşan yük raporlanır (darboğaz); yük başka döneme kaydırılmaz. Sonlu kapasite ayrı iş."
- **AA-13** (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-02-04.md`): "Kaynak, dönem başına kapasite ve kalem başına birim yük katsayısı MOD-0192'nin kendi verisi, planlamacı girer; yük = Demand v2 miktarı × katsayı; sonsuz modda aşan dönem darboğaz (Z-2)."
- **r3 — JJ-6…JJ-13** (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-03-02.md`, aynen): JJ-6 "Değerlendirmeyi gönderen kullanıcının yetkisiyle gönderim anında; yalnız türetilmiş yük saklanır." · JJ-7 "Demand v2'nin haftası." · JJ-8 "SKU başına." · JJ-9 "Evet, aynı kaynakta toplanır." · JJ-10 "Sıfır sayılmaz; değerlendirme açılmaz ya da `Failed` biter. Katsayısı olmayan SKU o kaynağı yüklemez." · JJ-11 "Açık bir kodla reddedilir." · JJ-12 "Ayrı, MOD-0192'ye ait sözleşme; SANDOP-CAPACITY'ye eklenmez." · JJ-13 "Evet, uygulanır. Bağlı soru (`constraintRefs` kullanılmazsa §22 Q292 kapısının SUPPLY-CONSTRAINTS koşulu düşer mi) paket revizyonunda CT ölçümüyle yazılır; sahip kararı gerekirse ayrıca sorulur."

### 26.2 Hesap kuralı

Değerlendirmenin `resourceRefs` listesindeki her kaynak `r` ve plan ufkundaki her dönem `p` için:

- `yük(r, p)` = Σ (planın bağlı olduğu Demand v2 revizyonunun `p` dönemindeki satırları) `grossQuantityBaseUom` × `katsayı(kalem, r)` (AA-13). [r2: "Kalem", "dönem" ve depo okumaları D19-2, D19-3 ve D19-4'tür.] **r3:** dönem `p` revizyonun haftasıdır (JJ-7); kalem satırın `skuId`'sidir (JJ-8); bir SKU'nun bütün depolardaki (`warehouseId`) satırları aynı kaynakta toplanır (JJ-9); katsayısı olmayan `(skuId, r)` çifti `r`'yi yüklemez (JJ-10); yalnız `valueKind` = `Known` satırlar toplanır, `Missing` / `Unknown` satır değerlendirmeyi açtırmaz (JJ-10, AC-CL07).
- `kapasite(r, p)` = MOD-0192'de girilmiş dönem kapasitesi (AA-13); [r2: senaryo düzeltmesinin eklenip eklenmeyeceği D19-8'dir.] **r3 (JJ-13):** kullanılabilir kapasite = girilmiş dönem kapasitesi + senaryonun aynı `resourceRef`, `period` ve `uomId` taşıyan `adjustments` satırlarındaki `availableCapacityDelta` toplamı (aynı üçlüde birden çok satır varsa toplanır: CT okuması). Darboğaz kuralındaki `kapasite(r, p)` bu kullanılabilir kapasitedir. [r3: Eksiye düşen kullanılabilir kapasite D19-10, girilmemiş dönem kapasitesi D19-11'dir (§26.10, açık).] **r4 (KK-5):** kullanılabilir kapasite eksiye düşerse değer olduğu gibi kullanılır: sıfıra kırpılmaz, senaryo oluşturma bu yüzden reddetmez (AC-CL13). **r4 (KK-6):** istenen bir `r` için ufuktaki bir `p` haftasının dönem kapasitesi hiç girilmemişse değerlendirme açılmaz; girilmemiş kapasite sıfır sayılmaz, o hafta atlanmaz (AC-CL14). Girilmiş `0` değeri girilmiş kapasitedir, "girilmemiş" sayılmaz; senaryo düzeltmesi girilmemiş dönem kapasitesinin yerini tutmaz (ikisi CT okuması). `constraintRefs` hesaba girmez (JJ-13).
- **Darboğaz (Z-2):** `yük(r, p) > kapasite(r, p)` ise tek bir `Bottleneck` satırı: `resourceRef` = `r`, `period` = `p`, `requiredCapacity` = yük, `availableCapacity` = kapasite, `shortfall` = yük − kapasite, `uomId` = kaynağın kapasite birimi. Şekil yayımlı `Bottleneck` şemasıdır (`docs/analysis/contracts/sandop-capacity.openapi.yaml:1080-1101`); alan eklenmez.
- `yük(r, p) ≤ kapasite(r, p)` ise satır yoktur. CT okuması: Z-2 "aşan yük raporlanır" der; eşitlik aşma değildir.
- **Yük kaydırılmaz (Z-2):** bir dönemin yükü yalnız o dönemin satırlarından gelir; aşan kısım ne önceki ne sonraki döneme eklenir.
- Ondalık: yayımlı `Decimal` metni, değişmez kültür (r1 §8); hesap ondalık türde yapılır, kayan nokta yoktur; çarpımın ölçeği ve yuvarlama teknik nottur (TN-C1); sessiz yuvarlama yoktur.
- Birim (CT önerisi, D19-3 ile teyit; r3: JJ-8 ile katsayı SKU başına, birim kuralı bu satırdaki CT önerisidir): katsayının anlamı "kalemin temel biriminin bir birimi başına kaynağın kapasite birimi"dir. Demand v2 miktarı temel birimdedir (`baseUomId`, `services/Diten.PlanningService/contracts/drafts/demand-v2.openapi.yaml:1093-1104`); birim dönüşümü yapılmaz.
- Sonlu kapasite (yükü kaydıran hesap) DL-4'te yoktur (Z-2: "Sonlu kapasite ayrı iş"). Sözleşmede `evaluationMode` `Finite` değeri durur (`sandop-capacity.openapi.yaml:1072-1074`); [r2: DL-4'te `Finite` isteğinin ne olacağı D19-6'dır.] **r3 (JJ-11):** DL-4'te `Finite` isteği açık bir kodla reddedilir, sıfır yazma; sonsuz gibi hesaplanmaz. Kod `evaluateCapacityScenario` için yayımlı değildir (422 olarak yalnız `INVALID_CONSTRAINT_REFERENCE`, `docs/analysis/contracts/sandop-capacity.openapi.yaml:618-619`): C-1 ek sürümünde konur; o zamana dek sessizce yayımlı başka bir koda düşülmez.

### 26.3 MOD-0192'nin kendi verisi (AA-13)

| Nesne (ad CT önerisi) | Anlam | Asgari alanlar (CT önerisi) |
|---|---|---|
| `CapacityResource` | Kaynak (ör. hat, iş merkezi) | `TenantId`, `LegalEntityId` (sunucu çözer), kod, ad, kapasite birimi (`uomId`); `EntityBase`, soft delete |
| `ResourcePeriodCapacity` | Bir kaynağın bir dönemdeki kapasitesi | kaynak, dönem (D19-2; r3: JJ-7, Demand v2 haftası), kapasite (`Decimal`, sıfır ya da pozitif) |
| `ItemLoadFactor` | Bir kalemin bir kaynağa birim yükü | kalem (D19-3; r3: JJ-8, `skuId`), kaynak, katsayı (`Decimal`, sıfır ya da pozitif) |

- "Planlamacı girer" (AA-13) bir ekran, yazma komutları ve izin ister. Hiçbiri r1'de yoktur: altı SANDOP-CAPACITY işlemi kapasite verisi yazmaz (r1 §21). Yeni işlemler bir sözleşme sürümü ister; [r2: yeri D19-7'dir (atıf).] **r3 (JJ-12):** yeri ayrı, MOD-0192'ye ait yeni bir sözleşmedir; SANDOP-CAPACITY'ye eklenmez. Sözleşme ayrı, sürümlü, tek yazarlı bir tanım işiyle yazılır (r1 §5); dosya adı, işlem adları ve sürüm o işte konur, r3 uydurmaz. Bu sözleşme ortak dosyaya dokunmaz; ama DL-4'ün `evaluateCapacityScenario` üzerindeki yeni ret kodları (JJ-3, JJ-4, JJ-10, JJ-11) ve TN-C4 ek metni SANDOP-CAPACITY'nin işidir ve C-1'de kalır.
- Yeni izin anahtarı, Gateway rotaları (integration-agent), sayfa ve eylem kaydı (§24) ve 7 dil metinleri gerekir. Adlar sözleşmeyle birlikte önerilir; r2 uydurmaz.
- Form alan sayısı formlar yazılınca sayılır; 8 ve altıysa GoldenReferenceSlim (§23 ile aynı kabuk, `_LayoutTenantShell`).
- Kiracı ve şirket kapsamı, çapraz kapsamda 404, soft delete, `Idempotency-Key` ve `X-Correlation-Id` kuralları r1'dekidir (§8, §12, §13).
- Bu üç nesne talep miktarı taşımaz (r1 §2). Alan adları r1 §16 ikinci satırının yasak listesindeki adları (`DemandQuantity`, `ForecastSeries`, `Confidence`, `DemandConfidence`, `Quantity`, `Series`) kullanmaz.

### 26.4 Değerlendirme nerede ve kimin adına çalışır

- Ölçüldü: değerlendirme 202 ile kabul edilir ve sonucu arka plan yürütücüsü üretir (`CapacityEvaluationExecutor : BackgroundService`, `CapacityEvaluationExecutor.cs:5`; çitli kira tasarımı r1 §21). Yürütücünün kullanıcı token'ı yoktur; servis token'ı altyapısı da yoktur (MOD-0190 §26.3, G-4; atıf). Demand v2 satır okuması çağıranın token'ıyla ve `demand.plans.consume` ile yapılır (§25.2).
- Bu yüzden yürütücü talep satırlarını kendisi okuyamaz. Seçenekler (D19-1; r3: JJ-6 ile (a) seçildi):
  - **(a) Gönderimde oku.** Değerlendirme isteği, çağıranın token'ıyla, revizyonun satırlarını sayfa sayfa okur, istenen kaynaklar için `(kaynak, dönem)` başına toplam yükü hesaplar ve değerlendirme kaydına yalnız bu türetilmiş yükü yazar; yürütücü yükü kapasiteyle karşılaştırır. Kalem miktarı saklanmaz. Okuma tam değilse (eksik sayfa, bütünlük hatası, üretici erişilemez) istek reddedilir ve değerlendirme açılmaz.
  - **(b) Servis kimliğini bekle.** Yürütücü satırları servis kimliğiyle okur. Kimlik MDM / Auth işidir (MOD-0190 W-1 kapanış koşulu; Ali'nin tahmini Aralık 2026 ortası — tahmindir, taahhüt değildir).
  - **(c) Eşzamanlı hesap.** 202 yerine 201: yayımlı işlem davranışını değiştirir, sözleşme sürümü ister; önerilmez.
- **CT önerisi: (a).** Gerekçe: bugünkü 202, kira ve çit tasarımı ile r1'in "talep miktarı saklanmaz" kuralı korunur ve iş servis kimliğine bağlanmaz. Bedeli: gönderim isteği revizyonun satırlarını okur (sayfa başına en çok 500 satır, taslak `:398`); süre ölçülmedi (TN-C6). Saklanan yük talep miktarı değildir: katsayıyla çarpılmış kapasite yüküdür.
- **r3 (JJ-6): (a) kabul edildi.** Gönderim isteği, gönderenin token'ıyla ve AC-CV02'deki başlıklarla, önce revizyonun durumunu (§25.6), sonra satırlarını sayfa sayfa okur; `(r, p)` başına türetilmiş yükü hesaplar; değerlendirme kaydına yalnız türetilmiş yükü ve okunan revizyonun kimliği ile sürümünü yazar (alan adları teknik tasarım; r1 §16 yasak listesindeki adlar kullanılmaz, AC-CL06). Yürütücü kira / çit tasarımı (r1 §21) değişmez; yürütücü talep okumaz, saklanan yükü kullanılabilir kapasiteyle (§26.2) karşılaştırır. Okuma tam değilse değerlendirme açılmaz (AC-CL05). Gönderim isteğinin süresi TN-C6'dır.

### 26.5 [r2: Açık kararlar] Kararlar (D-19 ayrıntıları) — sahip: Beste; r3: JJ-6…JJ-13 ile kapandı

| # | Soru (sade) | CT önerisi | Gerekçe / atıf | Durum (r3) |
|---|---|---|---|---|
| D19-1 | "Talep miktarları değerlendirme gönderilirken kullanıcının yetkisiyle mi okunsun, yoksa servis kimliği gelene kadar beklensin mi?" | Gönderimde oku, yalnız türetilmiş yükü sakla (§26.4 (a)). | §26.4. | kapandı (JJ-6): (a) gönderimde oku, yalnız türetilmiş yük; §26.4 r3 maddesi, AC-CL05. |
| D19-2 | "Kapasite dönemi Demand v2'nin haftası mı olsun?" | Evet: dönem = revizyonun haftası (`weekNumber` 1–52, `weekStart`, `weekEnd`). Dönemin metin biçimi teknik tasarımdır (bugünkü fikstür `2027-W03` kullanır, `CapacityEvaluationExecutor.cs:13`). | Demand v2 satırları haftalıktır (taslak `:1093-1104`). Ay gibi başka bir dönem bir toplama kuralı ister. | kapandı (JJ-7): dönem = Demand v2 haftası; metin biçimi teknik tasarım. |
| D19-3 | "Katsayı hangi 'kalem' için girilsin: Demand v2 satırının SKU'su mu, ürün (Item) mü?" | SKU (`skuId`). | Demand v2 satır anahtarı `skuId` + `warehouseId` + `weekNumber`'dır (taslak `:1096`). Ürün düzeyi bir SKU → ürün eşlemesi (MDM) ister. | kapandı (JJ-8): `skuId`. |
| D19-4 | "Bir SKU'nun farklı depolardaki talebi aynı kaynağa toplanarak mı yüklensin?" | Evet; v1'de depo ayrımı yok, yük bütün depoların toplamıdır. Kaynak ile depo / tesis bağı sonraki iştir. | Satırlar depo başınadır (`warehouseId`); AA-13 depo anmaz. | kapandı (JJ-9): depolar toplanır; kaynak ile depo / tesis bağı sonraki iş. |
| D19-5 | "Talep değeri bilinmeyen (`Missing` / `Unknown`) satır varsa ne olsun?" | Değerlendirme açılmaz ya da `Failed` biter; bilinmeyen değer sıfır sayılmaz. Bir SKU için bir kaynakta katsayı yoksa o SKU o kaynağı yüklemez (eksik veri değil, ilişki yok). | Taslakta `valueKind` `Known` / `Missing` / `Unknown`; miktar yalnız `Known`'da vardır (`:1105-1108`, `:1115-1118`). Sessiz sıfır yanlış bir "darboğaz yok" sonucu verir. Nedenin gösterimi: `CapacityEvaluation` şemasında hata nedeni alanı yok (`sandop-capacity.openapi.yaml:1102-1140`) → ortak sözleşme ek sürümü (atıf). | kapandı (JJ-10): sıfır sayılmaz; JJ-6 ile satırlar gönderimde okunduğu için değerlendirme açılmaz (AC-CL07); katsayısız SKU yüklemez. |
| D19-6 | "Sonlu kapasite ayrı iş olduğuna göre, DL-4'te biri `Finite` değerlendirme isterse ne olsun?" | Açık bir kodla reddedilir, sıfır yazma; sonsuz gibi hesaplanmaz. | Sözleşme `Finite` değerini taşır; bugün yalnız fikstür kâhini cevaplar. Ret kodu yayımlı değildir → ortak sözleşme ek sürümü (atıf). | kapandı (JJ-11): açık kodla ret, sıfır yazma; kod C-1'de (AC-CL08). |
| D19-7 | "Kaynak, dönem kapasitesi ve katsayı giriş işlemleri hangi sözleşmede yayımlansın?" | Ayrı, MOD-0192'ye ait bir sözleşme. | Bu veri yalnız MOD-0192'nindir (AA-13). SANDOP-CAPACITY'ye eklemek MOD-0190 ile ortak sürüm işidir (`x-owner`, `:15`; C-1 hattı, S-C; atıf); ayrı sözleşme ortak dosyaya dokunmaz. Karar sahip ve sözleşme sahiplerinindir. | kapandı (JJ-12): ayrı MOD-0192 sözleşmesi (AC-CL10). |
| D19-8 | "Senaryodaki kapasite düzeltmesi (`adjustments`) girilen dönem kapasitesine eklensin mi; kısıt başvuruları (`constraintRefs`, SUPPLY-CONSTRAINTS) hesapta ne yapsın?" | Düzeltme eklenir: kullanılabilir kapasite = dönem kapasitesi + `availableCapacityDelta` (aynı kaynak, dönem ve birim). Temel kapasite artık MOD-0192 verisi olduğundan (AA-13) `constraintRefs` hesapta kullanılmaz. §22'deki Q292 kapısının "SUPPLY-CONSTRAINTS sözleşmesi var" koşulunun düşüp düşmediği ayrıca sorulur. | `adjustments` ve `constraintRefs` şeması §23.6 (`constraintRefs` zorunlu dizi, boş olabilir); kapı metni §22. | kapandı (JJ-13): düzeltme uygulanır, `constraintRefs` hesaba girmez (AC-CL09); bağlı soru ölçüldü, açık karar D19-9 (§26.10). |

### 26.6 Kabul ölçütleri (DL-4, taslak)

- [ ] **AC-CL01** Yük formülü: bilinen satırlar ve katsayılarla `yük(r, p)` = Σ miktar × katsayı; sonuç ondalık metin olarak beklenenle bayt bayt aynıdır; kayan nokta yoktur. **r3 (JJ-7, JJ-8, JJ-9):** dönem revizyonun haftasıdır; katsayı `(skuId, kaynak)` başınadır; aynı SKU'nun iki deposundaki satırlar aynı kaynakta toplanır (iki depolu örnekte yük, iki miktarın toplamı × katsayıdır); başka haftanın satırı o haftanın yüküne girmez.
- [ ] **AC-CL02** Sonsuz kapasite: yükün kapasiteyi aştığı her `(r, p)` için tek darboğaz satırı vardır ve `shortfall` = yük − kapasite'dir; yükün kapasiteye eşit ya da altında olduğu dönem için satır yoktur. r3: buradaki kapasite §26.2'deki kullanılabilir kapasitedir (JJ-13, AC-CL09)[r3: ; dönem kapasitesi girilmemiş `(r, p)` ve eksi kullanılabilir kapasite D19-11 ve D19-10'a bağlıdır ve o kararlar gelmeden bu iki durum ölçüt dışıdır]. r4: iki durum artık ölçüt içindedir: eksi kullanılabilir kapasite AC-CL13 (KK-5), girilmemiş dönem kapasitesi AC-CL14 (KK-6).
- [ ] **AC-CL03** Kaydırma yok: iki dönemli örnekte ilk dönem aşar, ikinci dönemde boş kapasite vardır; ilk dönemin satırı fazlanın tamamını gösterir, ikinci dönem için satır yoktur ve ikinci dönemin yükü değişmez.
- [ ] **AC-CL04** Kendi veri: kaynak, dönem kapasitesi ve katsayı izinli planlamacı tarafından girilir ve değiştirilir; başka kiracı ya da şirket 404; izinsiz istek 403 ve sıfır yazma; her yazma §27'deki denetim satırını bırakır; ekran metinleri 7 dilde; izinsiz kullanıcı sayfa iskeleti görmez (UAS-001).
- [ ] **AC-CL05** [r2: (D19-1'e bağlı)] (JJ-6, JJ-2) Değerlendirme Demand v2 satırlarını yalnız çağıranın token'ıyla okur; eksik ya da doğrulanmamış okuma değerlendirme açmaz (sıfır yazma); kısmi yükle `Completed` bir değerlendirme yoktur. **r3 (kesin):** okuma `evaluateCapacityScenario` isteğinin içinde, gönderim anında, AC-CV02'deki yolla ve başlıklarla yapılır; yürütücü (`CapacityEvaluationExecutor`) Demand v2'ye hiç istek atmaz. Değerlendirme kaydına yalnız `(r, p)` başına türetilmiş yük ile okunan revizyonun kimliği ve sürümü yazılır; satır, SKU miktarı ya da depo miktarı yazılmaz. Eksik sayfa, bütünlük hatası ya da erişilemeyen üretici: değerlendirme açılmaz — sıfır değerlendirme, makbuz, denetim, olay ve etkin yuva; erişilemeyen üretici yayımlı 503 `DEPENDENCY_UNAVAILABLE`'dır. `supplychain.capacity-plans.evaluate` tutup `demand.plans.consume` tutmayan çağıran 403 `FORBIDDEN` alır, üretici çağrılmaz, sıfır yazma (JJ-2; sıra §25.6).
- [ ] **AC-CL06** Talep miktarı saklanmaz: yeni koleksiyonlar ve değerlendirme kaydı r1 §16 yasak listesindeki adları taşımaz; `CapacityIsolationTests` döngüsü yeni koleksiyonları da tarar.
- [ ] **AC-CL07** [r2: (D19-5'e bağlı)] (JJ-10) `Missing` ya da `Unknown` satır sıfır sayılmaz. **r3 (kesin):** istenen kaynaklardan en az birinde katsayısı olan bir SKU'nun ufuk haftalarındaki herhangi bir satırı `Missing` ya da `Unknown` ise değerlendirme açılmaz: ret, sıfır yazma (JJ-10'un "açılmaz" kolu; JJ-6 ile satırlar yalnız gönderimde okunduğu için "`Failed` biter" kolu DL-4'te oluşmaz). Ret kodu C-1'de konur; konana dek test yalnız "reddedildi ve sıfır yazma"yı ölçer. Hiçbir istenen kaynakta katsayısı olmayan SKU'nun `Missing` / `Unknown` satırı ret sebebi değildir, çünkü o SKU hiçbir istenen kaynağı yüklemez (CT okuması; bağımsız inceleme teyit eder). Katsayısı olmayan `(skuId, r)` çifti `r`'nin yüküne 0 katkı verir ve hata değildir.
- [ ] **AC-CL08** [r2: (D19-6'ya bağlı)] (JJ-11) `Finite` isteği sonsuz gibi hesaplanmaz. **r3 (kesin):** gerçek kapsamda `evaluationMode` = `Finite` isteği açık bir kodla reddedilir: sıfır değerlendirme, makbuz, denetim, olay ve etkin yuva; Demand v2 okunmaz. Kod C-1'de konur (§26.2 r3). Fikstür kâhininin `Finite` sonucu yalnız `Testing` ortamında kalır (TN-C5).
- [ ] **AC-CL09** [r2: (D19-8'e bağlı) Senaryo düzeltmesi kullanılabilir kapasiteye karara göre yansır.] **r3 (JJ-13, kesin):** kullanılabilir kapasite = dönem kapasitesi + aynı `resourceRef`, `period` ve `uomId` taşıyan düzeltmelerin `availableCapacityDelta` toplamıdır; pozitif düzeltme darboğazı kapatabilir, negatif düzeltme açabilir; başka bir kaynağın ya da haftanın düzeltmesi bu `(r, p)`'yi değiştirmez. Senaryo oluşturmada düzeltmenin `resourceRef`'i MOD-0192 verisinde yoksa ya da `uomId`'si kaynağın kapasite birimi değilse yayımlı 422 `INVALID_CONSTRAINT_REFERENCE`, sıfır yazma (r1 §12 "Resource belongs to resolved scope"; ek `:35` "altered tuple or UoM 422") (CT okuması, TN-C8; r4, F-1: bu cümle JJ-13 metninde yoktur, "kesin" etiketi yalnız önceki cümle içindir). [r3: `constraintRefs` sonucu değiştirmez: aynı senaryo farklı `constraintRefs` ile aynı darboğazları verir. Boş olmayan `constraintRefs`'in kabulü D19-9'a bağlıdır (§26.10).] r4 (KK-4): DL-4'te kabul edilen her senaryonun `constraintRefs`'i boştur (AC-CL12); `constraintRefs` hesaba girmez (JJ-13), bu yüzden "farklı `constraintRefs` ile aynı darboğaz" ölçümü gerçek bileşimde kurulamaz ve yerine şu gelir: hesap `constraintRefs`'i okumaz — aynı senaryo kaydında `constraintRefs` alanı değiştirilerek (test içinde, doğrudan veriyle) yürütülen hesap aynı darboğazları verir (ölçüm biçimi CT önerisi).
- [ ] **AC-CL10** (r3; JJ-12) Kaynak, dönem kapasitesi ve katsayı işlemleri ayrı, MOD-0192'ye ait sözleşmededir: SANDOP-CAPACITY'nin `paths` listesinde bu işlemlerden hiçbiri yoktur; yeni sözleşmenin işlemleri AC-CL04'teki kapsam, izin, denetim ve dil kurallarını taşır ve sözleşme testi her başarı ve hata şeklini kapsar.
- [ ] **AC-CL11** (r3; JJ-5) DL-3 ile DL-4 birlikte yayına çıkar: yayın kaydı DL-3'ün gerçek okuyucusunu ve DL-4'ün gerçek hesabını aynı yayında gösterir; gerçek okuyucusu kayıtlı ama yürütücüsü fikstür kâhini olan bir bileşik barındırıcı yayına alınmaz. **r4 (F-3) kanıt biçimi (CT önerisi; adlar teknik tasarımda):** (i) *otomatik test:* `Testing` dışı ortamda gerçek Demand v2 okuyucusu ile fikstür kâhini (`CAPACITY-EVAL-FIXTURE-192-01@1`, TN-C5) birlikte kayıtlı bir bileşik barındırıcı başlatmada hata verir ve hiçbir istek kabul etmez; ters bileşim (fikstür okuyucu + gerçek hesap) için de aynısı; yalnız "gerçek okuyucu + gerçek hesap" bileşimi açılır. Test bileşik barındırıcının kendi başlatma yolunu kullanır, kopyasını değil. (ii) *kabul kaydında denetlenecek alanlar:* DL-3 ve DL-4 kabul kayıtları aynı `Program.cs` bileşim özetini (§22 "Accepted composition" yeniden sabitlemesi) ve aynı yayın commit'ini gösterir; iki kayıttan birinde bu alan yoksa ya da değerler farklıysa AC-CL11 karşılanmamıştır.
- [ ] **AC-CL12** (r4; KK-4) *Senaryoda yalnız boş `constraintRefs`.* DL-3 / DL-4 gerçek bileşiminde `createCapacityScenario`: `constraintRefs: []` olan geçerli istek r1'deki gibi 201 döner ve senaryo boş diziyle saklanır; en az bir öğe taşıyan `constraintRefs` (öğe biçimi geçerli olsa da) yayımlı 422 `INVALID_CONSTRAINT_REFERENCE` döner; `capacity_scenarios`, `capacity_receipts`, `capacity_audit` ve `capacity_outbox` sayıları değişmez. Yeni hata kodu yoktur. Denetimin sırası yayımlı sıradır: aynı anahtarla birebir aynı geçerli istek, kısıt denetiminden önce özgün yanıtını yeniden döner (ek `docs/analysis/contracts/sandop-capacity-semantics-v3.0.0.md:46`; CT okuması). [r4: Gerçek bileşimde kısıt fikstür okuyucusu kayıtlı değildir; fikstürün tam başvuru kuralı yalnız `Testing` ortamında kalır (TN-C8).] **r4b (F-1):** Gerçek bileşimde kısıt fikstür okuyucusu kayıtlı değildir; okuyucu ve fikstürün tam başvuru kuralı DL-4'te yalnız `Testing` ortamında kayıtlı olacak (hedef; testi AC-CV04'ün eşi olarak bu ölçütün §26.7 sabotajı); bugün tohum açık her Production dışı ortamda kayıtlıdır (`services/Diten.SupplyChainService/src/Diten.SupplyChainService.Api/Program.cs:125`, `:134`; `services/Diten.SupplyChainService/src/Diten.SupplyChainService.Api/Composition/DemandConsumerComposition.cs:19`; TN-C8). SUPPLY-CONSTRAINTS sözleşmesi ya da üreticisi bu ölçütün kapısı değildir (KK-4).
- [ ] **AC-CL13** (r4; KK-5) *Eksi kullanılabilir kapasite olduğu gibi.* Dönem kapasitesi + düzeltme toplamı eksi olan bir `(r, p)` için: senaryo oluşturma bu yüzden reddetmez (201); hesap değeri sıfıra kırpmadan kullanır; darboğaz satırında `availableCapacity` eksi ondalık metindir ve `shortfall` = yük − kullanılabilir kapasite, yani yükten büyüktür (yayımlı `Decimal` deseni eksiye izin verir, `docs/analysis/contracts/sandop-capacity.openapi.yaml:726-728`; `Bottleneck` `:1080-1101`). Yükü sıfır olan haftada eksi kapasite de `yük > kapasite` olduğundan darboğaz satırı verir, `shortfall` = kapasitenin mutlak değeri (§26.2 kuralının sonucu; CT okuması, bağımsız inceleme teyit eder).
- [ ] **AC-CL14** (r4; KK-6) *Girilmemiş dönem kapasitesi.* İstenen kaynaklardan birinin ufuktaki (TN-C2) herhangi bir haftası için dönem kapasitesi hiç girilmemişse değerlendirme açılmaz: ret, sıfır değerlendirme, makbuz, denetim, olay ve etkin yuva; girilmemiş kapasite sıfır sayılmaz ve hafta atlanmaz. Ret, o haftada yük olmasa da verilir (KK-6 metni yükten bağımsızdır; CT okuması). Girilmiş `0` girilmiş kapasitedir ve reddettirmez; düzeltme satırı girilmemiş kapasitenin yerini tutmaz (CT okuması, §26.2). Varlık denetimi gönderimde yapılır, çünkü kararın "açılmaz" sonucu başka türlü kurulamaz (CT okuması; TN-C7'nin CT önerisiyle uyumlu). Ret kodu C-1'de konur (KK-6); konana dek test yalnız "reddedildi ve sıfır yazma"yı ölçer ve sessizce yayımlı başka bir koda düşülmez. Hata sırasındaki yeri: §25.6'daki "talep satırları ve hesap girdisi" adımı (CT önerisi).

### 26.7 Test beklentileri (DL-4)

Her ölçüt için bir test ve sabotaj kanıtı: çarpma toplamaya çevrilir (AC-CL01 kırmızı); eşitlik darboğaz sayılır ya da `shortfall` işareti ters çevrilir (AC-CL02 kırmızı); fazla sonraki döneme eklenir (AC-CL03 kırmızı); kaynak ya da katsayı süzgecinden `TenantId` kaldırılır (AC-CL04 kırmızı); `Unknown` sıfır sayılır (AC-CL07 kırmızı); bir talep miktarı alanı saklanır (AC-CL06 kırmızı). Testler gerçek MongoDB işlemleriyle (süitin kendi replika kümesi) koşar, sahte depoyla değil. E5 kanıtı Gateway üzerinden gerçek Demand v2 okumasıdır. r1 CapacityPlans süiti ve yürütücünün kira / çit kanıtı (X01–X10, r1 §21) yeşil kalır. **r3:** AC-CL01 — depolar ayrı kaynak satırına yazılır ya da yalnız ilk depo toplanır (kırmızı); katsayı ürün düzeyinde eşlenir (kırmızı); AC-CL05 — yürütücüye Demand v2 okuması eklenir ya da gönderimde okunan satırlar değerlendirme kaydına yazılır (kırmızı); yerel `demand.plans.consume` denetimi kaldırılır (kırmızı); eksik sayfayla değerlendirme açılır (kırmızı); AC-CL07 — `Missing` satır 0 sayılır ve değerlendirme açılır (kırmızı); katsayısız SKU için hata verilir (kırmızı); AC-CL08 — `Finite` isteği sonsuz gibi hesaplanıp 202 döner (kırmızı); AC-CL09 — düzeltme eklenmez ya da başka haftaya eklenir (kırmızı); bir `constraintRefs` değeri sonucu değiştirir (kırmızı); farklı birimdeki düzeltme kabul edilir (kırmızı); AC-CL10 — kaynak işlemlerinden biri SANDOP-CAPACITY'ye eklenir (kırmızı); AC-CL11 — gerçek okuyuculu bileşik barındırıcıda fikstür kâhini kayıtlı kalır (kırmızı). **r4:** AC-CL11 (F-3) — başlatma doğrulaması kaldırılır, "gerçek okuyucu + fikstür kâhini" barındırıcısı açılır ve 202 verir (kırmızı); AC-CL12 (KK-4) — boş olmayan `constraintRefs` kabul edilip saklanır (kırmızı); boş dizi reddedilir (kırmızı); gerçek bileşimde kısıt fikstür okuyucusu kaydedilir ve fikstürün tam başvurusu 201 alır (kırmızı); AC-CL13 (KK-5) — kullanılabilir kapasite sıfıra kırpılır (kırmızı); eksi sonuç veren düzeltmeyle senaryo oluşturma reddedilir (kırmızı); AC-CL14 (KK-6) — girilmemiş dönem kapasitesi 0 sayılır ve değerlendirme açılır (kırmızı); girilmemiş hafta atlanır ve değerlendirme `Completed` biter (kırmızı); girilmiş `0` "girilmemiş" sayılıp reddedilir (kırmızı); düzeltme satırı girilmemiş kapasitenin yerine sayılır (kırmızı).

### 26.8 Teknik notlar (sahip sorusu değil)

- **TN-C1** Çarpımın ölçeği ve yuvarlama kuralı teknik tasarımda yazılır ve AC-CL01 ile ölçülür.
- **TN-C2** Ufuk ile hafta: CT önerisi, `weekStart` değeri `horizonStart`–`horizonEnd` aralığındaki hafta hesaba girer; teknik tasarımda teyit edilir.
- **TN-C3** Okuyucu dikişi eşzamansızdır (bugün eşzamanlı `bool IsExact`, §25.1).
- **TN-C4** Ek metni: yayımlı ek değerlendirmeyi fikstüre bağlar — "Terminal fixture-only Completed/Failed is not a general optimizer claim" ve fikstürle uyumsuz `resourceRefs` için 422 `INVALID_CONSTRAINT_REFERENCE` (`docs/analysis/contracts/sandop-capacity-semantics-v3.0.0.md:37`; kapsam sınırları `:55`). Gerçek hesapta 422'nin anlamı "MOD-0192 verisinde olmayan kaynak" olur. Ek metninin değişmesi ortak sözleşme ek sürümü işidir (atıf: MOD-0190 §26.7 C-1, S-C); o sürüm yayımlanmadan DL-4 "genel hesap" diye kabul edilemez.
- **TN-C5** Fikstür kâhini `CAPACITY-EVAL-FIXTURE-192-01@1` yalnız `Testing` ortamında kalır (CT önerisi).
- **TN-C6** Gönderimde bütün satırların okunma süresi ölçülmedi; teknik tasarımda gerçek boyutlu bir revizyonla ölçülür.
- **TN-C7** (r3) Kullanılabilir kapasitenin (dönem kapasitesi + düzeltme) hangi anda okunduğu: gönderimde (yükle aynı istekte, değerlendirme kaydına yazılarak) ya da yürütücüde. CT önerisi: gönderimde; böylece sonuç gönderim anının verisine bağlıdır ve sonradan değişen dönem kapasitesi kabul edilmiş bir değerlendirmeyi değiştirmez. Teknik tasarımda yazılır, bağımsız inceleme teyit eder; iş kuralı gerektirdiği görülürse sahip sorusu olur. r4: KK-6'nın "değerlendirme açılmaz" sonucu, dönem kapasitesinin varlığının gönderimde denetlenmesini gerektirir (AC-CL14; CT okuması); değerin hangi anda okunduğu yine bu notun konusudur.
- **TN-C8** (r3) Senaryo ve değerlendirme doğrulamasının yeni kaynağı: bugün senaryo oluşturma ve değerlendirme gönderimi `IConstraintFixtureReader` ile doğrulanır (`services/Diten.SupplyChainService/src/Diten.SupplyChainService.Persistence/Features/CapacityPlans/CapacityRepository.cs:124`, `:162`) ve fikstür düzeltmeyi ve `resourceRefs`'i de fikstür değerine bağlar (`services/Diten.SupplyChainService/src/Diten.SupplyChainService.Infrastructure/Features/CapacityPlans/ConstraintFixtureReader.cs:13-19`). DL-4'te düzeltmenin `resourceRef` / `uomId`'si ve değerlendirmenin `resourceRefs`'i MOD-0192 verisine göre doğrulanır (AA-13; TN-C4); bu, D19-9'dan bağımsız olarak gereklidir. [r4: Fikstür okuyucu yalnız `Testing` ortamında kalır (AC-CV04'ün eşi).] **r4b (F-1):** Fikstür okuyucu DL-4'te yalnız `Testing` ortamında kayıtlı olacak (hedef; AC-CV04'ün eşi, AC-CL12 sabotajı §26.7). Bugün kayıt `if (demandSeed is not null)` bloğundadır (`services/Diten.SupplyChainService/src/Diten.SupplyChainService.Api/Program.cs:125`, kısıt okuyucusu `:134`) ve `DemandConsumerComposition.SeedFor` yalnız Production'da `null` döner (`services/Diten.SupplyChainService/src/Diten.SupplyChainService.Api/Composition/DemandConsumerComposition.cs:19`; tohum `DemandFixtures:Enabled` ile açılır, `:21`): tohum açık her Production dışı ortamda okuyucu kayıtlıdır (2026-12-03 ölçümü, HEAD `e347a7f11`). r4 (KK-4): gerçek bileşimde `constraintRefs` doğrulaması bir kaynağa sorulmaz; yalnız "dizi boş mu" denetimidir (AC-CL12).

### 26.9 Kapsam dışı ve kapılar

Kapsam dışı: sonlu kapasite ve yük kaydırma (Z-2, ayrı iş); iyileştirici (optimizer); grafik; bütün dönemlerin yük tablosu (sözleşme yalnız darboğaz döndürür; gerekirse yeni alan → sözleşme sürümü); kaynak ile depo / tesis bağı; ürün düzeyi katsayı.

Kapılar:

- [x] [r2: D19-1…D19-8 sahip kararları (Beste).] r3: kapandı — JJ-6…JJ-13 (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-03-02.md`).
- [x] [r3: D19-9, D19-10 ve D19-11 sahip kararları (Beste; §26.10). D19-9 kapanmadan AC-CL09'un boş olmayan `constraintRefs` kısmı, D19-10 ve D19-11 kapanmadan AC-CL02'nin o iki durumu kabul edilmez.] r4: kapandı — KK-4, KK-5, KK-6 (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-03-03.md`); karşılıkları AC-CL12, AC-CL13, AC-CL14.
- [x] r4 (KK-4): §22 Q292 kapısının SUPPLY-CONSTRAINTS koşulu DL-4 alımı için kapı değildir (§22 r4 notu). SUPPLY-CONSTRAINTS sözleşmesi ya da üreticisi beklenmez.
- [ ] DL-3 kapıları (§25.5).
- [ ] [r2: D19-7'nin sözleşmesi ve TN-C4'ün ek metni yayımlandı.] r3: (1) JJ-12'nin ayrı MOD-0192 sözleşmesi (kaynak, dönem kapasitesi, katsayı) ayrı, sürümlü, tek yazarlı tanım işiyle yazıldı ve donduruldu; (2) SANDOP-CAPACITY ortak ek sürümü (C-1; MOD-0190 §26.7, S-C; atıf) `evaluateCapacityScenario` için JJ-10 ve JJ-11 ret kodlarını ve TN-C4 ek metnini [r3: (ve D19-9 (a) seçilirse senaryo 422'sinin "fixture tuple" ifadesini)] yayımladı. Sahipleri sözleşme sahipleridir; bu paket sözleşme dosyası açmaz. r4: C-1 aynı sürümde ayrıca (3) KK-6'nın girilmemiş dönem kapasitesi ret kodunu, (4) KK-4 ile ekteki senaryo 422'sinin "fixture tuple" ifadesinin (`docs/analysis/contracts/sandop-capacity-semantics-v3.0.0.md:35`) güncellenmesini ve (5) KK-4 ile §22 Q292 kapı metninin güncellenmesini kapsar; (4) ve (5)'in işini CT yapar (KK-4). (3)'ün kodu gelmeden AC-CL14 yalnız "reddedildi ve sıfır yazma" olarak ölçülür; kod gerektiren kısım kabul edilmez.
- [ ] İzin anahtarı kaydı (platform sahibi), Gateway rotaları (integration-agent), §24 sayfa ve eylem güncellemesi.
- [ ] Plan satırı kontrolü: yeni plan MVP'si ya da yetenek kimliği varsa takip paketi (Teslim dilimleri notu).
- [ ] r3 (JJ-5): DL-3 ile birlikte yayın (AC-CL11).
- [ ] [r2: r2 bağımsız incelemesi (CT-APR-02) ve onay satırı (CT-APR-01).] [r3: r3 bağımsız incelemesi (CT-APR-02) ve onay satırı (CT-APR-01).] r4: r3'ün bağımsız incelemesi yapıldı (`docs/records/reviews/MOD-0192/2026-12-03-8adcc36e.md`, UYGUN; F-1…F-4 r4'te işlendi); [r4: r4 bağımsız incelemesi (CT-APR-02) ve onay satırı (CT-APR-01) bekler.] r4b: r4'ün bağımsız incelemesi yapıldı (`docs/records/reviews/MOD-0192/2026-12-03-f17bf6b1.md`, UYGUN; F-1…F-3 r4b'de işlendi; `execution/approvals/reviews.tsv` satırı `f17bf6b1…` metnine bağlıdır); r4b metni yeni LF sha256 taşıdığından r4b bağımsız incelemesi (CT-APR-02) ve onay satırı (CT-APR-01) bekler.
- [ ] r4 (F-4): paket, karar kayıtları (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-03-02.md`, `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-03-03.md`) ve inceleme kayıtları (`docs/records/reviews/MOD-0192/`) aynı birleşmede ana dala gider; PR açıklaması bunu yazar. 2026-12-03 ölçümü: üç kayıt da `origin/main`'de yok ve r3 commit'i `d37fbcc01` `origin/main`'in atası değil (`git cat-file -e`, `git merge-base --is-ancestor`); bu yüzden `pack_readiness.py` varsayılan tabanla karar kaydını bulamaz, `--base HEAD` ile ölçülür. Kimlik kapısının komut biçimi `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0192 --name "Capacity Planning"`'dir (çıkış 0); `verify_module_id.py . MOD-0192` (inceleme F-4) ve `--name`'siz `--check-id MOD-0192` biçimleri çıkış 2 verir (2026-12-03 ölçümü). **r4b (F-3):** karar kayıtları listesine `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-03-04.md` (KK-7) eklendi: aynı birleşmeye giden karar kayıtları -02, -03 ve -04'tür. Onay PR'ının gövdesinde şu satır bulunur: "karar kayıtları ct-owner-decisions-2026-12-03-02, -03, -04 ve MOD-0192 inceleme kayıtları bu PR'da". Satır PR gövdesinde görülmeden bu kapı kapanmaz (CT okuması). 2026-12-03 ölçümü (`git fetch origin main`, `origin/main` = `bad2319b7`): üç karar kaydı ve iki inceleme kaydı (`2026-12-03-8adcc36e.md`, `2026-12-03-f17bf6b1.md`) `origin/main`'de yok; r4 commit'i `c7d491304` `origin/main`'in atası değil.

### 26.10 JJ-13'ün bağlı sorusu ve r3'te açılan kararlar

r3'te eklendi. JJ-13 kararı bağlı soruyu "paket revizyonunda CT ölçümüyle" yazdırdı ve "sahip kararı gerekirse ayrıca sorulur" dedi. Ölçüm aşağıdadır; sahip kararı gerektiği için soru D19-9 olarak açıktır. **r4:** D19-9, D19-10 ve D19-11 sahip kararlarıyla kapandı: KK-4 (a), KK-5 ve KK-6 CT önerisi gibi (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-03-03.md`).

**Ölçüm (HEAD `87515ecad`, 2026-12-03).**

1. *Hesap.* Bugünkü kâhin `constraintRefs`'i ve hiçbir kısıt kaynağını okumaz: yalnız kapsamı, `resourceRefs`'i ve modu okur (`services/Diten.SupplyChainService/src/Diten.SupplyChainService.Infrastructure/Features/CapacityPlans/CapacityEvaluationExecutor.cs:32-36`). DL-4 hesabı (§26.2) da okumaz (JJ-13). Hesap için SUPPLY-CONSTRAINTS gerekmez.
2. *Doğrulama.* Senaryo oluşturma, kısıt okuyucusu `IsExact` yanlış dönerse 422 `INVALID_CONSTRAINT_REFERENCE` verir (`services/Diten.SupplyChainService/src/Diten.SupplyChainService.Persistence/Features/CapacityPlans/CapacityRepository.cs:124`); değerlendirme gönderimi `CanEvaluate` ile aynısını yapar (`:162`). Tek uygulama fikstürdür: fikstürün kiracı ve şirketini, tam bir başvuru (`line-4-hours` / `SUPPLY-CONSTRAINTS` / `8`) ve tam bir düzeltme (`line-4` / `2027-W03` / `80.000` / `HOUR`) ister; boş `constraintRefs` bile reddedilir (`Count == 1`, `services/Diten.SupplyChainService/src/Diten.SupplyChainService.Infrastructure/Features/CapacityPlans/ConstraintFixtureReader.cs:13-16`), oysa şema boş diziye izin verir ve yayımlı örnek `constraintRefs: []` taşır (`docs/analysis/contracts/sandop-capacity.openapi.yaml:550`).
3. *Sözleşme.* Yayımlı ek senaryo 422'sini "unknown/stale/cross-scope/mismatched fixture tuple"a bağlar ve geçerli bir isteği "valid existing constraint references" ile tanımlar (`docs/analysis/contracts/sandop-capacity-semantics-v3.0.0.md:35`, `:44`); r1 §12 aynı kuralı yazar. Boş olmayan bir başvuru bir kaynağa karşı doğrulanmadıkça kabul edilemez.
4. *Kaynak.* Depoda SUPPLY-CONSTRAINTS sözleşmesi yoktur (`git ls-files` içinde "constraint" geçen tek üretim dosyası fikstür okuyucudur); 2026-10-18 kapı açma kararı canlı kısıt istemcisini "G2 contract freeze + a named producer owner"a bırakır (`docs/records/decisions/2026-10/mvp6-0190-0192-section22-gate-open-owner-decision-01.md`).
5. *Kapının bugünkü durumu.* Q292 kapısı 2026-10-18'de fikstür ara çözümü için açıldı (aynı kayıt; §22 tablosundaki yeniden sabitleme); üretimde talep tohumu olmadığından kapasite üretimde bileşmez (`services/Diten.SupplyChainService/src/Diten.SupplyChainService.Api/Program.cs:80`, `:125`). Bileşik barındırıcı bugün kısıt fikstürünü kaydeder (`:134`).

**Sonuç.** SUPPLY-CONSTRAINTS koşulu **hesaptan düşer**, ama `constraintRefs` hesapta kullanılmadığı için **kendiliğinden düşmez**: boş olmayan başvuru kabul edildiği sürece senaryo doğrulaması bir kaynak ister. Ayrıca DL-4'te fikstür okuyucunun düzeltme ve `resourceRefs` doğrulaması D19-9'dan bağımsız olarak MOD-0192 verisine taşınır (TN-C8).

**r4 sonucu (KK-4).** SUPPLY-CONSTRAINTS koşulu DL-3 / DL-4 alımından çıktı: gerçek bileşimde senaryo yalnız boş `constraintRefs` kabul eder, boş olmayan başvuru kaynağa sorulmadan yayımlı 422 `INVALID_CONSTRAINT_REFERENCE` ile reddedilir (AC-CL12); yeni kod açılmaz. Yukarıdaki ölçüm (r3) değişmez; r4 bu ölçümü yenilemedi. Q292 kapı metni (§22) ve ekteki "fixture tuple" ifadesi C-1 ek sürümünde güncellenir (CT); §22'de metnin yanında r4 notu vardır. [r4: (a)'nın ekran etkisi (DL-2 senaryo formundaki kısıt tekrarlayıcısı, §23.6, boş olmayan satırda 422 alır) KK-4'te ayrıca karara bağlanmadı: ekran değişikliği gerekiyorsa ayrı bir UI revizyonudur (CT önerisi; açık nokta).]

**r4b sonucu (KK-7, `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-03-04.md`).** (a)'nın ekran etkisi karara bağlandı: DL-2 senaryo formundaki kısıt başvurusu tekrarlayıcısı kaldırılır; form kısıt başvurusu girdisi göstermez; gönderilen gövdede `constraintRefs` her zaman boş dizidir; kısıt sözleşmesi geldiğinde alan ayrı bir ekran revizyonuyla geri döner; sahip CT (paket revizyonu). Pakette: §23.6 r4b notu, CP-24 (§23.11), §23.12 sabotajları. Bağlı nokta açık: madde 2'deki fikstür boş diziyi de reddettiğinden ekran değişikliğinin yayın zamanı **DL2-1**'dir (§23.6; CT önerisi: DL-3 / DL-4 ile aynı yayında).

| # | Soru (sade) | CT önerisi | Gerekçe / atıf | Durum (r3; r4) |
|---|---|---|---|---|
| D19-9 | "SUPPLY-CONSTRAINTS sözleşmesi yokken senaryodaki kısıt başvuruları (`constraintRefs`) ne olsun?" (a) yalnız boş dizi kabul edilir, boş olmayan başvuru yayımlı 422 `INVALID_CONSTRAINT_REFERENCE` ile reddedilir; (b) başvurular doğrulanmadan opak saklanır; (c) Q292'nin SUPPLY-CONSTRAINTS koşulu olduğu gibi kalır | (a). Q292 kapısının SUPPLY-CONSTRAINTS koşulu DL-3 / DL-4 alımından çıkar ve "boş olmayan kısıt başvurusu" işine taşınır. | (a) yeni kod açmaz (kaynağı olmayan başvuru "unknown"dır) ve yayımlı örnek `[]` ile uyumludur; ekteki "fixture tuple" ifadesi C-1'de düzeltilir. (b) r1 §12'yi ve eki değiştirir. (c) DL-3 ve DL-4'ü (JJ-5 ile birlikte) sözleşmesi ve üreticisi olmayan bir kaynağa bağlar. (a)'nın ekran etkisi: DL-2 senaryo formundaki kısıt tekrarlayıcısı (§23.6) boş olmayan satırda 422 alır; ekran değişikliği gerekiyorsa ayrı UI revizyonudur. Q292 kapısı 2026-10-03'te sahip onayıyla kondu ve 2026-10-18'de §22 yetkisiyle açıldı: kapı metnini kimin değiştireceği de bu kararın parçasıdır. | [r3: açık — sahip: Beste] kapandı (KK-4): (a). Yalnız boş `constraintRefs`; boş olmayan yayımlı 422 `INVALID_CONSTRAINT_REFERENCE` (AC-CL12); SUPPLY-CONSTRAINTS koşulu DL-3 / DL-4 alımından çıkar; Q292 kapı metni ve ekteki "fixture tuple" ifadesi C-1 ek sürümünde (CT). CT önerisi sütunundaki "boş olmayan kısıt başvurusu işine taşınır" kısmı KK-4 metninde yoktur, CT önerisi olarak kalır. |
| D19-10 | "Senaryo düzeltmesi bir haftanın kullanılabilir kapasitesini eksiye düşürürse ne olsun?" | Senaryo oluşturma reddetmez (dönem kapasitesi sonradan değişebilir); hesapta eksi değer olduğu gibi kullanılır ve `availableCapacity` eksi, `shortfall` yükten büyük görünür. | JJ-13 düzeltmeyi uygular ama alt sınır söylemez. Yayımlı `Decimal` deseni eksiye izin verir (§23.6 `^-?\d+(\.\d+)?$`). Sıfıra kırpmak bir iş kuralıdır, CT koyamaz. | [r3: açık — sahip: Beste] kapandı (KK-5): CT önerisi gibi, değer olduğu gibi kullanılır (AC-CL13). |
| D19-11 | "İstenen bir kaynak için bir haftanın kapasitesi hiç girilmemişse ne olsun?" | Değerlendirme açılmaz (açık kodla ret, sıfır yazma; kod C-1'de); girilmemiş kapasite sıfır sayılmaz. | JJ-10'un ruhu (bilinmeyen değer sıfır sayılmaz) talep tarafı içindir; kapasite tarafı için karar yok. Sıfır saymak her yükü darboğaz gösterir, atlamak darboğazı gizler. | [r3: açık — sahip: Beste] kapandı (KK-6): CT önerisi gibi, değerlendirme açılmaz, girilmemiş kapasite sıfır sayılmaz; ret kodu C-1 ek sürümünde (AC-CL14). |

## 27. Audited Events

Kural: `.antigravity/rules/audit-trail-standard.md` (AUD-001), module-pack-standard §10.1. Bu paketin ilk denetim tablosudur: geçiş kuralına göre yazma komutu ekleyen ilk iş (DL-4) modülün bütün yazma komutlarını kapsar. Servisin denetim altyapısı vardır: `tests/architecture/audit-ledger/Diten.SupplyChainService.md` `## İzler` tablosunda `supplychain-merkezi-iletim`, yol `b`, belirteç `ICentralAuditDeclaration`; kapasitenin üç komutu yazmasını merkezi kayıtla aynı Mongo işleminde yapar (aynı dosya, "İşlem bütünlüğü (K2)" notu; `CentralAuditTransaction.EnlistAsync`, `services/Diten.SupplyChainService/src/Diten.SupplyChainService.Persistence/Features/CapacityPlans/CapacityRepository.cs:93`, `:133`, `:169`).

| Komut | Olay adı | Nesne (tür) | Yol | Önceki / sonraki ya da değişen alanlar | İstisna sınıfı + gerekçe |
|---|---|---|---|---|---|
| `CreateCapacityPlanCommand` (DL-1) | merkezi kayıt `Create` / `CapacityPlan` (modül `capacity-planning`); modül izi `capacity_audit` `Operation=createCapacityPlan`; yaşam döngüsü olayı `capacity.plan.created.v1` (Pending) | `CapacityPlan` | b | Sonraki: `Name`, ufuk, talep başvurusu (kimlik, sürüm, özet), `Status=Draft` | — |
| `CreateCapacityScenarioCommand` (DL-1) | merkezi kayıt `Create` / `CapacityScenario`; modül izi `Operation=createCapacityScenario`; `capacity.scenario.created.v1` (Pending) | `CapacityScenario` | b | Sonraki: `Name`, kısıt başvuruları, düzeltmeler | — |
| `EvaluateCapacityScenarioCommand` (DL-1; DL-4'te yük girdisi) | merkezi kayıt `Execute` / `CapacityEvaluation`; modül izi `Operation=evaluateCapacityScenario` | `CapacityEvaluation` | b | Sonraki: `Status=Accepted`, `evaluationMode`, `resourceRefs`; DL-4'te [r2: (D19-1 (a) seçilirse)] (r3: JJ-6 ile (a)) türetilmiş yükün varlığı ve okunan revizyonun kimliği ve sürümü | — |
| Kaynak-geçersiz işareti (DL-3, JJ-4; ayrı bir komut değildir: `EvaluateCapacityScenarioCommand` içindeki koşullu yazma, §25.6) | merkezi kayıt `Update` / `CapacityPlan`; modül izi `capacity_audit` `Operation=capacityPlanSourceInvalidated`; denetim eylem adı `CapacityPlanSourceInvalidated` (adlar CT önerisi, MOD-0190 `SandopPlanSourceInvalidated` eşi); yaşam döngüsü olayı yok (yayımlı üç olaydan biri değildir) | `CapacityPlan` | b | Önceki / sonraki: işaret yok → var; okunan revizyonun kimliği ve sürümü; aktör okumayı yapan gönderen | — |
| Kaynak oluştur / güncelle (DL-4; adlar CT önerisi `CreateCapacityResourceCommand`, `UpdateCapacityResourceCommand`) | merkezi kayıt `Create` ya da `Update` / `CapacityResource` | `CapacityResource` | b | Önceki / sonraki: kod, ad, kapasite birimi | — |
| Dönem kapasitesi gir (DL-4; ad CT önerisi `SetResourcePeriodCapacityCommand`) | merkezi kayıt `Create` (ilk giriş) ya da `Update` / `ResourcePeriodCapacity` | `ResourcePeriodCapacity` | b | Önceki / sonraki: kaynak, dönem, kapasite | — |
| Katsayı gir (DL-4; ad CT önerisi `SetItemLoadFactorCommand`) | merkezi kayıt `Create` (ilk giriş) ya da `Update` / `ItemLoadFactor` | `ItemLoadFactor` | b | Önceki / sonraki: kalem, kaynak, katsayı | — |

- Komutlar K2 sınıfında değildir: kimlik, yetki, kiracı durumu, GxP ya da KVKK özel nitelikli veri değiştirmezler.
- Kayda yazılmayan alanlar: token ve `Authorization` başlığı; Demand v2 satırları ve miktarları (r1 §2).
- Tekrar (idempotent replay), ret ve geri alınan işlem kayıt bırakmaz (r1; merkezi kayıt yalnız başarılı komutta).
- Değerlendirmenin sonlandırılması bir komut değildir: arka plan yürütücüsü `capacity_audit` `Operation=terminalCapacityEvaluation` satırını ve `capacity.evaluation.completed.v1` Pending olayını tek işlemde yazar (`services/Diten.SupplyChainService/src/Diten.SupplyChainService.Persistence/Features/CapacityPlans/CapacityLeaseStore.cs:96`, `:101`); `CapacityLeaseStore` merkezi bildirim denetiminin dışında adıyla durur (denetim defteri, "İşlem bütünlüğü (K2)" notu). r2 bunu değiştirmez.
- r3: kaynak-geçersiz işareti tek denetim satırı bırakır (AC-CV07): koşullu güncelleme bir kaydı değiştirmediyse satır yazılmaz. Reddedilen değerlendirme gönderiminin kendisi denetim satırı bırakmaz (yukarıdaki "ret kayıt bırakmaz" kuralı).
- DL-4 komut adları, olay türleri ve alan listesi sözleşme (D19-7; r3: JJ-12, ayrı MOD-0192 sözleşmesi) ile kesinleşir; bu tabloda olmayan bir DL-4 yazma komutu yazılamaz. Silme (soft delete) komutu r2'de önerilmez; gerekirse önce bu tabloya ve bir sahip kararına girer.

## 28. Değişiklik günlüğü

| Revizyon | Tarih | Metin | Değişiklik |
|---|---|---|---|
| r1 | 2026-09-15 … 2026-10-19 | commit `8fd22ddaa`, LF sha256 `8d8769d4d3ed5da338f35195cfdf028427fa1c39897f4bc85e74984f1786bdc8` | Yalıtılmış çekirdek (§§1–22), kiracı ekranı (§23), kendini kaydetme (§24) ve sahip kararlarıyla uygulanmış yamalar; kayıtlar §§21–24'te. Numarasızdı; r1 adı r2'de verildi. |
| r2 | 2026-12-03 | [bu commit] commit `c4faf5957`, LF sha256 `daea869d44b243647705b840ac487ce6e5200406986586854db1446dc4e9f6db` | D-18 (DL-3, §25; sahip kararı yok, D18-1…D18-5 açık) ve D-19 (DL-4, §26; Z-2 ve AA-13, D19-1…D19-8 açık); ilk `Teslim dilimleri` tablosu; §27 Audited Events; bu günlük; künyede `revision`. r1 metni değişmedi. Kod izni yok. |
| r3 | 2026-12-03 | [bu commit] commit `d37fbcc01`, LF sha256 `8adcc36ef9e1cf9d72dd8a3e859fe195da412230570c153be3bd1e514f6d0c9c` | Sahip kararları JJ-1…JJ-13 (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-03-02.md`) işlendi: D18-1…D18-5 ve D19-1…D19-8 kapandı (başta karar kapanış tablosu; §25.3 ve §26.5'e "Durum (r3)" sütunu); AC-CV01, AC-CV03, AC-CV05, AC-CL01, AC-CL02, AC-CL05, AC-CL07, AC-CL08, AC-CL09 kesinleşti; yeni AC-CV07, AC-CL10, AC-CL11; §25.6 (kaynak durumu sonradan değişen revizyon), §26.10 (JJ-13 bağlı sorusunun ölçümü; açık D19-9, D19-10, D19-11); TN-C7, TN-C8; §27'ye kaynak-geçersiz işareti satırı; kapılar (§25.5, §26.9) yeniden yazıldı; Teslim dilimleri DL-3 ve DL-4 ad hücreleri ve JJ-5 notu. r2 metni silinmedi, geri alınanlar `[r2: …]` köşeli ayraçta; r1 kuralı, dilim kimliği ya da kapsam sütunu değişmedi. Kod izni yok. |
| r4 | 2026-12-03 | [bu commit] commit `c7d491304`, LF sha256 `f17bf6b186fa932bbe40e9064952dc8878a1396bf0bfa6b58f805de8059f959b` | Sahip kararları KK-4, KK-5, KK-6 (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-03-03.md`) işlendi: D19-9 (a), D19-10 ve D19-11 kapandı (başta Revizyon 4 notu ve karar kapanış tablosu; §26.10 "Durum (r3; r4)" sütunu ve r4 sonucu); §26.2 hesap kuralı, AC-CL02, AC-CL09 güncellendi; yeni AC-CL12, AC-CL13, AC-CL14 ve §26.7 sabotaj satırları; §12 ve §22 (Q292) yanına r4 notu, §23.10'a gösterge (metinler silinmedi); TN-C7, TN-C8 r4 cümleleri; kapılar §25.5 ve §26.9 (KK kapısı kapandı, SUPPLY-CONSTRAINTS koşulu kapı değil, C-1 kapsamı genişledi, aynı birleşme kapısı). Bağımsız inceleme `docs/records/reviews/MOD-0192/2026-12-03-8adcc36e.md` F-1 (AC-CL09 "CT okuması, TN-C8"), F-2 (AC-CV05 (b), §25.6), F-3 (AC-CL11 kanıt biçimi), F-4 (komut biçimi, aynı birleşme notu) işlendi. Künyede `revision` r4 (önceki değer içinde). r3 metni silinmedi, geri alınanlar `[r3: …]` köşeli ayraçta; `status`, `status_note`, dilim kimlikleri ve kapsam sütunu, §27 değişmedi. Kod izni yok. |
| r4b | 2026-12-03 | bu commit | Küçük düzeltme turu. r4'ün bağımsız incelemesi `docs/records/reviews/MOD-0192/2026-12-03-f17bf6b1.md` (UYGUN) F-1…F-3 ve sahip kararı KK-7 (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-03-04.md`) işlendi: F-1 — §12 r4 notu, AC-CL12, TN-C8'de "fikstür okuyucu yalnız `Testing` ortamında" hedef olarak yazıldı, bugünkü kayıt (`Program.cs:125`, `:134`; `DemandConsumerComposition.cs:19`) eklendi, AC-CV04'e not; F-2 / KK-7 — §23.6 satırı ve r4b notu (DL2-1 açık nokta), §23.11 CP-VS1, CP-06…CP-08, CP-15/CP-16 notları ve yeni CP-24, §23.12 sabotajları, §23.13, §26.10 r4b sonucu; F-3 — §26.9 ve §25.5 aynı birleşme kapısına -04 ve onay PR'ı gövde satırı; inceleme kapısı satırları. Başta Revizyon 4b notu ve karar kapanış tablosu (r4b); Teslim dilimleri notu. Künyede `revision` r4b (önceki değer içinde). r4 metni silinmedi, geri alınanlar `[r4: …]` köşeli ayraçta; `status`, `status_note`, `form_field_count`, dilim kimlikleri, ad hücreleri ve kapsam sütunu, §27 değişmedi. Kod izni yok. |
