---
status: taslak — mobil ekibe HENÜZ İLETİLMEDİ
updated: 2026-12-16
audience: mobil ekip (Cihan) — Android, KMP shared, MyPossibility, iOS
source: MOD-0149-FU02 paketinin "Mobil notu" bölümü (`execution/domains/commercial-suite/module-packs/MOD-0149-FU02-crm-account-contact-row-visibility.md`, dal docs/crm/mod0149-fu02-pack-01)
---

# CRM → mobil: müşteri ve kişi satır görünürlüğü (MOD-0149-FU02)

> **Durum:** Paket `draft`; kod yazılmadı. Not, FU02 main'e girip canlıya çıktığında geçerli olur; o güne kadar bugünkü
> davranış sürer. **Tek doğru kaynak pakettir.** Paket değişirse bu dosya paketin "Mobil notu" bölümünden yeniden
> üretilir; aşağıdaki "Maddeler" o bölümle aynıdır. Ne zaman ve hangi sırayla iletileceğine Beste karar verir.
>
> **Neden:** canlıda (2026-12-12) AZ temsilcisi UZ müşterilerini görüyordu. Sahip kararı K-VIS-7'ye göre mobil de
> değişir. Kural sunucuda olduğu için mobil listeler kendiliğinden daralır.
>
> **Karar (2026-12-15):** Platform'da görev yeri tanımlı olmayan read-all kullanıcısı bütün kiracıyı görür (OD-1);
> ülkesi boş ya da tanınmayan müşteri her read-all sahibine görünür (OD-2). 5. maddedeki `companyScope = tenant_wide`.
>
> **Karar (2026-12-15, tur 1):** `tenant_wide` kişi listesinde hiçbir müşteriye bağlı olmayan kişiler de gelir (F-2);
> read-all (DL-2) Auth izni yüzünden gecikirse temsilci kısıtı onsuz erken canlıya çıkabilir, o sürümde `companyScope`
> hep `none`'dır (F-4). "Bölge atamanız yok" koşulu Web ile hizalandı (5. madde, F-10).
>
> **Güncelleme (2026-12-15, tur 2 ve OD-11):** Auth izni verildi; öncelikli yol read-all'un (DL-2) müşteri / kişi
> kısıtıyla birlikte çıkmasıdır, erken çıkış yalnız yedek yoldur. `companyScope` liste başınadır: müşteri ve kişi
> listesi ayrı değer taşıyabilir (5. madde, tur 2 F-4).
>
> **Güncelleme (2026-12-16, tur 3):** müşteri ya da kişi read-all'undan yalnız birini taşıyan kullanıcı, Platform / MDM
> sorulamadığında iki listede de 503 alır (6. madde, tur 3 F-4).
>
> Atıflar salt okunur mobil kaynak kopyasından (`DitenMultiApp-master`). iOS kaynağı kopyada yok.

## Sizden istenenler (özet)

| # | Konu | İstenen | Madde |
|---|---|---|---|
| 1 | 404'e dayanıklılık | Müşteri / kişi ayrıntısı, 360 ve ad okumasında 404 gelirse uygulama çökmesin, nötr yer tutucu göstersin | 3 |
| 2 | Boş listenin nedeni | `data.visibility.territoryStatus = unassigned` **ve** `companyScope = none` iken "bölge atamanız yok" metni (Web şeridiyle aynı koşul; her liste kendi `visibility` değeriyle) | 5 |
| 3 | Ön sipariş seçicisi | Eczane / depo için `pickers/*` yolu kullanılsın | 4 |
| 4 | Yeni müşteri | Oluşturduktan sonra ayrıntıya gitmeyin | 7 |
| 5 | iOS | Aynı çağrıların iOS karşılıklarını ve 404 davranışını ölçün | 8 |

## Maddeler

1. **Kural sunucuda.** Temsilci yalnız güncel bölge atamalarının kapsadığı müşterileri ve onlara etkin bağlı kişileri
   alır; ekip lideri ekibininkileri de; ataması olmayan hiçbir şey almaz; `crm.account.read-all` / `crm.contact.read-all`
   sahibi şirket ağacının ülkelerini alır. Uygulamada süzgeç yazmayın; sunucunun döndürdüğünü gösterin.
