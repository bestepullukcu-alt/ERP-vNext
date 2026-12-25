# İzin 11 Ocak'ı beklemeden paralel yürüyebilir mi?
> **Ek senaryo, 2026-12-25; onay değil, takvimi değiştirmez.** Sahip karar verene dek B2 geçerlidir. **Bütün saatler ve bitiş günleri tahmindir** (sıralama hesabı; 12 saatlik gün, hız oranı 1,0, 1 Ocak boş). "Ölçüldü" yazan ayrıdır.
> Kısaltmalar ve ön koşul numaraları: `four-modules-prerequisites-and-schedule-2026-12-25.md` (sürüm 6). İncelenmedi.

## Kısa cevap
- **Evet, uydurma kişilerle çalışan İzin 10 Ocak'a yetişebilir.** Üçüncü hat 29 Aralık'ta açılırsa ekranları 3 Ocak'ta biter (tahmin). Prototip yerine gerçek ekran gösterilir.
- **Gerçek izin 10 Ocak'a yetişmez.** Kodu en erken 8 Ocak'ta biter; birleştirme, canlıya çıkış ve veri girişiyle **en erken 12 Ocak** (tahmin).
- **Öneri: üçüncü hattı şimdi açmayın, hazırlığını şimdi başlatın.** 28 Aralık akşamı iki ölçüm iyi çıkarsa 29 Aralık'ta yalnız deneme sürümü için açılsın. Prototip her durumda yedek kalır.
- **Asıl dar boğaz bugün bilgisayar değil, Çalışan'ın onayıdır.** Çalışan DL-1 yeni sürüm ve iki onay bekliyor; üçüncü hat bunu hızlandırmaz.

## 1. Üçüncü hat yalnız İzin'e ayrılırsa
| Gün | Üçüncü hat (tahmin) | Saat (tahmin) |
|---|---|---|
| 29 Ara | İ DL-1, DL-2 biter; DL-3 başlar | 12,0 |
| 30 Ara | DL-3, DL-19, DL-5, DL-6 biter; DL-7 başlar | 12,0 |
| 31 Ara | DL-7, P-7 (ağ geçidi), DL-8, DL-9 (postalar) biter | 8,5 |
| 2 Oca | DL-10, DL-11 (İznim), DL-14 (tür ve onaylayan), DL-12 (onaylar) biter; DL-13 başlar | 12,0 |
| 3 Oca | DL-13 (İK listesi), DL-15 (haklar), P-5 biter | 6,9 |
| 4–6 Oca | Boş: düzeltme ve deneme ortamının kurulması | — |

**Deneme verisiyle 10 Ocak'ta:** uydurma Ayşe izin ister, vazgeçer, yeniden gönderir; yöneticisi onaylar ya da reddeder; İK hak girer ve bütün talepleri görür. Yalnız deneme ortamında; canlıda modül kapalı kalır. **En geç başlangıç:** 2 Ocak'ta başlarsa istek ve onay ekranları 5, hepsi 6 Ocak'ta biter; pay kalmaz (tahmin).

**Gerçek kullanımın zinciri** (hepsi tahmin):

| Halka | En erken biter | Neyi bekler |
|---|---|---|
| P-7 · P-5 | 31 Ara · 3 Oca | P-5: MOD-0024'e yazma izni ve onay |
| MOD-0033-FU05 → dördüncü çift → İzin'in beşinci çifti | 4 → 5 → 5 Oca | Kimlik tarafı; beşinci çifte ek paket metni ve onay |
| Ö-7, hesap–kişi bağı | En geç 6 Oca akşamı gerekir | Kimlik tarafı; paketi ve gün sözü yok. 8 Ocak'a kalırsa kod 10 Ocak'ta biter |
| Ç DL-8 → DL-9 | 6 → 7 Oca | Ç DL-6'nın kabulü, Ö-7 |
| İ DL-4 → DL-16 | **8 Oca** | Ç DL-9, P-5, beşinci çift |
| Birleştirme → canlı → hesap bağı ve hak girişi | **9 → 11 → 12 Oca** | Hafta sonu canlıya çıkılmaz [varsayım]; hukuk yanıtları L-1…L-9 |

## 2. İki hat kalır, S28'den kazanılan saat İzin'e verilirse
S28 planda 18 saattir. Kontrol ve düzeltme 6–10 saat sürerse 8–12 saat kazanılır; bu sayı bizim tahminimizdir, kontrol henüz yapılmadı.

| Durum (tahmin) | 6 Ocak'a kadar biten İzin işi | İstek ve onay ekranı |
|---|---|---|
| İzin 28 Aralık'ta onaylı, S28 6 saat | DL-1, 2, 3, 19, 5, 6, 7, P-7: arka taraf, ekran yok | 8 Oca |
| İzin 29 Aralık'ta onaylı | DL-1, 2, 3, 19, P-7 | 9 Oca |
| Aynı, hız oranı 0,8 çıkarsa | Hepsi | 6 Oca |

**Sonuç:** kazanılan saat çoğunlukla 28 Aralık'tadır; İzin o sabah onaylı değilse kullanılamaz. Plan hızında gösterilecek ekran çıkmaz. İşler plandan %20 hızlıysa üçüncü hatta gerek kalmaz.

## 3. Aynı dosyaya yazan işler
Takvimin §3.4 tablosu ve İzin paketinin dosya listesi karşılaştırıldı; kod yazılmadığı için ek dosya çıkabilir. Ö-1'in motor dosyalarında ve Zaman'ın kendi dosyalarında İzin'le ortak dosya bulunmadı.

