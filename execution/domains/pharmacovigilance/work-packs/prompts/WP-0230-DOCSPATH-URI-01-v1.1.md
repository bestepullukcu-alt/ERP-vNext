@[.antigravity/agents/testing-agent.md]
WP: WP-0230-DOCSPATH-URI-01 · Prompt PVG-WP-0230-DOCSPATH-URI-01-P v1.1
Repository: C:/Users/epenc/Documents/Codex/2026-09-29/https-github-com-bestepullukcu-alt-erp/work/ERP-vNext-git · Branch: codex/pvg-docspath-uri-fix-12 · Expected HEAD: 74628ce43d835b3b9352c85522fe31edfaaf3781 · Worktree: C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/pvg-docspath-uri-fix-20261221-12/worktrees/guard
Risk: HIGH · §9.1 sinyalleri: modüller-arası-yazma, uyum
Görev sınıfı: yönetişim · Kapsam kaydı: docs/records/decisions/2026-12/pvg-docspath-uri-xmc-approval-2026-12-21.md
İzinli yollar: tests/architecture/TenantArchitecture.ArchitectureTests/DocsPathGuardTests.cs
Korunan yollar: .antigravity/**, AGENTS.md, services/**, frontend/**, gateway/**, scripts/**, execution/**, docs/**, .github/**, tests/architecture/TenantArchitecture.ArchitectureTests/TenantArchitecture.ArchitectureTests.csproj
Önce oku:
1. AGENTS.md
2. .antigravity/agents/testing-agent.md
3. .antigravity/rules/git-safety.md
4. .antigravity/rules/code-style.md
5. .antigravity/rules/docs-organization.md
6. .antigravity/rules/cross-module-change-consent.md
7. .antigravity/rules/multi-tenancy.md
8. .antigravity/rules/security-jwt.md
9. docs/guides/operations/control-tower-operating-card.md
10. docs/guides/operations/control-tower-sop.md
11. docs/records/decisions/2026-12/pvg-docspath-uri-xmc-approval-2026-12-21.md
12. tests/architecture/TenantArchitecture.ArchitectureTests/DocsPathGuardTests.cs
13. tests/architecture/TenantArchitecture.ArchitectureTests/TenantArchitecture.ArchitectureTests.csproj
14. docs/roadmap/plans/pvg-owner-decisions-2026-12-21/M1-05-SOURCES.json
15. docs/records/audits/2026-12/pvg-docspath-uri-fix-12/ct_guard_evidence.py
16. docs/records/audits/2026-12/pvg-docspath-uri-fix-12/BASELINE-02.json
17. docs/records/audits/2026-12/pvg-docspath-uri-fix-12/PREPARATION.md
18. docs/records/audits/2026-12/pvg-docspath-uri-fix-12/PREPARATION-02.md

Sözleşme yüzeyleri:
- API: N/A — Bu ortak test-guard bakım işi endpoint, payload, servis, Gateway veya çalışma zamanı yüzeyi değiştirmez.
- İzin: N/A — Bu iş JWT/RBAC/tenant bağlamı, izin/grant/seed veya kullanıcı yetkisi değiştirmez.
- Test: «Satırda URL bulunduğu için bütün satır atlanmaz: aynı satırdaki gerçek yanlış yerel yol yine reddedilir.» (docs/records/decisions/2026-12/pvg-docspath-uri-xmc-approval-2026-12-21.md:15)
- Sabotaj: «Mevcut korumanın negatif/pozitif regresyonları ve hedefli sabotaj kanıtı, ardından uygun mimari süit ve PR CI kontrolleri yürütülür.» (docs/records/decisions/2026-12/pvg-docspath-uri-xmc-approval-2026-12-21.md:21)

Keşif: inceleme gerekli · rapor docs/records/audits/2026-12/pvg-docspath-uri-fix-12/DISCOVERY-CANONICAL.txt@74628ce43d835b3b9352c85522fe31edfaaf3781 · sha256 203b0e9dd06a64c9b77bfc2396cd7a338372728b0068a8c84b54887ac0f82545
Keşif kararı 1: parent — Tek BULGU mevcut WP-0230-DOCSPATH-URI-01 READY bakım satırının kendisidir; ortak mevcut guard tek dosyada düzeltilir, yeni modül/FU/kimlik veya ürün paketi açılmaz. Eski fiziksel CRLF üretici raporu tarihsel kalır; yeni HEAD üzerinde Git baytlarına eş özgün LF üretici açık gerçek CT köküyle koştu. Yeni rapor hem parse_report hem üretim report_contract kaynak-sürüm kontrolünden geçti; bu normal gate yerine geçmez. Yeni keşif çalıştırma.

NE: Yalnız izinli ortak guard dosyasında, dış HTTP(S) URI içinde kalan docs yolu segmenti ile yerel depo docs yolunu ayır; aynı dosyada gerçek matcher ve mümkün olan mevcut VerifyRoot fixture akışına bağlı regresyonlar ekle. İki özgün SAP HTTPS URL'si değişmeden kabul edilmeli; gerçek yerel yasak yol yine reddedilmelidir. Gerçek normal HIGH prompt kapısı 0 ve ayrı Root CODE GO alınmadan kod veya test başlatılmaz. Bu onay yalnız ortak test koruması bakımıdır; MOD-0230 ürün dilimi veya DL-5 başlangıcı değildir.

NEDEN: PR568 phase1'daki tek hata gerçek SAP URL'lerini yerel docs/SAP_S4HANA_ON-PREMISE yolu sanan matcher'dır. Kullanıcı tek dosyalık ortak guard düzeltmesini açıkça onayladı; immutable kaynak manifesti veya kural istisnası değiştirmek bu kök nedeni çözmez. Bu bakım işi yeni ürün/modül ve operasyon yetkisi değildir.

NASIL: Önce Expected HEAD, branch, temiz işçi ağacı ve tek yazarı kendin ölç; uyuşmazlıkta dur. Mevcut Slashed/Combined/Hits/Classify/VerifyRoot ve fixture/assert akışını oku. Yalnız gerçek dış HTTP(S) URI kapsamı içindeki eşleşmeyi repo-relative eşleşmeden ayır; alan adına/SAP klasörüne/dosya adına özel allowlist veya satır bazında URL varsa tümünü geçme ekleme. URI kapsamı güvenilir değilse yerel denetimi sürdür. C# yorumları ve test isimleri İngilizce, mevcut xUnit yaklaşımı ve bağımlılıklar korunur. İşçi modeli/effort'u inherited istenir; ölçülemeyen fiilî alanlar unknown/unmeasured kaydedilir. Yerel işçi dalı push edilmez; Root'un açık işçi commit GO'su olmadan Git yazımı yapılmaz.

YAPMA: İzinli tek .cs dosyası dışındaki hiçbir repo dosyasına yazma. PVG URL veya JSON byte'larını escape/bölme/taşıma/yeniden kodlama ile değiştirme. Kural, docs-path-authority, allowlist, seal, skip, eski fixture/expectation, NuGet/csproj, services/frontend/gateway veya worker dışı dal değiştirme. Repo içinde kontrolsüz mutant bırakma, test sonucu uydurma, eski geçişi bugünkü PASS sayma, force/main push veya PR merge yapma. Normal kurulu SDK ve mevcut proje bağımlılıklarını kullan; SDK/araç veya yeni bağımlılık kurma.

DOĞRULA: Gerçek matcher üzerinden iki exact SAP URL'sinin kabulünü; bağımsız yanlış local slashed/backslash/Path.Combine yolunun reddini; aynı satır URL + ayrı yanlış yerel yolun reddini; URI gibi görünen geçersiz metnin yerel ihlali saklayamamasını ölç. Mevcut contracts sınırı, nestedDocs, authority bütünlüğü ve presence kontrolleri aynı kalmalı. Hedefli DocsPathGuardTests koşusu gerçek dotnet test komutu/exit/TRX ve actual case sayısıyla kaydedilir; kapsam ve kaynak SHA bağlanır. İzole scratch kopyasında URI ayrımını kaldırınca yeni dış-URI regresyonu RED, özgün geri gelince GREEN; yerel denetimi kaldıran veya URI var diye tüm satırı geçiren mutantta yerel/same-line regresyonu RED, özgün kaynakta GREEN olmalıdır. Derleme/restore/ortam hatası RED kanıtı değildir. Son koddan sonra mimari süit bir kez, Root'un ortak test kilidi ve ölçüm sırasıyla yürütülür; bağımsız inceleyenlerle aynı anda tam süit koşulmaz. Son kaynakta mutant kalmadığı hash/diff ile doğrulanır. Kanıtları repo dışındaki C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/pvg-docspath-uri-fix-20261221-12/evidence/worker içine yaz; gerçek test komutlarına bu dizinin TRX sonuç yolu eklenir. Önce tüm değişikliği ve mevcut fixture korumalarını denetle, sonra bağımsız incelemeye ver; bu dosya hiçbir testin önceden geçtiğini söylemez.


CT kanıt betiği: docs/records/audits/2026-12/pvg-docspath-uri-fix-12/ct_guard_evidence.py · SHA-256 ddc6f5e7cd0e43aa03cd0c28761755b92369b728a46338b30f6daf56a1a78047. Çalıştırmadan hash'i ölç; değişirse dur. Gerçek kırmızı taban BASELINE-02.json'dadır (önceki 633881dea HEAD; aynı eski guard SHA 30739a5bdd6bce0ff5b965bb21fed2f685739342641fbeddcfa8d29838510618); 1 gerçek xUnit case iki exact SAP offender assertion'ıyla kırmızıdır. Baseline-01 satır sonu hatasıydı, geçerli URI kanıtı değildir.
Hedefli komut (worker kökünden): python -B -X utf8 docs/records/audits/2026-12/pvg-docspath-uri-fix-12/ct_guard_evidence.py --repo "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/pvg-docspath-uri-fix-20261221-12/worktrees/guard" --out "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/pvg-docspath-uri-fix-20261221-12/evidence/worker/focused-final" --expect green --filter "FullyQualifiedName~DocsPathGuardTests". Beklenen: dotnet exit 0, TRX'te gerçekten çalışan bütün guard case'leri Passed; sonuç sayısı ölçülür, önceden uydurulmaz. Betik gerçek dotnet test tests/architecture/TenantArchitecture.ArchitectureTests/TenantArchitecture.ArchitectureTests.csproj -c Release --filter FullyQualifiedName~DocsPathGuardTests --logger trx;LogFileName=guard.trx --results-directory <yeni out> çağırır.
Tam mimari komut: dotnet test tests/architecture/TenantArchitecture.ArchitectureTests/TenantArchitecture.ArchitectureTests.csproj -c Release --logger "trx;LogFileName=architecture.trx" --results-directory "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/pvg-docspath-uri-fix-20261221-12/evidence/worker/architecture-final". Beklenen: exit 0 ve bütün gerçek case'ler Passed; yalnız son kodda bir kez, Root'un test kilidiyle. Başka writer veya eşzamanlı full suite yok.
Harfe duyarsız HTTP(S) şema kıyası eklenirse OrdinalIgnoreCase veya eşdeğer kültürden bağımsız kıyas kullan; gerçek Hits/VerifyRoot üzerinden tr-TR regresyonu ve kültüre bağımlı ya da büyük harfi yanlış reddeden mutantın assertion RED kanıtını ölç. Kültür değişimini finally ile geri al; xUnit paralelliğinde başka case'e kültür sızdırma. Scratch mutantlar URI dışlama, local/same-line ve Combined korumalarını gerçek assertion ile düşürmeli; derlenmeyen kod RED sayılmaz. Restore sonrası özgün kaynak SHA eşitliği ve focused GREEN ölçülür. CT ortak betiği temel runner'dır; yeni regresyon/mutant kaynak ve assertion eşlemesi ayrıca raporlanır.

Durma koşulları: Tek dosya dışı değişiklik, yeni paket/kurulum, yeni sistem veya URI mimari politikası gereksinimi, kaybolan yerel ihlal/authority/presence kontrolü, kaynak veya gate uyuşmazlığı, test/sabotajın gerçek davranışı ölçememesi, beklenmeyen kirli kaynak veya aynı test kaynağında başka writer varsa dur ve CT'ye somut kaynak/etkiyle bildir. Uygulanır kapı veya Root CODE GO yokken hazırlıktan implementasyona geçme.

Rapor formatı: Kullanılan model/effort ve ölçülemeyenleri; baş/son branch/HEAD/status; exact tek dosya diff ve SHA; URI/local/mixed-line karar mantığı; her yeni ve korunmuş regresyonun gerçek komut/exit/TRX sonucu; her scratch mutantın beklenen gerçek assertion RED ve özgün GREEN eşleşmesi; full mimari süitin koşan/koşmayan sınırı; kurulum/bağımlılık değişmediği; bağımsız inceleme için açık noktalar; varsa CT'nin açık izniyle yerel worker commit SHA'sı. Root'un birleştirmesi ve PR güncellemesi yapılmış gibi yazma.
