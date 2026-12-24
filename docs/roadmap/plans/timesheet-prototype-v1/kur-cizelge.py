"""Zaman Çizelgesi prototipini tek dosyaya kurar. Depo kökünden ya da başka yerden çalışır."""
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
# Üst çubuk, etiket, karar ve pencere biçimleri öteki prototiplerle aynıdır.
izin = oku(burasi + 'kur-izin.py')
css += re.search(r"css\+='''(.*?)'''", izin, re.S).group(1)
css += '''
/*CIZELGE*/
i.p1{background:#ebeef0;color:#4b5763}i.p2{background:#e8fadf;color:#3d7a16}i.p3{background:#fff2d6;color:#8a5a00}
i.p1:before{content:"Bugün var"}i.p2:before{content:"10 Ocak"}i.p3:before{content:"Hemen sonra"}
main{overflow-wrap:break-word}main .btn,dialog .btn{white-space:normal}.badge{white-space:normal;text-align:start}
.proto-bar .d-flex{min-width:0;max-width:100%}.proto-bar select{min-width:0;max-width:100%}details>summary{padding:.25rem 0}
.time-entry-grid .time-entry-row-label{min-inline-size:10rem}.time-entry-grid td,.time-entry-grid th{padding:.4rem .3rem}
.time-entry-day-name,.time-entry-day-holiday-name,.hnot{white-space:normal}.time-entry-day-holiday-name{max-width:6.5rem;margin-inline:auto}
.hnot{display:block;font-size:.75rem;line-height:1.25;max-width:9rem;margin:.2rem auto 0;text-align:start;overflow-wrap:anywhere}
.time-entry-day-item{flex-wrap:wrap}.time-entry-day-item-label{flex:1 1 9rem}.tnot{flex:1 1 100%}
.time-entry-picker{flex-wrap:wrap}.time-entry-picker-select{min-inline-size:0;max-width:100%}
.ismenu{position:relative}.ismenu>div{position:absolute;right:0;z-index:20;width:15rem;max-width:80vw;background:var(--bs-paper-bg,#fff);border:1px solid var(--bs-border-color);border-radius:.375rem;padding:.35rem}@media (max-width:767.98px){.ismenu{position:static!important}.ismenu>div{left:1rem!important;right:1rem!important;max-width:calc(100vw - 2rem)}}
.ismenu>div button{display:block;width:100%;text-align:start;border:0;background:none;color:inherit;padding:.4rem .6rem}
.ismenu>summary{list-style:none}.ismenu>summary::-webkit-details-marker{display:none}
.bant{border-radius:.375rem;padding:.6rem .8rem;margin-bottom:.5rem}
@media(max-width:767.98px){.ismenu>div{right:auto;left:0}}
body.tel main{max-width:375px}body.tel main .time-entry-grid-host{display:none}body.tel main .time-entry-day-view{display:block}
body.tel main .row>[class*="col-"]{flex:0 0 100%;max-width:100%}body.tel main .time-entry-layout{grid-template-columns:minmax(0,1fr)}body.tel .ismenu>div{right:auto;left:0}'''
g = oku(burasi + 'cizelge.govde.html')
hedef = burasi + 'cizelge-prototip-v1.html'
open(hedef, 'w', encoding='utf-8').write('<!doctype html><html lang="tr" class="light-style" data-bs-theme="light"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>Zaman Çizelgesi · örnek prototip</title><style>' + css + '</style></head><body>' + g + '</body></html>')
print(hedef, os.path.getsize(hedef))
