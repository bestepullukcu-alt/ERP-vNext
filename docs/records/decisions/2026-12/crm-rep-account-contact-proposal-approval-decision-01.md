---
status: kayıt — sahip kararları alındı (toplantı 2026-12-17; canlı rol değişikliği 2026-12-18); bu belge yeni karar vermez, alınmış kararları kayda geçirir
decided: 2026-12-17
module: MOD-0149 (Customer 360 / Account), MOD-0150 (Contact / Account–Contact)
decision_ids: K-DCR-1 (kapalı — 2026-12-17 toplantısı; canlı uygulama 2026-12-18)
supersedes: K-CC-1 (`crm-rep-contact-create-owner-decision-01.md`, 2026-12-10)
source: 17 Aralık 2026 toplantısı (şirket yöneticisi, commercial-suite sahibi, CRM sorumlusu); sahibin 18 Aralık canlı rol bildirimi
---

# Temsilci müşteri ve kişi ekleyemez, düzenleyemez; önerisi bölge yöneticisinin onayına gider — K-DCR-1

> **Karar sahibi:** commercial-suite sahibi (Beste, K2), 17 Aralık toplantısında şirket yöneticisi ve CRM sorumlusuyla
> birlikte.
> **Sınır:** Bu kayıt kod, paket, push, PR, birleştirme ya da dağıtım izni değildir. Öneri akışının kodu yalnız onaylı
> (`ready-for-dev`) bir takip paketiyle yazılır.

## Önceki durum

- **K-CC-1 (2026-12-10), seçenek (B):** temsilci rolüne (`CrmUser`) `crm.contact.create` ve `crm.account-contact.manage`
  verildi; temsilci hekimi onaysız ekliyor ve kuruma bağlıyordu. Mükerrer ve kirli veri riski sahibin bilgisiyle kabul
  edilmişti.
- Temsilci rol tablosu (`ROL-VE-TEST-KULLANICISI.md` §1) bu iki anahtara ek olarak `crm.account.update`'i (müşteri
  düzenleme, B-3) de temsilci anahtarı sayıyordu.

## Karar

**K-DCR-1 (toplantı 2026-12-17):**

1. Temsilci müşteri (kurum: eczane, hastane vb.), kişi (hekim) ve müşteri–kişi bağı **oluşturmaz ve düzenlemez**.
2. Temsilcinin eklemesi ya da değişikliği **bekleyen bir öneri** olur. Öneriyi temsilcinin **bölge yöneticisi** Work Center
   görevinden onaylar ya da reddeder. **Her öneri için bir görev** açılır; eczane ön siparişi onayındaki gibi.
3. Toplantıda konan ilke: **her onay Work Center'da olur, başka yerde olmaz.**
4. Müşteri ve kişi düzenleme yalnız **sorumlu yöneticinin** işidir.
5. İstenen tarih: **Salı, 22 Aralık 2026.**

**Canlı uygulama (2026-12-18):** CRM sahibi canlıdaki `CrmUser` rolünden üç anahtarı kaldırdı:
`crm.contact.create`, `crm.account-contact.manage`, `crm.account.update`. Kod değişikliği yok; rol, kiracı yöneticisinin
Rol Yönetimi ekranından güncellendi (A05-3.1 ile aynı yol).

## Sonuçlar

- **K-CC-1 seçenek (B) geri alındı.** K-CC-1'in yerini bu kayıt alır; K-CC-1 belgesinin başına "yerini aldı" notu düşüldü.
  Bu karar K-CC-1'deki seçenek (C)'ye ("temsilci önerir, merkez onaylar") yakındır; fark, onaylayanın merkez değil bölge
  yöneticisi olmasıdır.
- **Rol tablosu düzeltildi:** üç anahtar `ROL-VE-TEST-KULLANICISI.md` §1'den §2'ye ("Temsilciye verilmeyecek anahtarlar")
  taşındı.
- **Mobil:** öneri akışı gelene kadar temsilciye müşteri / kişi ekleme ve düzenleme düğmeleri gösterilmez. Anahtarlar
  kaldırıldığı için bu uçların temsilciye 403 dönmesi beklenir (`[HasPermission]`; canlıda ölçülmedi); düğmeyi gizlemek
  kullanıcıyı hataya düşürmemek içindir.
- **Kod:** öneri akışı (bekleyen öneri kaydı, Work Center görevi, onay / ret) yalnız onaylı bir takip paketiyle yazılır.
  Muhtemel yer MOD-0149 ve / veya MOD-0150 takip paketi; kimlik bu kayıtta **verilmedi** (aşağıdaki keşif sonucu).
  Paket açılmadan önce `verify_module_id.py --check-id` ön kontrolü koşulur.

## Kimlik keşfi (salt-okunur, 2026-12-21)

`py -3 .antigravity/scripts/verify_module_id.py . --discover "account contact proposal approval"` — HEAD `25dc6b7e5`
(origin/main), 662 ref; çıkış 3 ("inceleme gerekli").

