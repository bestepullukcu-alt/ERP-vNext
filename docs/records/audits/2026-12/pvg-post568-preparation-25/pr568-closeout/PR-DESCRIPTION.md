## Kapsam

- PVG CT hazırlık ve kanıt dalgası: MOD-0230 DL-12/ACL/SDK devri ve AuditEvent taslakları; MOD-0231/0232 paket, sahiplik, bağımsız inceleme ve teknik hazırlık kayıtları.
- **Üretim kaynaklarında değişiklik yok.** Toplam 1.229 dosya: 1.200 `docs`, 28 `execution`, 1 ortak mimari test dosyası. `DocsPathGuardTests.cs`, geçerli HTTP(S) belge bağlantılarının yerel `docs` yolu sanılmasını düzeltir; yerel/geçersiz yolların ret senaryoları korunur.

## Doğrulama

- HEAD `f54b8fbbcc4194b59c8f88fac6aba4fde0df3b2d`: **[40/40 CI kontrolü başarılı](https://github.com/bestepullukcu-alt/ERP-vNext/pull/568/checks)**; hata, iptal ve bekleyen kontrol yok.
- [service-tests attempt 3](https://github.com/bestepullukcu-alt/ERP-vNext/actions/runs/51306263549/attempts/3): Auth kabul testi ve bağlı sonuç başarılı; diğer 38 kontrolün başarısı korundu. Paketlerin resmî ve bağımsız HIGH inceleme kayıtları PR içindedir.

PR incelemeye hazır, çakışma yok. Operasyonel kullanım açılmaz. **Merge, Beste'nin incelemesinden sonra yapılacak.**
