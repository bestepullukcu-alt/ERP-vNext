# MOD-0018-FU36 DL-1 — teslim kaydı (2026-12-29)

- **Paket:** `execution/domains/platform-shared-services/module-packs/MOD-0018-FU36-employee-explicit-grant-permission-keys.md`,
  rev 1.4, sha256 `b1fd96b0d6b6999ca236cfd98054739421608659b482d0ba109353cfe33d6d52`.
- **Kapsanan dilim:** DL-1. **Dal:** `feature/auth/mod-0018-fu36-dl1`, taban `4607f9c7c`.
- **Kod:** `8dc195b33` ve bu kaydı taşıyan commit (inceleme düzeltmeleri: iki test işi ve bir yorum; davranış değişmedi).
- **Karar kayıtları:** sıra K-1 (a), K-2 (b), K-3 (a) `work-ledger.md@ce96210da:778`; K-6 (a) `work-ledger.md@d248b48a2:1144`
  (ayrıntı paketin "Kararlar" tablosunda).
- **Durum:** işçi teslimi; kabul kaydı değildir.

## Onay kapısı (AC-14) — BEKLİYOR

**Sapma:** AC-14, kodun onay satırı ana dala girdikten sonra yazılmasını ister. Kod, onay satırı ana dala girmeden kendi dalında
yazıldı ve yalnız yerel tutuldu; onay satırı bu dalda vardır. `scripts/pack_approval.py check` çıkış 1 verdi: onay ve inceleme
satırları henüz ana dalda değil. Kapı çıkış 0 vermeden PR açılmaz.

- Kapının çıkış 0 çıktısı: **BEKLİYOR**. Kayıtlar commit'ten sonra değişmediği için çıktı bu klasöre ayrı dosya olarak eklenir.
- Süreç sabotajı (paketin bir boşlukla değiştirilmiş kopyasında ret çıktısı): **BEKLİYOR**, aynı dosyada.

## Ne değişti

`ExplicitGrantOnlyPermissions` 17 → 20 anahtar: `mod0251.employee.read-tenant-wide`, `.cancel-any-draft`, `.link-account`. Üçü tohum
kataloğunda kiracı kapsamlı satırdır; hiçbir hazır role kendiliğinden verilmez, yalnız açık atamayla verilir. Tohumun modül atama
yöntemi bu listeyi süzer. Rol izinleri ekranında iki yeni fiil yedi dilde yazılıdır.

## AC ↔ test ↔ sabotaj

Sabotajlar üretim kodunda tek tek uygulandı. Her çapa uygulamadan önce bir kez bulundu; her geri alıştan sonra fark özeti
aynıydı; sonunda odak takımı yeşildi. S-1…S-8 paketindir; S-9…S-11 inceleme düzeltmesiyle eklendi.