- Paket bulgusu 1: `MOD-0149-FU02-crm-account-contact-row-visibility.md` (`ready-for-dev`) — dosya adındaki
  "account contact" eşleşmesi. Bu paket temsilcinin hangi müşteri ve kişileri **gördüğünü** düzenler (satır görünürlüğü);
  öneri ya da onay akışı içermez. Mükerrer değil; ilgili komşu iş (bölge yöneticisinin hangi bölgeyi gördüğü sorusu orada
  da geçer).
- Gateway bulgusu 1: `account` → 5057 (üretici-tüketici eşleşmesi; çakışma değil).
- Blueprint, registry, görev kaynağı bulgusu yok. MOD-0150 registry'de `reserved / planned`, kendi paketi
  `MOD-0150-contact-relationship-management.md`; MOD-0149 `ready-for-dev`.
- Keşfin kör noktaları (aracın kendi raporu): bu makinede olmayan dallar, commit edilmemiş işler, kayıtlı olmayan görev
  kaynakları ve paketlerin iş kapsamı okunmadı.

## Sahip cevapları (2026-12-21)

Açık soruların beşi sahip tarafından 2026-12-21'de cevaplandı; bu cevaplar takip paketinin kapsamına girer.

| # | Soru | Karar (sahip, 2026-12-21) |
|---|---|---|
| A-1 | Öneriyi kim onaylar? | Temsilcinin **kendi şirketindeki bölge yöneticisi (area manager)**; pozisyondan bulunur. Şirkette bölge yöneticisi yoksa o şirketin **ülke yöneticisi (head of country)**; o da yoksa kiracının **Admin**'i. Birden çok bölgesi olan temsilci için kuralın ayrıntısı pakette ölçülerek yazılır. |
| A-2 | Ret olunca ne olur? | Temsilciye **bildirim gider**; ret **nedeni zorunludur**. Temsilcinin öneriyi düzeltip yeniden göndermesi pakette tanımlanır. |
| A-3 | Mükerrer denetimi yapılır mı? | **Evet**, onaydan önce: var olan kayıt ve bekleyen başka öneri aranır. Hangi alanlarla aranacağı ve onaylayana benzer kayıtların nasıl gösterileceği pakette yazılır. |
| A-4 | Temsilci neyi önerebilir? | **Yeni kayıt ve var olan kayıtta değişiklik** (müşteri, kişi, müşteri–kişi bağı). Alan listesi pakette yazılır. |
| A-5 | K-CC-1 dönemindeki kayıtlar geriye dönük incelenecek mi? | **Hayır.** |

## Açık sorular

| # | Soru | Sahibi |
|---|---|---|
| A-6 | Work Center görevi ve görev kaynağı (görev kartından öneriye gidiş) Work Center / iş akışı tarafında yeni bir parça istiyorsa o parça Work Center sahibinin alanındadır (XMC-001); hangi parçanın kimde olacağı Work Center sahibine sorulur ve paket taslağında yazılır | commercial-suite sahibi + Work Center sahibi (kapandı 2026-12-23, aşağıda) |

## Work Center ve Auth sahibinin cevabı (2026-12-23)

Cevap Beste üzerinden aktarıldı.

- **A-6 — kapandı.** Kartta yalnız "Aç" olur; koşullar: kural genel olur ve Work Center'a CRM'e özel kod girmez; karttan
  onay ve ret sunucuda da kapalıdır; karar aynı onay görevini kapatır. Kodu commercial-suite yazar, paketi ve kodu Work
  Center sahibi onaylar.
- **Auth'a dört yeni izin satırı.** Koşullu izin: satırların adı ve kapsamı pakette yazılır; Auth sahibi paketi onaylayınca
  satırlar da onaylanmış olur. Paket onayından önce Auth kodu değişmez.

## OD-11 — panel dışından verilen onay (sahip, 2026-12-23)

Yönetici CRM ekranını atlayıp onayı doğrudan iş akışı ucuna gönderirse mükerrer uyarısını görmemiş olur. **Karar:** öneri
uygulanmaz; yöneticiye ve temsilciye bildirim gider; temsilci yeniden gönderir.

## İnceleme turu 1 sonrası sahip kararları (2026-12-24)

CT önerileri sahip tarafından aynen kabul edildi:

- **OD-14 — geri çekme yetkisi.** Ön siparişteki yol izlenir: temsilciye `platform.workflow.tasks.cancel`, "yalnız kendi
  başlattığını iptal eder" kuralı gelince verilir; daha önce verilmez.
- **OD-15 — benzer kayıt uyarısı.** Temsilci yalnız "benzer kayıt olabilir" uyarısını görür; sayı ve ayrıntı yalnız
  onaylayana gösterilir.
- **OD-16 — kişisel verinin ömrü.** Sonuçlanan önerideki değerler 90 gün sonra silinir. Görev kartında ve bildirimde
  hekimin yalnız adı geçer.

## İnceleme turu 2 sonrası sahip kararları (2026-12-25)

Kararları sahip (Beste) verdi, koordinatör oturum iletti. Tırnak içi sahibin sözüdür; anahtar adı, kimin hangi uçta ne
göreceği gibi ayrıntılar paketin tasarımıdır ve paket onayıyla kesinleşir.

