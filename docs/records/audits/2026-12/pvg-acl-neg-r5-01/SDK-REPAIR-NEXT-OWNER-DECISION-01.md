# Ortam: SDK edinimi için somut ayrı sahip kararı — BEKLİYOR

2026-12-03 Asia/Baku. Mevcut method03/READY/onayları geçerli; yeniden istenmiyor. Önceki sahip kararının 36. satırı “Yeni privilege/kurulum/indirme veya acceptance waiver yoktur.” dediği için yeni resmi SDK indirmesi ayrı kapsamdır. Hazırlık ve bağımsız inceleme tamamlanmıştır; indirme yapılmadı.

## İncelenebilir sonuç

Plan: `docs/roadmap/plans/pvg-sdk-repair-8.0.428-2026-12-03/PROPOSAL-01.md`. Bağımsız HIGH sonucu: `docs/records/reviews/MOD-0230/2026-12-03-pvg-sdk-repair-scope-01.md`; UYGUN, kritik0/ENGEL0/diğer0. Root sınırı: `SDK-REPAIR-SCOPE-CT-DISPOSITION-01.md`. UYGUN sonucu sahip onayı değildir.

Yalnız resmi SDK8.0.428 win-x64 ZIP'i https://builds.dotnet.microsoft.com/dotnet/Sdk/8.0.428/dotnet-sdk-8.0.428-win-x64.zip adresinden bir kez edinmek; resmi SHA512 cce1dc5cfb2c5b73ddd9d3658f6009deb85be3a58dbec44a6dfe3910bb32b044ad2fc6bb28c77aded70c73270a204d207fe790dcb82ffca6c7b42c1335b51c21 ile doğrulamak; yalnız visualization kökündeki yeni `sdk-repair-8.0.428-01` altında güvenli açma/tam envanter/eşlik kanıtı üretmek önerilir. Eski SDK ve başarısız alanlar korunur. Global PATH/registry/ACL/admin değişmez. İndirme512MiB, açılmış2GiB, giriş50000/tek dosya256MiB, en az4GiB boş alan; yeni edinim bütçesi900s/outer960s. Tek deneme, uyuşmazlık/çözülemeyen gerekli bağımlılık/kaynak farkında STOP; retry, karışık DLL veya hash istisnası yok. Asıl test ve compiler bütçeleri değişmez.

Resmi arşivde mevcut9 tool/vendor pininin,97 mevcut runtime dosyasının ve runtime deps181 girdisinin eşliği henüz ÖLÇÜLMEDİ. Başarılı eşlik varsayılmaz. Edinim sırasında SDK binary'si, `--version` dahil, çalıştırılmaz. Acquisition onayı build/test/assembly/native/Job/IPC/probe/runtime ölçümü, kabul veya V kanıtı istisnası vermez.

## Onay için önerilen tam kapsam

“SDK8.0.428 için PROPOSAL-01.md içindeki yalnız ayrı klasöre resmi indirme/doğrulama kapsamını, belirtilen yeni kaynak/bütçelerle onaylıyorum. Eski araçlar korunacak. Exact eşlik kanıtı sağlanırsa sonraki SDK yol taşımasının yalnız somut farkı ayrı işçiye paketlenecek, bağımsız incelenecek ve Root faz izniyle yapılacak. Derleme ve ölçüm ayrıca somut Root kapısı ister; V kanıtı ve kabul şartları gevşetilmeyecek.” Kısa yanıt anahtarı: `sdk-onay`.

Snapshot açıklığı: eski compile03/source03 yalnız immutable tarihsel arşiv/kanıttır. Edinim pre/post pinleri o anda geçerli donmuş9 dosyayı bağlayacak; mevcut aday source05 manifest791fb2f8734578e181b4f02011a066af460ee6119bc061e69b433ff854df66f0. Source03'e rollback yapılmaz, eski compiler sonucu aktarılmaz. İcra paketi/faz GO öncesinde current9 exact pinleri ve kaynak/boş alan/klasör yokluğu yeniden doğrulanır. Bugün yeni SDK klasörü yoktur.

## Ali'ye iletilecek soru

Ali, kullandığımız SDK17.11.2-hotfix-26528-32 içindeki vstest.console (V) sürecinin gerçek başlatma cwd'sini, miras aldığı tam ortamı ve stdin/stdout/stderr bağlarını; SDK/CLR davranışını, akış tüketimini veya tutamak ömrünü değiştirmeden kanıtlayan önceki bir yöntem var mı? Varsa exact dosya/API ve yakalama anını paylaşır mısın? Yoksa bu alanların önceki çözümde doğrulanmadığını belirtmen yeterli. D/H verileri veya sonradan değişebilen durum V başlatma kanıtı sayılmıyor.

Bu soru sahibin iletmesi içindir; Ali'ye mesaj gönderilmedi. V çalışma dosyaları ve önceki PID+StartTime örnekleri korunur; ZIP erişim veya CLR davranış doğrulaması varsayılmaz.
