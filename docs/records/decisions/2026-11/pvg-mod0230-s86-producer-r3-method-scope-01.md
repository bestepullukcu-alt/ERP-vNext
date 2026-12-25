---
module: MOD-0230
work_packages: WP-0230-S86-PRODUCER-01-R3
status: decided
decision_date: 2026-11-26
decision_owner: PVG Control Tower
decision_kind: resolved-r3-windows-tool-environment-method-reassessment
authorization_reference: docs/records/decisions/2026-11/pvg-mod0230-s86-verification-approval-01.md
authorization_scope: same-approved-v3-single-producer-windows-tool-environment
new_human_approval_claimed: false
operational_runtime_authorized: false
publication_authorized: false
---

# S-86 R3 — çözümlenmiş Windows araç ortamı yöntemi ve dar kapsam

CT, ayrı bağımsız R3 yöntem raporunu tamamen okudu ve tek dar önerisini karara bağladı: aynı mevcut PS1 yeterlidir. Rapor docs/records/audits/2026-11/pvg-s86-producer-r3-dispatch-01/METHOD-REASSESSMENT.md; dış özgün SHAd32be73d32a0efa56fad7aa0cc26b67298be200e2b1eb4c5afcfea1ad93661a6, proof5fca8fc75ecc7371d4bc2e3a55037cdf890e7866136a73d5e1c7e80a3a3787e3. İnceleyen /root/pvg_s86_r2_review, yazardan/operatörden ayrıdır; istenen inherited/high, fiilî unknown. Yazarın iki exact DLL metadata/IL teşhisi ve CT’nin gerçek hata/prototip kayıtları ayrıca karşılaştırıldı. Somut kaynak itirazı yoktur. Bu karar yeni insan onayı veya kod GO değildir; mevcut doğrudan onaylı v3 ve tek dosya/ayrı yazar sınırındadır.

## Neden ve Y3 kararı

R2 P=c77ddc0b14eacbdc6e97379d0bcea039aa7743a0/raw83ad4614ee4f99fb9d825aa833441fae4a33a9310f83622e862a0a936b226345 kaynakta yedi ölçüt/beş bağı ve altı gerçek hedef RED’i kapattı. İlk gerçek Collect09:30UTC’de SDK restore16/TOOL_EXIT_restore_api ile durdu; runner2/outside-out NuGet migration nedeniyle completed record yok. NuGet’in OS dizin çözümlemesinde kullandığı dört OS dizin env girdisi P.Clear tarafından siliniyor; null path1’in doğrudan yolu PROGRAMFILES(X86)/PROGRAMFILES ikilisinin eksikliğidir ve exact yerel NuGet metadata/IL ile pinned kaynakla bağlandı. PROGRAMDATA/ALLUSERSPROFILE aynı dar sözleşmenin diğer dizin dallarını karşılar. Migration ayrıca SDK8’in native known-folder yoludur; SDK8 ile .NET10 managed fallback karıştırılmaz. Eski SDK çocuğunun HRESULT’ı kaydedilmedi. Detaylı başarısızlık R2/PRODUCER-RUNTIME-CT-DISPOSITION.md’dedir.

SOP28.2/Y3 aynı kök nedenin iki ardışık rework turunda kapanmamasını escalation nedeni yapar. Bu yeni SDK kusurunda o eşik kanıtlanmadı; R1’in eski beş kanıt açığıyla aynı neden diye sunulmaz. Bununla birlikte gerçek araç -R3 için exact yeni işe bağlı çözülmüş reassessment kaydı ister. CT bu kayıtta yeni gözlenen nedeni, daha küçük çözümü, ölçülebilir önkoşulu ve retest sınırını **çözüme bağlar**; yalnız bir dosya var diye resolved saymaz. Kapsam/gereç değişikliği gerekmiyor. Yeni uygulama bu karar, yeni DoR/keşif, bağımsız HIGH prompt ve gerçek normal0+CT GO tamamlanana kadar kapalıdır.

## Tek izinli dosya; dört somut bağ

Yalnız docs/records/audits/2026-11/pvg-s86-rev22-verification-01/scripts/measure-native.ps1.

