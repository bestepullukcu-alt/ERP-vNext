# Yerel gerçek GitHub CLI çağrısı

2026-12-24 UTC · araç hazırlığı, kod/kapı/onay izni değildir.

Doğrulanmış gerçek executable:

`C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/pvg-support-and-audit-preparation-20261224-26/cli-tool/gh-2.108.0-windows-amd64/bin/gh.exe`

Sürüm: `gh version 2.108.0 (2026-12-16)`. Executable SHA-256: `0f91a3524706cd8dd4842ba269d972952683e5380dbf73c86330195e7a6e8cab`.

Resmî arşiv: [gh_2.108.0_windows_amd64.zip](https://github.com/cli/cli/releases/download/v2.108.0/gh_2.108.0_windows_amd64.zip). Yayımlanmış SHA-256 ve API asset digest eşleşti; Windows Authenticode `Valid`, yayıncı GitHub, Inc. ZIP/exe yalnız bu dış araç klasöründe kalır; Git'e veya gelecek PR'a eklenmez.

Gelecekte CT, normal kapının çalışacağı **alt sürecin** normal ortamını koruyup bu gerçek `bin` dizinini o sürecin PATH'ine ekleyebilir. Python'da `shutil.which('gh', path=<bu gerçek bin dizini>)` bugün aynı executable'ı çözümledi; sistem/global PATH değiştirilmedi. Bu bir wrapper/shim veya REST taklidi değildir. Alt sürecin PATH seçimi gerçek CLI'ı normal `gh api` çağrılarına erişilebilir yapar; normal kapı kodu değişmez.

Örnek gelecek ortam düzeni (bu kod bu görevde çalıştırılmadı):

```python
child_env = os.environ.copy()  # Preserve the normal environment; never print it.
child_env['PATH'] = str(verified_exe.parent) + os.pathsep + child_env.get('PATH', '')
resolved = shutil.which('gh', path=child_env['PATH'])
assert resolved is not None and Path(resolved).resolve() == verified_exe.resolve()
# Run the unchanged normal tool only after its actual authority and inputs are ready.
```

Kimlik doğrulama bu alt görevde hazırlanmadı. Root, ayrıca yetkilendirilmiş mevcut süreç kimliğiyle gizli bilgiyi göstermeyen ayrı smoke check yapabilir. Token/credential/PATH dökümü, yeni login veya kalıcı auth/config değişimi yapılmaz. CLI'ın sürümünün çalışması normal approval/require/prompt kapısının geçtiği, Beste'nin onay verdiği veya kod GO olduğu anlamına gelmez.
