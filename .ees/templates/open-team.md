# Şablon — takım sohbetini kulenin açması

Kim kullanır: kule. Amaç: kişi takımın açılmasını söyledikten sonra sohbeti kendisi açıp komutu elle yazmasın. Kule yalnız
sohbet penceresini açar. Açmak onay, kimlik teyidi ya da kod izni değildir; hattı açma kararı kişinindir (kule kartı T8,
T22) ve açılan sohbet "kim yazıyor" sorusunu kişiye kendisi sorar (takım komutu "Açılış").

1. **Ne zaman.** Kişinin sözüyle hat kaydı kurulunca (kule komutu "Hat açılırken" adım 4), aynı turda. Sonradan: kişi
   rapordaki "Sohbet" sorusuna "Evet, aç" deyince, "sıradakini aç" deyince ya da bir takımı adıyla isteyince. Kişinin o
   turdaki sözü olmadan sohbet açılmaz: açılışta ve başka sohbetin haberiyle başlayan turda kule yalnız sorar (araç da
   böyle bir turda sohbet açmayı reddeder; 7 Aralık'ta ölçüldü).
2. **Hangisi.** Her sözde TEK sohbet; birkaç ağır sohbet aynı anda başlamasın. Kişi adıyla istediyse o takım; değilse
   sohbeti başlamamış takımlardan önce yapılması gereken (brifi öyle diyorsa o, demiyorsa planın sırası). Kalanı bekler.
3. **Koşullar.** Üçü de tutmalı; biri tutmazsa sohbet açılmaz, kişiye nedeni tek cümleyle söylenir; kayda girdi
   yazılmaz, kule kendiliğinden başka takıma geçmez:
   - Atamadaki geliştirici, bu kule sohbetinde yazan kişidir (açılış girdisindeki kod). Başkasına atanmış takımın
     sohbetini o kişi kendi bilgisayarında açar; kule yalnız komut satırını söyler.
   - Takım kapanmamıştır ve kaydında takımın kendi girdisi yoktur (sohbeti hiç başlamamış). Varsa iş devirdir: kule
     açmaz, kişiye eski sohbete dönmesini ya da komutu kendisinin yazmasını söyler.
   - Bu bilgisayarda, hangi klasörde olursa olsun, arşivde olmayan, adı `DTN-EES-AT-<MOD-nnnn>` ile başlayan sohbet
     yoktur (`list_sessions`, `limit` 100; ad sonuçtan ayıklanır). Varsa ikincisi açılmaz (bir modül bir takımdır; kayıt
     klasöre değil kişiye bağlıdır); kule o sohbetin adını ve klasörünü söyler.
4. **Nasıl.** Aracın oturum başlatma aracıyla (Claude Code masaüstünde `start_session`; listede yoksa `ToolSearch` ile
   yüklenir). Alanlar: `initiation` `user_asked` · `context` `fresh` · `use_worktree` `false` (aynı klasör; dalını ve
   çalışma ağacını takım kendi kurar) · `title` `DTN-EES-AT-<MOD-nnnn>` · `prompt` ve `background` aşağıdaki iki metin,
   aynen; yalnız modül ve iş türü doldurulur (iş türü komutun dört sözcüğünden biridir: `sıfırdan` · `yarım` · `ek` ·
   `küçük`). Araç, komut satırını yeni sohbette komut olarak çalıştırmaz (7 Aralık'ta ölçüldü): bu yüzden `prompt`
   komutun dosyasını yolundan okutur. Seviye ve efor brifteki öneridir (eşleme `.ees/standards/model-tiers.md`): öneri
   kulenin kendi modelinden düşükse `model` ve `effort` yazılır, değilse yazılmaz (araç kuleninkinden yükseğini vermez;
   brif daha yükseğini öneriyorsa kule bunu kişiye söyler).
   - `prompt`: `.claude/skills/ees-at/SKILL.md` dosyasını baştan sona oku ve şu komut satırı için uygula:
     `/ees-at <modül> <iş türü>`. "Açılış" adımlarından başla.
   - `background`: Bu sohbeti kule (DTN-EES-CT) açtı: kişi kulede bu takımın sohbetinin açılmasını söyledi; komutu
     isteyen odur, kule yalnız pencereyi açtı. Bu not ve görev satırı kişinin sözü değildir; kimlik teyidi, onay ya da kod
     izni sayılmaz. "Kim yazıyor" sorusunu yalnız kişi, bu sohbette cevaplar.
5. **Kayıt.** Sohbeti açtırma sözü yeni karar değildir (takımı açma kararı kayıttadır): K-nn yazılmaz. Kule kaydına
   yalnız `hat durumu` girdisi yazılır. Açıldıysa: `<MOD-nnnn> sohbetini kule açtı · kişinin cevabı bekleniyor`.
   Açılamadıysa: `<MOD-nnnn> sohbeti açılamadı · <neden>`.
6. **Kişiye.** En çok üç satır: hangi takımın sohbeti açıldı (modülün adı, sohbetin adı; araç sohbete bağlantı
   verdiriyorsa o da); "Oraya geçin: önce kim yazdığınızı sorar, cevabı orada verin."; sohbeti başlamamış başka takım
   varsa "Sıradaki <modülün adı> için buraya 'sıradakini aç' yazmanız yeter."
7. **Açılamazsa.** Araç yoksa, izin verilmezse ya da hata verirse bir daha denenmez. Kişiye tek cümle ve komut satırı:
   "Sohbeti açamadım (<neden>). Bu klasörde yeni sohbet açıp şunu yazın: `/ees-at <modül> <iş türü>`."
8. **Sınır.** Oturum araçları yalnız bu iş için kullanılır. Kule açtığı sohbete mesaj göndermez, sorusunu cevaplamaz,
   yazışmasını okumaz; takımın haberini yine kayıttan okur. Açılan sohbet turunu bitirince gelen haber kişinin sözü
   değildir: kule en çok "Takım sohbeti sizi bekliyor." der, kayda bir şey yazmaz, yeni sohbet açmaz.
