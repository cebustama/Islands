"""Monta index.html: plantilla del skill capturar + cuerpo.html + lab.js + respuestas."""
import json,re,pathlib
S=pathlib.Path(r'C:\Users\cebus\.claude\skills\capturar'); A=pathlib.Path(__file__).parent; r=lambda p:p.read_text(encoding='utf-8')
T=r(S/'plantilla-wrapped.html'); css=re.search(r'<style>(.*?)</style>',T,re.S)[1]; js=re.findall(r'<script>(.*?)</script>',T,re.S)[-1]
css=css[css.index('*{box-sizing'):]
root='''
:root{--display:"Barlow Condensed","Arial Narrow",sans-serif;--body:"Barlow",system-ui,sans-serif;--mono:"Barlow",system-ui,sans-serif;
 --bg:#e4d3b0;--surface:#f6ecd6;--surface-2:#ead9b8;--line:#c9b185;--fg:#22180d;--muted:#655236;--ember:#a63d12;--ember-ink:#fff4e4;--teal:#17604a;--warn:#7a4a00;--agua:#b07a3c;--roca:#5b4a38;--rs-hi:#e9a23b;color-scheme:light}
@media (prefers-color-scheme:dark){:root:not([data-theme="light"]){--bg:#17120b;--surface:#241c12;--surface-2:#33281a;--line:#54432c;--fg:#f3e8d2;--muted:#bda985;--ember:#f0894a;--ember-ink:#1d0f05;--teal:#7fcfae;--warn:#ecc06a;--agua:#9a6a34;--roca:#463a2d;color-scheme:dark}}
:root[data-theme="dark"]{--bg:#17120b;--surface:#241c12;--surface-2:#33281a;--line:#54432c;--fg:#f3e8d2;--muted:#bda985;--ember:#f0894a;--ember-ink:#1d0f05;--teal:#7fcfae;--warn:#ecc06a;--agua:#9a6a34;--roca:#463a2d;color-scheme:dark}
'''
extra='''
.eyebrow,.yours h3,th,.tag{text-transform:none!important;letter-spacing:0!important}.eyebrow,.yours h3{font-size:15px;font-weight:600}.tag,th,.bar .src{font-size:13px}
h1,h2{font-weight:700}.prop h3{margin:0;font:700 22px/1.15 var(--display)}.prop{border-top:1px solid var(--line);padding-top:16px;display:grid;gap:8px}
figure{margin:0}figure img{width:100%;height:auto;display:block;border-radius:6px}figcaption{font-size:14px;color:var(--muted);margin-top:6px}
.gal{display:grid;grid-template-columns:repeat(auto-fill,minmax(min(170px,100%),1fr));gap:12px}
.si,.medio,.no{display:block;font-size:14px}.si{color:var(--teal)}.medio{color:var(--warn)}.no{color:var(--ember)}
code{font-size:.92em;overflow-wrap:anywhere}.t{font:600 16px var(--body);fill:var(--fg)}.t.e{fill:var(--ember)}
.lab{display:grid;gap:12px}.lab canvas{width:100%;display:block;border-radius:6px}.lab label{display:grid;grid-template-columns:1fr auto;font-size:15px;font-weight:600}.lab input{grid-column:1/-1;width:100%;height:32px;accent-color:var(--ember)}
.read{display:grid;grid-template-columns:repeat(auto-fit,minmax(110px,1fr));gap:10px}.read b{display:block;font:700 27px/1.1 var(--display)}.read span{font-size:14px;color:var(--muted)}.read p{grid-column:1/-1;font-size:15px}
.pre{display:flex;flex-wrap:wrap;gap:8px}.pre button{font:600 15px var(--body);min-height:44px;padding:6px 14px;border:1px solid var(--line);border-radius:6px;background:var(--surface-2);color:var(--fg);cursor:pointer}.pre button[aria-pressed=true]{background:var(--ember);color:var(--ember-ink)}
@media(max-width:640px){#tabla table,.card table{min-width:560px}.card table.cr{min-width:0}.cr td{padding:8px 5px;font-size:14px}}
'''
D='anoto el paso en el diseño de hidrología (Hydrology_Module_Design.md) con su regla, su mando y sus pruebas, y le preparo el arranque. No programo nada hasta que abras esa sesión.'
items=[dict(sel='#p1',tipo='decide',id='narrows',titulo='1. Narrows',accion=D),
 dict(sel='#p2',tipo='decide',id='pozas-contracorriente',titulo='2. Rápido, poza y contracorriente',accion='lo anoto en el diseño de hidrología como paso posterior a la 1, y leo antes Kusack 2024. Sin código.'),
 dict(sel='#p3',tipo='decide',id='aldea-del-rapido',titulo='3. El pueblo donde se corta el río',accion='añado la regla «fin de lo navegable» a la guía de asentamientos de mundo-islas, marcada como propuesta aceptada.'),
 dict(sel='#p4',tipo='decide',id='vado-temporada',titulo='4. El vado tiene temporada',accion='lo anoto en el diseño de hidrología como paso independiente, con la prueba de las dos cuencas. Sin código.'),
 dict(sel='#p5',tipo='decide',id='islas-de-rio',titulo='5. Islas de río',accion='lo anoto en el diseño de hidrología junto a los trenzados que ya estaban en la cola. Sin código.'),
 dict(sel='#p6',tipo='decide',id='canon-submarino',titulo='6. Cañón submarino',accion='lo apunto como idea sin orden en el diseño de hidrología.')]
html=f'''<!DOCTYPE html><html lang="es"><head><meta charset="utf-8"><title>El río en la garganta</title>
<meta name="claude:search" content="Baraja de tarjetas sobre el río Congo: qué rasgos definen un río, cuáles representa ya un generador de mundos y cuáles faltan. Incluye una sección del río interactiva a escala real, contraste con fuentes, galería y seis propuestas para aceptar o rechazar.">
<meta name="viewport" content="width=device-width,initial-scale=1,viewport-fit=cover">
<link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Barlow+Condensed:wght@600;700&family=Barlow:wght@400;600;700&display=swap">
<style>{root}{css}{extra}{r(S/'respuestas.css')}</style></head><body>
<div class="wrap"><div class="bar"><div class="src">Planet Proof, «Exploring The Deepest River On Earth» · 27:43 · 12-dic-2026 · <a href="https://youtu.be/CuGhtOVahYw">ver el video</a></div>
<div class="nav"><button id="prev" type="button" aria-label="Tarjeta anterior">←</button><span class="count" id="count"></span><button id="next" type="button" aria-label="Tarjeta siguiente">→</button></div></div>
<div class="deck" id="deck" tabindex="0" aria-label="Tarjetas del resumen">
{r(A/'cuerpo.html')}
</div><div class="dots" id="dots" aria-label="Ir a una tarjeta"></div></div>
<script>window.RS={json.dumps(dict(pagina='2026-12-23-rio-congo',items=items),ensure_ascii=False)}</script>
<script>{r(A/'lab.js')}</script><script>{r(S/'respuestas.js')}</script><script>{js}</script></body></html>'''
(A/'index.html').write_text(html,encoding='utf-8'); print(len(html))
