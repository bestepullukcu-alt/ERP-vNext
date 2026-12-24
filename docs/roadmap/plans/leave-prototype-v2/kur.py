import re
w='frontend/Diten.Web/wwwroot/'
css=''.join(open(w+f,encoding='utf-8').read()+'\n' for f in ['assets/vendor/css/core.css','assets/css/demo.css','assets/css/backbone-custom.css','css/site.css'])
css=re.sub(r'/\*.*?\*/','',css,flags=re.S)
css=re.sub(r'@import[^;]+;','',css)
# Tek dosya: veri olmayan her adres (yazı tipi, resim) çıkarılır; ağ isteği kalmaz.
css=re.sub(r'url\(\s*(?!["\']?(?:data:|#))[^)]*\)','none',css)
ic=open(w+'assets/vendor/fonts/iconify-icons.css',encoding='utf-8').read()
css+=''.join(re.findall(r'(\.bx\s*\{[^}]*\}|\.icon-base\s*\{[^}]*\})',ic)[:3])+''.join(re.findall(r'(?:^|\})\s*(\.bx-plus\s*\{[^}]*\})',ic))
css+='''
[hidden]{display:none!important}.proto-bar{position:sticky;top:0;z-index:1080;background:var(--bs-paper-bg,#fff);border-bottom:1px solid var(--bs-border-color);padding:.75rem 1.25rem}
@media(max-width:991px),(max-height:700px){.proto-bar{position:static}}
i.p{font-style:normal;font-size:.6875rem;font-weight:500;border-radius:.25rem;padding:.15rem .4rem;margin-left:.25rem;white-space:nowrap;text-transform:none}
i.p1{background:#e8fadf;color:#3d7a16}i.p2{background:#fff2d6;color:#8a5a00}i.p3{background:#ebeef0;color:#4b5763}
i.p1:before{content:"Parça"}i.p2:before{content:"Hemen sonra"}i.p3:before{content:"Sonra"}
.karar{font-size:.6875rem;font-weight:600;border:1px dashed #6a3fc4;background:#f3edff;color:#5a2fb4;border-radius:1rem;padding:.2rem .6rem;white-space:nowrap}
.karar:hover{background:#e4d8ff}button:focus-visible,summary:focus-visible,.table-responsive:focus-visible{outline:2px solid #5a2fb4;outline-offset:2px}
.gizli i.p,.gizli .karar,.gizli .gelecek{display:none!important}
dialog{border:0;padding:0;background:var(--bs-paper-bg,#fff);color:inherit;overflow-x:hidden;overflow-y:auto}dialog::backdrop{background:rgba(34,48,62,.5)}
dialog.yan{margin:0 0 0 auto;width:min(480px,100vw);max-width:100vw;height:100dvh;max-height:100dvh}
dialog.orta{margin:auto;width:min(520px,calc(100vw - 2rem));max-height:calc(100dvh - 2rem);border-radius:.5rem}
.ozet{background:var(--bs-lighter,#f5f5f9);border-radius:.5rem}.haric{max-height:9rem;overflow:auto}.deneme{border:1px dashed var(--bs-border-color);border-radius:.5rem;padding:.5rem .75rem}
.kucuk>div{display:flex;justify-content:space-between;gap:1rem}.kucuk dt{font-weight:400}.kucuk dd{margin:0;font-weight:500}
dd{overflow-wrap:anywhere}#mesaj:focus{outline:0}summary{cursor:pointer}
.kisiler{max-height:18rem;overflow:auto}.kendi{display:inline-block;min-width:11rem;max-width:16rem;white-space:normal}#yyarim .btn{white-space:normal}'''
g=open('.tmp/prototip/izin.govde.html',encoding='utf-8').read()
open('.tmp/prototip/izin-prototip-v2.html','w',encoding='utf-8').write('<!doctype html><html lang="tr" class="light-style" data-bs-theme="light"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>İzin · örnek prototip</title><style>'+css+'</style></head><body>'+g+'</body></html>')
