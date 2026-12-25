# R1 keşif ve temiz kaynak hazırlığı

25 Kasım 2026, Asia/Baku. İlk CT kayıt commit'i `e1e499465eb443d75a769ce4d31671ed5ff18c52`. Temiz eski yazar worktree'sinde eski P dalı korunarak `feature/pvg/mod-0230-s86-producer-r1` açıldı; CT metadata merge'i `db29e895c4e663d7871e2eaabab89a02c1e2f8a9`. Yeni üretici kodu yazılmadı. Eski P blobu değişmedi. Yeni keşif kaydı alındıktan sonra yazarın kesin Expected HEAD'i yeniden ölçülecek.

## Gerçek keşif

Mevcut, değiştirilmemiş kanonik Git-LF araç kopyası gerçek CT köküyle yalnız bir kez çalıştı. Araç çıkış 3: inceleme gerekli; 37 BULGU (Blueprint1, registry1, paket1, Gateway2, görev32), 544 ref. Raporun ilk 74 satırındaki bütün bulgular ve EKSİK sınırları okundu; yüzlerce ref'in iş içeriği incelenmiş sayılmaz. Rapor footer `03c99a1433cb6f0f5855990647f48565b149f2002b142a364183707950e1f090`; kalıcı LF dosyanın ham SHA'sı `fee6b92401794b9e1a9e341e90e63d4f0b25844220b71d7aeaf99c7cdf62c18f`. Özgün ham stdout `65825811dd596ccccd1498df955a18741cc6ccf353b287f0d31079c56c283d01`; stderr boş. Üretici araç SHA'sı `72d27f77dcf4aa6c40cf6bd6c44808fe79b15c9911f4cae835da637e0763368f`; mevcut HEAD Git blobuyla eşitliği çağrıdan önce ölçüldü. Araç ve helper repo içinde değiştirilmedi.

Dış yakalama sarmalayıcısı dosyaları ve gerçek exit'i kaydettikten sonra stdout'u cp1254 konsola basarken UnicodeEncodeError verdi. Bu araç hatası veya kayıp rapor değildir; özgün rapor dosyadan UTF-8 olarak okundu. Keşif yeniden koşturulmadı. Uzak/başka makine, kayıtsız sohbet ve commit edilmemiş başka işler için tamlık iddiası yok. origin/main yerel pini `85e3b1eeca0e04c8089604cb04f85c1227b2c7a8`.

Blueprint ve registry aynı mevcut MOD-0230'u doğruladı; yeni MOD/FU yok. Farklı ref'lerdeki eski künye/TBD durumları yeni sahip onayı değildir. R1 yalnız doğrudan onaylı v3'ün dar düzeltmesidir; ürün paketinin bütününü üstlenmez. Başka domain hr-case-management ad benzerliğine dokunulmaz. PVG 5011 mevcut route ailesi okunur; route yazılmaz. Önceki bütün görevler tarihsel durum ve sahipliğiyle korunur. Özgün üretici REWORK; yalnız yeni R1 READY ve yeni normal kapıdan sonra dağıtılabilir. Her BULGU'nun tekil gerekçesi yeni prompt'ta bulunacak.

## Bağımsız ön inceleme

`/root/pvg_r22_views_e2` kapsam/DoR/yazar yanıtını salt okunur inceleyip hazırlığı UYGUN buldu; formal HIGH prompt incelemesi değildir. İstenen model/çaba GPT-6.2-astra/high, fiilî unknown. İncelemenin ek açıklamaları aynı eski helper beklentileridir: 1d'de beklenmeyen JSON üyesi, 2b/6b'de beş kodun yanında fazladan ad/tip, hızlı ret logunda `Now listening on` veya bind arızası kabul edilmez. Yeni sekizinci kapsam eklenmedi. Runner kaydında PID alanı yok; gerçek collector/child ebeveyn ilişkisi canlı CIM/tutamaçtan alınır, completed record'da uydurma alan aranmaz.

Yeni yazar prompt'u tam bu kaynakları, yedi bulgunun ölçülebilir kapanışını ve kaynak P ham hashini taşıyacak. Parse-only yazar sınırı sürer. Yeni kaynak paketi/HIGH inceleme ve normal dispatch kararı halen açık. Faz 0, Collect, Evaluate, ürün test/build/HTTP/port yürütülmedi.
