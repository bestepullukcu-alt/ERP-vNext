# Şablon — paketin süreç uyumu isteği (süreç mühendisliğine)

> Kural: `.ees/standards/module-pack.md` MP35–MP38. Bir paket için bir istek. Takım sohbeti doldurur; sahip gönderir ve
> cevabı takım sohbetine geri yapıştırır. Teknik paket (bütün satırları `teknik`) gönderilmez. Karşı taraf bu yolu kabul
> edene dek istek yalnız teslim listesi ve zip'le gider (MP38): takım sohbeti aynı teslim komutunu koşar; paket teslim
> klasörüne kayıt kimliğinin ilk yedi karakterini taşıyan adla kopyalanır (`<ID>-<kısa-ad>-<7 karakter>.md`; verilmiş dosya
> yerinde değişmez); istekte "Depo ve dal" ile "Kayıt kimliği" satırları yerine "Zip içindeki dosya: <ad>" ve "Teslim
> listesi: <handover-list-…tsv>" yazılır; karşı taraf kayıt kimliğini göremeyeceği için "Cevap biçimi"nin son satırı
> "Onaylanan dosya ve kapsam: <zip içindeki ad> · SHA-256 <değer> · yalnız süreçle uyum", yeniden incelemede "Önceki
> onayınız" satırı da o dosya adı ve SHA-256 olur. Köşeli alanlar doldurulur, açıklama satırları silinir. İlk istek "İlk inceleme",
> aynı paketin sonraki sürümü "Yeniden inceleme" biçimidir; ikisi de kendi başına yeterlidir. Uyum dökümü bir sayfayı
> geçmez (işlem başına bir satır) ve kendi özet değeriyle zorunludur.

## İlk inceleme

```text
Hedef: süreç mühendisliği (Business Process Engineering CT) · Sınıf: Internal

Konu: <MOD-nnnn> paketinin süreçle uyumu — <modülün adı>

Paket
- Depo ve dal: <depo adresi> · <dal adı>
- Yol: execution/domains/<alan>/module-packs/<ID>-<kısa-ad>.md
- Kayıt kimliği (tam): <40 karakterlik commit kimliği>
- Bağlı süreç (künyedeki business_process): <mvp>/process-<ad> · sürüm <N> · adım <X-a>–<X-b>
- Dosyanın SHA-256 değeri: <değer>
- Özet değeri, süreç kısmı (onayınızın bağlanacağı kısım): <değer>
- Uyum dökümü: aşağıdaki döküm paketin yukarıdaki kayıt kimliğindeki hâlinden araçla üretildi; özet değeri: <değer>

Uyum dökümü (adım → işlem → izin → ölçüt; işlem başına bir satır)
| Adım | İşlem (iş diliyle) | Kim (rol) | İzin anahtarı | Kabul ölçütü |
|---|---|---|---|---|
| <X-a> | <işlem> | <rol> | <izin.anahtarı> | AC-<n>, AC-<n> |
Onay durakları sizin süreç belgenizdedir; pakette her durağın karşılığı bir kabul ölçütüdür.
Pakette kapsanmayan adımlar: <adım> → <gittiği modül, ek paket ya da süreç sahibine soru> (yoksa "yok")
Açık soru sayısı: <n>
Teknik satırlar (adım taşımaz; bakılmaz): <işlem ya da AC-n listesi>

Bakmanızı istediğimiz dört madde
1. Adım eşleşmesi: süreçteki her adım pakette var mı, her işlem ve ölçüt bir adıma bağlı mı?
2. Her işlemin izin anahtarı yazılı mı; süreçteki role ve yazma düzeyine uyuyor mu?
3. Her onay durağının (onay verilmezse ne olacağı dahil), her açık senaryonun, süreçte yazılı her istisnanın ve süreç sonucunu
   etkileyen her alan ya da ek bölüm kuralının kabul ölçütü var mı?
4. Açık soru kaldı mı? Kalan her sorunun sahibi ve beklettiği dilim yazılı mı?

Yalnız sürece uyum soruluyor.

Cevap biçimi
- Sonuç: UYGUN | KOŞULLU | UYGUN DEĞİL
- Her bulgu: <adım anahtarı> · <madde no (1–4)> · <bulgu, tek cümle>
- Onaylanan kayıt kimliği ve kapsam: <commit kimliği> · yalnız süreçle uyum

Sizin kurallarınızdan anladığımız (bizim kuralımız değil; yanlışsa düzeltin)
- Cevap süresi eksiksiz teslimle başlar.
- Sessizlik onay sayılmaz.
- Onay kaydınız onaylanan kayıt kimliğini ve kapsamı ("yalnız süreçle uyum") yazar ve EES'in paket onayından ayrı görünür.
```

