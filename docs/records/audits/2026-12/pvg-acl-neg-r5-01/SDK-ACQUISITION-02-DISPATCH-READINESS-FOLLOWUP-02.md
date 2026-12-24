# SDK02 kayıtlı kuyruk denetimi takip sonucu

77530 numaralı oturum ilk çalıştırıldığı işçi bağlamında bir kez yoklandı. Dış denetim işleminin gerçek çıkışı 0. İç `require --in-force` ve `validate` komutlarının gerçek çıkışları ayrı ayrı **1**.

`require`, WP-0230-DL12-SDK-ACQUIRE-02 için 59. satırda Blueprint okunamadığı için modül varlığını doğrulayamadı. Yerel origin/main profilinde PVG kaydını gördü. `validate` 64 hata ve 0 uyarı bildirdi. 58 hata Blueprint okumasına, altı hata tarihsel kabul kayıtlarının paket incelemesi bağlarına ait. Bu koşulda dağıtım durur.

05/13 özgün makbuzları ve stdout/stderr baytları ilk kesitten sonra tamamlandı. Dosyalar ayrı manifestle doğrulandı. Sonuç ilk toplu koşunun ait olduğu CT sürümü 21644690ccb953aecda1deac10b934d0f8a5ca4f için geçerlidir. Takipte kuyruk, gate veya SDK yeniden çalıştırılmadı. Önceki kesitin null değerleri korundu. İstenen efor HIGH, fiilî model/efor unknown/unmeasured.
