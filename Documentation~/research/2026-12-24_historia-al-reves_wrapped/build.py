"""Une fuente.html con respuestas.css y respuestas.js. Salida: _bandeja/.../wrapped/index.html (junto a img/ y g/)."""
from pathlib import Path
S=Path.home()/'.claude/skills/capturar'; A=Path(__file__).parent
h=(A/'fuente.html').read_text(encoding='utf-8')
for k,f in(('/*RSCSS*/','respuestas.css'),('/*RSJS*/','respuestas.js')): h=h.replace(k,(S/f).read_text(encoding='utf-8'))
o=Path('D:/Projects/_bandeja/capturas/2026-12-24-qud-historia/wrapped/index.html'); o.write_text(h,encoding='utf-8'); print(o,len(h))
