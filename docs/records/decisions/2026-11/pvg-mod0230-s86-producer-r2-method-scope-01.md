---
module: MOD-0230
work_packages: WP-0230-S86-PRODUCER-01-R2
status: decided
decision_date: 2026-11-25
decision_owner: PVG Control Tower
decision_kind: early-method-reassessment-and-bounded-correction
authorization_reference: docs/records/decisions/2026-11/pvg-mod0230-s86-verification-approval-01.md
authorization_scope: same-approved-v3-single-producer-five-binding-corrections
new_human_approval_claimed: false
operational_runtime_authorized: false
publication_authorized: false
---

# S-86 üreticisi — erken yöntem kararı ve R2 kapsamı

Kullanıcının doğrudan onaylı v3 kapsamı sürer: CT paketler/yönetir, ayrı yazar tek kanıt betiğini düzeltir, başka inceleyen ve ölçücü doğrular. Bu kayıt yeni insan onayı değildir. M `22d30cc75b75215c6efc3094cebe0ef9c0c470b6`, tree `4065b3e81dc01e8db8c4be608ad0c9fd5888aeb5`, rev22 pack SHA `d20813b2a4290bc299d29c4c72fbb7c64c095908294213b820533e6fafeafd0b` değişmez. Gerçek yeni fetch origin/main'i yine `85e3b1eeca0e04c8089604cb04f85c1227b2c7a8` verdi.

## Yeniden değerlendirme ve karar

İlk P `f916846ffc897187b02e995588ba699e0dde62a3` ve R1 P′ `b0d409fa7cc26e9606a326c3075ef05c7b03c015` iki başarısız teslimdir. İlk P 4 HIGH/3 MEDIUM, P′ 2 HIGH/2 MEDIUM grupta beş eksik nedeniyle statik incelemede reddedildi. P′'de özgün1/5/7 kaynakta kapalı, 2/3/4/6 kısmi. İki ayrı rework teslimi yaşandığı iddia edilmiyor. SOP§28.2 iki ardışık rework turunu, kart Y3 daha genel iki turu söyler; mekanik `ct_queue.py` n>=3'te reassessment kaydı ister. R2'nin mekanik muafiyeti tek başına anlamsal GO değildir. CT, tekrar eden kanıt/yaşam döngüsü bağları için **erken gönüllü yöntem değerlendirmesi** yaptı ve bu kayıtta karara bağladı.

Bağımsız yöntem inceleyeni `/root/pvg_s86_method_reassessment`, yazardan ayrıdır. Rapor `docs/records/audits/2026-11/pvg-s86-producer-r2-dispatch-01/METHOD-REASSESSMENT.md`, dış özgün SHA `b172aa7856e67dcc3fcb51a8c290727778fc52dd85aed41d07d366392025f94d`; root tamamını okudu. İstenen inherited/high, fiilî unknown. CT P′ ilgili kaynaklarını ve yazarın bütün bulguları kabul eden beşli yanıtını ayrıca karşılaştırdı. Tek öneri benimsenir: **aynı native PS1 ve v3 yeterli; aşağıdaki beş dar edinim→saklama→offline karar bağı tamamlanacak**. PowerShell'in yetersizliği veya yeni mimari/yardımcı ihtiyacı gösterilmedi. Kök neden, zorunlu kanıt anlarının ve canlıda bilinen alanların offline'a eksiksiz taşınmamasıdır. Sadece kod satırı eklemek veya parse0 bu nedeni kapatmaz.

## Beş kapanış; tek izinli dosya

Tek yazma yolu `docs/records/audits/2026-11/pvg-s86-rev22-verification-01/scripts/measure-native.ps1`. Aşağıdaki alan isimleri zorunlu yeni dış şema değil, gerçek somut bağ gerekliliğidir. Ayrıntılı matris bağımsız yöntemde ve özgün R1 yazar yanıtındadır.