| AC | Test | Sabotaj → sonuç |
|---|---|---|
| AC-1, AC-11 | `EmployeeExplicitGrantPermissionTests` (küme); `AccountKindTests`, `SupplierPortalExplicitGrantPermissionTests` (sayı 20) | S-1 (`EmployeeLinkAccount` `Keys`'ten çıkar) → 11 kırmızı |
| AC-2, AC-3, AC-4 | `EmployeeExplicitGrantPermissionTests` (şablon, tam katalog, hak eşitlemesi) | S-1 → `link-account` vakaları kırmızı |
| AC-5 (i), (ii) | aynı dosya; kayıt tutan denetim sahtesi | S-6 (açık atama 403 döner) → 6 kırmızı |
| AC-5 (iii) | `EmployeeExplicitGrantSeedMongoTests`: başka kiracının rolü 404, satır ve denetim kaydı yok; kontrol 204 | S-7 (rol sorgusunun kiracı süzgeci silinir) → yalnız 404 testi kırmızı, kontrol yeşil |
| AC-6 | `EmployeeExplicitGrantPermissionSeedTests` (katalog satırı) | S-4 (`link-account` satırı silinir) → 9 kırmızı |
| AC-7 (i), (ii) | aynı dosya (tohum rol listeleri) | S-2, S-3 (listeye anahtar eklenir) → 2'şer kırmızı; AC-8 yeşil kaldı, satırı süzgeç durdurdu |
| AC-7 (iii) | `EmployeeExplicitGrantSeedMongoTests.The_seeds_module_assignment_skips_the_keys_even_when_its_list_carries_them` | S-9 (yalnız süzgeç silinir) → yalnız bu test kırmızı |
| AC-8 | aynı dosya; iki kiracı, üç açılış; Admin 16 / 14, Viewer 3 / 3 satır | S-8 (süzgeç silinir ve listeye anahtar eklenir) → 5 kırmızı |
| AC-8, ikinci ve üçüncü açılış gerçekten koştu | aynı testler: önce Admin'in sıradan bir `mod0251` satırı silinir, açılıştan sonra geri gelir | S-10 (mod0251 rol ataması hiç koşmaz) → 2 kırmızı; S-11 (yalnız ilk açılışta koşar) → 2 kırmızı, ikisi de "satır geri geldi" denetiminde |
| AC-9 | `PermissionScopePreservationTests` | önce-kırmızı koşu, aşağıda |
| AC-10 | Vitest `role-assignments-label-ledger.test.js` (28 test) | S-5 (ru `ActionVerb_LinkAccount` silinir) → 3 kırmızı |
| AC-12 | tam takımlar | aşağıda |
| AC-13 | `git diff --name-only <taban>...HEAD -- . ':(exclude)docs/records'` → 16 dosya, hepsi Repo Scope'ta; `ExplicitGrantOnlyPermissions.cs`'te silinen satır 0, `DataSeeder.cs`'te 1 (süzgecin eski satırı) | süreç sabotajı koşulmadı |

- Viewer vakaları (AC-2, AC-4) listeyi değil "yalnız `read` eylemi" kuralını ölçer; S-1'de de yeşil kalır. Listeyi SuperAdmin ve
  Admin vakaları korur.
- S-4, S-5 ve S-6 paketin yazdığından fazla kırmızı verdi; beklenenlerin hepsi içindedir.
- AC-8'in ön koşulu tuttu: iki kiracının hiçbir rol kümesi başka bir tohum adımıyla değişmedi.

## AC-9 — önce-kırmızı koşu

Katalog satırları eklenip CSV eklenmeden `Baseline_covers_every_seeded_permission_and_nothing_else` kırmızı:

    seeded but not in baseline: mod0251.employee.cancel-any-draft, mod0251.employee.link-account, mod0251.employee.read-tenant-wide
    in baseline but no longer seeded:

Üç CSV satırıyla yeşil. Aynı anda etiketler yokken Vitest etiket defteri 2 kırmızı verdi (`cancel-any-draft`, `link-account`);
etiketlerle 28 / 28. Üretim kodu yokken yeni testlerle odak koşusu 31 kırmızı verdi.

## Taban → son

| Takım | Taban `4607f9c7c` | Son |
|---|---|---|
| AuthService Application (tamamı) | 3629 yeşil, 2 kırmızı, 19 atlanan | 3677 yeşil, aynı 2 kırmızı, 19 atlanan (+48 yeni test) |
| `tests/architecture` | 218 yeşil, 43 kırmızı | 218 yeşil, aynı 43 kırmızı |
| Web (Governance, Role, L10n, Resx süzgeci) | 494 yeşil, 1 kırmızı | aynı (`8dc195b33`'te) |
| Vitest (tamamı) | 5857 yeşil, 13 kırmızı | aynı küme (`8dc195b33`'te) |
| Auth API Release derlemesi | ölçülmedi | 0 hata (`8dc195b33`'te) |

Tabandaki kırmızılar bu işten önce de vardı. Auth: `UnixProcessObservationTests`, `OwnedMongoResolutionTests` (Windows'ta koşan
Unix vakaları). Web: `MvpOneListL10nTests`. Vitest yerelde Node 24 ile koştu; ortam CI ile aynı değildir.

## Yerelleştirme (K-4 (a))

en ve tr metni pakettendir. Öteki beş dili bu dilimin yazarı yazdı; **anadil kontrolü yapılmadı.**

| Dil | `ActionVerb_CancelAnyDraft` | `ActionVerb_LinkAccount` |
|---|---|---|
| fr | Annuler n'importe quel brouillon | Lier un compte |
| es | Cancelar cualquier borrador | Vincular cuenta |
| zh | 取消任意草稿 | 关联账户 |
| ar | إلغاء أي مسودة | ربط حساب |
| ru | Отмена любого черновика | Связывание учётной записи |

## Ölçülmeyenler

- AC-14'ün kapı çıktısı ve süreç sabotajı (yukarıda, BEKLİYOR).
- AC-13'ün süreç sabotajı.
- AC-15: ortam başına dağıtım sırası, dağıtım sonrası salt okunur sorgu ve iki süreç sabotajı. Hiçbir ortama dağıtılmadı.
- Rol izinleri ekranı tarayıcıda açılmadı; etiketler yalnız kaynak dosyalardan ölçüldü.
- Taban kırmızılarının CI'daki durumu.