- **OD-17 — takılan öneri (inceleme bulgusu F-9).** CRM yöneticisi takılan öneriyi kapatabilir ya da başka onaylayana
  yönlendirebilir («tamam»). Yeni onaylayan temsilcinin kendisi ya da öneren olamaz; işlem denetim izi bırakır. Anahtar ve ayrıntı
  paketin §3.4.4 bölümündedir.
- **OD-18 — kayıtlı ama temsilcinin görmediği hekim (F-13).** Onaylayan, yeni hekim önerisini var olan hekime **bağ** olarak
  onaylayabilir («tamam»). Temsilciye o hekimin varlığı ya da bilgisi karardan önce sızmaz (OD-15 korunur).
- **OD-19 — hekim adının sızması (F-2).** Adı görev başlığından çıkarma önerisi **reddedildi**
  («o zaman anlamazlar ki hangi hekim olduğunu»). Ad başlıkta kalır; sızıntı iş akışı okuma uçlarında kapatılır. Bu tür görevi yalnız başlatan, adayı, karar
  vermiş kişi ve yetkili yönetici okur. Temsilci token'ıyla ölçüm canlıya çıkış koşuludur.

Hâlâ izin bekleyenler: Auth iç okuma ucu (OD-12), Work Center ekranı (OD-13) ve OD-17'nin getirdiği beşinci Auth izin satırı
(OD-20).

## İnceleme turu 3 sonrası sahip kararları (2026-12-26)

Kararları sahip (Beste) verdi, koordinatör oturum iletti. Sahip CT önerilerini aynen kabul etti: «yedi karar da önerin gibi» ve
«8 - 9 - 10 önerin gibi». Bu pakete düşen dört karar aşağıdadır; ayrıntılar paketin tasarımıdır ve paket onayıyla kesinleşir.

- **OD-22 — yeni hekimde kurum.** Soru: «Temsilci yeni hekim önerirken kurum seçmek zorunda olsun mu?» **Karar:** evet. Kurumsuz
  hekimi hiçbir temsilci göremez (MOD-0149-FU02). Kurum kayıtlı ve temsilciye görünür olmalıdır; onaylanmamış kurum önerisine
  hekim bağlanamaz.
- **Kayıtlı hekime bağ kurulamadığında temsilci ne öğrenir (inceleme bulgusu F-8, OD-18'in devamı).** Soru: «Öneri zaten kayıtlı bir
  hekime denk geldi ama kuruma bağlanamadı. Temsilci "bu hekim zaten kayıtlı" bilgisini öğrensin mi?» **Karar:** hayır. Temsilci
  olağan bir yeni hekim hatasından ayırt edemeyeceği genel bir hata görür; gerçek nedeni yalnız onaylayan ve bütün önerileri okuma
  yetkisi olan görür. Ayrıntı paketin §3.5.8 bölümündedir.
- **OD-21 — sıra.** Önce MOD-0023-FU06, sonra bu paketin DL-6 dilimi. FU06 gecikirse DL-6 bekler.
- **E-imza kaydındaki hekim adı (F-9).** Risk şimdilik kabul edildi; kapatmak MOD-0022 sahibiyle ayrı iştir. Ayrıntı paketin §3.11
  bölümündedir.

Bu kararların uygulanışından doğan üç soru aynı gün sahibe ayrıca soruldu:

- **Benzer hekim araması (OD-8 tablosu, §3.6).** Soru: «Yeni hekim önerilince yalnız seçilen kurumda değil, aynı şehirde de arayalım
  mı? Önerim: evet, yoksa başka hastanede kayıtlı hekim bulunmaz.» **Karar:** «evet».
- **Temsilcinin göreceği hata (§3.5.8).** Soru: «Onaylanan yeni hekim önerisi kaydedilemezse temsilci neden ne olursa olsun yalnız
  "uygulanamadı, yeniden gönderin" görsün mü? Önerim: evet, yoksa hekimin zaten kayıtlı olduğunu anlayabilir.» **Karar:** «evet».
- **Yeniden gönderilen öneri (§3.5.6).** Soru: «Hekim ilk denemede oluştuysa, temsilcinin ikinci gönderimde değiştirdiği bilgiler
  hekime işlenmesin mi? Önerim: işlenmesin. Onaylayan farkı görür, temsilci sonra değişiklik önerir.» **Karar:** «tamam» (işlenmez).

Hâlâ izin bekleyenler değişmedi: OD-12, OD-13 ve OD-20.

## İnceleme turu 4 sonrası sahip kararı (2026-12-27)

- **OD-23 — "Aç" düğmesi ve canlıya çıkış.** Soru: «İzin gecikirse öneri akışı düğmesiz canlıya çıksın mı? Önerim: hayır, düğmeyi
  bekleyelim. Kodlama beklemez, yalnız canlıya çıkış bekler.» **Karar:** «tamam». Akış, Work Center'daki "Aç" düğmesi (DL-7)
  canlıya çıkmadan açılmaz; öteki dilimlerin kodu sürer.
