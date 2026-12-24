# Zaman Çizelgesi 10 Ocak kapsam taslağı sürüm 2: bağımsız inceleme

**Tarih:** 2026-12-25 · **Sonuç: KOŞULLU.** İlk incelemenin altı bulgusu (B1–B6) kapandı ve on dilimin tasarımında onayı durduracak
yeni hata bulunmadı. Açık kalan yer kurulum: §6 listesi bu hâliyle 10 Ocak için yetmez (Y1, Y2).

| İncelenen | sha256 |
|---|---|
| `execution/domains/human-capital-management/work-packs/hcm-time-entry/JANUARY-2027-SCOPE-DRAFT.md` | `0bbeac87b5e0a0cf19583380c3e6b4bc743ea875372f27802da1a25415b58a25` |
| `docs/roadmap/plans/timesheet-prototype-v1/cizelge.govde.html` | `436d634941c369617d22f812f7dd8c67904130096dba4e3941128343a7457888` |
| Paket MOD-0280-FU01 | `6e95726df08bd98d274a2cf3a69b058018d349ae1f64660c0939afc9d3631472` |

**Nasıl incelendi:** yalnız okundu. Servis, test, tarayıcı ve prototip çalıştırılmadı; canlı ayarlara bakılmadı.

## 1. İlk incelemenin bulguları

| Bulgu | Durum | Not |
|---|---|---|
| B1 kayıt sürerken yazılan siliniyor | Kapandı | K0 ilk iş ve inmez. Kayıt yanıtında yeni sürüm numarası gerçekten var, tasarım uygulanabilir |
| B2 geçersiz süre | Kapandı | K2 kaydı, göndermeyi, "Katıldım"ı ve yeniden çizimi kapsıyor |
| B3 önerilen kategorinin adı | Kapandı | Ad metni ve çeviri anahtarı birlikte geliyor |
| B4 "8.30" | Kapandı | K9 yazımı reddediyor. Önerdiğim uyarıdan daha güvenli; `1,25` testi bozulmuyor |
| B5 arife adı | Kapandı | Taslak ve prototip yalnız "Yarım gün" yazıyor |
| B6 izin ve dosyalar | Kapandı | §5, §7 ve §8 tamamlandı |
| Sabotaj, hukuk, B8, B11 | Kapandı | §4, §6, §9 |

Saat toplamları doğru: kod 26,5–28,5, kurulumla 32,5–34,5; K0–K3 14,5–16.

## 2. Yeni bulgular

**Y1 (önemli). Kurulum §6 md. 4 paketle çelişiyor ve eksik.**

- Paket §21.3 "canlıya çıkarken üç işin de açık olması gerekir" diyor. Taslak yalnız onay sonucu işini açıyor, gece yarısı ve
  hatırlatma işlerini kapalı bırakıyor. Sayaç ve hatırlatma kapalıyken taslağın seçimi mantıklı, ama §8 çelişki listesinde yok.
- İşin adını açmak yetmez. `BackgroundJobs:Enabled` ve `RegisterStandardJobs` da açık olmalı; temel ayarda `Enabled` kapalı
  (`services/Diten.Platform/src/Diten.Platform.API/appsettings.json:54`). Bu ayar öteki modüllerin işlerini de ilgilendirir; hangilerinin
  açılacağı önceden yazılmalı.
- İş kapalı kalırsa karar kaybolmaz: hafta ya da onay listesi açılınca işlenir. Göreve işlenen süre ve onay e-postası o zamana kalır.

**Y2 (önemli). Rol dağılımı yazılmamış.** §6 md. 3 "elle verilir" diyor. Rol araştırmasına göre modül kiracıya açılınca `Admin` modülün
bütün izinlerini, `Viewer` ise `read` izinlerini kendiliğinden alır (`docs/records/analysis/roles/2026-10-09-canli-rol-onerisi.md:35`).
Yani hafta açma ve ayar yetkisi, istenmeden her `Admin`'e gider. Hangi role ne verileceği tablo olarak yazılmalı (öneri §3).

**Y3 (küçük). Hafta değiştirirken yazılan süre.** Kaydedilecek bir şey yokken "Sonraki" haftaya basılıp yanıt gelmeden eski haftaya süre
yazılırsa, yeni hafta gelince silinir (`J/index.js:226-269`, `:274-279`). K0 yalnız kayıt sürerken koruyor. K0'a "hafta yüklenirken
giriş kilitli" kuralı ve bir test eklenmeli; K0'ın saatine sığar.

**Y4 (küçük). Taslak metni.**

- Başlık tablosu "kalıcı kopya sürüm 1'indir, yenilenmeli" diyor; artık doğru değil. İki kopya aynı ve sürüm 2.
- §9 tablosunda boş satır var; son dört satır tablo olarak görünmez.
- K9 metni "{saat} ya da {ondalık} yazın" diyor; `8.80` gibi yazımın saat karşılığı yok. Prototip orada genel bir örnek gösteriyor;
  bu ikinci metin §5'e eklenmeli.

## 3. Ekim bulguları: sabah bildirimi ve ilk kurulum

