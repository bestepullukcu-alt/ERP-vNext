---
status: kayıt — K-VIS-1…K-VIS-7 karara bağlandı (2026-12-12); OD-1 ve OD-2 karara bağlandı (2026-12-15); OD-3…OD-14 CT önerileriyle karara bağlandı (2026-12-15); tur 1 bulguları F-2 ve F-4 karara bağlandı (2026-12-15, CT önerisi aynen); OD-11 Auth sahibinin XMC-001 izni verildi (2026-12-15); OD-11b Auth test dosyası izni verildi (2026-12-17); OD-11c üç mevcut Auth test dosyası izni verildi (2026-12-23)
opened: 2026-12-12
module: MOD-0149
work_package: MOD-0149-FU02 (CRM Account and Contact Row Visibility) — taslak paket `execution/domains/commercial-suite/module-packs/MOD-0149-FU02-crm-account-contact-row-visibility.md`
decision_ids: K-VIS-1…K-VIS-7 (KARAR 2026-12-12); OD-1, OD-2 (KARAR 2026-12-15); OD-3…OD-14 (KARAR 2026-12-15, CT önerisi aynen); tur 1 F-2, F-4 (KARAR 2026-12-15, CT önerisi aynen); OD-11 (İZİN 2026-12-15, Auth sahibi); OD-11b (İZİN 2026-12-17, Auth sahibi); OD-11c (İZİN 2026-12-23, Auth sahibi)
parent_record: yok (canlı bulgudan doğan yeni iş; Faz C kararlarına bağlı değil)
---

# MOD-0149-FU02 — Hesap ve kişi satır görünürlüğü: sahip kararları (2026-12-12)

> **Karar sahibi:** commercial-suite sahibi (Beste). Kararlar CT oturumunda sohbetle verildi; CT yazıya geçirdi.
> **Sınır:** Bu kayıt push, PR, birleştirme, kod ya da dağıtım izni değildir. Paket `draft`, `runtime_code_allowed: false`.

## Kaynak — canlı bulgu (2026-12-12)

- AZ temsilcisi Elmir (bölge atamaları: AZ-BAKU bölgesi, AZ-SUMQAYIT bölgesi, AZ ülkesi) `/CRM/Accounts` ekranında UZ
  kurumlarını görüyor.
- Kök neden (`origin/main` 0bbb6eb33): `GET api/crm/accounts` yalnız `[HasPermission("crm.account.read")]` taşır, satır
  kapsamı yoktur (`services/Diten.CrmService/src/Diten.CrmService.Api/Controllers/CRM/AccountController.cs:24-43`). Bölge
  ve ülke çipleri yalnız süzgeçtir (`GetAccountListHandler.cs:119-159` `ResolveTerritoryCoverageScopeAsync`; çip yoksa
  kapsam `null`). Kişiler aynı durumda (`ContactController.cs:25-37`). Temsilciye göre süzülen tek uç
  `api/crm/visit-plan/my-accounts`'tır (`GetMyAccountsQuery.cs:129-162`).
- Temsilci rolü `CrmUser`: `crm.account.read`, `crm.contact.read`, `crm.account-contact.read`
  (`scripts/rbac/w6_cfg_role_matrix.json:19-33`; `ROL-VE-TEST-KULLANICISI.md:30-32`). Bugün `crm.account.read-all` ve
  `crm.contact.read-all` anahtarı yoktur.
- Kimlik geçidi: `verify_module_id.py . --check-id MOD-0149-FU02 --name "CRM Account and Contact Row Visibility" --parent MOD-0149`
  → çıkış 0 (`OK  MOD-0149-FU02: proven against Blueprint/registry.`).

## Kararlar (2026-12-12, sahip; CT oturumunda sohbetle)

