# R5 hazırlığı — F kaynak rolü

2 Aralık 2026 Asia/Baku, CT kaynak `944891816eb2c5651761e9b65650031a973d45e4`. Normal tek-ref inceleme paketinde gerçek F test/assertion/proje metni hash-listesine indirgenmesin diye dört tam gövde değişmeden arşivlenmiştir. Git F `c97efc9b3683f90dfa09650f9be875deb9b26cfc` ve G4 `b50d3822bd747ba4e05deb93fd0aac71328e9547` aynı dört blob'u taşır; hepsi cat-file/show byte eşliğiyle doğrulandı. Root ürünündeki eski Windows metodu F sanılmaz. Bu yalnız kaynak paketleme; F/G4 ürün merge, yeni test veya kaynak uygulaması değildir.

| Repo yolu | Git blob | Bayt | SHA256 |
|---|---|---|---|
| services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/PvgServiceApiHostTests.cs | e3e9f4b08dd6f6e7397ce55e14a454ef5121a93d | 142726 | c0c390562b18cf759ac3141e6fa873743f2db20abeeac373f4801f31fe366c65 |
| services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Persistence/PvgMongoTestHarness.cs | 8a8c69ab0086dd5c0bb893422c5224d99fc7148c | 14878 | 6981496b72735be360ed41e45771faae9a3c99f41ba10c49bcfe37a499d6eea7 |
| services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Persistence/PvgPersistenceBoundaryScanTests.cs | 081258660b4331d441d3804852d9b73c8629ceb1 | 19803 | f1dd99c82066961d4d16b59740e6e0f3a9b8b46cf880db61a44f0b9d1a925ac0 |
| services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj | 01029719fa0d0c503fec725fbbc905077737b26e | 1164 | 09842861bc5bd092e5fdae93c5848e2e23561e990076f73bc4ae50cfdc4e6a8b |

`docs/records/audits/2026-12/pvg-acl-neg-r5-01/F-CANONICAL-SOURCE-ROLE-01.zip`: 36109bayt/SHA256`57efae9ee512797f1b99b1601a052d0ebc7000e930bcac4fc9b5f3e1c1bacc7b`,5üye; dört asıl ve kaynak-mapping MANIFEST.json. Kaynaklar çalıştırılmaz/derlenmez; Windows hedef1/tam456/35Mongo geçmiş baseline'ı yeni program sonucu olmaz. Bu bundle final tek Root ref'inden normal prompt readlistine girer; ikinci canlı Gitref gerekmez. R5PLANNED, auto-review ret sınırı ve noGO korunur. Eski sekiz failed alan yeni runtime alanı yapılmaz.
