# ACL NEG — orchestration SOURCE02 kapanış incelemesi 02

**Sonuç: UYGUN — incelenen exact SOURCE02 hazırlık kaynakları için. Açık kritik/P1 bulgu:0. Açık bloker:0.** SOURCE01'deki iki P1 düzeltilmiştir; parser'ın önceki F1–F3 kapanışı korunur. **Bu inceleme MEASUREMENT GO, runtime sonucu, E2 veya ürün kabulü değildir.**

İstenen model/effort inherited/high; fiilî model/effort unknown/unknown. Root'un immutable **ACL-NEG-ROOT-PREP-SOURCE-READ-02/** kopyası kullanıldı. Tam değişen runner/observer, iki yeni hazırlık source'u, exact diff ve yeni handoff okundu;23 değişmeyen eski payload byte eşliğiyle önceki incelemeye bağlandı. Source01/02 dosyaları değiştirilmedi. SDK/runner/observer/native/process/parser/gate/test çalıştırması veya Git işlemi yapılmadı. Yalnız ordinary dosya/ZIP/JSON/hash okumaları ve bu create-new not üretildi.

## Exact kimlik ve paket doğrulaması

| Bağ | Exact SHA256 |
| --- | --- |
| ZIP02,123253B |8b151d6236b62161190ebaeb8afcea8437461f113a73e8fd4c55e56369877653 |
| Manifest02,9617B |d64171ea245cfbbd79eee3461ec88d28b896848f44c4ed11b05b4cbbf3628cc6 |
| HANDOFF02,4937B |280c8d053d0b8b27ee8a19c54bbd5e356352bfdfb237c8dbb6d41154f9d6a44b |
| Exact SOURCE01→02 diff |f5e87ef2ec12c381c0c9ec151722fef9f63f5f2b7a79ae252d258cca90eb9d5f |
| run_matrix.py,36680B |bfcb031eaf55017868ea189fcb0403b777e785eda623234eea6b8b64d613acb3 |
| observe-case.ps1,24536B |8e4ad1c462db9b67d37ea5baf324dc33aa64b60475b90719837b6f84e9b17d91 |
| portable_metadata.py,13339B |f08ac450cd5986f44d67fe269b80e61104739d2a7cd7408767353dff8aa35634 |

34 ZIP üyesinin tamamı açılıp immutable kopyayla bayt eş karşılaştırıldı. Manifest'in33 payload'ı boyut/hash olarak doğrulandı;34. dosya manifest'in kendisidir. SOURCE01'in25 dosyasıyla doğrudan kıyasta **yalnız run_matrix.py ve observe-case.ps1 değişmiştir; kalan23 dosya birebir eşittir**. Kaydedilmiş exact diff, bu iki eski/yeni byte kaynağından bağımsız yeniden oluşturulup aynı f5e87 hash/byte eşliğiyle doğrulandı.

Yeni iki source tam okundu: **freeze-preparation-02.py** SHA8ac67067f86b664de2c4a71cce50ad46f3048d2bd0817605761517b48ae531f3 ve **inspect-powershell-source-02.ps1** SHA27a5e7ffaab65de401e194129efed10b5fc041ae8adf0ca27b62e1d7761e817c. Bunlar kaynak/AST/ZIP/manifest/inceleme okuma ve create-new hazırlık kaydı üretir; runtime çağrısı eklemez. Mevcut20 JSON dosyası full structured parse ile okundu; tarihsel raw logların yeniden tam semantik denetimi iddia edilmez.

## A — ilk hata / kesinti / stream kanıtı: KAPALI

Yeni capture():

- Stream açma, child start ve wait'i **BaseException** altında tutar; dolayısıyla kesinti de capture hata yoluna girer.
- preserve_first ilk orijinal traceback/PID/argv/start/eldeki exit olgusunu **first-capture-error.json**'a cleanup/close/hash öncesinde create-new yazar. Sonraki hata first_error'u değiştirmez.
- Cooperative observer STOP ve bounded wait korunur. Cleanup hatası independent_cleanup_error alanındadır. Sonlandırılmamış observer öldürülmeden unresolved bırakılır ve canlı/unknown durum dürüstçe kaydedilir; yeni case'e geçilmez.
- Stream close, preservation ve metadata hatalarını ayrı tutar. **capture-state.json**, fallible file_row değerlendirmesinden önce core hata/cleanup/exit/PID/state verisini saklar.
- Child canlı veya state bilinmiyorsa nihai stream hash'i iddia etmez. Child exited durumunda file_row hatası ayrı stream_metadata_errors alanına alınır; erken first-error/core receipt'i değiştirmez.
- Capture/preservation/close/metadata hatalarının herhangi biri STOP olur; expected exit kontrolü bunları successful RED/GREEN'e çeviremez.

