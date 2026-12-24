---
status: approved
date: 2026-12-21
scope: single-shared-docs-path-guard-maintenance
work_packages: WP-0230-DOCSPATH-URI-01
implementation_authorized: true
operational_runtime_authorized: false
merge_authorized: false
---

# PR568 ortak docs-path guard — XMC-001 kapsam onayı

Kaynak: kullanıcının bu CT sohbetindeki doğrudan “obaylıyorum” yanıtı. Yanıt, şu somut soruya verildi: “Bu tek dosyalık düzeltmeyi ayrı ajana yaptırıp aynı PR’ı güncellememi onaylıyor musun?” Önceki mesaj tek dosyayı `tests/architecture/TenantArchitecture.ArchitectureTests/DocsPathGuardTests.cs` ve URL/yerel yol ayrımı + regresyon kontrolleri olarak tanımladı. PR568 exact başı `6981268c039f6dc25853f2fdd2c5a42459a6da50` üzerinde 39 kontrol başarılı, yalnız phase1 docs-path guard yanlış pozitif nedeniyle başarısızdı.

İzin bu ortak mimari test dosyasındaki gerçek HTTP(S) URI ile yerel docs yolu ayrımına ve aynı dosyadaki anlamlı regresyon kontrollerine özeldir. İki özgün SAP URL'si ve PVG kaynak manifesti değişmez. Satırda URL bulunduğu için bütün satır atlanmaz: aynı satırdaki gerçek yanlış yerel yol yine reddedilir. Yerel slashed/backslash/Path.Combine, contracts sınırı, nestedDocs, authority ve presence korumaları korunur; test skip, istisna/allowlist veya kural değişikliği yetkili değildir.

Tek teknik yazma yolu:

- tests/architecture/TenantArchitecture.ArchitectureTests/DocsPathGuardTests.cs

Kod ayrı işçiye verilir; CT ölçüm, bağımsız inceleme ve kayıtları yönetir. Mevcut korumanın negatif/pozitif regresyonları ve hedefli sabotaj kanıtı, ardından uygun mimari süit ve PR CI kontrolleri yürütülür. Yeni modül, ürün davranışı, servis, frontend, Gateway, bağımlılık veya paket kurulumu yok. Bu küçük ortak guard bakım işi için yeni MOD/FU kimliği oluşturulmaz.

CT kendi dalında onay/istem/kanıt/takip kayıtlarını ve yerel commitleri yönetebilir. Kullanıcının önceki açık izniyle yalnız chore/ct/pvg-ct-01 push edilip mevcut PR568 güncellenir; işçi dalı push edilmez. İşçi sonucu CT dalına birleştirilip temiz işçi worktree'si kullanıcı tercihine göre kaldırılır. Main'e push, force, PR merge veya operasyonel PVG kullanımı yok.

Bu kayıt XMC kapsam iznidir; normal uygulanır işçi/istem kapıları, yeni kaynak/ref bağları, fiilî test ve inceleme sonuçları gerçekleşmiş sayılmaz. WP etiketi yalnız bu sınırlı bakım işini bağlamak içindir; READY veya onaylı ürün paketi değildir.