2. **Davranışı değişen çağrılar.**
   - Android CRM modülü (`CRM/src/main/java/com/diten/crm/lookup/data/api/`): `CrmLookupApi.kt:48` (müşteri listesi),
     `:67` (müşteri ayrıntısı), `:71` (hiyerarşi), `:74` (müşterinin kişileri), `:78` (kişi arama), `:89` (kişi ayrıntısı),
     `:99` (kişi listesi), `:115` (kişi 360), `:122` (kişinin müşterileri).
   - Paylaşılan KMP istemcisi (`shared/src/commonMain/kotlin/com/diten/shared/network/`): `ErpCrmLookupClient.kt:59`,
     `:72`, `:75`, `:78`, `:81`, `:87`, `:97`, `:108`, `:111` — aynı dokuz çağrı.
   - MyPossibility: `PreOrderApi.kt:105` (`pickers/*` yokken eczane / depo seçicisinin geri düşüşü — `PreOrderWrite.kt:72`,
     `:114`); `TargetNameApi.kt:17`, `:20`, `:24` (ziyaret satırındaki müşteri / kişi adı ve kişi araması).
   - **Değişmeyen:** `api/crm/visit-plan/my-accounts` ve `api/crm/accounts/filter-options` (ziyaret planlamada
     "müşteri ekle" bugünkü gibi çalışır).
3. **Kapsam dışı kayıt = 404.** Müşteri / kişi ayrıntısı, hiyerarşi, 360 ve bağ uçları kapsam dışı kayıt için silinmiş
   kayıttaki 404'ün aynısını döner. Uygulama çökmez; ziyaret satırında ad yerine nötr yer tutucu ("Bilinmeyen müşteri"
   gibi kendi metniniz) gösterir, ayrıntıya gitmez. Yazma uçları da (müşteri düzenle) kapsam dışı kayıtta 404 döner.
4. **Ön sipariş geri düşüşü.** Sunucuda `pickers/*` yokken eczane ve depo listesi `api/crm/accounts?accountType=…`'den
   gelir; FU02 sonrası bu liste temsilcinin bölgesiyle daralır ve bölgesi olmayan depolar listeden düşer. CRM, FU02'yi
   MOD-0168-FU01 seçicileri canlıdayken dağıtır (OD-12); uygulamanın `pickers/*` yolunu kullanması yeterlidir.
5. **Boş liste ve neden.** Liste yanıtı eklemeli `data.visibility` taşır: `territoryStatus` (`assigned` | `unassigned` —
   `my-accounts`'taki değerlerle aynı), `companyScope` (`none` | `resolved` | `tenant_wide`), `countries`. "Bölge atamanız
   yok" metninizi yalnız `territoryStatus = unassigned` **ve** `companyScope = none` iken gösterin (Web şeridiyle aynı
   koşul); `companyScope = resolved` iken liste boş olsa da bu metni göstermeyin (kullanıcı şirket ülkeleriyle görüyor).
   `companyScope = tenant_wide`: read-all sahibinin şirket kapsamı belirlenemedi (birincil görev yeri yok, görev yerinde
   şirket yok, şirket ana veride yok ya da şirket grubunda geçerli ülke yok), sunucu bütün kiracıyı döndürdü (OD-1); kişi
   listesinde bu durumda hiçbir müşteriye bağlı olmayan kişiler de gelir (tur 1 F-2); isterseniz "görev yeri / şirket
   bilginiz eksik" bilgisini gösterin. Ülkesi boş ya da tanınmayan müşteri her read-all sahibine görünür (OD-2).
   `companyScope` **liste başınadır** (tur 2 F-4): müşteri listesindeki değer `crm.account.read-all`'a, kişi listesindeki
   `crm.contact.read-all`'a bakar; yalnız müşteri read-all'u olan, bölge ataması olmayan kullanıcının müşteri listesi
   `resolved` ya da `tenant_wide` iken kişi listesi `none` + `unassigned` ve boştur — metni her liste kendi `visibility`
   değerine göre seçin. read-all (DL-2) müşteri ve kişi kısıtıyla birlikte çıkar (öncelikli yol); ayrı ve sonra çıkarsa
   (erken çıkış yedek yolu, tur 1 F-4) aradaki sürümde `companyScope` hep `none`'dır. Alan yoksa (eski sunucu) bugünkü
   gibi davranın.
6. **503 `crm_visibility_company_unavailable`.** Yalnız read-all sahiplerinde (müşteri ya da kişi read-all'undan
   herhangi biri; bu kullanıcıda müşteri ve kişi listesinin ikisinde de — tur 3 F-4), Platform / MDM sorulamadığında; "tekrar
   deneyin" gösterin. Temsilci bu kodu almaz.
7. **Yeni müşteri.** Bölge ataması gelmeden oluşturulan müşteri oluşturana görünmez (OD-7): oluşturmadan sonra ayrıntıya
   gitmeyin; "oluşturuldu, bölgeye atanınca listede görünür" deyin.
8. **iOS.** Aynı uçları çağırıyorsa aynı maddeler geçerlidir; kaynak bu kopyada olmadığı için CRM ölçemedi.