| Kimlik | Karar | Pakette |
|---|---|---|
| K-VIS-1 | Temsilci Hesaplar ve Kişiler'de (liste VE ayrıntı) yalnız **güncel** bölge atamalarının kapsadığı kurumları (kendi düğümleri, alt ağaç dahil — `RepTerritoryCoverage` / `AccountCurrentCoverageResolver` kuralı) ve bu kurumlara **etkin** bağlı kişileri görür. Kapsam dışı kayıt 404 döner (kiracı yalıtımındaki gibi: kapsam dışı = yok). | §4.1, AC-1…AC-4 |
| K-VIS-2 | Ataması olmayan temsilci hiçbir şey görmez: liste boş, ayrıntı 404 (fail-closed; `DoctorInsightsVisibility` emsali). Bilinçli ayrılık: "benim kurumlarım" ucunun K-5 kuralı (atamasız ⇒ bütün kiracı) bu FU'da DEĞİŞMEZ; ileride hizalanıp hizalanmayacağı açık soru (OD-6). | §4.1, AC-5, AC-6, AC-14 |
| K-VIS-3 | Ekip lideri (alt ağaç ataması taşıyan) ekibinin bölgelerini kendiliğinden görür (`TeamScopeResolver` kalıbı). | §4.1, AC-7 |
| K-VIS-4 | Yeni izin anahtarları `crm.account.read-all` ve `crm.contact.read-all`; yalnız açık hibe (`ExplicitGrantOnlyPermissions`'a eklenir; Platform `CrmManifestProvider`'da tanımlanır); hibe ELLE, parametreli operatör betiğiyle (depoda kiracı kimliği yok). Hedef: yöneticiler, pazarlama, yönetici rolü ve öteki bölüm kullanıcıları (ör. tedarik zinciri, ön sipariş seçicileri). | §3.4, §14, AC-15, AC-16 |
| K-VIS-5 | read-all kiracı geneli DEĞİLDİR: sahibi, çağıranın **birincil Platform koltuğunun tüzel kişiliği** ve onun **bütün alt şirketlerinin** ülkelerindeki kurumları görür (ön siparişteki yol: koltuk → `LegalEntityId` → MDM; alt şirketler MDM `ParentLegalEntityId` ile). `Account.CountryRef` ile `LegalEntity.CountryCode` karşılaştırması ülke sözlüğünü normalleştirerek yapılır. Kabul edilen sınır: aynı ülkede iki şirketimiz varsa ikisi de o ülkenin tamamını görür. Fail-closed: koltuk / tüzel kişilik yoksa görünür kayıt yok; Platform / MDM ulaşılamazsa 503 — kiracı geneline asla düşülmez. Birleşim kuralı: hem read-all hem bölge ataması olan kullanıcı ikisinin birleşimini görür. | §3.5, §4.1, §4.2, AC-17…AC-25 |
| K-VIS-6 | Kapsam: bu FU **yalnız Hesaplar ve Kişiler** uçları ("önce yalnız Hesaplar ve Kişiler"). Kapsam içi uç listesi paketin §2 tablosudur. Servisler arası uçlar (`accounts/lookup`, `lookup-validation`, `ship-to`) DEĞİŞMEZ. Öteki yan kapılar (izin / tercih, segment ve kampanya hedefi, kişi uygunluğu, bölge hazırlığı, bölge modeli kurum atamaları, ziyaret QR, rota önizlemesi, `my-accounts/{id}/doctors` bölge dışı işareti, ön sipariş oluşturmada eczane denetimi) sonraki FU'ya yazılır. | §2, AC-13, §20 |
| K-VIS-7 | Mobil de değişir ("mobil de değişmesi gerekir, bizim API'leri kullanıyorlar"). Kural sunucudadır; mobil listeler kendiliğinden daralır. Pakete mobil notu yazılır; kapsam dışı kurum / kişi 404 döndüğünde uygulama çökmez, nötr yer tutucu gösterir. | Mobil notu, AC-35 |

CT varsayılanı olarak pakete yazılan ve sahip cevabı bekleyen kurallar aşağıdaki açık sorulardadır; her biri pakette
"CT varsayılanı" diye işaretlidir.

## Açık sorular (CT önerisi yazılı)

