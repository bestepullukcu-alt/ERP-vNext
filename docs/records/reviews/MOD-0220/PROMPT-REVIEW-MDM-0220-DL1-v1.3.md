PROMPT İNCELEME KAYDI v1
wp: MDM-0220-DL1
prompt: MDM-0220-DL1-P v1.3
prompt-sha256: c1dc599c33c8cf7edc6064547789c6d2edaa798c1c82d8ccd2d8fc6b79974d10
kaynak-paketi-sha256: 1b1a068088a96249d18e87064d5563f832b6e8f0a5df9bb171baefd8bbb0cf02
yazar: CT · Ürün ana verisi
inceleyen: Claude Opus 5.5 (claude-opus-5-5) · S-54 bağımsız inceleme alt ajanı a1805a9dd59109445; talimatın yazarı değil
tarih: 2026-11-19
ölçüm tabanı: chore/ct/mdm-ct-02 @ 60e721e07 (Expected HEAD 30927094a); yerel origin/main 171bf8906 (fetch yapılmadı); salt okunur; derleme, test, servis, prompt_gate koşulmadı; kırmızı taban dosyaları (red-baseline, red-baseline-2) okundu

kontrol sözleşme: tamam — dokuz paket alıntısı (:933, :945, :950, :959, :964, :965, :970, :979, :992) Expected HEAD'de birebir; paket sha256 30927094a'da 1b1a0680…cf02, 393baf735'te 91248a47… (F-12). LegalEntityModels.cs:100-106 LegalEntityLookupDto, :238-245 ToLookupDto, ValidateLegalEntityReferenceHandler.cs:20, Program.cs:418, InMemoryLegalEntityRepository.cs:26, LegalEntity.cs:50 tutuyor; ana dal birleşmesi MdmService'te satır kaydırmadı (83b0e3d9c..30927094a ve c1e5ae8bc..30927094a farkı boş).
kontrol dosyalar: tamam — İzinli ve Korunan yollar pakete uyuyor; "Önce oku" 17 dosyanın hepsi 30927094a'da; kabul betiği sha256 122f56a42fc4…4d talimat :66 ile aynı; keşif raporu sha256 8c63ba65… tutuyor; CT-QUEUE.tsv:3 MDM-0220-DL1.
kontrol ct-onayı: tamam — approvals.tsv:80 hem 30927094a'da hem origin/main 171bf8906'da (1b1a0680…, approve, HIGH, bestepullukcu-alt, 2026-11-09, whole_pack=MDM-0220-DL1); paket §22.5 "satır main'de" şartı karşılanıyor. NEDEN (:53) hâlâ :61 diyor (diğer bulgu).
kontrol kabul: eksik — AC-T1…T5 ve S1a…S6 talimatta ve betikte birebir; süzgeç §22'ye daraltılmış (red-baseline-2: Application 18/18, Api 0, Product* yok). Ancak kabul betiği her koşuda sabotage_part satır 804'te NameError ile çöküyor; çıkış 1, summary.json yok; DOĞRULA 6 yeşil olamaz.
kontrol durma: tamam — talimat :94-109 durma kümesi yeterli; betik çökmesi :104'te yakalanıyor.
kontrol risk: eksik — HIGH, sözleşme ve kiracı sinyalleri doğru; ancak ana daldan gelen Platform MdmLegalEntityShortCodeReader approvalStatus görününce davranışını değiştiriyor; paketin 13 okuma noktası envanteri ve talimatın D9/1 iddiası bunu kapsamıyor.

bulgu: engelleyici · açık · Kabul betiği mdm_0220_dl1_accept.py (122f56a4) satır 804'te `k` tanımsız; her koşu çıkış 1 ile ve summary.json yazılmadan biter (red-baseline ve red-baseline-2 stderr.txt). Kule betiği düzeltir, yeni sha256 alır, yeni tabanda S-83 kırmızı tabanı kaydeder (beklenen çıkış 2, summary.json var), betik başlığındaki talimat sürümü ve PROMPT_EXPECTED_HEAD güncellenir, talimat v1.4 yazılır.
bulgu: kritik · açık · Platform MdmLegalEntityShortCodeReader.cs (MOD-0040-FU02) approvalStatus DRAFT/SUBMITTED/REJECTED için NotEligible → AllocateRecordCodeHandler 422 LEGAL_ENTITY_NOT_ELIGIBLE; okuyucu birim ve pozisyon oluşturmada da kullanılıyor. LegalEntity.ApprovalStatus varsayılanı Draft; DL-1 birleşince Active ama Approved olmayan şirketlerde davranış değişir. Paket §22.4 envanterinde yok; MOD-0040-FU02 paketi bu geçişi "MOD-0220 v1.1 ile aynı sürümde FU-RCS-15" diye bağlıyor. Birleştirmeden önce MDM sahibi ve Beste kararı kayda yazılmalı; talimatın AC-T4 "koşmadı" listesine ve açık kayıt bölümüne eklenmeli.
bulgu: diğer · açık · NEDEN (:53) onay satırını approvals.tsv:61 gösteriyor; doğrusu :80.
bulgu: diğer · açık · Worktree /Users/alitufanoglu/ERP-vNext/.claude/worktrees/mdm-0220-dl1-r1 yok; dal adı çakışması yok; dağıtımdan önce yeni Expected HEAD'den açılmalı.
bulgu: diğer · kapandı · v1.1 engelleyicisi 1 (geniş süzgeç) red-baseline-2'de kapandı.
bulgu: diğer · kapandı · v1.1 engelleyicisi 2 (onay satırı main'de değil) kapandı: approvals.tsv:80, origin/main 171bf8906.
kritik-açık: 1
engelleyici-açık: 1
sonuç: DÜZELT — açık engelleyici 1 (kabul betiği çöküyor), açık kritik 1 (Platform okuyucusunun davranış değişikliği, birleştirmeden önce sahip + Beste kararı); dağıtım yok
