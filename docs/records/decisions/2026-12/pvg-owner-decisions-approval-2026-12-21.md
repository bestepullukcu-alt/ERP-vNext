---
date: 2026-12-21
timezone: Asia/Baku
modules: [MOD-0230, MOD-0231, MOD-0232]
status: accepted-proposals
source_commit: 0c0e06095aee6e5f64bccfefda1b55fa502d4946
implementation_authorized: false
operational_runtime_authorized: false
push_pr_merge_authorized: false
---

# Ali'nin üç PVG karar taslağını kabulü

Kaynak: kullanıcının bu CT sohbetine ilettiği Ali yanıtı, 2026-12-21. Tam kabul sözü: **«Evet, hepsini kabul»**. Açıklaması: M1-05 D1–D4, M1-04 M104-*, M1-03 yedi satır, hepsi önerildiği gibi. Bundan sonraki karar kaydı, paket revizyonu, istem hazırlığı, inceleme ve kapı işleri CT'ye devredildi. Başka domain kodu, push/PR/merge ve CT'nin gerçekten çözemediği engeller tekrar sorulur. QPPV, QA ve diğer kişi adları TBD kalır; yalnız gerçek engel olurlarsa sorulur.

## Kabul edilen tam kaynaklar

`docs/roadmap/plans/pvg-owner-decisions-2026-12-21/` altındaki aşağıdaki dosyalar, GitHub'a gönderilmiş source_commit nesnesindedir:

| Belge | Kabul kapsamı | Ham Git SHA-256 |
|---|---|---|
| M1-05-MEDDRA-DECISIONS.md | D1, D2, D3, D4 | 9caa34576d8d6e4caf421e56aa83163aecc1062e748bea253b8f4cdd5a11dcb1 |
| M1-04-CASE-PROCESSING.md | M104-OWN, M104-GAP, M104-GATE | 90e1530ce4d23444c401283c76f79d02ccdac440892eba4388c68d112a9d9074 |
| M1-03-OPERATIONAL-APPROVALS.md | M103-RBAC, M103-FIELD, M103-AUDIT, M103-WORKFLOW, M103-EVIDENCE, M103-TRACE, M103-RETENTION | 7d7ffc99ed765b897d2ee06120514a707d2bd91be4fd9f787ab16c1fd174705f |

Kabul söz konusu metinlerdeki öneriler ve sınırlar içindir. Kaynak belgeler sessizce approved yapılmaz. Eski OD-5 ve 20 Ekim AT paket rolü kararı korunur. AT bir rol etiketidir; kişiye/GitHub hesabına yeni eşleme yapılmadı. AT'nin MOD-0231 teknik/teslim hesap verebilirliği önerisi kabul edildi; QPPV klinik yetkisi ve uygulayıcı/QA görevleri ayrı kalır.

## Uygulama sınırı

- MOD-0231 ve MOD-0232 paket owner:TBD → AT uyumu ve kabul edilmiş planlama politikasının paketlere işlenmesi hazırlanabilir. Kanonik modül kimliği, operasyonel kapalı sınır ve ayrı paket/istem/inceleme kapıları korunur.
- M104-GAP cevabı ilk hazırlık kapsamını seçer; mevcut metadata eşlemesi önce yapılır, gereksiz yeni tip yazılmaz. M104-GATE normal kapılardan sonra yalnız non-operational class-library sözleşme/test sınırını korur. Bu kabul bugün ürün kodu veya test yazma/koşma talimatı değildir.
- MedDRA lisansı, gerçek abonelik, ithal edilmiş sözlük, klinik uygunluk veya QA/QPPV aktivasyonu onaylanmış sayılmaz. MSSO/Hukuk yazılı teyidi ve ilerideki gerçek kabul kanıtları ayrıca gerekir; sözlük verisi alınmaz.
- Yedi operasyonel satırın önerilen imza/rol/bağımlılık yaklaşımı kabul edilmiştir. Kaynak enabler sahiplerinin imzası, çalışan PVG adapter'i ve E5 ölçümü üretilmiş sayılmaz; DenyAll ve operational_runtime_gate:closed korunur.
- K-14 sayısal audit saklama yılını seçen QPPV rolü korunur; yıl TBD'dir. QA/ruhsat/Hukuk ortak incelemesi ve audit-owner uyumu ayrıdır; case/legal-hold sahibi de ayrı TBD'dir.
- MOD-0230 DL-5, kullanıcının son yönlendirmesine göre FU03 DL-3…DL-6 kapanışı sonrasında başlatılır. Bu karar onu başlatmaz; merkezi alanların kodu veya dış domain dosyası değiştirilmez.
- M1-05/M1-04/M1-03 kabulü bir GitHub hesap doğrulaması, sürüm özeti bağlı yeni HIGH paket onay satırı, resmî inceleyen araç seçimi, READY kaydı veya kod GO olarak uydurulmaz. Gerçek normal kapılarla ayrıca ölçülür.

Bu kayıt önerileri yeniden onaya sunmaz. Kişi adları/delegeler TBD olarak kalır; karar hazırlığı bu nedenle durdurulmaz. Önceki exact 0c0e06095 push izni tüketilmiştir; yeni SHA push'u veya herhangi bir yeni PR/merge bu kayıtla yetkilendirilmez. CT kendi dalındaki yerel belge commit yetkisini korur.
