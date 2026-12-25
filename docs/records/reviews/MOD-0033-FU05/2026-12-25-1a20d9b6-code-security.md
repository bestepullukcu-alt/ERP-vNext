hedef: MOD-0033-FU05 DL-1 kodu — commit 1a20d9b65b3e2c796768150f82b22169da4f1295 (taban b321fb4b6), paket sha256 21412ed352cd214a8b317588d8e00765236eaddc44617b4937f7c09249938871

Not (CT): TK-3, DL-1 farkının ve sabotaj kaydının salt okunur güvenlik incelemesi (security-agent alt ajanı af1b66d9e8997106e, bildirdiği model claude-sonnet-5-6; yazmayan). Ajan kod okudu, test koşmadı. İki parçada yapıldı: önce kod farkı, sonra sabotaj sayıları. Koddaki üretim değişikliği ServiceIdentityTokenAudiencePolicy.cs içinde bir sabit, bir açıklama ve bir çift satırıdır. Ana daldaki oturum iptali değişikliğiyle (PR 574) kesişim bulunmadı; gizli bilgi bulunmadı. CT, aşağıdaki sayıları işçinin sonuç dosyalarından (trx) ayrıca okudu; testleri kendisi koşmadı.

F-1 | DÜŞÜK | S-7'yi (kiracı izni ayrımı) Application takımında yalnız gerçek MongoDB testleri yakalar; bu testler ortama göre atlanabilir. Kabul kaydı ayırt eden testin koştuğunu göstersin | kapandı: Platform_client_grants_keep_tenants_apart_for_the_mdm_reference_audience son koşuda Passed, S-7'de Failed (ServiceIdentityTokenMongoTests.cs:429, Assert.False); atlanan 19 testin 15'i ServiceClientSecretOutputSinkUnixTests, 4'ü Operational; Mongo testi yok | K: CT | 2026-12-25
F-2 | DÜŞÜK | Hedef kitle listesi testi const alanlardan türetiliyor; const olmayan yeni bir hedef kitle bu testin dışında kalır. DL-1'i engellemez | açık | K: CT · Auth | 2026-12-31
F-3 | DÜŞÜK | Sabotaj tablosu koşu başına proje, filtre ve düşen test adını yazmıyordu | kapandı: işçi S-1…S-20 (S-3 ve S-15 dörder hedef kitle, toplam 26 sabotaj) için üçünü de verdi; düşen sayıları trx sayaçlarıyla aynı | K: CT | 2026-12-25

CT'nin trx'ten okuduğu son koşu (toplam / geçen / kalan / atlanan):
- Diten.AuthService.Application.Tests 3547 / 3526 / 2 / 19. Kalan iki test tabanda da kırmızı: UnixProcessObservationTests.The_proc_reader_reads_command_lines_images_and_kernel_threads ve OwnedMongoResolutionTests.The_owned_mongod_is_resolved_by_one_rule (/opt/homebrew satırı).
- Diten.AuthService.ServiceClientRegistry.Tests 201 / 201 / 0 / 0.
- Diten.AuthService.AccountKindAcceptanceHost.Tests 71 / 43 / 28 / 0; tabanda 29 kalan vardı (Windows).
- Platform seçili testler 31 / 31 / 0 / 0.

Ölçülmeyenler: güncel ana dalla birleşmiş ağaçta test; Linux koşusu (CI yapacak); canlı ortam.

sonuç: UYGUN
