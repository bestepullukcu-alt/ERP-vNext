# HOST-METHOD-EVIDENCE-03 — aynı CLR commit, doğru resmi repo yolu

2026-12-04 UTC. Requested Codex HIGH/inherited; actual exact model/effort unknown/unmeasured. Yalnız Rootun verdiği issue+iki exact URL edinildi; başka sürüm veya kaynak araması yapılmadı. Önceki01/02 paketleri immutable kaldı:49/19 dosya; manifestlerde48/18 girdinin bütün byte/hash'leri yeniden eşlendi,0 fark; manifest SHA256'ları sırasıyla503bb4150c138759637eb998050044710f7d4f8c5c266814b1a0482811716f73 ve bfca5eccc7275de7706d9a376d6d5af724ef6999ae21bec64814adedb1b47373.

## Kaynak bağı

[Official runtime issue136839](https://github.com/dotnet/runtime/issues/136839) tam HTML303476B/SHA256 b3a4205d343171e9e8348c4c8620a1dbff26371c41494db58632d2d94045ee09 kaydedildi. Issue'da Member akoeplinger'ın10Kasım2026 yanıtı shipping kaynakları için VMR'ı esas gösteriyor; issue gövdesi ve8Kasım yorumu0427b9abbead3fa64c6655eb4290c537397131fa VMR commit'ini adlandırıyor. Member yanıtı tek başına her installed binary'nin yeniden üretilebilir eşliğini kanıtlamaz. Önceki CoreLib informational metadata commit'i ile AYNI commit bu kez resmi dotnet/dotnet deposunda iki gövde verdi (HTTP200):

- [AssemblyLoadContext.cs](https://raw.githubusercontent.com/dotnet/dotnet/0427b9abbead3fa64c6655eb4290c537397131fa/src/runtime/src/libraries/System.Private.CoreLib/src/System/Runtime/Loader/AssemblyLoadContext.cs):33549B/SHA2563188b58824bc9d43c3a4b7b5bf7bf66aca544ea4ddbf3d421fb0e27003fa1b33.
- [AssemblyLoadContext.CoreCLR.cs](https://raw.githubusercontent.com/dotnet/dotnet/0427b9abbead3fa64c6655eb4290c537397131fa/src/runtime/src/coreclr/System.Private.CoreLib/src/System/Runtime/Loader/AssemblyLoadContext.CoreCLR.cs):12179B/SHA25613885a3f63bcfc8a13f625056eec6211913489d261fc6470439489538d500b93.

URL/UTC/status/byte/local saved-body hash SOURCES-03.json'da. Önceki dotnet/runtime URL404 kayıtları doğru tarihsel gözlem olarak kalır; exact kaynak bulunmaması sorunu bu managed iki gövde için giderilmiştir, alternatif version kullanılmamıştır.

## Seçili loader sınırı

Olgu: Shared kaynak ham375–434 LoadFromStream(assembly)→LoadFromStream(assembly,null)→ReadAllBytes→InternalLoad. Exact MemoryStream/TryGetBuffer başarılıysa span alınır; değilse byte[] allocation+ReadExactly kullanılır. CoreCLR ham72–82 span'leri fixed pointer ile LibraryImport AssemblyNative_LoadFromStream QCall'ına geçirir (declaration21–22). Bu managed seçili yolda application helper/temp/cache/output dosyası açımı veya external compiler başlatımı görülmedi. Verilen iki kaynakta bu zincirin çağırdığı ad LoadFromInMemoryAssembly değildir; ayrı LoadFromInMemoryModule kolu vardır ve seçili yol değildir.

Çıkarım: Stream assembly çıktısını diske yazmayı gerektiren managed ara adım bulunmadığına ilişkin exact-commit kaynak kanıtı artık vardır. Unknown: QCall'ın native implementasyonu bu yalnız-iki-source görevinde alınmadı; bütün native loader/dependency closure kanıtlanmadı. Shared314–317 default Load null;663–679 Load/Resolving,616–639 subscriber çağrıları;CoreCLR137–143 VM resolution fallback'ini gösteriyor. Gerçek chosen hostun callback/dependency seti ölçülmedi; bu genel hook davranışından somut dosya yazımı tespit edildiği anlamına gelmez. Genel OS audit/JIT/background log zero-I/O talep edilmez; policy/log bastırma önerisi yoktur.

## Sınırlar

Üç resmi HTTP gövdesi dışında edinim yapılmadı. Read/hash/seçili satır okuma ve yalnız yeni03 klasörüne CreateNew yazıları yapıldı. Git/repo/queue/pack/önceki kanıt değişikliği, Add-Type/compiler/assembly load/native/Job/probe/identity/SDK/DNS preflight veya yeni agent yok. Compiler/cache ve Windows pending/last-close açıkları otomatik kapanmaz; runtime assurance, bütün build/source eşliği veya yürütüm kararı yok. Manifest rapor/proof dahil byte/SHA verir; kendini listelemez.