# R4 Parser provenance eki — yeniden ölçüm yok

Özgün PARSE-WIP-01.json SHA67a353e1b4db6b319f0cb2a728600b8dab51585ea7dcc77c2ecf1ac55f278fc9 aynen korundu. Gerçek12:13:15.5727160Z Parser.ParseFile API çağrısı PS7.6.9/hata0/fonksiyon92 verdi. Bu ayrı bir Parser child süreci değildir. Gerçek exec_command sonucu chunk6598e2 outer exit_code0 gösterdi; o komut Parser/rapor yazımı ve ardından salt kaynak Git kontrollerini içeriyordu. Dış exit0 bağı bu gerçek tool sonucundandır, sonradan ölçülmüş bağımsız Parser exit'i değildir.

Yan JSON literal cmd ve tool workdir/seçeneklerini, önceki çağrının kayıtlı girişinden tam olarak taşır. O çağrıda shell/login alanları verilmemişti. Çalışan OS sürecinin tam argv'si ve executable path'i özgün çağrıda kaydedilmedi: unknown. Araç varsayılanının iç sarmalayıcı bayraklarını veya olası UTF8 önekini tahmin ederek gerçek argv diye yazmadım.

Sonraki salt metadata okumasında mevcut tool-shell yolu C:\Program Files\WindowsApps\OpenAI.CodexPrimaryRuntime.v26-1123-915-0_26.1123.915.0_x64__3k8sg7r9htsxt\dependencies\native\powershell\pwsh.exe, SHA2562a6769a3330dc1084d0154bfde7d164ab750ca7f700f313f9d417c1be78b2233 ölçüldü (tool chunk5676ef). Bu mevcut pinned binary ile ve tarihsel R3 hostuyla eşliktir; geçmiş Parser sürecinin kaydedilmemiş path/argv'si yerine geçirilmez.

Betik kimliği Parser öncesi12:12:47.304377Z immutable WIP edinimi ve sonrası12:14:16.023250Z tüm disk/index/WIP eşliği ile aynı2ff1369e497f4ddd14afc8ba316365dd8df44c7c5ddcf598b619fdedc113fcba/104747B'ye bağlıdır. Parser içinde eşzamanlı SHA alınmadığından bu sınırlı ön/son byte tanığı olarak sunulur. Arada yazar kaynak değişikliği yapmadı. Özgün rapor/WIP/diğer hashler değiştirilmedi; Parser tekrar koşulmadı. Yeni kod/index/ref/commit, SDK/native/producer/runtime işlemi yoktur. Erken staging PROCESS-NOTE kaydı aynen geçerlidir.

Bu ek eksik metadata'yı dürüstçe açıklar; bağımsız inceleme veya CT kabulü değildir. Gerçek OS argv/path kaydını geleceğe dönük olarak düzeltmek için bu turda yeni Parser koşusu önermiyorum; kaydedilmeyen alanları unknown tutuyorum. Root WIP sonucu ve devamını bekliyorum.
