---
module: MOD-0230
work_packages: WP-0230-DL12-ACL-NEG-01-R4
status: decided
decision_date: 2026-12-01
decision_owner: PVG Control Tower
decision_kind: resolved-observer-method-reassessment
authorization_reference: docs/records/decisions/2026-11/pvg-mod0230-acl-source-transition-owner-approval-01.md
new_human_approval_claimed: false
operational_runtime_authorized: false
publication_authorized: false
---

# AC45 — R3 ilk STOP sonrası yöntem kararı ve R4 sınırı

1 Aralık 2026 Asia/Baku, UTC2026-12-01T12:16:40.124999+00:00. CT kaynak cfc603cecc7905b75479142dff9905ccc1216b69. Root paketler/yönetir; uygulama ve ölçüm ayrı işçilerdedir. Rev23 ready-for-dev/approved0fe3f57a827ea2977a170b6b98865536b70ea221e9975f760bb669a891c09bb9, doğrudan owner3af4cf4d6ddde6d24c731aaaae19d31d2e5d1f191609f000c4f7b34fa328fb27 ve S117 kapsamında teknik yöntem seçimi çözümlenir. Bu karar yeni insan onayı, ürün/test değişikliği, uygulama veya ölçüm GO'su değildir.

## Önceki kararın değiştirilen kesin noktası

Y3 docs/records/decisions/2026-11/pvg-mod0230-acl-neg-r3-method-reassessment-01.md@ed30c235b963041734d4d9ee075a7ca00fa9475a yalnız tek target-CIM satırında present-null ExecutablePath atfını seçmişti. Yeni R4 yöntemi için yalnız normal test listener'ında **hatasız ve eksiksiz mevcut target-CIM sorgusunun gerçekten sıfır ham satır vermesi** ek bir tarihsel provider-PID örnek sınıfı olarak seçilir. Önceki tek-satır kabul/retleri ve diğer S1–S4 hükümleri korunur. R3'ün eski prompt/GO/çalışması bu kararla geriye dönük değiştirilmez veya başarılı sayılmaz.

Asıl0/8SUPERSEDED, R1initial-acquisition0/8REWORK, R2present-null-path1/8REWORK ve R3zero-target-CIM0/8REWORK korunur. Aynı teşhis edilmiş runtime kök nedeni kanıtlanmadı; iki aynı neden sayısı uydurulmaz. Tekrarlanan observer kanıt engeli için Y3/SOP28.2 yeniden değerlendirme yapılır ve R4+ exact reassessment_record bağı yeni kayıt@gerçekcommit ile kurulur. R4 satırı henüz yoktur.

R3 tek runnerPID6504 exit98; NEG01 gerçek RED geçerli, originalRAW restore/build0/test0/Passed1 fakat observer98 ve restoreclassifier yok. İlk hata5354/40b3841f… TCP9 PID36696/127.0.0.1:58071 sonrası targetCIM10errornull/Count0'dır;11:55:14.1117212UTC535STOP doğrudur. Hedef exit anı/provider nedeni bilinmiyor. Son cleanup ve mutable finalcapture ilk immutableerror'ı kapatmaz. Bağımsız E2 ve Root kararı cfc603ce'de REWORK0/8; raw150üye1764684/f00ea1d91bdf7b0e08b0623a1cce1873aac04184619d3f71a34e406a311a036a @cd89325c6b01839950f11aa17050554eed6811a9 içinde korunur.

## Seçilen tek yöntem ve yetki sınıflaması

Taze TCP sağlayıcısının raporladığı PID, aynı Poll'un ilk genel CIM sorgusunda tam doğrulanmış ve doğru gerçek Process/SafeHandle'ı kesintisiz tutulan aynı süreç nesnesiyle **yalnız tarihsel korelasyon** olarak bağlanır. Yeni target-CIM Count0 örneği currentIdentity unavailable/boş gerçek aday listesi olarak kalır. Eski path, parent, name veya creation tick güncel alanlara doldurulmaz. Güncel full-CIM, canlılık, exit zamanı, reappearance, kesintisiz socket ömrü, exclusive descriptor ownership veya cleanup yetkisi çıkarılmaz.

