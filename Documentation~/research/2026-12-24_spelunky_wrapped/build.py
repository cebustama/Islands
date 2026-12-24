# Joins the page into one file, pictures inside. The pictures stay in _bandeja (third-party frames, not in the repo).
#   python build.py <out.html>
import re,sys,base64
K='C:/Users/cebus/.claude/skills/capturar/'; W='D:/Projects/_bandeja/capturas/2026-12-24-spelunky/wrapped/'
rd=lambda p:open(p,encoding='utf-8').read()
T=rd(K+'plantilla-wrapped.html')
css=re.search(r'<style>(.*?)</style>',T,re.S).group(1); deck=re.findall(r'<script>(.*?)</script>',T,re.S)[-1]
dark='--bg:#16203a; --surface:#1f2b4a; --surface-2:#2b395d; --line:#43547f;\n  --fg:#f6ecd4; --muted:#b9bdd0; --ember:#f0a02c; --ember-ink:#1f1302; --teal:#8fd06a; --warn:#ff8a78;'
light='--bg:#f0b045; --surface:#fff8e6; --surface-2:#f7e3b4; --line:#d3a65a;\n  --fg:#2a1a08; --muted:#6b4d22; --ember:#b3261a; --ember-ink:#fff4ea; --teal:#2f6414; --warn:#a3271b;'
css=re.sub(r'--bg:#10202b.*?--warn:#f0c674;',dark,css,count=1,flags=re.S); css=re.sub(r'--bg:#e8eef1.*?--warn:#8a5a00;',light,css,flags=re.S)
css=css.replace('Noche de campamento: azul profundo, una hoguera ámbar en el centro.','Minas de Spelunky: roca azul, tierra ocre y el rojo de la planta.')
css=css.replace('"Bricolage Grotesque","Trebuchet MS"','"Bevan","Rockwell","Georgia"').replace('font-weight:800','font-weight:400')
css+='''
figure{margin:0;display:flex;flex-direction:column;gap:6px}figure img{width:100%;height:auto;border-radius:8px;border:1px solid var(--line)}figcaption{font-size:13.5px;color:var(--muted)}
.gal{display:grid;grid-template-columns:repeat(auto-fill,minmax(170px,1fr));gap:12px}.gal figcaption b{font-family:var(--mono);color:var(--ember)}
h1{font-size:clamp(34px,6.4vw,54px)}h2{font-size:clamp(25px,4.6vw,36px)}
.cueva{display:flex;flex-direction:column;gap:10px}.cueva svg{width:100%;background:#0f1528;border-radius:12px}
.cueva .roca{fill:#5b3b17;cursor:pointer}.cueva .roca:hover{fill:#7a5122}.cueva .sala{fill:#e59a2b}.cueva .rota{fill:#c0392b}
.cueva .paso{stroke:#0f1528;stroke-width:9;stroke-linecap:round;pointer-events:none}.cueva text{font:700 14px var(--body);fill:#1f1302;text-anchor:middle;pointer-events:none}
'''+rd(K+'respuestas.css')
I={'2132': 'i 3605', '2915': 'i 3606', '3304': 'i 3607', '3316': 'i 3608', '3748': 'i 3609', '4432': 'i 3610', '4602': 'i 3611', '4652': 'i 3612', '4926': 'i 3613', '4332': 'i 392', '4747': 'i 393'}  # destino final (24-dic)
dest=lambda m,d: d if m not in I else ('general, PCG' if d=='general' else d)+' · '+I[m]
G=[('2132','Classic: araña gigante y telarañas','general'),('2818','El mono de la selva','fuera'),('2910','Los apodos de los fantasmas','fuera'),('2915','Tres persiguen, uno va a lo suyo','general'),('3156','Cargar con la damisela','fuera'),('3304','El tótem saca los pinchos','general'),('3316','Lago con pirañas','general'),('3648','Dentro del castillo encantado','fuera'),('3748','Tienda junto a un nido de arañas','general'),('3800','El altar de Kali','fuera'),('3905','Classic: la damisela','fuera'),('4320','Yetis en la cueva de hielo','fuera'),('4332','La planta roja','ALWTTT'),('4422','La rana de fuego, de cerca','fuera'),('4432','El caballero del escudo','general'),('4522','Entrada a la selva','fuera'),('4602','Vacío y ovnis','general'),('4652','Dentro del gusano','general'),('4747','El aviso del nivel especial','ALWTTT'),('4926','La bomba abre camino','general')]
img=lambda p:'data:image/jpeg;base64,'+base64.b64encode(open(W+p,'rb').read()).decode()
cards=rd('tarjetas.html').replace('@@GAL@@',''.join(f'<figure><img src="g/{m}.jpg" alt="{t}" loading="lazy"><figcaption><b>{m[:2]}:{m[2:]}</b> {t} · <em>{dest(m,d)}</em></figcaption></figure>' for m,t,d in G))
cards=re.sub(r'src="((?:g|img)/\d+\.jpg)"',lambda x:f'src="{img(x[1])}"',cards)
n=cards.count('<section class="card"')
page=f'''<!DOCTYPE html>
<html lang="es"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1,viewport-fit=cover">
<title>Reglas que chocan</title><meta name="claude:search" content="Resumen en tarjetas, en español, del documental de Noclip sobre cómo se hizo Spelunky: piezas simples con reglas compartidas, un camino garantizado, niveles especiales y descanso. La portada genera cuevas de 4 por 4 salas; las propuestas se contestan en la página y hay una galería de fotogramas.">
<link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Bevan&family=Instrument+Sans:wght@400;500;600;700&family=JetBrains+Mono:wght@400;600&display=swap"><style>{css}</style></head><body>
<div class="wrap"><div class="bar"><div class="src">Noclip, «The Making of Spelunky» · 58:38 · <a href="https://youtu.be/jv434Xyybqc">ver el video</a></div>
<div class="nav"><button id="prev" type="button" aria-label="Tarjeta anterior">←</button><span class="count" id="count">1 / {n}</span><button id="next" type="button" aria-label="Tarjeta siguiente">→</button></div></div>
<div class="deck" id="deck" tabindex="0" aria-label="Tarjetas del resumen">
{cards}
</div><div class="dots" id="dots" aria-label="Ir a una tarjeta"></div></div>
<script>window.RS={rd('respuestas.json')};</script>
<script>{rd(K+'respuestas.js')}</script>
<script>{deck}</script>
<script>{rd('cueva.js')}</script></body></html>'''
open(sys.argv[1],'w',encoding='utf-8').write(page); print(n,len(page))
