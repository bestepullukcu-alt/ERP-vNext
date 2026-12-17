---
status: taslak — mobil ekibe HENÜZ İLETİLMEDİ
updated: 2026-12-16 (OD-6b: yerel gece yarısı bütün ülkeler için; paketin Mobil notu bölümünden yeniden üretildi)
audience: mobil ekip (Cihan) — Android, iOS
source: MOD-0155-FU11 paketinin "Mobil notu" bölümü (`execution/domains/commercial-suite/module-packs/MOD-0155-FU11-crm-business-clock.md`, dal docs/crm/mod0155-fu11-pack-01)
---

# CRM → mobil: "bugün" ve rapor süresi temsilcinin saat diliminde (MOD-0155-FU11)

> **Durum:** Paket `draft`; kod yazılmadı. Not, FU11 main'e girip canlıya çıktığında geçerli olur; o güne kadar bugünkü
> (UTC) davranış sürer. **Tek doğru kaynak pakettir.** Paket değişirse bu dosya paketin "Mobil notu" bölümünden yeniden
> üretilir; aşağıdaki "Maddeler" o bölümle aynıdır. Ne zaman ve hangi sırayla iletileceğine Beste karar verir.
>
> **Neden:** AZ saha açılışında (kiracı GMG, Bakü UTC+4) sunucu "bugün"ü UTC'den hesaplıyor; Bakü'de gece 00:00–04:00
> arasında bir önceki günde sanıyor (ziyaret başlatma, plansız ziyaret, "kaçırıldı" durumu, rapor süresi, hafta durumu).
> Sahip bu konuyu "Faz G"den öne aldı (2026-12-15). Açık sorular (alan adları dahil) sahip tarafından karara bağlandı
> (2026-12-15, `docs/records/decisions/2026-12/mod0155-fu11-owner-decisions-01.md`); 2026-12-16'da sahip kuralı bütün GMG
> ülkelerine genişletti (OD-6b: TR, AZ, BY, GE, UZ, TM, KZ, UA, ES, PL — her temsilci kendi ülkesinin yerel günüyle). Paket değişirse not yeniden üretilir.

## Maddeler

1. **Tarih biçimi değişmez.** Ziyaret tarihleri (`plannedDate`, hafta başları) `yyyy-MM-dd` metin olarak kalır; siz de
   `yyyy-MM-dd` göndermeye devam edin.
2. **"Bugün" artık temsilcinin saat dilimidir.** Sunucu "bugün"ü temsilcinin şirketinin ülkesinden (AZ → Bakü) hesaplar
   (ülke bulunamazsa kiracının saat dilimine, o da yoksa UTC'ye düşer). Bu yalnız AZ için değil, temsilcisi olan her ülke
   için geçerlidir (TR, BY, GE, UA, UZ, TM, KZ, ES, PL …). Bakü'de gece 00:00–04:00 arasında bugünkü "dün" hataları
   biter: o saatte bugünün ziyareti başlatılabilir, plansız ziyaret bugüne eklenebilir, dünün ziyareti "kaçırıldı" görünür.
3. **Sunucunun "bugün"ünü kullanın.** Çalışma alanı takvimi (`GET api/crm/visit-workspace/calendar`), ziyaret takvimi
   (`GET api/crm/visit-report/calendar`) ve plan ayrıntısı (`GET api/crm/visit-plan/sessions/{id}`) yanıtına iki eklemeli
   alan gelir: `today` (`yyyy-MM-dd`) ve `timeZone` (IANA, örn. `Asia/Baku`; bölge bulunamazsa `UTC`). "Bugün" rozeti,
   plansız ziyaret tarihi ve "geçmiş gün" kararları için cihaz tarihini değil `today`'i kullanın. Alan yoksa (eski sunucu)
   bugünkü gibi davranın. Alan adları kesindir (sahip kararı, 2026-12-15).
4. **`reportDeadline` biçimi aynı, değeri erken.** Hâlâ UTC anı (`…Z`). Artık planlanan günün **yerel** gece yarısından
   hesaplanır: Bakü'de 16 Aralık ziyaretinin süresi `2026-12-18T19:59:59Z`'dir (eskiden `2026-12-18T23:59:59Z`); İstanbul'da
   `2026-12-18T20:59:59Z`, Taşkent'te `2026-12-18T18:59:59Z`. Geri sayımı
   bu alandan yapın; kendi hesabınızı yapmayın.
5. **Hata kodları aynı.** `visit_not_today`, `visit_not_yet_due`, `visit_cancel_past_day`, `unplanned_visit_today_only`,
   `visit_report_deadline_passed`, `week_in_past` aynen; yalnız açıldıkları an yerel güne göredir.
6. **Sizden istenen:** uygulamanın bugün "bugün"ü nasıl hesapladığı (cihaz yerel tarihi mi, UTC mi) — Android ve iOS ayrı.
   Cihaz yerel tarihiyse FU11 sonrası sunucuyla hizalanırsınız; yine de 3. maddeyi uygulayın (cihaz saat dilimi yanlış
   ayarlı olabilir).
7. **iOS.** Aynı uçları çağırıyorsa aynı maddeler geçerlidir; kaynak bu depoda olmadığı için CRM ölçemedi.