| Dosya | Kim yazar | Nasıl çözülür |
|---|---|---|
| **Rol ekranı sözlüğü** (`_IndexL10n.cshtml`, 7 dil). §3.4'te İzin yoktu | Ö-6, T OC-01; İ DL-1, 2, 3, 7, 16 | **Yan yana yazılmaz.** Ö-6 → DL-1…3 → OC-01 → DL-7. DL-3 sarkarsa OC-01 önce girer; izin sayısını sonra giren düzeltir |
| Bağımlılık kaydı (iki `DependencyInjection.cs`) ve veritabanı kaydı (`PlatformCollections.cs`, `PlatformSchemaManifest.cs`, `SchemaProfile.cs`) | S28-P1, Ö-4a, 4b, 4c; İzin'in sunucu dilimleri | Yalnız ek satır; İzin kendi öbeğine yazar, Ö-4 önce girer, sonra biten birleştirir |
| Platform'dan dışarı ilk servis belirteci | Ö-4c, İ DL-4 | Ö-4c önce; İzin onun istemcisini kullanır |
| Ortak dil ve yardım (`SharedResource`, `PageHelpResource`, `PageHelpCatalog.cs`) | Çalışan, Zaman K5, İzin | Yalnız ek satır; K5'in yardım sayacına İzin satır eklemez |
| Görev Merkezi'nin beş dosyası | P-5, Ö-8 | Tek hatta, arka arkaya |

**Kural:** İzin ayrı dalda kalır ve 7 Ocak birleştirmesine **girmez**; deneme ortamı o daldan kurulur. Böylece İzin'deki bir hata öteki üç modülün canlıya çıkışını durdurmaz.

## 4. Ek onaylar
| Söz ya da onay | 29 Aralık başlangıcı için en geç | Payı olmayan son gün |
|---|---|---|
| O-12 (karttan ret kapansın) ve "Devret" kararı | 26 Aralık | 30 Aralık |
| İzin sürüm 16'nın yazımı ve kısa incelemesi | 28 Aralık öğlen | 1 Ocak |
| Sürüm 16 «onayla»: sahip **ve** ikinci kişi; Platform'a yazma izni (P-1) aynı sözün içinde | 28 Aralık akşamı | 2 Ocak sabahı |
| Üç işçiye izin. Sınır S-99'dan gelir, S-117 yineler; ayrıca defterdeki 1, 11 ve 14. kararlar değişir | 28 Aralık akşamı, ölçümden sonra | 2 Ocak sabahı |
| İ DL-1 ve DL-2 iş metinleri (eski taslaklar kullanılamaz); P-7 görevi 31 Aralık'ta | 28 Aralık | 1 Ocak |
| Yalnız gerçek kullanım: P-5 onayı, beşinci çiftin ek metni, Ö-7 paketi | 2, 4 ve 4 Ocak | — |

## 5. Çalışan zincirine etkisi ve öneri
- **Kâğıt üzerinde etki yok:** üçüncü hat açıkken de B2 6 Ocak'ta biter (tahmin). Gerçek risk ortak kaynaktır: bellek, inceleme sırası ve aynı iki kişinin onayı. FU06 ile İzin sürüm 16 aynı iki güne düşer; **FU06 önce gelir.**
- **İki ana hat %10 yavaşlarsa** B2 7 Ocak'a, %20 yavaşlarsa 8 Ocak'a kayar (tahmin). O zaman Ö-4c, ilk aktif çalışan, birleştirme ve canlıya çıkış da kayar.
- **Şifreli alanların saati bilinmiyor (x).** Çalışan 27 Aralık'ta başlar ve x yalnız DL-1…DL-3'teyse yaklaşık 10 saate kadar emilir; 28 Aralık'ta başlarsa emilecek yer kalmaz (tahmin). DL-4…DL-6'ya düşen saat doğrudan zinciri uzatır.
- **Çalışan onayı 27 Aralık'ta gelmezse** onun hattı boş kalır. İzin onaylıysa üçüncü hat açmadan o hatta İzin'in arka tarafı (6 Ocak'a kadar yaklaşık DL-1…DL-5) yürür; **önce bu yol kullanılır.** Çalışan onaylanınca hat ona döner.

**Bu ölçümler olmadan üçüncü hat açılmaz:**
1. **İki ağır iş birlikte.** Tek Platform koşusu 6,7 GB (ölçüldü); ikisi yaklaşık 13,4, üçü 20,1 GB eder, ayrılan bellek 15 GB (tahmin). Üç hat olsa da aynı anda **en çok iki** Platform koşusu olur; üçüncüsü sırada bekler. Geçer: bellek 14 GB'ı aşmaz, süre 105,8 saniyenin iki katını geçmez, bilinen 18 kırmızıdan başka kırmızı çıkmaz [eşikler öneridir].
2. **28 Aralık akşamı hız oranı.** İki ana hat plan hızında (oran en çok 1,0) ve FU06 metni zamanında ise açılır. Oran 0,8 ise İzin iki hatta sığar, üçüncü hat gereksizdir.

**Kapatma kuralı:** Çalışan zinciri bir gün geri kalırsa ya da inceleme sırası bir günü aşarsa üçüncü hat o akşam durur; sunumda prototipe dönülür. **İzin'in gerçek kullanımı için gün sözü verilmez:** Ö-7'nin günü belli değildir.

Dayanak: takvim sürüm 6 (§3.4–3.6, §4) · `MOD-0280-FU02-leave-absence-management.md` sürüm 15 (Slice Notes, dosya listesi, P-1…P-7) · iş defteri "Sahip kararları" 10–16 · `control-tower-operating-card.md` satır 450, 611 · `o8-p5-work-center-cards.md`. S28'in durumu ve Windows ölçümleri o bilgisayarın raporudur; S28 dalı bu bilgisayarda görülmedi.