Windows PROCESS_INFORMATION.dwProcessId sözleşmesi doğru açık handle boyunca process object serbest kalmadığı için PID yeniden tahsisini engeller. Kaynak/receipt sürekliliği kernel trace gibi sunulmaz. Süreç nesnesi termination sonrası yaşayabilir. [Windows](https://learn.microsoft.com/en-us/windows/win32/api/processthreadsapi/ns-processthreadsapi-process_information). MSFT_NetTCPConnection.OwningProcess provider PID'sidir. Shared socket başka descriptor tutabilir; eski full-CIM de exclusive descriptor sayımı yapmıyordu. Pack90/94/2699 özel süreç/port/veri izolasyonu ve cleanup ister, bütün kernel descriptor kullanıcılarının census'unu istemez. Bu hipotetik ihtimal tek başına yeni owner onayı/STOP kapısı değildir. Gerçek foreign resource, görev dışı paylaşılan port/veri, kayıp child/kimlik, gap veya cleanup kusurunda mevcut ilk STOP aynen geçerlidir.

Owner son paragraf aynı onaylı kapsamda normal kaynak ve doğrulamanın otonom sürmesini, yalnız somut yeni kapsamda karar istenmesini söyler. Üreticinin üç literal byte-eşliği measure-native.ps1 içindir. Dış observer bu aynı sekiz hedefin, gerçek assertions/izolasyon/bütçenin teknik kanıt aracıdır. Bağımsız değerlendirme ile güvence kaybı olmadığı bu sınırlı yöntem düzeyinde çözüldü; yeni insan sözü gerekmez. Gerçek üst-seviye izolasyon/erişim/mimari/bütçe/kabul farkı çıkarsa yalnız o somut fark sahibe sunulur.

## Zorunlu kaynak kapanışları

1. Yalnız normal test-observation listener yolu. Aynı Poll'un mevcut ilk tek genel CIM sorgusu556–558, hedef için tek tam beş-property/full-CIM-tick kimliğini sağlar. Mevcut owned571–577 başarılı refresh; yeni child589/604/607 aynı ilk snapshot satırından,332–346 eski tam native canlı bracket/parent/registry kabulüyle gelir. again587–612 aynı diziyi yeniden dolaşır, sorgu değildir. Primary eski ayrı koşullarındadır. Önceki poll, lastCompleteCimUtc tek başına, eski acquisition, eksik/çoğul başlangıç satırı veya son disposal bu şartın yerine geçmez.
2. Bu ilk genel sorgunun kimlik/sequence/start/end, özgün tam tuple ve başarılı refresh/yeni edinim sonucu aynı key'e bağlı skaler makbuzla TCP öncesinde korunur. Tek Owned/NativeRegistry, aynı row/entry/Process/SafeHandle/receipt referansları, association/key, doğru launcher-borrow/registryowner ve kesintisiz gerçek pin gerekir. Rejected/gap/gone/nativeExited/reuse/önceki hata, kapanma, değişmiş receiver/owner/association, disposal attempt/error varsa STOP. CIM/CIM tamtick; native/CIM mevcut altı kesir karşılaştırması değişmez. Süreklilik kaynak yaşam döngüsü ve gerçek acquisition ile gösterilir; sadece ReferenceEquals veya son flag yeterli değildir.
3. Her ulaşılan özgün TCP satırının PID tipi/değeri, tek owned adayı, ordinal127.0.0.1/::1 ve güvenli integralport koşulu kimlik/dedup öncesindedir. Bozuk PID cast edilmez; foreignPID'ye sahiplik atanmaz; çoğul/çelişkili owned/registry STOP.27017/5000/5001/5011 retleri ve ilk bağlamda iki endpoint ihlali korunur. Önceki safe endpoint sonraki satırı yetkilendirmez.
4. Tek mevcut target-CIM sorgusu ve özgün satır toplama161–189 yolu korunur. Yalnız tam success/errornull/gerçek ham Count0 yeni örneğe adaydır. Partial enumeration/error/multiple STOP. Count1'in null/bozuk property, boş veya yanlış path, yanlış PID/parent/name/image/tick sonucu Count0'a filtrelenemez veya normalize edilemez; eski full-Identity ve dar present-null kuralları aynen uygulanır. Identity hatasını catch edip yeni kola kaçış yoktur.
5. Her kabul edilen sıfır-row örnekte boş ham adaylar/currentIdentity unavailable, ayrı priorIdentity, genelCIM→pin→TCP→targetCIM sıra/zamanı, association, özgün endpoint/karar/tip ve örnek sınıfı değişmez skaler kayda girer. Dedup öncesi her örnek yazılır, aynı endpointin sonraki örneği de ayrı kalır. Missingwriter/serialization/writeerror terminalSTOP. Mutable tuple veya sonradan doldurulan alan olay anının kanıtı olamaz. Mevcut tek-satır null örnek kaydı da korunur.
6. Örnek hiçbir yaşam-döngüsü/yokluk flag'ini veya consumer yetkisini değiştirmez. Acquisition/liveparent/ownedrefresh/primary/snapshot-again/STOP/finalCIM-TCP, deepest-first doğrulanmış retained nesneyle termination, tek launcher/registry disposal ve unresolved/FSW/fixture kuralları eski koşullarda kalır. Cleanup Poll739/751/755 ve finalTCP760/CIM766 yeni kola erişemez. Kayıp child/identity coverage yeni örnekle onarılamaz. Tüm doğrudan/dolaylı çağrılar yeni full source/diff'te denetlenir.
7. Ek nativegetter/API, SafeHandle yenidenedinimi/Refresh/reopen/duplicate/AddRef/Release/IsClosed probe, query/retry/thread/wait/subscription/erişim yoktur.300s/420s,30+10s,5000msgap,3000mstermination,5minnormal,10scleanup,10000msstream sınırları korunur. Ürün/test/fixture/argv/using/harness/scanner/DACL/classifier/CI/ledger, sekiz tek-kusur hedef ve dört AI vektörü, RAWrestore/freshbuild/PE-PDB/TRX/ilkSTOP ve finalcleanup başarı ölçütü değişmez.

## Bağımsız inceleme ve Root benimsemesi

Seçili tam öneri docs/records/audits/2026-12/pvg-acl-neg-r4-01/METHOD-PROPOSAL-03.md,24878B/4b40e398a7a85cadc266439dad547a2631d69c18310ef714e5472a13975a9da7,proof68831/f8376d104efacbcd1693d61edf5b86b15409e5ba8477019e048ef0f48fea90d0.01/02 araöneriler/prooflar değiştirilmeden korunur, güncel seçilen03'tür. Ayrı inceleyen raporu docs/records/reviews/MOD-0230/2026-12-01-acl-neg-r4-method-01.md,9968B/68d54c1890ebf86e31d919544444ef5f8d0c7c367c8eb238c25782e19d1b5196,proof51716/8c790a96069f42646e9fffa5e43eea1f631b3b878e13d70349a56f80957d4f5e: yöntem seçimi için UYGUN0kritik/0engel/0diğer. Root iki tam raporu, proof'un kapsam/bağ/karar/sınır bölümlerini, gerçek Poll/Read-CimRows kodunu ve owner/pack hükümlerini karşılaştırıp benimsedi. İtiraz yok.58+4fizikselpin Root tarafından tekrar hash'lendi; aynıpoll/newchild ve bozukCount1 sınırları bağımsız kaynak yükümlülüğüyle çözüldü.

Önerinin .NET8 açıklaması hostruntime kimliği sayılmadı. İnceleyen gerçek pwsh komşusu runtimeconfig/deps veProcess/CoreLib/pwsh.exe dosyalarının beyan/özetlerini ölçtü; paket10.0.14 ve resmi aynı sürüm kaynak yaşam döngüsü çapraz denetlendi. Root bu beş dosyayı yeniden hashledi. SafeHandle getter, Close owner-disposal, non-owning kısa wrapper ve ownership-gated release kaynağı çıkarımı destekler; yüklenmiş CLR/kernel hareketi ölçülmedi. Doğru sürekliliği fiilî yeni adayda göstermek hâlâ zorunludur. Öneri lane model/eforu parenttan miras/bilinmiyor; bağımsız incelemede istenen gpt-6.2-astra/high,fiilîunknown.

docs/records/audits/2026-12/pvg-acl-neg-r4-01/METHOD-REASSESSMENT-RAW-01.zip, 103466B/SHA25647e9ce21ceac3aaed39baae23fc8f268987f13bc6eeeefc47685e7ea9b4d1d19,11üye;10özgünöneri/inceleme/Root dosyası ve self-excluded manifest. Tüm CRC/üye baytları eş. K7: sınırlı yöntem hamları tek arşiv, önceki1.7MBSTOP ve SOURCE02 ayrıca tekrar kopyalanmadı.

## Sonraki sıra ve izin sınırı

Yalnız yöntem seçimi çözüldü. Bilinmeyen runtime nedeni veya sekiz çift kapanmadı. Bu kayıt commit edilip gerçek reassessment_record bağı kurulmadan yeni R4 satırı/dağıtım açılmaz. Root aynı modülün metadata/carrier/managedscratch/DoR hazırlığını yönetebilir; uygulama izni değildir. R3frozen02 yeni baseline olacaktır; eskiSOURCE01 yerine güncel üçprogram/üçveri tam baytları yeni normaltek-ref carrier zincirinde okunabilir olmalıdır. Root'un farklı ürünhostunu G3 ile iki-ref ek olarak sunmak normalpack değildir. G4/tree/N/digest/matris/prompt kimlikleri ancak gerçek araçlardan ölçülür; burada uydurulmadı.

Yeni keşif/kararlar/DoR, exactprompt/literalmatris/normal tek-ref tam kaynak paketi, geçmişsiz tam HIGH ve actual registeredgate0 gerekir. Sonra ayrı PREPARATION GO, yeni fullfreeze/diff/AST/import/reader/data/S1–S4 ve yukarıdaki kaynak kapanışları, bağımsız inceleme/Root benimsemesi; ancak ardından ayrı yeniMEASUREMENT GO. Yeni sekiz taze gerçekRED/exactRAWrestoreGREEN çifti, ilkbeklenmedikSTOP'ta durur. EskiR3GOtüketildi; başarısızalan/rapor/frozen01/02 ve oldR1/R2silinmez/yenidenkullanılmaz. ÜrünF/G3/G4erkenmerge,producer/Unix/parentE4/Done/yayın/ops/push/PR/mainmerge ve worktreecleanup verilmedi. ParentWindowsIN_PROGRESS,producerR4BLOCKED,altıeskiACCEPTEDbağı ve tarihselHIGHriskaçıklığı korunur.
