"""Toplantı prototipini tek dosyaya kurar. Depo kökünden ya da başka yerden çalışır."""
import os, re
kok = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
w = os.path.join(kok, 'frontend/Diten.Web/wwwroot/')
burasi = os.path.join(kok, '.tmp/prototip/')
oku = lambda y: open(y, encoding='utf-8').read()
css = ''.join(oku(w + f) + '\n' for f in ['assets/vendor/css/core.css', 'assets/css/demo.css', 'assets/css/backbone-custom.css', 'css/site.css'])
css = re.sub(r'/\*.*?\*/', '', css, flags=re.S)
css = re.sub(r'@import[^;]+;', '', css)
# Tek dosya: veri olmayan her adres (yazı tipi, resim) çıkarılır; ağ isteği kalmaz.
css = re.sub(r'url\(\s*(?!["\']?(?:data:|#))[^)]*\)', 'none', css)
ic = oku(w + 'assets/vendor/fonts/iconify-icons.css')
css += ''.join(re.findall(r'(\.bx\s*\{[^}]*\}|\.icon-base\s*\{[^}]*\})', ic)[:3]) + ''.join(re.findall(r'(?:^|\})\s*(\.bx-plus\s*\{[^}]*\})', ic))
# Üst çubuk, etiket, karar ve pencere biçimleri izin prototipiyle aynıdır.
izin = oku(burasi + 'kur-izin.py')
css += re.search(r"css\+='''(.*?)'''", izin, re.S).group(1)
css += '''
main{overflow-wrap:break-word}.minw{min-width:0}.satirli{white-space:pre-line}.ozdl dt{font-weight:500}.ozdl dd{margin-bottom:.5rem}
main .btn,dialog .btn{white-space:normal}.proto-bar .d-flex{min-width:0;max-width:100%}.proto-bar select{min-width:0}.genis{min-width:12rem;white-space:normal}.gm{flex:1 1 12rem;min-width:0;width:auto}
.badge{white-space:normal;text-align:start}.cip button{border:0;background:none;color:inherit;font-size:1rem;line-height:1;padding:0 .25rem}
details>summary{padding:.25rem 0}#fkisi>div{max-width:100%}[data-eksik]{background:#ffe9e6}
@media(min-width:992px) and (min-height:700px){.ozetk{position:sticky;top:11rem}}
.tk{display:grid;grid-template-columns:repeat(7,minmax(0,1fr));border-top:1px solid var(--bs-border-color);border-left:1px solid var(--bs-border-color)}
.tkb,.tkg{border-right:1px solid var(--bs-border-color);border-bottom:1px solid var(--bs-border-color);padding:.2rem;min-width:0}.tkb{text-align:center;font-size:.75rem;font-weight:500}
.tkg{min-height:5.5rem}.soluk{background:var(--bs-lighter,#f5f5f9)}.bu{box-shadow:inset 0 0 0 2px #696cff}.tkn{border:0;background:none;color:inherit;font-size:.8125rem;padding:.1rem .35rem}
.tkc{display:block;width:100%;border:0;border-radius:.25rem;padding:.15rem .3rem;margin-bottom:.2rem;font-size:.75rem;text-align:start;overflow:hidden;text-overflow:ellipsis;white-space:nowrap}
.hf{display:grid;grid-template-columns:repeat(7,minmax(0,1fr));gap:.5rem}.hf .tkc,.border>.tkc{white-space:normal;overflow-wrap:anywhere}.hf .btn{white-space:normal}.cizik b,.cizik>span:first-of-type{text-decoration:line-through}
@media(max-width:991px){.hf{grid-template-columns:1fr}}
@media(max-width:575px){.tkg{min-height:4rem;padding:.1rem}.tkc{padding:.1rem;font-size:.6875rem;text-align:center;text-overflow:clip}}'''
g = oku(burasi + 'toplanti.govde.html')
hedef = burasi + 'toplanti-prototip-v1.html'
open(hedef, 'w', encoding='utf-8').write('<!doctype html><html lang="tr" class="light-style" data-bs-theme="light"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>Toplantılar · örnek prototip</title><style>' + css + '</style></head><body>' + g + '</body></html>')
print(hedef, os.path.getsize(hedef))
