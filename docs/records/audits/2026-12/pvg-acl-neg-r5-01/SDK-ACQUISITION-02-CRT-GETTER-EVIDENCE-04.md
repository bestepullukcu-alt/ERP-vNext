# SDK02 — önerilen standart akış getter'ı için statik kanıt 04

**Sonuç.** Kurulu Microsoft Windows Kit başlığı, stdout için 1 ve stderr için 2 geçildiğini ve dönüşün `FILE*` olduğunu bildiriyor. Pinli x64 UCRT'nin 17 baytlık gövdesi bu iki sabit için kendi yazılabilir veri bölümündeki iki ayrı adresi döndürür. Bu, tam olarak bu imajda opak ve ödünç adres yorumunu destekler. Microsoft işlevi sürümler arasında değişebilen dahili bir ayrıntı sayıyor. [Microsoft'un dahili CRT işlevleri belgesi](https://learn.microsoft.com/en-us/cpp/c-runtime-library/internal-crt-globals-and-functions?view=msvc-170)

WP-0230-DL12-SDK-ACQUIRE-02 / MOD-0230 DL12. İşçi `/root/sdk02_source17_static_evidence_03`. İstenen Codex gpt-6.2-astra HIGH, gerçekleşen model/efor ölçülmedi. CT'nin bildirdiği R referansı 4be10a90a. Bu iş önerilen getter'a ilişkin statik araştırmadır. Mevcut izin 18 CPython / 9 CRT / 7 doğrudan kernel32 API ile sınırlıdır. Getter için çağrı veya uygulama izni verilmedi.

## Başlık ve ABI

- Arama yalnız iki standart Windows Kits 10 Include kökünün doğrudan sürüm dizinleriyle sınırlıydı. x86 Program Files altında 10.0.22621.0 bulundu. Diğer kök DirectoryNotFound döndürdü. `ucrt/stdio.h` 81489 B / SHA256 `06cbab3a501306fdd9176a00a83e5bb92ea4d7863cfd666355743527cf99edc6`, satır 13'te aynı dizindeki `corecrt_wstdio.h` başlığını içerir. İkinci dosya 75265 B / `a10bbf4667b3aada380a6b80df853f9fbddc3cc691ca57389b3b6759f119e515`.
- `corecrt_wstdio.h` 34. satırın bildirgesi `_ACRTIMP_ALT FILE* __cdecl __acrt_iob_func(unsigned _Ix);`. Satır 37–38, stdout/stderr makrolarını sırasıyla 1/2 ile bu işleve bağlar. Windows AMD64 ABI'de tek unsigned int argümanın 32 düşük biti ECX'tedir, pointer dönüşü RAX'tadır. Hedef işaretçi opaktır. Başlığın kullanılabilirliği desteklenen, sürümler arası bir ABI taahhüdü vermez. [Microsoft x64 çağrı sözleşmesi](https://learn.microsoft.com/en-us/cpp/build/x64-calling-convention?view=msvc-170)

## Pinli kısa gövde ve ömür

`C:/Windows/System32/ucrtbase.dll` 1399656 B / SHA256 `dedb7611e1abc1ff3852dcac3d4c93a048d729e25b061973b9969f22698f14ca`. PE export tablosunda tam ad bir kez bulunur, RVA `0x73DE0` .text içindedir ve forwarder aralığı dışındadır. Root'un daha önce kaydettiği ilk 32 baytın başındaki 17 bayt bu çalışmada yeniden okundu.

| Gövde ofseti | Bayt | x64 etkisi |
|---|---|---|
| +0 | 8B C1 | MOV EAX,ECX. Yazım RAX'in yüksek 32 bitini sıfırlar. |
| +2 | 48 8D 0D 57 4E 0C 00 | LEA RCX,[RIP+0xC4E57]. Sonraki RIP = imagebase+0x73DE9, dolayısıyla RCX = imagebase+0x138C40. |
| +9 | 48 6B C0 58 | IMUL RAX,RAX,0x58. |
| +13 | 48 03 C1 | ADD RAX,RCX. |
| +16 | C3 | RET. |

1 için sonuç RVA `0x138C98`, 2 için `0x138CF0`. İkisi de .data sanal sınırları içindedir. Gövdede indeks sınama, iç çağrı, heap allocation, native I/O, stream alanı okuma veya yazma yoktur. RET normal dönüş adresini stack'ten alır. Stride 88 yalnız bu imajdaki adres hesabıdır. Buradan FILE yapı boyutu veya alan layout'u türetilmedi. Kodun kendi imaj tabanına göre adres üretmesi ve yeni kaynak edinmemesi, imaj yüklü kaldığı süre içinde adresin statik depoya ait olduğunu destekler. Akışın başlatılmış, açık, yazılabilir ya da başka writer'lardan arındırılmış olduğu bu adresten çıkarılamaz. Ödünç adres için sahiplik transferi veya fclose/free anlamı yoktur.

## CPython importu ve kalan sınır

Pinli python313.dll 6142688 B / SHA256 `26026530507a7389e7892ce130e7c1753b32a2df03ec3721d45ad8c1705d40eb`. Diskteki import descriptor `api-ms-win-crt-stdio-l1-1-0.dll` içindeki getter'ı tam adla ister. ILT sıra indeksi 15, IAT slot RVA `0x2C0AE0`. Aynı isim pinli UCRT'de yukarıdaki export'u tanımlar. Diskteki bu iki uç, gelecekte loader'ın o slota gerçekten hangi işlev adresini yazdığını veya aynı canlı application-mode FILE durumunu kullandığını ölçmez. Kit başlığı ve imaj davranışının seçili x64 imzada birleşmesi, Kit sürümünün bu DLL'nin derleme girdisi olduğunu da ispatlamaz.

Önceki MS fflush belgesi opak bir stream işaretçisi alan public flush işleminin sözleşmesini açıklar. Getter'ın kendisi için Microsoft'un dahili sınıflandırması geçerlidir. Hiçbir pointer veya stream içeriği dereference edilmedi; kod yüklenmedi, çağrılmadı veya derlenmedi. Yeni web sorgusu/gövdesi 0/0. Yerel header, mevcut Microsoft HTML/HTTP receipt ve disk PE okuması yeterliydi. Tüm dosya ve kaynak pinleri `SDK02-CRT-GETTER-EVIDENCE-04/FILES-MANIFEST-04.json` üzerinden izlenebilir. Bu rapor Source17/SCOPE incelemesi, yeni yetki, GO veya çalışma zamanı sonucu vermez.
