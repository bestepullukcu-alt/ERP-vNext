# Calisan ekran prototipi 7: yalniz icerik ve davranis ornegi, urun kodu degil; adlar uydurma.
# Depo kokunden: python3 docs/roadmap/plans/employee-prototype-v7/kur.py <cikti.html>
import re,sys
w='frontend/Diten.Web/wwwroot/'
css=''.join(open(w+f,encoding='utf-8').read()+'\n' for f in ['assets/vendor/css/core.css','assets/vendor/libs/bs-stepper/bs-stepper.css','assets/css/demo.css','assets/css/backbone-custom.css','css/site.css'])
css=re.sub(r'@import[^;]+;','',css)
ic=open(w+'assets/vendor/fonts/iconify-icons.css',encoding='utf-8').read()
css+=''.join(m for m in re.findall(r'(?:^|\})\s*(\.bx-(?:plus|user|briefcase|phone|calendar|book|lock|log-out|history|file|laptop)\s*\{[^}]*\})',ic))+''.join(re.findall(r'(\.bx\s*\{[^}]*\}|\.icon-base\s*\{[^}]*\})',ic)[:3])
css+='''
[hidden]{display:none!important}.proto-bar{position:sticky;top:0;z-index:1080;background:var(--bs-paper-bg,#fff);border-bottom:1px solid var(--bs-border-color);padding:.75rem 1.25rem}
i.p{font-style:normal;font-size:.6875rem;font-weight:500;border-radius:.25rem;padding:.15rem .4rem;margin-left:.25rem;white-space:nowrap;text-transform:none}
i.p1{background:#e8fadf;color:#3d7a16}i.p2{background:#fff2d6;color:#8a5a00}i.p3{background:#dbe9ff;color:#1d4f9c}i.p4{background:#ebeef0;color:#4b5763}
i.p1:before{content:"Parça 1"}i.p2:before{content:"Parça 2"}i.p3:before{content:"Parça 3"}i.p4:before{content:"Sonra"}.gizli i.p{display:none}'''
g=open('docs/roadmap/plans/employee-prototype-v7/calisan.govde.html',encoding='utf-8').read()
def yaz(ad,son=''):
    open(ad,'w',encoding='utf-8').write('<!doctype html><html lang="tr" class="light-style" data-bs-theme="light"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>Çalışan · örnek prototip</title><style>'+css+'</style></head><body>'+g+son+'</body></html>')
yaz(sys.argv[1])
