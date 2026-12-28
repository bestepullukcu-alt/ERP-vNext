---
module: MOD-0150 (Contact / Account–Contact)
topic: Saha temsilcisinin yeni hekim eklemesi
decision_ids: K-CC-1 (kapalı — Beste, 2026-12-10)
source: kullanıcı sorusu (mobil uygulamada yeni hekim kim ekler?), CT ölçümü origin/main 93cd3489c
---

> **Superseded (2026-12-17/18):** bu kaydın yerini K-DCR-1 aldı — `crm-rep-account-contact-proposal-approval-decision-01.md`; seçenek (B) geri alındı.

# Saha temsilcisi yeni hekim ekleyebilir — K-CC-1

## Soru

Uygulama çalışırken sisteme yeni hekim kim ekler: temsilci mi, yalnız yönetici mi? Mobilde hekim ekleme ekranı var.

## Ölçülen bugünkü durum (origin/main 93cd3489c)

- Hekim oluşturma: `POST api/crm/contacts` — `[HasPermission("crm.contact.create")]` (`ContactController.cs:61-64`).
- Hekimi kuruma bağlama: `POST api/crm/accounts/{accountId}/contacts` — `[HasPermission("crm.account-contact.manage")]`
  (`AccountContactController.cs:44-49`).
- Temsilci rol tablosunda (A05-3.1, `ROL-VE-TEST-KULLANICISI.md`) bu iki anahtar yoktu; temsilci hekimleri yalnız okuyordu.
  (Ekim'deki canlı rol önerisi `docs/records/analysis/roles/2026-10-09-canli-rol-onerisi.md:190` mümessile
  `crm.contact.read/create/update` öneriyordu; canlı roldeki bugünkü durum ölçülmedi.)
- Onay adımı yok: eklenen kişi hemen geçerli kayıttır.
- Mükerrer denetimi yalnız dış sistem kimliğiyle (`SourceSystem` + `ExternalId` → 409, `CreateContactHandler.cs:59-64`);
  ad, uzmanlık ya da kurumla mükerrer denetimi yok.
- Temsilcinin listesinde (ziyaret planlama, kendi kurumları ve doktorları) yeni hekim, ancak onun bölgesindeki bir kuruma
  bağlıysa görünür.

## Seçenekler

- (A) Yalnız merkez ekler (bugünkü durum).
- **(B) Temsilci doğrudan ekler: temsilci rolüne `crm.contact.create` ve `crm.account-contact.manage` verilir.**
- (C) Temsilci önerir, merkez onaylar (yeni paket gerekir).

## Karar

**K-CC-1 (Beste, 2026-12-10): (B).** Temsilci rolüne (`CrmUser`) iki anahtar eklenir. Kod değişikliği yok; canlıda
kiracı yöneticisi Rol Yönetimi ekranından uygular (A05-3.1 ile aynı yol).

## Kabul edilen riskler (sahibin bilgisiyle)

1. **Mükerrer kayıt:** aynı hekim farklı temsilcilerce iki kez eklenebilir.
2. **Kirli veri:** yazım farkları, eksik uzmanlık; 8 Aralık toplantısındaki temizlenmiş hekim listesi yüklendikten sonra
   da yeni kayıtlar denetimsiz girer.
3. **Bağ yetkisinin genişliği:** `crm.account-contact.manage` kiracıdaki her kurumda bağı ekler, düzenler, siler ve toplu
   bağ içe aktarır (`AccountContactController.cs:44-59`, `ImportExportController.cs:159-170`); bölgeyle sınırlı değil.
4. **Düzeltme yok:** `crm.contact.update` verilmedi; temsilci eklediği hekimdeki yanlışı düzeltemez (merkez düzeltir).

## İzleme önerileri (karar değil; ayrı iş adayları)

- Merkezin haftalık mükerrer taraması (ad + soyad + uzmanlık + kurum).
- İleride (C) ya da "oluştururken benzer kayıt uyarısı" paketi.
- Bağ silme / toplu içe aktarma için ayrı, daha dar bir anahtar (izin ayrımı) — MOD-0150 paketi gerektirir.