## Yeniden inceleme

Karşı taraf onayının süreç kısmına bağlanmasını kabul edene dek her yeni sürümde gönderilir (MP35); kabulden sonra yalnız
süreç kısmının özet değeri değiştiğinde. Değişen her adımın yalnız değişen satırı değil, o adımın bütün işlem
satırları ve ölçütleri gider; yazım değişikliği de dahildir. Bağlı süreç sürümü değiştiyse bütün adımlar yazılır.

```text
Hedef: süreç mühendisliği (Business Process Engineering CT) · Sınıf: Internal

Konu: <MOD-nnnn> paketi, yeniden inceleme — <modülün adı>

Paket
- Depo ve dal: <depo adresi> · <dal adı>
- Yol: execution/domains/<alan>/module-packs/<ID>-<kısa-ad>.md
- Önceki onayınız: <commit kimliği> · süreç kısmı özet değeri <önceki değer>
- Yeni kayıt kimliği (tam): <40 karakterlik commit kimliği>
- Bağlı süreç: <mvp>/process-<ad> · sürüm <N> (önceki: sürüm <M>; değişmediyse "aynı")
- Dosyanın SHA-256 değeri: <değer> · süreç kısmının özet değeri: <değer>
- Uyum dökümü yeni kayıt kimliğinden araçla üretildi; özet değeri: <değer>

Değişen adımlar ve o adımların bütün satırları
| Adım | Ne değişti (tek cümle) | İşlem satırları (Kim (rol) dahil) | İzin anahtarları | Kabul ölçütleri (tam metin) |
|---|---|---|---|---|
| <X-n> | <…> | <…> | <…> | AC-<n>: <…> |
Açık soru sayısı: <n>

Bakmanızı istediğimiz dört madde (yalnız yukarıdaki adımlar için)
1. Adım eşleşmesi: süreçteki her adım pakette var mı, her işlem ve ölçüt bir adıma bağlı mı?
2. Her işlemin izin anahtarı yazılı mı; süreçteki role ve yazma düzeyine uyuyor mu?
3. Her onay durağının (onay verilmezse ne olacağı dahil), her açık senaryonun, süreçte yazılı her istisnanın ve süreç sonucunu
   etkileyen her alan ya da ek bölüm kuralının kabul ölçütü var mı?
4. Açık soru kaldı mı? Kalan her sorunun sahibi ve beklettiği dilim yazılı mı?

Yalnız sürece uyum soruluyor.

Cevap biçimi
- Sonuç: UYGUN | KOŞULLU | UYGUN DEĞİL
- Her bulgu: <adım anahtarı> · <madde no (1–4)> · <bulgu, tek cümle>
- Onaylanan kayıt kimliği ve kapsam: <commit kimliği> · yalnız süreçle uyum

Sizin kurallarınızdan anladığımız (bizim kuralımız değil; yanlışsa düzeltin)
- Cevap süresi eksiksiz teslimle başlar.
- Sessizlik onay sayılmaz.
- Onay kaydınız onaylanan kayıt kimliğini ve kapsamı ("yalnız süreçle uyum") yazar ve EES'in paket onayından ayrı görünür.
```