1. **Normal stop kimliği:** yaşayan normal API/Gateway host'u kapatmadan hemen önce aynı sahipli handle'ın taze PID/start/CIM ve atanmış port + owned PID'nin tüm TCP listener örneğini sakla; child/UTC/stop/exit sırasına ve offline kimlik/loopback/owner kararına bağla. Son HTTP örneğini tekrar kullanma. Ölçüm arızası kanıtı düşürür; erken metadata arızasında eldeki handle ile güvenli temizlik yine sürer. Zaten çıkmış hızlı-ret çocuğuna sahte yaşayan örnek yazılmaz.
2. **İlk hata/cleanup ayrımı:** ilk gerçek assertion/kod/aşama bir kez korunur; stream içerik hatası genel cleanup etiketine çevrilmez. Gerçek stop/stream/port arızası ayrıca tutulur, eski ilk hatayı ezmez. İlk ham deneme korunur, hassas değer yazılmaz, sonraki şerit ilerlemez.
3. **Host cwd/rota kaynağı:** API cwd gerçek M kökü, Gateway cwd gerçek M/gateway/Diten.ApiGateway olarak kalır; canlı ve offline aynı beklenen rol/yol kararını kullanır. Göreli ocelot bu doğrulanan dizinden M kaynağına bağlanır. Yanlış veya eksik host cwd, başka yerdeki doğru ocelot okunarak kabul edilmez. Raw dosya/Git-LF kimlikleri karıştırılmaz.
4. **Ret TCP örnekleri:** sayaç yerine her gerçek sorgunun zaman/sıra/child PID-start/kapsam/başarı/satır dizisi korunur. Atanmış5000/5011 ve owned PID kapsamı; gerçek boş sonuç ile sorgu arızası ayrılır. Offline aynı iddia bu örnekleri ve varsa sayacın türetilmesini inceler. İlk dolu/hatalı örnek başarısız denemede durur. Polling araları için sürekli yokluk iddiası yoktur.
5. **4c özel gizlilik bağı:** gerçekten oluşturulup ilgili çocuğa verilen biçimsiz referansın yalnız uzunluk/SHA tanığı, case/child ve iki tam özgün stream hash/boy bağı saklanır. Offline aynı özel değeri iki tam logda, parça sınırında da kaçırmadan tarayabilir. Eksik tanık/akış veya sızıntı STOP; ham referans yayımlanmaz. Dört mevcut auth sentinel ve AC yüzeylerinin genel taraması korunur. Doğru senaryolar4a–4c'dir.

Kaynakta kapanan1/5/7 ve özgün v3'ün diğer bütün koşulları regresyona karşı korunur. Yeni AC, ürün davranışı veya şerit eklenmez. Yeni helper/OS/WSL/SDK/package kurulumu, indirme, ürün/test/helper/guard/ledger/CI/ocelot/pack/domain ve eski kanıt değişikliği yok. Bu dar dosya yeterli değilse CT'ye somut kapsam ihtiyacı bildirilir; sessiz genişleme yok.

## Ayrı execution ve kapılar

Y1 uyarınca asıl WP ve R1 terminal REWORK kalır, eski P/P′ ve bütün ham raporlar korunur. Yeni gerçek `WP-0230-S86-PRODUCER-01-R2`, asıl kimlik ve R1'e bağımlı **neden: kod** düzeltmesidir. Bu karar kapsamı ve erken yöntem konusunu çözer; dağıtım kapısı değildir. Yeni DoR/keşif/kaynak paketi, yazardan ayrı HIGH prompt incelemesi ve gerçek normal require/PQG0 olmadan işçi başlamaz.

Yazar kendi ayrı R2 dalında yalnız bu dosyayı değiştirebilir, yalnız Parser.ParseFile ve tam diff/byte/kapsam ölçümü yapar, açık tek yolla stage ve tam staged denetimden sonra **bir normal yerel commit** oluşturup durur. Bu önceki açık tek-dosyalı yerel commit sınırının aynı kullanıcı onayında devamıdır; S99 işçi dallarına genelleştirilmez. Eski P′ dal/ref korunarak mevcut temiz worktree yeni R2 dalında kullanılabilir; CT yalnız yönetim kaynaklarını hazırlar, kodu yazmaz.

Yeni sabit P'nin tamamı bağımsız statik UYGUN alınca aynı SHA'da gerçek iki tarihsel kaynak reddi ve dört tek değişkenli ret ölçülür. Sonra sabit runtime talimatı ve bağımsız kaynak/yalıtım/port kontrolleriyle v3'ün beş E3/bir yalnız Options E4 koşusu yapılabilir. Yazar kendi üreticisini çalıştırmaz. Bu karar yeni altı RED, GREEN, acceptance veya tam kuyruk geçişi değildir. Altı tarihsel ACCEPTED ve parent DL12 IN_PROGRESS sürer. Push, yeni PR/main merge ve yayın yetkisi yoktur.
