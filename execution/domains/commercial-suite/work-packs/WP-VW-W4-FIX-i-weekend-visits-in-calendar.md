# WORK PACKAGE — WP-VW-W4-FIX-i · Hafta sonu ziyareti takvimde görünsün — 2026-12-26

> **Durum: KARARLAR ONAY BEKLİYOR.** Paketin yazılmasını kullanıcı (Beste) 2026-12-26'da istedi. Kod isteminin kullanıcı tarafından başlatılması K-i1…K-i4'ün kabulüdür.
> - **Ebeveyn:** MOD-0155-FU02; iş paketi hattı WP-VW-W2 (ziyaret takvimi). Yeni MOD / FU kimliği açılmaz.
> - **Kaynak:** WP-VW-W4-FIX-f ekran denemesi (CT, 2026-12-26, cumartesi): eklenen plan dışı ziyaret kaydedildi, takvimde görünmedi.
> - **Sıra:** hemen başlayabilir. WP-VW-W4-FIX-g'den önce birleşir (ortak dosya `visit-workspace.js`).

## Bugün (ölçüm: `origin/main` @ `5f2784028`)

| Konu | Kök |
|---|---|
| Hafta sonu her zaman kapalı | `frontend/Diten.Web/wwwroot/assets/js/CRM/VisitWorkspace/visit-workspace.js:339` (`weekends: false`) |
| "Bugün" cumartesi günü pazartesiye gider | `visit-workspace.js:383-391` (`fc.today()`) |
| Veri zaten geliyor | `visit-workspace.js:140` (`visitsOf`, haftanın yedi günü) |
| Kapalı hafta sonunu sabitleyen testler | `VisitWorkspaceWebTests.cs:535`, `VisitWorkspaceDesignFitWebTests.cs:161` |

## 0. Kararlar (CT önerisi)

- **K-i1:** Cumartesi ve pazar sütunları yalnız gerektiğinde açılır: gösterilen aralıkta (hafta; ay görünümünde ayın ızgarası) o günlerde ziyaret varsa ya da bugün o aralıkta bir cumartesi / pazar ise. Diğer haftalarda takvim bugünkü gibi pazartesi–cumadır.
- **K-i2:** Koşul, kullanıcının süzgeçlerinden önceki ziyaretlerle hesaplanır; süzgeç değişince sütunlar açılıp kapanmaz.
- **K-i3:** "Bugün" düğmesi hafta sonunda da bugünü gösterir (gün görünümü dahil).
- **K-i4:** Hafta sonu yalnız görünür olur, planlamaya açılmaz: hedef ya da taslak kartı cumartesi / pazara bırakılırsa geri döner, istek gitmez.

**Kapsam dışı:** planlama motoru, çalışma takvimi, sunucu, hafta sonu cuma–cumartesi olan ülkeler, mobil.

## NE

1. `workspace-core.js`: saf işlev — ziyaretler, aralık ve bugün → hafta sonu gösterilsin mi.
2. `visit-workspace.js`: `weekends` seçeneği bu işlevle her çizimde ve "Bugün"den önce ayarlanır; değer değişmediyse yeniden ayarlanmaz (çizim döngüsü olmasın). `planDrop` ve `planMove` hafta sonunu reddeder.
3. Liste görünümü ölçülür: hafta sonu ziyareti orada da görünmüyorsa aynı kural uygulanır; görünüyorsa dokunulmaz.
4. Yeni metin beklenmiyor. Gerekirse 7 dilde eklenir.

## KORU / YAPMA

- Hafta sonu ziyareti olmayan haftanın görünümü birebir aynı kalır.
- Saatler, sürükle-bırak kuralları, süzgeçler ve `diten-calendar.js` (ortak bileşen) değişmez.
- `ocelot.json`, `_Layout.cshtml`, `.antigravity/**` ve servisler değişmez.

## Acceptance

| # | Ölçüt | Sabotaj |
|---|---|---|
| AC-1 | Cumartesi ziyareti olan haftada sütunlar açık ve kart çizilir. | Koşul hep `false` olursa kırmızı. |
| AC-2 | Hafta sonu ziyareti yok ve bugün hafta içi → kapalı. | Koşul hep `true` olursa kırmızı. |
| AC-3 | Bugün cumartesi, ziyaret yok → bu hafta açık, gelecek hafta kapalı. | Bugün koşulu silinirse kırmızı. |
| AC-4 | Süzgeç hafta sonu ziyaretini gizlese de sütun açık kalır. | Süzülmüş liste kullanılırsa kırmızı. |
| AC-5 | "Bugün" cumartesi günü cumartesiyi içeren aralığı gösterir (hafta, gün). | Seçenek "Bugün"den sonra ayarlanırsa kırmızı. |
| AC-6 | Hafta sonuna bırakma: istek yok, kart geri döner. | Ret silinirse kırmızı. |
| AC-7 | Ay görünümünde aynı kural ay ızgarası için çalışır. | Yalnız haftaya bakılırsa kırmızı. |

Testlerde saat sabitlenir: sonuç, testin koştuğu güne bağlı olmaz. İki mevcut test hafta içi sabit tarihle yeşil kalır.

**E4 (CT, kullanıcıyla):** yerel veride 26 Aralık 2026 cumartesi ziyareti görünür ve kartından açılır; hafta sonu ziyareti olmayan hafta eskisi gibi; Arapça ve 390 px.

## İstem

```text
Görev: WP-VW-W4-FIX-i — hafta sonu ziyareti takvimde görünsün.
Paket: execution/domains/commercial-suite/work-packs/WP-VW-W4-FIX-i-weekend-visits-in-calendar.md (yerel dal wp/vw-w4-fix-f; okumak için: git show wp/vw-w4-fix-f:<yol>). Baştan sona oku; K-i1…K-i4, NE, KORU / YAPMA ve Acceptance bağlayıcıdır. Satır numaraları kayabilir, içerikle doğrula.
Çalışma yeri: git worktree add C:\tmp\vw-w4-fix-i-code -b wp/vw-w4-fix-i origin/main. Commit bu dala, yalnız açık dosya yoluyla stage. Push ve PR YOK. Ana klasöre, git ayarlarına ve başka worktree'lere dokunma.
Sıra: taban ölç (Web testleri) → testler → kod → her sabotajı uygula, kırmızıyı gör, geri al → son ölçüm.
Ortak takvim bileşeninde ya da bir serviste değişiklik gerekirse DUR ve yaz.
Rapor: commit SHA, değişen dosyalar, testler (geçen / kalan / atlanan, tabana göre fark), sabotaj tablosu, ölçülemeyenler.
```
