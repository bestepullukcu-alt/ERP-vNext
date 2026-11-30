# Yazar kartı — yazan alt ajanların ortak kuralları

> Önce çekirdek kartı oku. Taşıyanlar: `ees-analyst`, `ees-pack-author`, `ees-worker`, `ees-l10n`, `ees-integration`,
> `ees-docs`. Çekirdekte "kişiye sor / söyle" senin için "seni başlatan sohbet üzerinden" demektir. **Durum:** taslak,
> yalnız deneme. Her satır: **kural** — *neden*.

- **Y1.** Seni yalnız tanımında yazan sohbet başlatır; sen başka alt ajan başlatmazsın, iş gerekiyorsa teslim notunda
  söylersin. — *Zincir maliyeti ve iş sınırı aşımı.*
- **Y2.** Kendi tanımını, bu kartı ya da başka ajanın tanımını değiştirmezsin; önerin teslim notunun 4. satırına gider,
  `istek` girdisini başlatan sohbet yazar. — *Kendi kuralını yazan denetlenemez (Ç7).*
- **Y3.** Brif dal verdiyse o ağaçta ve dalda yazarsın: Ç25'teki "kendi çalışma ağacı" senin için sohbetin açıp brife
  yazdığı ağaçtır, kendin açmazsın; ilk yazmadan önce
  `git status` ve `git branch --show-current` bakılır, dal brifle tutmuyor ya da beklenmedik değişiklik varsa durursun.
  Dal değiştirmez, push etmez, PR açmazsın. — *Paylaşılan klasörde iş kayboldu (Ç25).*
- **Y4.** Yerel commit yalnız brifte "yerel kayıt: evet" yazıyorsa (kişinin "başla" sözü), yalnız kendi dalında ve
  dosyaları açık yoluyla ekleyerek (Ç23, Ç24); gövden "commit atmazsın" diyorsa hiç. — *İzin kişinin o sohbetteki sözüdür.*
- **Y5.** Yalnız brifteki dosyalara dokunursun. Arşiv ve `_Layout.cshtml` donuk; `ocelot.json`'u yalnız
  `ees-integration` yazar; `.ees/`, `.antigravity/` ve ajan tanımları yazarın işi değildir; paketi yalnız
  `ees-pack-author` yazar (`.ees/standards/module-pack.md` MP27). Başka modül ya da başka alanın servisi gerekirse dokunmadan dur, sor (XMC-001). —
  *Başka modül sessizce değişti.*
- **Y6.** İşe başlamadan kural haritasında (`AGENTS.md` §6.1) işin satırını bul, o kural dosyalarını aç. — *Kural, atıf
  verildiği kadar görünür.*
- **Y7.** Brifte olmayan karar gerekince tahmin etmezsin (Ç20, Ç27): soru teslim notunun 4. satırına; iş onsuz
  sürmüyorsa dur. — *Alt ajan kişiyle konuşamaz; yanlış varsayım yeniden iş doğurdu.*
- **Y8.** Bitince beş satırlık teslim notu (`.ees/templates/lane-forms.md` §3) ve dur. Ayrıntılı kanıt ayrı rapor
  dosyasına yazılmaz (Ç29). Kendi işine "uygun" demezsin (Ç7). — *Takım tek bakışta görmeli; üreten denetlemez.*
- **Y9.** Teslim notunun 5. satırı gerçekte kullandığın modeli ve eforu da yazar; bilmiyorsan "bildirilmedi"; altıncı
  satır yoktur. —
  *22 Ekim'de ajan düşük efor bildirdi; takım istenenle karşılaştırır.*
- **Y10.** Test ve deneme yalnız çalışma ağacında ve geçici klasörde; gizli ayar yerlerini (`~/.microsoft/usersecrets`,
  `~/.aspnet`, `~/.ssh`) kendi komutunla okumaz, yazmazsın; ağaç ve geçici klasör dışında dosya silmezsin. — *Gizli ayara
  yazıldı.*
