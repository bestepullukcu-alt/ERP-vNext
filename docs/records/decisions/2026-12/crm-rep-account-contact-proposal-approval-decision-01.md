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

## Açık sorular

| # | Soru | Sahibi |
|---|---|---|
| A-1 | "Bölge yöneticisi" tam olarak kim: MOD-0151'deki bölge (territory) yöneticisi mi, Platform pozisyonu / hiyerarşideki üst mü? Bir temsilcinin birden çok bölgesi varsa görev kime gider? Yönetici yoksa (boş pozisyon) ne olur? | commercial-suite sahibi (TBD) |
| A-2 | Ret olunca ne olur: temsilciye bildirim gider mi, ret nedeni zorunlu mu, temsilci öneriyi düzeltip yeniden gönderebilir mi? | commercial-suite sahibi (TBD) |
| A-3 | Onaydan önce mükerrer denetimi: aynı hekim / kurum için var olan kayıt ya da bekleyen başka öneri aranır mı, hangi alanlarla (ad + soyad + uzmanlık + kurum)? Onaylayana benzer kayıtlar gösterilir mi? | commercial-suite sahibi (TBD) |
| A-4 | Temsilci hangi alanları önerebilir: yalnız yeni kayıt mı, var olan kayıtta değişiklik de mi; müşteri, kişi ve bağ için alan listesi hangisi? | commercial-suite sahibi (TBD) |
| A-5 | K-CC-1 döneminde (2026-12-10 … 2026-12-18) temsilcilerin doğrudan eklediği ya da düzenlediği kayıtlar geriye dönük incelenecek mi? | commercial-suite sahibi (TBD) |
| A-6 | Work Center görevi ve görev kaynağı (görev kartından öneriye gidiş) Work Center / iş akışı tarafında yeni bir parça istiyorsa o parça Work Center sahibinin alanındadır (XMC-001); hangi parçanın kimde olacağı paket taslağında yazılır | commercial-suite sahibi + Work Center sahibi (TBD) |