| Kimlik | Soru | CT önerisi (pakette varsayılan) | Neden |
|---|---|---|---|
| OD-1 | read-all sahibinin birincil koltuğu yok, tüzel kişiliği yok ya da tüzel kişilik ağacında hiç ülke yok: ne görür? **KARAR 2026-12-15: B — bütün kiracı (aşağıdaki "Karar — OD-1 / OD-2").** İlk kayıt (2026-12-12): TBD — sahip teyidi bekleniyor. Aynı gün çalışan ikinci bir ajan sahibin "Hepsi görür" dediğini bildirdi; bu yazılı kayıtta yok ve fail-closed ilkesiyle çelişiyor, CT yeniden teyit ediyor | **A (CT önerisi, pakette yazılı):** 422 değil; liste 200, yalnız bölge kısmı, `visibility.companyScope = no_company`; ayrıntı kapsam dışıysa 404. **B (bildirilen, teyitsiz):** read-all sahibi bütün kiracıyı görür | A: koltuk verisi eksik yönetici dar liste görür (canlıya çıkıştan önce koltuklar tamamlanmalı). B: eksik koltuk kaydı erişimi genişletir ve K-VIS-5'i (read-all kiracı geneli değil) deler; canlı hata koltuksuz yöneticilerde sürer. Her iki seçenekte: Platform / MDM sorulamazsa 503 `crm_visibility_company_unavailable`, asla kiracı geneli |
| OD-2 | `CountryRef`'i boş ya da tanınmayan (2 harfli ISO kodu olmayan) kurum read-all sahibine görünsün mü? **KARAR 2026-12-15: B — her read-all sahibine görünür (aşağıdaki "Karar — OD-1 / OD-2").** İlk kayıt: TBD (bildirilen "Hepsi görür" teyitsiz) | **A (CT önerisi, pakette yazılı):** hayır — yalnız bölge kapsamıyla görünür; E-0 bu kurumları sayar. **B (bildirilen, teyitsiz):** her read-all sahibine görünür | A: ülkesiz kurumlar yönetici seçicilerinde görünmez, veri düzeltmesi gerekir. B: ülkesi bilinmeyen (ör. UZ'deki) kurum her şirketin read-all sahibine açılır; boş alan erişimi genişletir |
| OD-3 | Hiçbir kuruma etkin bağı olmayan kişi (yetim kişi) kime görünür? | **Kimseye** (K-VIS-1 ve K-VIS-5'in harfiyen okunuşu). E-0 yetim kişi sayısını ölçer; sayı büyükse sahip, read-all sahibine "kişinin kendi `CountryRef`'i şirket ülkelerindeyse görünür" ek kuralını seçebilir | Kişi görünürlüğü kurum üzerinden tanımlandı; yeni bir kural sahip kararıdır. **Daraltıldı 2026-12-15:** `tenant_wide` kişi read-all sahibine yetim kişi görünür (aşağıdaki "Karar — tur 1 bulguları F-2 ve F-4") |
| OD-4 | Görünür bir kaydın projeksiyonunda (kurumun kişileri, kişinin kurumları, kurum ilişkileri, hiyerarşi, 360 alt listeleri, kişi listesinin bölge sütunu) öteki tarafı görünmeyen satırlar? | **Gösterilmez** (satır ve adı yanıtta yok); hiyerarşide görünmeyen çocuğun dalı budanır | "Yalnız kapsadığı kurumları görür" (K-VIS-1). Yan etki: bölge ataması olmayan distribütör / depo, eczanenin "hizmet alır" ilişkisinde temsilciye görünmez (OD-12 ile bağlantılı) |
| OD-5 | Yazma uçlarında yalnız yoldaki kayıt mı (`{id}`, `{accountId}`, `{contactId}`) denetlenir, gövdede adı geçen kayıt da mı (bağlanan kişi, ilişki hedefi, üst kurum)? | **Yalnız yoldaki kayıt.** Gövdedeki kayıt bugünkü gibi var olma ve kiracı denetiminden geçer | Kişi bir kuruma bağlanınca görünür olur; bağlanacak kişiyi de görünürlüğe bağlamak yeni kişinin hiç bağlanamaması demektir |
| OD-6 | "Benim kurumlarım" (`my-accounts`) ve `filter-options` uçlarının atamasız ⇒ bütün kiracı kuralı (K-5) K-VIS-2 ile hizalansın mı? | **Bu FU'da hayır** (K-VIS-2 notu). Ayrı karar; hizalanırsa ziyaret planlama ve mobil "bölge dışı ekle" akışı da değişir | Kapsam K-VIS-6 ile Hesaplar ve Kişiler'e sınırlı |
| OD-7 | Bölge ataması yokken kurum oluşturan kullanıcı, oluşturduğu kurumu hemen göremez (oluşturma 200, ayrıntı 404). Kabul mü? | **Kabul** — kurum bölge ataması (MOD-0151) ya da read-all ile görünür olur; mobil oluşturmadan sonra ayrıntıya gitmez, "oluşturuldu, bölgeye atanınca görünür" der | Oluşturanı ayrıcalıklı kılmak üçüncü bir görünürlük kuralı açar. `CrmUser` bugün `crm.account.create` taşımıyor (rol matrisi) |
| OD-8 | Şirket ağacına hangi tüzel kişilikler girer? | **Silinmemiş bütün alt şirketler**, işletim durumundan (aktif / askıda / arşiv) bağımsız | Askıya alınmış bir iştirakin eski müşterileri yönetimce okunabilmeli; durum süzgeci ayrı karar |
| OD-9 | Başarım eşiği | Yerel 97c5 verisinde (≈ 43 K kurum, ≈ 129 K kişi) ilk sayfa, temsilci / ekip lideri / read-all sahibi için ardışık 20 çağrıda p95 ≤ 1,5 sn; `explain` hiçbir dalda `COLLSCAN` göstermez | Eşik CT önerisidir; ölçüm DL-1 / DL-2 kanıtına girer |
| OD-10 | Kişi içe aktarım şablonunun ve kişi dışa aktarımının "Kurumlar" sayfası (`includeAccounts`) kapsama girsin mi? (sahip listesinde yoktu) | **Evet**, aynı görünürlükle süzülür | Aynı kurum listesini ikinci bir yoldan bütün kiracı olarak verir (paket §2) |
| OD-11 | Auth hizmetindeki değişiklik (iki izin satırı + `ExplicitGrantOnlyPermissions`) için Auth sahibinin izni (XMC-001) | İzin istenir; FU02'nin DL-2'si onay gelmeden başlamaz | Auth başka ekibin servisidir; önceki `read-all` anahtarları da aynı dosyaya CRM işleriyle eklendi (`ExplicitGrantOnlyPermissions.cs:73`, `:79`, `:87`). **Tamamlandı 2026-12-15:** izin gecikir ya da reddedilirse erken çıkış (aşağıdaki "Karar — tur 1 bulguları F-2 ve F-4") |
| OD-12 | Dağıtım sırası: mobil ön sipariş akışı, `pickers/*` ucu yokken eczane ve depo listesini `api/crm/accounts`'tan alıyor. FU02 canlıya çıkınca bölgesi olmayan depolar temsilcinin depo listesinden düşer | **FU02, MOD-0168-FU01 seçici uçları canlıda olduktan sonra** dağıtılır (ya da aynı sürümde) | Aksi halde temsilci ön siparişte depo seçemez (paket §7, Mobil notu madde 4) |
| OD-13 | read-all sahibinin MDM tüzel kişilik okuma izni (`mdm.legal-entities.read`) yoksa? | **503** (`crm_visibility_company_unavailable`) — MDM'nin 403'ü "sorulamadı" sayılır; hibe betiği rolde bu anahtar yoksa uyarı basar, kendisi vermez | Emsal F-MDM-PERM (MOD-0165-FU07). MDM anahtarını CRM betiği vermez (MDM'nin anahtarı) |
| OD-14 | Temsilcinin yazma yetkisi (`crm.account.update`) görünürlük dışındaki kurumda 404 olur; mobil "müşteri düzenle" görünmeyen kurumda zaten açılamaz. Ek bir "yazma görünürlüğü" kuralı gerekli mi? | **Hayır** — yazma, okuma görünürlüğünü izler (K-VIS-6 CT varsayılanı) | Tek kural; ayrı yazma kapsamı yeni anahtar ister |

## Karar — OD-1 / OD-2 (2026-12-15, sahip; CT oturumunda sohbetle)

CT iki seçeneği (A: eksik veri = dar görünürlük; B: eksik veri = geniş görünürlük) riskleriyle birlikte sordu; CT A'yı
önerdi. Sahibin cevabı (Beste, 2026-12-15, sohbet):

- OD-1 sorusu "görev yeri tanımlı olmayan ama 'tümünü görme' izni olan kullanıcı tüm kiracıyı mı görsün" → **"tüm kiracıyı
  görsün"**.
- OD-2 sorusu "ülkesi boş müşteriler tüm 'tümünü görme' sahiplerine mi görünsün" → **"tümünü görme yetkisi olanlar görsün"**.

| Kimlik | Karar | Pakette |
|---|---|---|
| OD-1 | read-all sahibinin şirket kaydı yoksa (birincil koltuk yok, koltukta tüzel kişilik yok, tüzel kişilik MDM listesinde yok, ağaçta geçerli ülke yok) o anahtarın listesi ve ayrıntısı **kiracı geneli**dir; yanıt `companyScope = tenant_wide`, Web şeridi `VisibilityTenantWide`. Yalnız "kayıt yok" durumunu kapsar: Platform / MDM **sorulamazsa** (403 dahil) 503 `crm_visibility_company_unavailable` kalır, kiracı geneline düşülmez. | §3.5, §4.1, §4.4, §11.1, AC-21, AC-22, S-24 |
| OD-2 | `CountryRef`'i kanonik olmayan kurum (alan yok, `null`, boş, boşluklu, karışık harf, 2 harf dışı) her read-all sahibine görünür; read-all'u olmayana yalnız bölge kapsamıyla. Kanonik ama ağaçta olmayan kod (`UZ`) görünmez. | §4.1, §4.2, AC-19, S-22 |

**K-VIS-5'e etkisi.** K-VIS-5'teki "Fail-closed: koltuk / tüzel kişilik yoksa görünür kayıt yok" cümlesi OD-1 ile
değişti: koltuk / tüzel kişilik kaydı yoksa read-all sahibi kiracı genelini görür. K-VIS-5'in geri kalanı (read-all
şirket ağacının ülkeleridir; sorulamazsa 503; birleşim kuralı) aynen geçerlidir.

**Sahibin kabul ettiği risk.** Eksik veri erişimi genişletir: koltuğu silinmiş ya da hiç girilmemiş read-all sahibi UZ dahil
bütün şirketleri görür; ülkesi boş ya da hatalı yazılmış kurum her şirketin read-all sahibine açılır. Azaltım: E-0 bu
kullanıcıları ve kurumları sayıp dağıtımdan önce sahibe raporlar; veri düzeltmesi kiracı yöneticisinindir; Web şeridi
kullanıcıya kiracı geneli gördüğünü söyler.

## Karar — OD-3…OD-14 (2026-12-15, sahip; CT oturumunda sohbetle)

CT, OD-3…OD-14 için yukarıdaki tabloda yazılı önerilerin onaylanmasını sordu ("OD-3…OD-14'te benim önerdiğim
varsayılanları onaylarsanız bağımsız inceleme istemini yazarım"). Sahibin cevabı (Beste, 2026-12-15): **"evet başlat"**.

Bu yüzden OD-3…OD-14'ün her biri tablodaki **CT önerisi** ile aynen karara bağlanmıştır; pakette "CT varsayılanı" diye
yazılı kurallar artık sahip kararıdır. Tek istisna yürütmeyle ilgilidir: **OD-11** kararı "Auth değişikliği için Auth
sahibinden XMC-001 izni istenir; DL-2 izin gelmeden başlamaz" şeklindedir; izin henüz alınmadı (dış bağımlılık, paket §18).

Bağımsız inceleme (CT-APR-02) bu kayıttaki kararları da okur. Paket `ready-for-dev`'e açık soru
kalmadan geçmez.

## Karar — tur 1 bulguları F-2 ve F-4 (2026-12-15)

**Kaynak.** CT-APR-02 bağımsız inceleme tur 1 (`docs/records/reviews/MOD-0149-FU02/2026-12-15-3967ccd4.md`, hedef
3967ccd4, KOŞULLU). F-2 ve F-4 sahip kararı istedi. CT iki soruyu önerisiyle birlikte CT oturumunda sohbetle sordu; sahip
(Beste, 2026-12-15) **CT önerilerini aynen kabul etti**. Öteki bulgular (F-1, F-3, F-5…F-10) paket yazarının düzeltmesidir;
nerede kapandıkları paketin §19 "Tur 1 işlenişi" tablosundadır.

| Kimlik | Soru | Cevap (CT önerisi, sahip aynen kabul) | Pakette |
|---|---|---|---|
| F-2 | Kişi listesinde `crm.contact.read-all` sahibinin şirket kapsamı `tenant_wide` ise (OD-1: görev yeri / şirket kaydı yok → bütün kiracı) hiçbir kuruma etkin bağı olmayan (yetim) kişiler görünsün mü? Paket bir yerde "`tenant_wide`'da satır süzgeci yok" (yetim görünür), OD-3 ise "yetim kişi kimseye görünmez" diyordu. | **Görür.** `tenant_wide` = o anahtar için `TenantId` dışında hiçbir satır süzgeci yok; kişi listesi, araması, ayrıntısı ve dışa aktarımı yetim kişiler dahil kiracının bütün kişilerini verir (etkin bağlı kişi kimlikleri `$in` ile gönderilmez). OD-3 kuralı ("yetim kişi kimseye görünmez") bölge (temsilci) kapsamı ve `resolved` şirket kapsamı için aynen kalır. | §3.1, §4.1, §4.3, §4.4, §13, AC-21, S-35, OD tablosu, Mobil notu 5 |
| F-4 | OD-11 (Auth sahibinin XMC-001 izni, DL-2) gecikir ya da reddedilirse ne olur: izin beklenir mi, yoksa CRM satır süzgeci DL-2'siz erken mi çıkar? | **Erken çıkabilir.** İzin gecikir ya da reddedilirse CRM satır süzgeci (DL-1) ve Web şeridi dilimi DL-2'siz erken canlıya çıkabilir. read-all (şirket / ülke) görünürlüğü yalnız DL-2 geldiğinde açılır. | başlık bandı, frontmatter `target`, §4.4, §14, §17.3, §18, "Teslim dilimleri", Handoff, OD tablosu |

**F-4 gerekçesi (sahibin kabul ettiği).** Fail-closed: Auth kataloğunda read-all anahtarı olmadığı için read-all sahibi
olamaz; her listede `companyScope = none`'dır ve kimse fazladan erişim almaz. Canlı sızıntı (AZ temsilcisinin UZ
müşterilerini görmesi) hemen kapanır. AZ yöneticilerine 2026-12-15'te temsilci görev yeri ve bölge verildi; kendi
bölgelerini görmeye devam ederler (sahibin bildirimi; CRM ölçmedi). Bedeli: bölgesi olmayan öteki yönetici, pazarlama ve
tedarik zinciri kullanıcıları DL-2'ye kadar boş liste ve boş seçici görür (paket §11.2, §14).

**OD-3'e etkisi.** OD-3 bölge kapsamı ve `resolved` şirket kapsamı için aynen geçerlidir; yalnız `crm.contact.read-all`
şirket kapsamı `tenant_wide` olan kullanıcıya yetim kişi görünür.

**OD-11'e etkisi.** OD-11 kararı ("DL-2 izin gelmeden başlamaz") aynen; izin yokluğu artık öteki dilimlerin çıkışını
durdurmaz.

**Dilim etiketi notu (CT, kayıt sırasında; sahip 2026-12-15'te teyit etti — aşağıdaki "Teyit" paragrafı).** Soruda Web şeridi dilimi "DL-3" diye anıldı. Pakette
Web şeridi ve yerelleştirme **DL-4**'tür; **DL-3** yazma uçlarının 404'ü ve dışa aktarımdır. İncelemenin kapanış önerisi de
"DL-1 ve DL-3 erken çıkışı" diyordu. Paket iki okumayı da kapsayacak biçimde erken kümeyi **DL-1 + DL-3 + DL-4**
(DL-2 dışındaki her dilim) olarak yazdı. DL-3'ün kümede kalmasının nedeni: `accounts/contact-links/export`, temsilcinin
taşıdığı `crm.account-contact.read` ile açıktır; DL-3 olmadan bu dışa aktarım kiracı geneli kalır ve sızıntı orada
sürer. CT bu etiketi sahibe teyit ettirir; teyit farklı çıkarsa paketin "Teslim dilimleri" dağıtım kuralı düzeltilir.

**Teyit (2026-12-15, kule sohbeti 780dee5f · CT · CRM).** CT'nin sorusu: «FU02'de dışa aktarımın da erken çıkmasını ve
Auth izni gelene kadar bölgesiz kullanıcıların listeleri boş görmesini kabul ediyor musunuz?» Sahibin (Beste) cevabı:
«evet kabul ediyorum». Sonuç:

1. Erken çıkış kümesi **DL-1 + DL-3 + DL-4**'tür (DL-2 dışındaki her dilim); dışa aktarım (DL-3) kümededir. Paketin
   "Teslim dilimleri" dağıtım kuralı değişmez.
2. Erken çıkışın bedeli kabul edildi: OD-11 izni gelip DL-2 çıkana kadar bölgesi olmayan ve read-all taşımayan
   kullanıcılar (ör. pazarlama, tedarik zinciri) hesap / kişi listelerini ve seçicileri boş görür; bölge yönetimi
   ekranının kurum listesi de buna dahildir. Önlem: OD-11 izni hızlandırılır (Auth sahibine not iletildi).

## OD-11 — Auth sahibinin XMC-001 izni verildi (2026-12-15)

Auth sahibinin yazılı cevabı Beste üzerinden CT'ye iletildi (kule sohbeti 780dee5f · CT · CRM, 2026-12-15). Auth
sahibinin kendi sohbetindeki sorusu: «CRM'nin iki izin satırını Auth'a eklemesine izin veriyor musunuz?» Cevabı:
«Evet, izin ver».

Kapsam (Auth sahibinin yazdığı, paketin §3.4'üyle aynı):

1. `DataSeeder.cs`'e iki katalog satırı: `crm.account.read-all` ve `crm.contact.read-all`; ikisi de "explicit grant
   only; never granted automatically".
2. `ExplicitGrantOnlyPermissions.cs`'e iki sabit.

Auth'ta bunun dışında hiçbir şey değişmez. Kod, paket onaylanıp `ready-for-dev` olduktan sonra yazılır.

**Sonuç:** OD-11'in izin koşulu karşılandı; DL-2 artık izin beklemez, yalnız paketin `ready-for-dev` kararını bekler.
F-4'teki erken çıkış kuralı yürürlükte kalır ama izin geldiği için öncelikli yol DL-1…DL-4'ün birlikte çıkmasıdır.

## OD-11b — Auth test dosyası izni (tur 3 F-1; istendi 2026-12-16, verildi 2026-12-17)

Tur 3 bağımsız incelemesi (`docs/records/reviews/MOD-0149-FU02/2026-12-16-deff1de7.md`, F-1) paketin Auth test projesine
yeni bir dosya eklediğini ve bunun OD-11 izninin dışında kaldığını buldu:
`services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Authorization/AccountContactReadAllPermissionSeedTests.cs`
(S-18: iki anahtar açık-hibe listesinde ve hiçbir varsayılan rol şablonunda değil). CT'nin sorusu: «Auth sahibinin iznini
test dosyasını da kapsayacak şekilde genişletmek için sorulsun mu, yoksa test paketten çıkarılsın mı?» Sahibin (Beste)
cevabı: «İzni genişlet».

Auth sahibine iletilecek soru: «CRM'nin, iki izin satırını ölçen tek bir yeni test dosyasını Auth test projesine
eklemesine izin veriyor musunuz? Dosya yalnız test; üretim kodu değişmez. Emsal: `DoctorInsightsPermissionSeedTests.cs`,
`KnowledgePermissionSeedTests.cs`.»

**Durum (2026-12-16, o günkü):** cevap bekleniyordu; paket o zamana kadar `ready-for-dev` olmazdı. Cevap 2026-12-17'de geldi (aşağıda; tur 4 F-4 ile güncellendi).

**Cevap (2026-12-17, kule sohbeti 780dee5f · CT · CRM).** Soru Beste üzerinden Auth sahibine iletildi; Beste'nin
aktardığı cevap: «auth izin verdi». Sonuç:

1. CRM, Auth test projesine yalnız
   `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Authorization/AccountContactReadAllPermissionSeedTests.cs`
   dosyasını ekleyebilir; dosya yalnız testtir, Auth üretim kodunda OD-11 kapsamı (iki katalog satırı, iki sabit) dışında
   hiçbir şey değişmez.
2. Tur 3 F-1 bu izinle kapanır (kapanış önerisinin ilk yolu); S-18 ve §5 Testler aynen kalır.
3. Paket `ready-for-dev` için artık yalnız CT-APR-02 tur 4 kapanışını, CT-APR-01 onay satırını ve sahibin `ready-for-dev`
   kararını bekler.

## OD-11c — üç mevcut Auth test dosyası izni (2026-12-23)

CT incelemesi, OD-11'in iki izin satırının üç mevcut Auth testinin beklentisini değiştirdiğini ölçtü; OD-11 ve OD-11b bu
dosyaları kapsamıyordu. Soru Beste üzerinden Auth sahibine iletildi. Beste'nin aktardığı cevap: «Evet, güncelleyebilirsiniz.
Yalnız bu üç test dosyası ve iki onaylı izin satırının sonucu olan değişiklikler; üretim kodu yok.»

Kapsam (`services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/` altında):

1. `Authorization/permission-scope-baseline.csv` — iki satır, kiracı kapsamı;
2. `Roles/SupplierPortalExplicitGrantPermissionTests.cs` — sayı 15 → 17;
3. `Users/AccountKindTests.cs` — sayı 15 → 17, iki anahtar adıyla ölçülür.