1. Start-Child Environment.Clear korunur. Yalnız PROGRAMFILES(X86),PROGRAMFILES,PROGRAMDATA,ALLUSERSPROFILE gerçek parent OS kaynaklarından dar allowlist ile aktarılır; nonempty/canonical/local absolute/existing-directory kontrolleri ve güvenli seçili değer bağı gerekir. Tüm parent env, credential/GIT_CONFIG/proxy passthrough yoktur.
2. Canonical private profile altında gerçek AppData/Local ve AppData/Roaming kurulur; LOCALAPPDATA/APPDATA bunlarla eşleşir. USERPROFILE/HOME/CLI/TEMP özel run sınırında kalır. Gerçek kullanıcı AppData’sı veya göreli fallback kabul edilmez. Operatör yeni kısa PrivateParent’i V kökünde atar; bu tek başına doğrulama değildir. Eski başarısız private dizin yeniden kullanılmaz.
3. **İlk SDK çocuğundan önce**, mevcut pinned Python -I -B -c ve stdlib ctypes ile tek native SHGetKnownFolderPath önkoşulu aynı Start-Child environment builder, Windows architecture/token/yetkili bağlamda çalışır. Local GUID F1B32785-6FBA-4FCF-9D55-7B8E7F157091, Roaming GUID3EB685DB-65F9-4CF6-A03A-E3EF65729F3D; flags0/token0. Gerçek iki HRESULT0 ve var olan tam expected canonical private dizin şarttır. Boş/yanlış/göreli/gerçek-user yolu STOP; native bellek güvenli serbest bırakılır. SDK/NuGet bundan önce başlatılmaz.
4. Native child gerçek PID/parent/start/exit/cwd/argv, raw JSON stdout/stderr hash/boy ve iki gerçek native sonuç mevcut indekste saklanır; GUID/flags/token/architecture/path/OS env bağı ortak live/offline karara girer. Tam canonical expected-process setinde tek native probe vardır; probe completion ilk SDK start’ından önce olmalıdır. Missing/yanlış probe boolean/sayaçla kapatılamaz. Offline yalnız aynı saklanan somut alanları tekrar değerlendirir; canlı gözlem üretmez.

CT’nin R3-PYTHON-KNOWNFOLDER-PROBE-02.json feasibility ölçümü, yetkili native bağlam + canonical kısa aligned profile ile bu iki native çağrının0/expected-private sonucunu gösterdi. İlk default/forward-slash prototip Local03 ile korunur; hangi tek etkenin düzelttiği çıkarılmaz. Bu platform yapılabilirliği yeni P’nin probe/SDK/Collect başarısı değildir. SDK locals all --list ilk-use/config/marker yazdığı için P’ye eklenmez; mevcut teşhis yalnız özel cwd içinde tutulur. Yeni helper dosyası, .NET projesi, paket/OS/WSL/firewall kurulumu, indirme veya sürekli izleme yoktur.

## Değişmeyen kapsam ve yeni doğrulama

API cwd=M kökü, Gateway cwd=M/gateway/Diten.ApiGateway ve SDK cwd/restore/build/test argv korunur. Native probe’un kendi declared cwd’si ve canonical argv’si açıkça kaydedilip offline denetlenir; SDK cwd değiştirme kısa yolu kullanılmaz. Özgün yedi, R2 beş bağı, W1 ilk-stop-proof/stopCalled koruması ve W2 ilk assertion/native-stage/ayrı cleanup mekanizması regresyona karşı yeniden incelenir. Mevcut v3 beşE3/yalnız read-only OptionsE4, gerçek209 test kimliği/iki ledger, loopback5000/5011 ve gizlilik/owned-handle temizlik sınırları genişlemez.

Yazar mevcut temiz producer worktree’de ayrı R3 dalından yalnız bu PS1’i değiştirir; Parser.ParseFile, tam diff/byte/BOM/CR/Git blob ve tek açık yolla stage+tam staged denetim sonrası **bir normal yerel kod commit’i**, ardından DUR. Üretici/native probe/SDK/restore/build/test/RED/Evaluate/Collect/host/HTTP yazar tarafından çalıştırılmaz. CT yalnız yönetim kaynaklarını/dal hazırlığını yapar, kod yazmaz. Eski P/R1/R2 ref’leri ve raporları korunur. Kaynak alanı yetmezse somut nedenle CT’ye döner; sessiz genişleme yoktur.

Yeni P’nin tamamı bağımsız statik UYGUN → aynı yeni P/SHA’da altı gerçek hedef RED → gerçek makbuzlarla yeni runtime talimatı/bağımsız kaynak ve ortam incelemesi → taze yetkili native koşu. R2’nin altı RED’i yeni P için kullanılamaz. M2 temiz aynı M22d30cc75b75215c6efc3094cebe0ef9c0c470b6/tree4065b3e81dc01e8db8c4be608ad0c9fd5888aeb5 kopyasıdır; fiziksel SourceRoot değiştiği için PID negatif baseline/candidate DLL ve CIM/identity argv yolları M2’ye yeniden bağlanır, yalnız owner15000→15001 farkı korunur. Yeni input manifest/receipt/observation dizinleri kullanılır. M1 ve ilk out/iki marker/ham private değiştirilmez.

Altı tarihsel ACCEPTED ve parentDL12 IN_PROGRESS devam eder. Yeterli yeni gerçek kanıt/normal kabul kapıları olmadan ACCEPTED/INTEGRATED/DONE veya tam kuyrukPASS yoktur. Ürün/test/guard/ledger/pack/domain/CI/ocelot/kural/eski kanıt değişikliği, işletim/yayın/push/yeniPR/main merge yetkisi yoktur.

Yerel bağlı proof: `docs/records/audits/2026-11/pvg-s86-producer-r3-dispatch-01/METHOD-REASSESSMENT.proof.json`; dış ham SHA256 `5fca8fc75ecc7371d4bc2e3a55037cdf890e7866136a73d5e1c7e80a3a3787e3`. Bağımsız özgün raporun metni/baytları değiştirilmedi.
