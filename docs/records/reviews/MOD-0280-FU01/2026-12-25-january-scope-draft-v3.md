# Zaman Çizelgesi 10 Ocak kapsam taslağı sürüm 3: kapanış incelemesi

**Tarih:** 2026-12-25 · **Sonuç: UYGUN**, iki küçük metin düzeltmesiyle (§2). Taslak sahibin kararına sunulabilir. Bu kayıt paket onayı
değildir; kod için yeni paket revizyonu, incelemesi ve sahibin onayı gerekir.

| İncelenen | sha256 |
|---|---|
| `execution/domains/human-capital-management/work-packs/hcm-time-entry/JANUARY-2027-SCOPE-DRAFT.md` | `814653a6dc74bb9b579c677426051f0f625b857882c5d69862145afd7aaf0ec3` |
| `docs/roadmap/plans/timesheet-prototype-v1/cizelge.govde.html` | `2aebdfc4a7486cc2e6cf0b074c548e6970c192643ac8567cff21a5dde4c80607` |
| Paket MOD-0280-FU01 | `6e95726df08bd98d274a2cf3a69b058018d349ae1f64660c0939afc9d3631472` |

Yalnız okundu; servis, test, tarayıcı ve prototip çalıştırılmadı, canlıya bakılmadı.

## 1. Önceki bulgular

| Bulgu | Durum |
|---|---|
| Y1 üç arka plan işi | Kapandı. §6.4 üç anahtarı ve nedenleri yazıyor, §8 satır 13 sapmayı kaydediyor. Ana anahtar düzeltmesi doğru: her iş kendi adını da ister |
| Y2 roller | Kapandı. §6.1 |
| Y3 hafta yüklenirken yazılan süre | Kapandı. K0'ın üçüncü kuralı, iki kabul maddesi ve sabotajları var; prototipte de var |
| Y4 metin | Kapandı. Yalnız başlıktaki "kopya yenilenmeli" yine eskidi: iki prototip kopyası bugün aynı |

## 2. Düzeltilecek iki nokta

**Z1 (küçük). Adım 3'ü kiracıdaki biri yapamaz.** "Takvim yetkilisi" denilen iki izin platform kapsamlıdır; sayfası `/Platform/WorkingCalendars`
altındadır. Kiracı yöneticisi bunları bir role veremez (`docs/records/analysis/roles/2026-10-09-canli-rol-onerisi.md:63` de böyle diyor).
"Kim" sütununa, adım 2'deki gibi **Platform yöneticisi** yazılmalı.

**Z2 (küçük). F-9 "kısmen kapandı" değil, açık.** Gösterilen kabul commit'leri Ekim'de incelenen pakette de vardı (`17f29160…`, satır
1142–1146). O günden beri bu madde için bir şey değişmedi. Özet "sekizi açık, biri kısmen kapalı" olmalı.

## 3. Kurulum bölümü

Elle izlenebilir: sıra, yapan kişi, yer ve beklenen sonuç yazılı; yönetici bağı denetimi ve on satırlık deneme var.

İzinler kodla karşılaştırıldı ve adlar aynı: altı `time-entry.*`, iki `platform.workflow.tasks.*`, `platform.positions.read`,
`mdm.legal-entities.read`, `platform.organization.read-manager-chain` ve takvim izinleri. `Admin`'e altı, `Viewer`'a iki iznin kendiliğinden
gittiği ve bunların elle kaldırılamadığı da koddan doğrulandı.

## 4. Ekim bulguları tablosu (§14)

Önceki kaydımda "Ekim kaydı depoda yok" demiştim. Kayıt sonradan depoya eklendi; bu tablo artık kaynağıyla karşılaştırılabildi.

| Madde | Taslaktaki durum doğru mu? |
|---|---|
| F-1 | Evet, açık. Sayfa önce açılırsa bildirim gitmiyor (`TimerReadModel.cs:62`). Ekim'de **ENGEL** düzeyindeydi; tabloya yazılması iyi olur |
| F-2, F-3, F-4, F-5, F-7, F-8 | Evet, açık |
| F-6 | Evet, kısmen. MOD-0362 notu Ekim'den sonra eklenmiş |
| F-9 | Hayır; açık (Z2) |

10 Ocak etkisi doğru: F-5 ve F-8 kurulumu ilgilendirir, F-1 yalnız sayaç açılırsa.

## 5. Yeni iddia: ülke ve günlük hedef

- **Ülke boşsa hafta sonu iş günü sayılır: doğru.** Ülke yoksa takvime sorulmaz ve her gün iş günü döner (`WorkingHoursProvider.cs`,
  `ResolveCalendarScopeAsync` ve `ResolveDayKindAsync`). Hedef o günlere de 8 saat yazılır. Ülke girilip takvim yüklenmezse sonuç aynıdır;
  taslak adım 3'te bunu söylüyor.
- **Günlük hedef 8 saat, değiştiren ekran yok: doğru.** Alan yalnız tanımlandığı ve okunduğu yerde geçiyor (`Tenant.cs:66`,
  `WorkingHoursProvider.cs`); yazan uç ya da ekran bulunmadı. Şirketin günü 8 saat değilse sahibin kararı ve ayrı iş gerekir.

## 6. Saat

Toplam doğru: dilimler 26,5–28,5, kurulum 6, birlikte **32,5–34,5**. K0–K3 14,5–16. Paket eki ve incelemesi (3–6) bunun dışında; taslak bunu
açık yazıyor. Kurulumun 6 saati yalnız organizasyon ve takvim verisi hazırsa geçerli.

## 7. Prototip

Taslakla aynı. Üç kilit ve hafta yükleme artık "Kayıt ve yükleme yavaş" durumunda var; kod okundu, denenmedi.
