# GitHub biçimi — canlıya geçişte onay, kabul ve kayıt

> **Durum: YÜRÜRLÜKTE DEĞİL.** Deneme sürerken hiçbir şey GitHub'a gitmez (Ç23, L30). Bu dosya canlıya geçişte, düzenin
> sahibinin sözüyle yürürlüğe girer; o gün kartlardaki "denemede" cümleleri bu dosyaya göre düzeltilir
> (`.ees/standards/ees-change.md` yolu). Bu dosya gönderme, birleştirme isteği ya da ayar değişikliği izni vermez.
> Dayanak: sahibin 18 ve 25 Kasım 2026 kararları. Örnekler Legal Entity (MOD-0220) içindir; kimlikler uydurmadır.
> Her satır: **kural** — *neden*. PR = birleştirme isteği.

## 1. Onay ve kabul
- **G1.** Paket ve her dilim ayrı PR'dır; paket PR'ı ana dala girmeden kod yazılmaz. — *Ölçüt kapsamı kontrolü paketi ana
  dalda arar; paket ve kod aynı PR'da gelirse CI kırmızı olur.*
- **G2.** "Onayla" ve "Kabul" kişinin takım sohbetindeki sözü olarak kalır. PR'ı, onu açmayan ve onaylayanlar listesinde
  olan ikinci kişi onaylar ve birleştirir; ajan hiçbir zaman (Ç5, Ç6). — *GitHub, PR'ı açan hesabın onayını saymaz.*
- **G3.** Riskli pakette ikinci yetkilinin sözü paket PR'ının onayıdır; o gelene dek riskli adımı taşıyan dilimler bekler
  (MP33, MP34). — *Sözün bugün yazılı bir yeri yoktu.*
- **G4.** Kabul mesajına üçüncü seçenek eklenir: "Kabul ve PR aç". Bu söz yalnız o dilimin o kayıt kimliği için gönderme ve
  PR izni sayılır; başka her gönderme ayrı söz ister (Ç23). — *Tek sözde iki iş; izin genişlemez.*
  Örnek: "DL-1 · Kabul ve PR aç" → `lane/mod-0220-legal-entity-dl1 @ 3f2a9c1` gönderilir, PR açılır.
- **G5.** Onaylayanlar listesi var olan `execution/approvals/approvers.tsv` ve `.github/CODEOWNERS`'tır; yeni liste açılmaz.
  — *İki liste iki doğru üretir.*
- **G6.** Süreç, plan, ek ve taslak için PR yoktur: belge depoya girmez (`.ees/standards/inbox.md` IB1). Sahibin
  "geçerli"si sohbette söylenir; planlama kaydına yalnız belgenin adı, sürümü ve SHA-256'sı yorum olarak yazılır.
  — *Depo herkese açık; oraya giren dışarıya açıklanmış sayılır.*

## 2. Göndermeden önce ve sonra
- **G7.** Göndermeden önce takım `origin/main..<kayıt kimliği>` aralığında ad ve sır taramasını koşar
  (`python3 scripts/scan_added_lines.py --base origin/main --head <kimlik>`; ad taraması planlama komutundaki gibi);
  "uyarı" sıfır değilse gönderilmez. Yerel geçmişteki yanlış satırın temizliği kişinin kararıdır. — *Depo herkese açık;
  gönderilen geri alınamaz.*
- **G8.** CI kırmızısı bir kez düzeltilir (Ç16), sonra karar kişinindir; ana dalda da kırmızı olan test tur sayılmaz
  (`scripts/known_failures.py`). — *Yeni bir tur sınırı gerekmez.*
- **G9.** Birleşmeden sonra takım kaydın ana dalda olduğunu ölçer (`git merge-base --is-ancestor <kimlik> origin/main`,
  derinlik parametresiz fetch'ten sonra) ve kayda yazar. — *Ölçülmeden "birleşti" denmez.*
- **G10.** PR açıklaması var olan şablonladır (`.github/pull_request_template.md`). — *Şablon var.*

## 3. Kayıtların yeri
- **G11.** Kayıt klasörünün yerini GitHub iş kayıtları (issue) alır: takım başına bir kayıt (etiket `ees-lane`, başlık
  `<birim> · <ID> · <modül adı>`), tek kule kaydı (`ees-ct`), bir planlama kaydı, takımı belli olmayan istek başına bir
  kayıt (`ees-request`). Girdiler aynı tek satır biçiminde yorumdur; yazarı hesap kanıtlar; "atanan" alanı kullanılmaz.
  — *Sahibin 18 Kasım kararı.* Örnek: LE takımı `takım: · durum · …` satırını kendi iş kaydına yorum olarak yazar.
- **G12.** MVP bir kilometre taşıdır (milestone); takımın iş kaydı ona bağlanır. — *Liste kayıtta, ilerleme GitHub'da.*
- **G13.** Deneme kayıtları taşınmaz: geçişte kule açık her takımın iş kaydına tek özet yorum yazar (atama, brif yolu,
  dal, son durum), önce ad ve sır taraması; deneme klasörü depo dışında arşiv kalır. — *Ham kayıt depoya girmez (Ç21).*
- **G14.** Bekleme kancası "bekliyor"u takımın iş kaydına yazar; bildirimi GitHub gönderir. — *Sahibin 18 Kasım kararı;
  denemede kanca yerel takım kaydına yazar (`scripts/ees/wait_hook.py`).*
- **G15.** Raporun ilk satırı kulenin "deneme" mi "canlı" mı olduğunu tek sözcükle söyler; "Son haber" sütunu dalın son
  değişiklik saatini de gösterir (`git log -1 --format=%ci <dal>`). — *Kule komutundan buraya taşındı; deneme ile canlı karışmasın.*

## 4. Başka bilgisayar ve geçişte sorulacaklar
- **G16.** Başka bilgisayardaki takım aynı komutla, kendi `~/.config/ees/paths`'iyle çalışır; kaydı `gh issue view` ile
  okur. Durdurma T34'teki gibidir: kule "durdurma istendi"yi iş kaydına yazar, oturumu o bilgisayardaki kişi durdurur
  ve yazar. — *Kule başka bilgisayardaki oturumu durduramaz.*
- **G17.** Geçişte sahibe sorulur, bu dosya karar vermez: başka kişiye devirde önceki kararların geçerliliği (T13);
  kayıt kaybında kurtarma; ana dal koruması (ayarı sahip yapar); zorunlu CI taraması ve gönderme koruması; `AGENTS.md`,
  `CLAUDE.md` ve eski düzenin kapanışı (`.ees/standards/old-system-map.md`). — *İzin ve ayar kişinindir.*
- **G18.** Ana dal kancası her kopyada bir kez kurulur; kuran kişidir: `python3 scripts/ees/git_hooks.py install`. Takım
  açılışta `python3 scripts/ees/git_hooks.py check` koşar; sonuç "TAMAM" değilse satırı kişiye aynen verir ve kanca
  kurulmadan kayıtlı değişiklik yapmaz. — *Sahibin 26 Kasım kararı: komut freni metni okur, kanca kayıt anında git'e
  sorar; ikisi birlikte iki ağdır. Kanca yalnız `git commit`'i tutar; `--no-verify` onu atlar, fren bunu ajan için reddeder.*
