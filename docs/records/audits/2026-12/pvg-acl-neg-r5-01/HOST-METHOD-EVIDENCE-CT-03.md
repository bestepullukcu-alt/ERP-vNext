# Test: aynı CLR commit için doğru resmi kaynak gövdeleri — CT03

2026-12-04 Asia/Baku. Root REPORT03 ve proof tam metnini okudu;7dosya/6manifest girdisinin boyut/hash'ini doğruladı. Tam official runtime issueHTML ve iki exact CLR .cs gövdesi özgün baytlarıyla raw ZIP'te korunur. Repo rapor/proof kopyaları açık Git-LF türevidir; mapping aşağıda. Önceki evidence01/02 unchanged49/19file ve48/18pin ölçümü raporlanmıştır; eski404 kayıtları değiştirilmedi.

Rootun source routing sorusu somut sonuç verdi: kurulu CoreLib metadata commit0427b9abbead3fa64c6655eb4290c537397131fa, dotnet/runtime yerine resmi dotnet/dotnet VMR altında aynı commit ve src/runtime yolu ile iki HTTP200 gövde verdi. Alternatif sürüm ikame edilmedi. Member açıklamalı issue shipping kaynakları için VMR yönünü destekler; issue ve kaynak eşleşmesi bütün installed binary/build'in yeniden üretilebilir eşliğine yükseltilmez. İki managed loader gövdesinin yokluğu böylece giderildi; eski raporlar o anki doğru404 gözlemleridir.

Seçili managed LoadFromStream→MemoryStream buffer/byte[]→InternalLoad→AssemblyNative_LoadFromStream QCall zincirinde application helper/temp/cache/output dosyası veya external compiler açımı bulunmadı. İncelenen kaynakta LoadFromInMemoryAssembly adı bu seçili zincir değildir; ayrı InMemoryModule kolu ile karıştırılmaz. Native QCall/dependency ve chosen host callback seti tam incelenmedi. Bu kaynak olgusu yeni runtime/Job/compile veya tam no-IO closure kanıtı değildir.

Bu son dar kaynak eki source14 yazarına rapor/proof hash'leri ve sınırlarıyla gönderildi; yeni araştırma veya runtime istenmedi. Exact kaynak altı belge teslimi ve iki bağımsız teknik inceleme beklenir. Gelecekte Root method adoption/GO bu sınırlardan otomatik türetilmez. Somut PowerShell app cache branch ve pending/lastclose argümanı önceki kayıtlardaki gibi açıktır; yalnız zaten yüklü command binding/missingSTOP tasarımı ve kaynak/primary sözleşmesi bağımsız challenge edilecek.

SDK02 aynı PLANNED/58satır; owner03 verilmiş ve slotunused/A2yok. Source13 UYGUN DEĞİL, A1/OldSDK/source05/W/B/tarih/VF2/üçguard/AC45/0pair/0stage korunur. Compiler/Add-Type/assembly load/native/Job/probe/SDK/DNS preflight/normalgate/GO02 çalıştırılmadı. Root yalnız kendi CT dalında yerel metadata; ürün/push/PR/main yok.

LF mapping (özgünler raw ZIP içinde):

[
  {
    "repo_path": "docs/records/audits/2026-12/pvg-acl-neg-r5-01/HOST-METHOD-EVIDENCE-REPORT-03.md",
    "original_sha256": "503c59ae3246154d0476cdaa820aaf9204809c20354ffbcfe738977f73d7e915",
    "LF_sha256": "503c59ae3246154d0476cdaa820aaf9204809c20354ffbcfe738977f73d7e915",
    "original_bytes": 3977,
    "LF_bytes": 3977
  },
  {
    "repo_path": "docs/records/audits/2026-12/pvg-acl-neg-r5-01/HOST-METHOD-EVIDENCE-REPORT-03.proof.json",
    "original_sha256": "ac9c176db57103988280648777819807a661a2a15d1e967b989ab20e380c4f6b",
    "LF_sha256": "49bc8c7e4e3395de7f61a703b820fce691eb894d6cb1fb549525fa243b1e795a",
    "original_bytes": 1879,
    "LF_bytes": 1823
  }
]