**Kaynak bulunamadı.** Bu iki bulguyu taşıyan bir Ekim kaydı depoda yok; `docs/`, `execution/` ve git geçmişinde arandı. Var olan tek
kayıt 2026-11-11 tarihli. Oradaki F-1 başka bir konudur (DL-6 test kanıtı), F-8 yoktur. O UYGUN yalnız DL-6 ekip toplamlarını
kapsar ve "T1–T3 yeniden incelenmedi" der; bu yüzden iki bulgunun kapandığını **göstermez**. Aşağıdaki sonuç yalnız konu başlığına göredir.

| Bulgu | Bugünkü pakette | 10 Ocak'a etkisi |
|---|---|---|
| F-1 sabah bildirimi | **Tam kapanmamış.** §16 D3 (satır 903) "kapanan her gün için tam bir sabah bildirimi" diyor. §21.3 N6 ise "en çok bir; arada kesilirse e-posta kaybolur" diyor. Kodda iş 15 dakikada bir çalışıyor; e-posta sabah değil, gece yarısından hemen sonra gider. Ekrandaki uyarı yazılmış (`frontend/Diten.Web/wwwroot/assets/js/shared/timer-chip.js:178`) | Yok, sayaç kapalı. Sayaç açılmadan önce paket cümlesi düzeltilmeli |
| F-8 ilk kurulum sırası ve rol matrisi | **Kapanmamış.** §19.3 satır 9 kurulacakları sayıyor ama sıra vermiyor. §14 izinleri sayıyor, hangi role verileceğini yazmıyor. Yalnız ekip toplamı rolü (TT-6) tanımlı | Var: Y1 ve Y2 |

**Kurulum listesi yeterli mi? Hayır.** Önerilen sıra; kalın olanlar taslakta yok:

1. **Önce Platform, sonra Web yayımlanır** (ürün iş listesinde BL-484 kaydı bu sırayı istiyor). **Modül kiracıya açılır.**
2. **Kiracının saat dilimi ve günlük hedefi denetlenir.** Öntanımlı değerler UTC ve 8 saat; UTC kalırsa "bugün" ve hafta sınırı kayar.
3. **2026 ve 2027 çalışma takvimi yüklü ve etkin mi bakılır** (1 Ocak 2026-W53'tedir). Takvim yoksa tatiller iş günü sayılır ve K2 boş
   yere uyarır.
4. **Her çalışanın ana pozisyonu ve bağlı olduğu yönetici denetlenir.** Onaylayan buradan bulunur; eksikse hafta havuza gider ya da gönderilemez.
5. Yedek onaylayan havuzu seçilir (taslak md. 2).
6. Kategoriler kurulur (md. 1).
7. Roller verilir (aşağıda), **`Admin` ve `Viewer`'a kendiliğinden gelenler denetlenir.**
8. Arka plan ayarları (Y1); hatırlatma ve sayaç kapalı kalır (md. 5).
9. **Onay e-postalarının gerçekten gittiği denenir.** Sonra uçtan uca deneme (md. 6).

| Rol (öneri) | İzin |
|---|---|
| Çalışan | `time-entry.timesheets.read`, `.update` |
| Yönetici | Çalışanınkiler + `time-entry.approvals.read` + `platform.workflow.tasks.approve`, `.reject` |
| İK / zaman yetkilisi (en az iki kişi) | Yöneticininkiler + `time-entry.categories.manage`, `.settings.manage`, `.weeks.reopen` |

Havuzdaki kişiler onay verdiği için yönetici izinlerini de taşımalıdır. Kiracı yöneticisi iki onay iznini bugünkü koda göre
verebilir (`SeedOwnedTenantScopeKeys.cs:64-65`); 9 Ekim tarihli rol belgesi bu noktada eski. Canlıda denenmeli.

6 saatlik kurulum tahmini, organizasyon ve takvim verisi hazırsa makuldür. Hazır değilse yetmez; ne kadar eksik olduğu bilinmiyor.

## 4. Prototip

İlk incelemedeki dört fark giderildi. K0 (yavaş kayıt), K2, K9, "Yarım gün", onay kutusu cümlesi ve listede "toplam / hedef" etiketi
taslakla aynı. Alan listesi de uyumlu. Kalan farklar küçük:

1. Gönderme kutusundaki "Gideceği kişi" satırı "Hemen sonra" etiketli; taslağın "hemen sonra" listesinde yok.
2. Prototip yavaş kaydı yalnız "Taslağı kaydet" ve "Onaya gönder"de gösteriyor. "Katıldım", "Katılmadım" ve plandan doldurma
   sırasındaki kilit denenemiyor; bunları K0 testleri ölçmeli.

## 5. Onaydan önce yapılacaklar

Y1 ve Y2 için §6'ya kurulum sırası ve rol tablosu, §8'e üç iş çelişkisi yazılsın. Y3 K0'a eklensin. Y4 metin düzeltmesidir. Pakete
giren revizyon F-1 cümlesini de düzeltsin. Bu değişiklikler kod saatini belirgin artırmaz.
