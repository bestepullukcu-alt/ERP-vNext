# MDM-0220-DL1 — aktarım kapsamı için sahip kararı (önceki Karar 2'nin yerine geçer)

tarih: 2026-11-19
karar veren: sahip, bu oturumda kendi tıklamasıyla (soru kartı)
kayıt eden: CT · Ürün ana verisi (mdm-ct-02)
yerine geçtiği: docs/records/decisions/2026-11/mdm-0220-dl1-legacy-backfill-owner-decision-01.md "Karar 2" (hiç etkinleşmemiş taslaklar DRAFT kalır; yalnız alanı kayıtlı olmayanlar aktarılır). Kayıtlar değiştirilmez; bu kayıt onu günceller.

## Durum

"Şimdilik onaylı açılsın" kararı (mdm-0220-dl1-approval-path-owner-decision-01.md, Karar 1) ile önceki kapsam çelişiyor: bugüne kadar sihirbazdan açılan şirketler belgeye açıkça Draft (1) yazıldı (oluşturma bütün belgeyi yazar). Bu değer bir onay kararı değil, varsayılandır; onay akışı hiç olmadı. Aktarım yalnız alanı kayıtlı olmayanları alırsa, sihirbazdan açılmış şirketler kayıt kodu, birim ve pozisyon alamaz, onaylanma yolu da yoktur ve canlıya çıkış durur.

## Seçenekler

1. Mevcut tüm şirketler (önerilen)
2. Yalnız etkin / askıda / arşivde
3. Önceki karar kalsın

## Karar

"Mevcut tüm şirketler (Önerilen)".

## Sonuç

- Aktarım, silinmemiş her şirketi APPROVED yazar: onay durumu alanı kayıtlı olmayanlar ve açıkça DRAFT olanlar; işletme durumundan bağımsız (hiç etkinleşmemiş taslaklar dahil).
- Açıkça SUBMITTED ya da REJECTED yazılmış kayıtlara (yalnız servis üzerinden gelebilir) dokunulmaz; sayım betiğinde raporlanır.
- Aktarım kiracı başına yine bir kereliktir (tamamlanma işareti) ve her satır için kalıcı makbuz yazılır.
- Bu karar kod, commit, push ya da dağıtım izni değildir.
