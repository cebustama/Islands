# Joins the page: css of the skill's template with its own palette, the cards, and the answers module. Images stay in _bandeja (not in the repo).
import re,sys
K='C:/Users/cebus/.claude/skills/capturar/'
T=open(K+'plantilla-wrapped.html',encoding='utf-8').read()
css=re.search(r'<style>(.*?)</style>',T,re.S).group(1); deck=re.findall(r'<script>(.*?)</script>',T,re.S)[-1]
dark='--bg:#12110f; --surface:#1d1b17; --surface-2:#2a2720; --line:#423c30;\n  --fg:#efe9da; --muted:#ada48f; --ember:#ff8a3c; --ember-ink:#1e0d02; --teal:#b6cf5a; --warn:#f3c969;'
light='--bg:#efe9da; --surface:#faf7ee; --surface-2:#e4dcc6; --line:#c9bea2;\n  --fg:#221d12; --muted:#665c45; --ember:#a84300; --ember-ink:#fff4ea; --teal:#4d6310; --warn:#7d5600;'
css=re.sub(r'--bg:#10202b.*?--warn:#f0c674;',dark,css,count=1,flags=re.S); css=re.sub(r'--bg:#e8eef1.*?--warn:#8a5a00;',light,css,flags=re.S)
css=css.replace('Noche de campamento: azul profundo, una hoguera ámbar en el centro.','Mazmorra de terminal: piedra parda, fuego y pasto.')
css+='''
figure{margin:0;display:flex;flex-direction:column;gap:6px}figure img{width:100%;height:auto;border-radius:8px;border:1px solid var(--line)}figcaption{font-size:13.5px;color:var(--muted)}
.gal{display:grid;grid-template-columns:repeat(auto-fill,minmax(170px,1fr));gap:12px}.gal figcaption b{font-family:var(--mono);color:var(--ember)}
pre{margin:0;overflow-x:auto;background:var(--surface-2);border-radius:8px;padding:12px;font:13.5px/1.5 var(--mono)}
.map{font:600 clamp(11px,2.6vw,16px)/1.15 var(--mono);white-space:pre;color:var(--muted);background:var(--bg);border-radius:10px;padding:14px;overflow-x:auto}.map i{font-style:normal;color:var(--ember)}.map b{color:var(--teal)}
'''+open(K+'respuestas.css',encoding='utf-8').read()
cards=open('tarjetas.html',encoding='utf-8').read()
G=[('0248','Añadir una sala a lo que ya hay','fuera'),('0312','Maneras de hacer una sala','fuera'),('0500','Nivel de salas con rodeos','general'),('0602','Un lago que no corta el paso','general'),('0635','Terreno añadido: puentes, hierba','fuera'),('0725','Máquina del pasto seco','general'),('0812','Estatuas que despiertan','general'),('0835','Isla en la lava','general'),('0920','Máquinas encadenadas','general'),('1055','Guarida de duendes','fuera'),('1205','La máquina, en componentes','general'),('1320','Caminos orgánicos','fuera'),('1410','Tipos por función','fuera'),('1515','Vestíbulos','fuera'),('1600','Áreas','fuera'),('1740','Sitios candidatos','general'),('2035','El tiempo corre si te mueves','fuera'),('2325','Enredaderas','fuera'),('2435','Terreno que se cae','fuera')]
cards=cards.replace('@@GAL@@',''.join(f'<figure><img src="g/{m}.jpg" alt="{t}" loading="lazy"><figcaption><b>{m[:2]}:{m[2:]}</b> {t} · <em>{("general, PCG · i "+str(3597+[g for g,_,x in G if x=="general"].index(m))) if d=="general" else d}</em></figcaption></figure>' for m,t,d in G))
if 'con-imagenes' not in sys.argv: # without permission on _bandeja: links to the minute in place of the pictures
    link=lambda m,t,d='':f'<a href="https://youtu.be/Uo9-IcHhq_w?t={int(m[:2])*60+int(m[2:])}">{m[:2]}:{m[2:]}</a> {t}{d}'
    cards=re.sub(r'<figure><img src="g/(\d+)\.jpg".*?</b> (.*?)</figcaption></figure>',lambda x:'<p>'+link(x[1],x[2])+'</p>',cards)
    cards=re.sub(r'<figure><img src="img/(\d+)\.jpg".*?<figcaption>.*? · (.*?)</figcaption></figure>',lambda x:'<p class="note">'+link(x[1],x[2])+'</p>',cards)
    cards=cards.replace('Los demás siguen en la bandeja.','Aquí van como enlaces al minuto del video; las imágenes se añadirán cuando la sesión tenga permiso sobre esa carpeta.')
n=cards.count('<section class="card"')
rs=open('respuestas.json',encoding='utf-8').read()
head=T[:T.index('<style>')].replace('El sitio al que vuelves','Máquinas de lugar')
page=f'''<!DOCTYPE html>
<html lang="es"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1,viewport-fit=cover">
{head}<meta name="claude:search" content="Resumen en tarjetas, en español, de una charla sobre generación de niveles en Brogue: máquinas, salas y vestíbulos, con propuestas que se contestan en la página y una galería de fotogramas."><style>{css}</style></head><body>
<div class="wrap"><div class="bar"><div class="src">Brian Walker, «Procedural level design in Brogue and beyond» · 32:47 · Roguelike Celebration 2018 · <a href="https://youtu.be/Uo9-IcHhq_w">ver el video</a></div>
<div class="nav"><button id="prev" type="button" aria-label="Tarjeta anterior">←</button><span class="count" id="count">1 / {n}</span><button id="next" type="button" aria-label="Tarjeta siguiente">→</button></div></div>
<div class="deck" id="deck" tabindex="0" aria-label="Tarjetas del resumen">
{cards}
</div><div class="dots" id="dots" aria-label="Ir a una tarjeta"></div></div>
<script>window.RS={rs};</script>
<script>{open(K+'respuestas.js',encoding='utf-8').read()}</script>
<script>{deck}</script></body></html>'''
open(sys.argv[1],'w',encoding='utf-8').write(page); print(n,len(page))
