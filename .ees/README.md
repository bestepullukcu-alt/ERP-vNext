# .ees — EES kaynak klasörü (yeniden kuruluyor)

**Durum:** yeniden kurulum sürüyor (Kasım 2026) ve yalnız bu dalda. Ana daldaki `.ees` bugüne kadarki pilot sürümüdür.

Bu klasörde yalnız insanın yazdığı metinler durur. Kökte yalnız bu tabela ve dağıtım listesi bulunur; her şey bir klasörün içindedir: `cards/` (kartlar), `skills/` (komut metinleri), `templates/` (şablonlar), `standards/` (çizelge ve standartlar). Araçların okuduğu kopyaları kopyalama aracı üretir (`python3 scripts/ees/sync_adapters.py`; denetim için `--check`); kopyalar elle
düzenlenmez. Dosya, klasör ve kimlik adları İngilizce, metinler Türkçedir.

| Yol | Ne | Durum |
|---|---|---|
| `cards/core.md` | Herkesin okuduğu ortak kart | taşındı; içeriği henüz gözden geçirilmedi |
| `cards/ct.md` | Kule kartı | taslak |
| `skills/ct/SKILL.md` | Kule komutu: kule sohbeti açılınca yapılanlar | taslak |
| `skills/module-research/SKILL.md` | Modül araştırma talimatı | taşındı; henüz gözden geçirilmedi |
| `templates/ct-summary.md` | Kulenin sahibe raporu | taslak |
| `templates/owner-question.md` | Sahibe soru biçimi | taşındı; henüz gözden geçirilmedi |
| `standards/model-tiers.md` | Model seviyeleri çizelgesi | taşındı; henüz gözden geçirilmedi |
| `adapters.json` | Dağıtım listesi (kopyalama aracı okur) | eski düzenin 7 kaydı ve kulenin 2 kaydı (kule komutu, modül araştırması) |

Taşınan dosyaların içinde eski yollara ve eski kural numaralarına göndermeler durur; her dosya kendi başlığında gözden
geçirilirken düzeltilir.

Her başlık bitince bu dosyaya o başlığın bir sayfalık bölümü eklenir: hangi dosyalar o başlığa ait, her biri ne işe yarar ve
kim okur, bir şeyi düzeltirken hangi dosya değişir, hangi komut çalışır ve nasıl denenir, hangi kararlara dayanır.