Böylece SOURCE01'in “log snapshot hatası ilk timeout'u JSON öncesi kaybettirir” ve “BaseException cleanup yolunu atlar” açıkları kaynakta kapanmıştır. Fiziksel disk/yazma yetkisinin bütünüyle kaybolduğu durumda kalıcı kanıt üretimi garanti edilmiş sayılmaz; mevcut kaynak böyle bir I/O hatasını başarı veya final absence olarak kabul etmez. Bu kayıt runtime sabotage/timeout denemesi değildir.

## B — aynı native handle üzerinde cleanup: KAPALI

Stop-Owned, eski CIM PID/start/image/parent tuple denetimini korur. Aynı Process nesnesinde **SafeHandle kontrol öncesinde açılıp değişkende tutulur**; null/invalid/closed handle halinde Kill yapılmaz. Ardından StartTime/MainModule doğrulaması, Kill, Wait ve finally Dispose aynı bağlı Process nesnesi üzerinden yürür.

Bu, SOURCE01'de kontrol ve Kill arasında PID üzerinden yeniden açılma boşluğunun dar mevcut-API düzeltmesidir. Yeni P/Invoke, privilege, framework, by-name veya tree kill eklenmedi. Pin/identity/termination alınamaması cleanup error/STOP kalır. Gerçek PID-reuse yarışı bu incelemede çalıştırılarak ölçülmedi.

## Önceki bağların korunması

Exact diff içinde başka runtime davranış değişikliği yoktur; yalnız A, B ve current manifest okuyucusunun **PREPARED-SOURCE-MANIFEST-02.json** olması değişmiştir. SOURCE01'in manifest/handoff/raw receiptleri tarihsel olarak bayt eş korunur; bunlar SOURCE02 live runner hash'i diye kullanılmaz.

Buna göre önceki kapsam aynen sürer: pinned matrix literal argv/env/cwd/TRX dizileri;21 Git child-only arayüzü ve VALUE loglamama; SDK/test'e kontrol GODEBUG taşımama; gerçek profiller/offline cache; tekSDK version; unique CASE-SPEC RAW mutasyonu; intended RED+known1+cleanup olmadan restore/nextcase'e geçmeme; exact RAW restore/freshcompile/named GREEN/known0; source546/ancestor ve fresh PE/PDB/current Document/static map/TRX storage bağları. Parser f08/expected-source altıncı argümanı değişmemiştir. RED gerçek ErrorInfo/target source frame ister, statik IL aralığı dinamik offset diye sunulmaz; GREEN stack üretilmez.

CIM live-parent ownership/reuse/race/gap, bütün owned listener final absence, parent-only FSW lifecycle, geç kuyrukları drain/dispose, first observer error/actual exit/cleanup ayrımı da diff'e göre korunur. Passive polling bütün sub-poll süreçlerini matematiksel olarak dışlıyor diye sunulmaz; gerekli kimlik/lifecycle/gap eksikliği STOP'tur.

## Statik receiptler ve son karar sınırı

PYTHON-STATIC-PARSE-04 **8 Python**, POWERSHELL-STATIC-PARSE-04 **3 PowerShell** source'u için current exact hash ve syntax0/boş error kayıtları bağımsız karşılaştırıldı. Bu receiptler yalnız okundu; AST/PowerShell parser'ı bu lane'de çalıştırılmadı. Eski IMMUTABLE-F-PARSER-READ03 aynen korunmuş f08 metadata kanıtıdır; yeniden parse veya fresh mutant/restore testi değildir.

**Bilinen açık kritik/P1:0; açık blocker:0; yeni kaynak bulgusu:0.** Kabul yalnız yukarıdaki SOURCE02 hash/ZIP sınırındadır. Sonraki source değişikliği yeni pin/diff incelemesi gerektirir. Bu lane yeni gereksinim, Type19/genel framework veya ek probe önermemiştir. Root'un ayrıca actual manifest ile ayrı MEASUREMENT GO bağlaması gerekir. E2/parentE4/live/final Unix/F entegrasyonu/producer kapanışı ve tarihsel durumlar ayrı kalır.
