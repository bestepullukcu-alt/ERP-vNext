# MG-MEET-S28 ve MG-MEET-S13 — Dağıtım öncesi kontrol (kart §1)

> Control Tower kaydıdır. Satırı `READY` yapar; kod, commit ya da işçi başlatma izni değildir. Başlatma sözü sahibindir.
> Ölçüm: 2026-11-01, ana dal 0504c96ea üstünde `chore/ct/mg-ct-01`.

| Madde | MG-MEET-S28 (erişim güvenliği), P1 | MG-MEET-S13 (sayfa yardımı ve tur), P1 |
|---|---|---|
| Kimlik ve sahip | MOD-0357 Management Review & Cadence, SoR kendisi | aynı |
| Paket yetkisi | `pack_approval.py check` çıkış 0, HIGH, ana dalda | aynı |
| Sözleşme | Yeni izin ve olay yok; alıntılar prompt'ta, kapıda birebir | Yeni uç yok; alıntılar prompt'ta, kapıda birebir |
| Bağımlılık | Yok (paket §24.7), SATISFIED | Yok (paket §24.7), SATISFIED |
| Kapsam | `mg-s28-inspection-01/PLAN.md`, izinli ve korunan yollar prompt'ta | `mg-s13-s14-inspection-01/PLAN.md`, izinli ve korunan yollar prompt'ta |
| Git yalıtımı | Kendi dalı ve klasörü, temiz başlangıç, Expected HEAD prompt'ta | aynı |
| Yürütme | Profile B, Agent Lane `MG-S28-DEV-01` (DEV), risk HIGH | Profile A, Agent Lane `MG-S13-DEV-01` (DEV), risk LOW |
| Hedef ajan | `backend-architect`, §17.4 alanları dolu | `orchestrator`, prompt'ta |
| Model · Effort (istenen) | claude-sonnet-5-5 · high (karmaşık uygulama) | claude-sonnet-5-5 · medium (açık ve rutin iş) |
| Kabul | Parça sonunda E5 (P4); bu adım E2 üretir | Parça sonunda E3; CT tarayıcıda ölçer |
| Görev kaynağı | `mg` kaydı ana dalda, `confirmed` | aynı |
| Paralel | S13 ile ortak dosya yok | S28 ile ortak dosya yok |

**Açık, bu adımı engellemeyen:** staging ve canlı mükerrer sayım sonucu S28 P3'ten önce gerekir. S28 P2, P3, P4 ve S13 P2'nin son hali bir önceki adımın commit'inden sonra çıkar. S14 ayrıca incelemeye gider ve S28 P2 ile ortak dosyası vardır; bu kayıtta `READY` yapılmaz.

**Ölçülmeyen:** bu makinede Toplantılar testleri hiç koşmadı; taban çizgisi her prompt'un ilk adımıdır.
