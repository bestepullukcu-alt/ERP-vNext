---
name: ees-module-research
description: "EES modül araştırması (salt-okunur): adı verilen yeni modül ya da kapsam için Blueprint, kimlik keşfi, paket ve geçmiş kararlar; dört parçalı yanıt. Yeni düzenin kulesi kullanır."
disable-model-invocation: true
---

> **Üretilmiş kopya — elle düzenlemeyin.** Kaynak: `.ees/skills/module-research/SKILL.md` · kaynak özeti: `sha256:45dca9659b9e` · yeniden üret: `python3 scripts/ees/sync_adapters.py`

# Modül araştırması — salt-okunur keşif (asıl tanım)

Yeni modül ya da kapsamda kulenin, var olan ya da yarım modülde takımın salt-okunur yardımcısı bu dosyayı yolundan okur;
kişi `/ees-module-research` ile çağırır. Salt-okunur: hiçbir dosya yazmaz (geçici dosya dahil), dal değiştirmez, kod ya da
paket izni vermez; bu işte yazma aracı olan ajan başlatılmaz. Eski `control-tower` becerisinin araştırma bölümünden
sadeleştirildi; eski beceri eski hatlar için yerinde durur.

## Yeni modül ya da kapsam
1. **Kimlik ve mükerrer:** `python3 .antigravity/scripts/verify_module_id.py . --discover "<ad>"`; ad bir alan adıysa keşfi o
   alanın modülleriyle tek tek koş. `--check-report` yalnız bütünlüğü kanıtlar, güncelliği değil.
2. **Blueprint:** modülün satırı, alanı, süiti; yoksa "Blueprint'te yok" yaz.
3. **Paket ve alan ayarı:** `execution/domains/<alan>/module-packs/` ve `domain-config.md`; var olan paketin onay durumu.
4. **Geçmiş kararlar:** `git log --all --grep "<ad>"` ve `docs/records/decisions/`; her kararı `yol@commit` ile yaz ve "hâlâ
   geçerli mi?" diye sor.
5. **Yoksa ayrım:** ana modül, ek (FU), yeni modül ya da aday — gerekçesiyle.
6. **Plan dışı öneri:** önerilen modül onaylı hiçbir planda yoksa yanıtın 3. parçasında "Blueprint'te / SAP'de / Oracle'da
   nasıl" satırı zorunludur.

### Yanıt (dört parça)
1. Okunan kaynaklar (çıkarım ayrı).
2. Koşmayan ya da eksik keşif ve nedeni ("kısmi inceleme").
3. Adaylar ve mükerrerler; gerekçeli **tek** ilk kapsam önerisi, "öneri — onay değil" diye işaretli.
4. Açık onay ve sahiplik kararları (TBD dahil).

## Var olan ya da yarım modül
Takım, hattın ilk işi olarak salt-okunur yardımcıya bu altı adımı yaptırır (kule kartı T23, takım kartı L34):
1. **Kimlik kaydı:** `python3 .antigravity/scripts/verify_module_id.py . --check-id <ID> --name "<ad>"` ve Blueprint satırı.
2. **DCP, alan ayarı ve paket:** modülün DCP'si, `domain-config.md` satırı, paketleri (ek paketler dahil) ve her birinin
   onay durumu (künyedeki `status`).
3. **Açık dal, çalışma klasörü ve PR:** `git branch -a` ve `git worktree list` içinde modülü anan dallar ve klasörler;
   açık birleştirme istekleri (bakılamadıysa "bakılamadı").
4. **Onaylanan ↔ iddia edilen ↔ kod:** paketin onaylı kapsamı, iddia edilen uygulama ve kod; kod iddianın kanıt
   sürümünde (dayandığı kayıt kimliği) ve güncel hâliyle ayrı okunur. Sütunlar takım komutundaki karşılaştırma
   tablosudur.
5. **Çalışma denemesi:** yapılmadıysa "yapılmadı" yazılır.
6. **Açık sahip kararları:** cevapsız soru ve onay bekleyen iş, `[AÇIK SORU]` ve TBD dahil.

Yanıt bir tablodur (adım · bulgu · kaynak `yol@commit`), karar değildir; okunamayan kaynak "kısmi inceleme" diye
işaretlenir.

İki yanıtta da kişi adı yazılmaz: araç çıktısındaki ad (ör. paket künyesindeki `owner`) rol ya da kodla geçer.
