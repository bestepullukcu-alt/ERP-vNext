# MOD-0192 WP-0192-DL4A (DL-4 Adım A, kapasite hesap çekirdeği) — CT kabul kaydı (01)

- **Tarih:** 2026-12-08. **Yazan:** merkez CT (Beste adına). Bu kayıt push, PR ya da merge izni değildir.
- **İş notu:** WP-0192-DL4A (HAZIR, CT zinciri `e0ee54bc6`). **Pack:** `MOD-0192-capacity-planning.md` r4b, LF sha256 `328a4ba4…fd44d`
  (`approvals.tsv:152`). **Kararlar:** CCC-90, CCC-91, CCC-92.
- **Dal:** `feature/sce/mod-0192-dl4a-calc-core`, taban `b47e216bf` (MVP-1 hattı), uç `724392bbe`, 1 commit, push edilmedi.
  Worktree `C:/Users/Ali/erp-vnext-wt-0192-dl4a`.
- **Sonuç:** **KABUL.** Bloklayan bulgu yok. Kanıt seviyesi E4 (okuyucu dikişi, pack satır 108); yayın değildir (JJ-5).

## 1. Kapsam

- Yalnız WP §3'teki 3 yeni dosya: `CapacityLoadCalculator.cs`, `CapacityCalculationInputs.cs` (Domain `Features/CapacityPlans/`) ve
  `CapacityLoadCalculatorTests.cs` (34 test). `double` / `float` yok, kiracı yok, kullanıcıya görünen metin yok.
- Hiçbir bileşik barındırıcıya, `Program.cs`'e, Gateway'e, sözleşmeye ya da Web'e bağlanmadı.

## 2. Bağımsız CT ölçümü

Ayrık detached LF worktree @ `724392bbe`; kendi replica set'i `rs-ctdl4a` (27047, `enableTestCommands=1`), 8 SupplyChain test URI'si buna
bağlı. 27017–27021 kullanılmadı.

- SupplyChain tam suite (filtresiz): **1094 / 0 / 1 atlanan**. Geliştiricinin ölçümüyle aynı (taban 1060 + 34 yeni).

Sabotajlar (geliştiricininkilerden ayrı; geri alma `git checkout`, her birinde sha256 önce = sonra `62f51aa4…`, `git status` temiz;
worktree kaldırıldı, mongod durduruldu):

| # | Değişiklik (üretim, `CapacityLoadCalculator.cs`) | Kırmızı |
|---|---|---|
| CT-S1 | Düzeltmede birim eşitliği denetimi kaldırıldı | 1: `AC_CL09_adjustment_of_another_resource_week_or_unit_has_no_effect` |
| CT-S2 | Ondalık metin normalleştirmesi kaldırıldı (TN-C1) | 8: `TN_C1_…` ×3, `AC_CL01_…` ×3, `AC_CL09_negative…`, `AC_CL13_zero_load…` |
| CT-S3 | Ufkun son haftası hariç (`<=` → `<`, TN-C2) | 8: `TN_C2_…both_ends_are_included`, `AC_CL14_…` ×5, `AC_CL07_…` ×2 |

**Geliştirici ölçümü (CT tekrarlamadı):** 17 sabotajın 17'si kırmızı, geri dönüş 34 / 34. Ayrıntı: `scratchpad/dl4a-sabotage-results.txt`.

## 3. Geliştiricinin soruları — CT kararı

- **Ç-1:** Sonuç `CapacityLoadBottleneck` (dönem `DateOnly WeekStart`) adlı ayrı iç türdür. Var olan `CapacityBottleneck`'e (dönem metni)
  dönüşüm Adım C'de G-1 ile. **Kabul.** WP §1.1'deki tür adı bu kayıtla düzeltilmiş sayılır.
- **Ç-2:** Mongo'lu kanıt (pack §26.7) Adım B / C'ye kalır; Adım A E4'tür. **Not.**
- **S-5:** Ufuk haftaları = Demand v2 takvim haftaları (ufuk içi) ∪ ufuk içindeki satır haftaları. **Kabul;** sonraki pack revizyonunda
  metne alınır.
- **S-6:** Ret sırası `Finite` → `DemandValueNotKnown` → `PeriodCapacityNotEntered`. **Geçici kabul;** kesin sıra C-1'de.
- **Kesinlik:** 28 basamak ölçeğini aşan girdi ya da yuvarlama gerektiren çarpım/toplam açık iç hata. **Kabul** (sessiz yuvarlama yok).

## 4. Açık

- Hatta birleştirme: Adım A ölü koddur (hiçbir yerden çağrılmıyor). Dal, Adım C ile birlikte ya da sahip kararıyla hatta alınır.
- WP §6 S-3 (JJ-12 sözleşme yazarı) ve S-4 (kapasite planı seçicisi) TBD. Adım B ve C kapıları değişmedi.
