# MOD-0186 DL-6 — CT kabul kaydı (01)

- **Tarih:** 2026-12-04. **Yazan:** merkez CT (Beste adına). Bu kayıt push, PR ya da merge izni değildir.
- **İş notu:** `execution/domains/supply-chain-execution/work-packs/mvp6/WP-0186-DL6-return-correlation-root.md`.
- **Paket:** MOD-0186 r12. LF sha256 `f533773b7f419128f913feac82f3cbbbf23b01c6f0910e6f8d98347526732229`. Onay `approvals.tsv` satır 114 (HIGH).
- **Dal:** `feature/sce/mod-0186-dl6-correlation-root` (yerel; push yok). Taban `origin/main` `600d5ec27`.
- **Commit'ler:**

  | Commit | İçerik |
  |---|---|
  | `6e8794cc9` | CT, iş notu |
  | `b1f16257f` | servis + sözleşme 3.6.0, LL-1 |
  | `dcbd70741` | Web + ekran |
  | `649a07c4c` | CT, DocsPathGuard yeniden sabitleme, LL-2 |

- **Sonuç:** **KABUL — KOŞULLU.** Tek koşul RC-8: canlı tur (WP §2 madde 3). O ölçülene kadar kabul koşullu kalır.

## 1. Kapılar

- **K-1…K-6:** Geliştirici raporunda ölçüldü, CT tekrarına gerek görülmedi.
- **Sözleşme:** YAML LF `6024d3f0738a4d55830ced9e97e7b4db41e4c6576ece3da6163e38ade615d7bb` (3.6.0). Ek belge `returns-semantics-v3.1.0.md` LF `60ded8dd…34bb`. `git apply -R --check` geçiyor.
- **Değişmeyen dosyalar:** `ContractErrorCodes.cs`, `ContractErrorCodeParityTests.cs` ve `ShipmentBundleContract.cs` değişmedi.

## 2. CT'nin bağımsız koşuları (HEAD `649a07c4c`, filtresiz)

| Takım | Sonuç | Geliştirici raporuyla |
|---|---|---|
| SupplyChain.Tests | 1058 geçti / 0 kırmızı / 1 atlandı. Atlanan: `ClaimReplayTests.Receipt_TwoIndependentTestProcesses_DurableRecovery` | aynı |
| Web.Tests | 5118 geçti / 25 kırmızı. Kırmızıların 24'ü `PvgCaseIntakeTriageWebTests` (Node 24 ortamı). Biri `ReturnDetailsBehaviorTests.DetailsJs_shows_names_not_ids…` (bilinen). | liste birebir aynı; yeni kırmızı yok |
| TenantArchitecture.ArchitectureTests | 232 geçti / 0 kırmızı. Yeniden sabitlemeden önce 5 DocsPathGuard kırmızısı vardı (LL-2 penceresi, beklenen). | sabitleme sonrası yeşil |

**Ortam:**
- Kendi mongod 9.0'ımız, tek üyeli `rs0`, `127.0.0.1:27022`. 27017 kullanılmadı.
- `INVENTORY_TEST_MONGO` boş. AccountKindAcceptanceHost koşulmadı.
- Loglar oturum scratchpad'inde (`ct0186/`).

## 3. Sabotajlar

- Geliştiricinin 12 sabotajı (S-RC-1…S-RC-9) raporda var. Her birinde hedef test kırmızı oldu, geri alma bayt bayt eşit yapıldı.
- **S-RC-9 yaml (CT, yeniden sabitlemeden sonra):**
  - YAML'ın sonuna tek bayt eklendi.
  - `DocsPathGuardTests` 5/49 kırmızı oldu: `AuthorityFixture_ReadsExactFilesAndProvenance`, `AuthorityFixture_RejectsInvalidEvidence` (3 vaka), `NoCodeFilePointsIntoDocsOutsideTheFiveFolders`.
  - Geri alma sha256 `6024d3f0…d7bb` (önce = sonra). Ardından 49/49 yeşil, `git status` temiz.
  - Geliştiricinin "S-RC-9 sözleşme baytı ayrışmıyor" notu bu ölçümle kapandı.

## 4. Sapmalar (CT değerlendirmesi)

1. **Sabotaj yeri:** Sabotajlar ayrık worktree yerine dalın LF worktree'sinde yapıldı. Geri alma bayt bayt eşit ve `git status` temiz olduğu için kabul edildi.
2. **Değişen yerleşim:**
   - RC-6 öz testi yeni `ReturnCorrelationRootTests.cs`'te.
   - `Root_resolution_follows_the_annex` testi, sınadığı tip kalktığı için silindi.
   - Test adı "twenty_five" → "twenty_four".

   Üçü de RR-8 ve RR-9'un doğrudan sonucu; kabul edildi.
3. **S-RC-3 sırasında asılı kalma:** Sabotaj altında bir §34 testi bitmedi. Sabotajsız koşularda yok. Bilgi olarak kaydedildi.
4. **CT kararı — Web lookup kök kodu (geliştiricinin açık sorusu 5):** `LookupShipmentAsync`'in Shipment 500 `SHIPMENT_ROOT_INVALID` → 502 `RETURN_SHIPMENT_ROOT_INVALID` eşlemesi **olduğu gibi kalır**.
   - Gerekçe: Bu eşleme sevkiyat okumasının hata yansımasıdır, iade kökünü çözmez. RR-8 yalnız `ReturnRootResolution` eşlemesinin kaldırılmasını ister; O-R11-2/3 ön okumayı tutar.
   - RC-7'nin "adaptör kök kodu üretmez" ifadesi iade kökü içindir. Ölçen test fikstürün sevkiyat kökünden bağımsız olarak bunu doğruluyor.
5. **Kullanılmayan parametre:** `root` parametresinin adı arayüz değişmesin diye kaldı; açıklamalar eklendi. Bir sonraki dokunuşta yeniden adlandırılabilir.

## 5. Açık kalan

- RC-8: canlı tur (filo, Gateway üzerinden iade oluştur → geçiş → teslim).
- Push ve PR: modül sonunda, Beste'nin açık onayıyla. Python betik testleri ve faz-1 kapıları o PR'da koşulur.
