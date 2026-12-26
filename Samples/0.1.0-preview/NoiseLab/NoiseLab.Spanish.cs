using System.Collections.Generic;
using UnityEngine;

// PL-14: the words of the game, in Spanish. Asked for by Claudio on 2026-12-23: Home, the game and its end; the tools stay in English.
//
// - The rules, the notes (walkNote) and the log speak English, the same from the game and from the tools. Only what is drawn is said here.
// - Said: a note of the rules, by a list. One that is not in it is shown as it is; ClaudeScreensBridge asks for all of them.
// - TreadSays and LookSays: what one stands on and what one looks at, in plain words and without the numbers of the rules.
public partial class NoiseLab
{
    static readonly string[] StartNamesEs = { "sorpresa", "donde sea", "costa", "cumbre", "alero", "valle", "rápido", "mi punto", "un lugar", "cuesta" };
    static readonly string[] GaitNamesEs = { "", "Sigilo", "Andar", "Correr" };
    static readonly string[] HardNamesEs = { "suave", "normal", "difícil" };
    static readonly string[] HardSays = { "Frío como en la Tierra; guanacos confiados.", "Frío ×2; guanacos atentos.", "Frío ×3, ríos ×2; guanacos ariscos." };
    static readonly string[] TowardsEs = { "este", "noreste", "norte", "noroeste", "oeste", "suroeste", "sur", "sureste" }; // as CompassNames

    static readonly string[] CellNamesEs = { "agua honda", "agua baja", "arena", "grava", "barro", "pantano", "tierra desnuda", "pasto", "matorral", "suelo de bosque", "roca", "nieve", "turbera" };
    // Of CoverRule's kinds: how one is with it on the same cell, and what it is from afar.
    static readonly string[] KindWithEs = { "", "bajo un árbol frondoso", "bajo una conífera", "bajo una palma", "bajo un árbol de ribera", "entre arbustos", "junto a un cactus", "entre juncos", "entre piedras", "junto a un chagual", "entre coirones", "sobre una llareta", "entre quilas", "entre tillandsias", "entre nalcas" };
    static readonly string[] KindIsEs = { "", "un árbol frondoso", "una conífera", "una palma", "un árbol de ribera", "un arbusto", "un cactus", "juncos", "piedras", "un chagual", "un coirón", "una llareta", "quilas", "tillandsias", "una nalca" };
    static readonly string[] BlocksEs = { "", "el tronco de un árbol frondoso", "el tronco de una conífera", "el tronco de una palma", "el tronco de un árbol de ribera", "", "", "", "una roca enorme" };

    static readonly Dictionary<string, string> NotesEs = new Dictionary<string, string>
    {
        { "you wake on a coast", "Despiertas en una costa." },
        { "you wake on a summit", "Despiertas en una cumbre. Llevas palos para una fogata." },
        { "you wake under a rock shelter", "Despiertas bajo un alero de roca. Llevas palos para una fogata." },
        { "you wake in a valley", "Despiertas en un valle." },
        { "you wake by a rapid", "Despiertas junto a un rápido, con un palo en la mano: ayuda a vadear." },
        { "no coast found: anywhere", "No encontré una costa: despiertas donde sea." },
        { "no summit found: anywhere", "No encontré una cumbre: despiertas donde sea." },
        { "no shelter found: anywhere", "No encontré un alero: despiertas donde sea." },
        { "no valley found: anywhere", "No encontré un valle: despiertas donde sea." },
        { "no rapid found: anywhere", "No encontré un rápido: despiertas donde sea." },
        { "you wake where you chose", "Despiertas en el punto que elegiste." },
        { "no here found: anywhere", "En ese punto no se puede estar de pie: despiertas donde sea." },
        { "you wake near a place with a story", "Despiertas cerca de un lugar con historia. Búscalo." },
        { "no place found: anywhere", "No encontré un lugar con historia: despiertas donde sea." },
        { "you wake at the foot of a slope", "Despiertas al pie de una cuesta, con un palo en la mano: apoyado en él no resbalas. Las puntas del suelo miran cuesta abajo." },
        { "no slope found: anywhere", "No encontré una cuesta: despiertas donde sea." },
        { "no mild place in this world: the least harsh", "En este mundo no hay ningún sitio templado: despiertas en el menos duro que encontré." },
        { "nothing at hand", "Ahí no hay nada que puedas usar. Lo que tienes a tu alcance está marcado." },
        { SlipDownNote, "¡Resbalas! Bajabas sin cuidado. Baja en Sigilo, o andando con un palo en la mano (Equipo)." },
        { SlipRunNote, "¡Resbalas! En una cuesta así no se puede correr, ni con palo. Andando con un palo, te sostienes." },
        { "the stone rolls down", "La piedra rueda cuesta abajo. Quien la oiga mirará hacia ahí." },
        { "the rock rolls down", "La roca rueda cuesta abajo, y suena mucho." },
        { "the rock falls", "La roca cae, y suena mucho. Quien la oiga mirará hacia ahí." },
        { "the rock falls in the water", "La roca se hunde." },
        { "too far for a rock: 4 m at most", "Está muy lejos: la roca llega a 4 m." },
        { "it falls on the fire and feeds it", "Cae en el fuego y lo aviva." },
        { "both hands hold the rock", "Tienes las dos manos en la roca: déjala antes." },
        { SlipNote, "¡Resbalas! Es demasiado empinado. Empuña un palo (Equipo), o sube por donde tu marco no esté rojo." },
        { "too far to tell", "Está demasiado lejos para distinguirlo." },
        { "it does not fit: too heavy", "No puedes con más peso: suelta o usa algo." },
        { "you are burning: get off the fire", "¡Te quemas! Sal del fuego." },
        { "a lagoon with fireflies", "Un humedal con luciérnagas: se apagan donde algo pasa cerca. Mientras las ranas cantan, no se te oye." },
        { "a lagoon among trees", "Un humedal entre árboles. De noche debe de estar llena de luces." },
        { "a dead guanaco under condors", "Un guanaco muerto, y las sombras de los cóndores que giran encima: con Zoom ×0,5 los ves volar. Con Mirar puedes leer de qué murió." },
        { "a dead guanaco", "Un guanaco muerto. Con Mirar puedes leer de qué murió." },
        { "several dead guanacos", "Varios guanacos muertos, juntos. Con Mirar puedes leer de qué murieron." },
        { "huge bones", "Huesos enormes junto al agua. No son de guanaco." },
        { "a dung heap of guanacos", "Un bosteadero: las manadas vuelven siempre al mismo. Andan cerca." },
        { "a hunter's blind", "Un parapeto de cazadores: medio círculo de piedras. En sigilo entre ellas, apenas se te ve." },
        { "an old hearth", "Un fogón viejo: aquí bastan dos palos, y el fuego dura más." },
        { "the world ends here", "Aquí termina el mundo: más allá solo queda el polo." },
        { "no dry ground for a fire", "Aquí no hay suelo seco para una fogata." },
        { "not enough sticks for a fire", "Te faltan palos para la fogata." },
        { "a fire: stay beside it to get warm and dry", "Fogata encendida. Descansa al lado para calentarte y secarte." },
        { "only embers are left of the fire", "Del fuego solo quedan brasas: calientan menos y casi no alumbran." },
        { "the fire holds no more", "En el fuego no cabe más leña." },
        { "the fire is about to go out", "A las brasas les quedan 10 minutos." },
        { "the fire has gone out", "El fuego se apagó." },
        { "the water put the torch out", "El agua apagó la antorcha." },
        { "you lost sight of it: its senses go", "Lo perdiste de vista: ya no ves sus sentidos." },
        { "too far for a bone: 16 m at most", "Está muy lejos: el hueso llega a 16 m." },
        { "the bone falls", "El hueso cae, y suena. Quien lo oiga mirará hacia ahí." },
        { "deep water ahead", "Agua honda: pulsa otra vez para nadar." },
        { "you missed: from so far it is not sure", "Fallaste: de tan lejos no siempre se acierta." },
        { "no way on from here: live as long as you can", "Desde aquí no hay más camino: aguanta cuanto puedas." },
        { "no way from here to there", "No hay camino hasta ahí." },
        { SpentNote, "Sin fuerzas: recuperas el aliento." },
        { "drowning: no strength left", "Te ahogas: no te quedan fuerzas." },
        { "no guanacos found near here", "No hay guanacos cerca: camina y búscalos." },
        { "no stones left", "No te quedan piedras: en la grava siempre hay." },
        { "too far for a stone: 20 m at most", "Está muy lejos: la piedra llega a 20 m." },
        { "nothing to throw", "No tienes nada que lanzar." },
        { "too far for a stick: 14 m at most", "Está muy lejos: el palo llega a 14 m." },
        { "too far for dung: 10 m at most", "Está muy lejos: la bosta llega a 10 m." },
        { "the stone falls in the water", "La piedra se hunde. Quien la oiga mirará hacia ahí." },
        { "the bone falls in the water", "El hueso se hunde. Quien lo oiga mirará hacia ahí." },
        { "the dung falls in the water", "La bosta se deshace en el agua." },
        { "the stick falls in the water", "El palo flota. En agua quieta, el viento lo lleva a la orilla." },
        { "nowhere dry to sit", "Aquí no hay dónde sentarse en seco." },
        { "you sit down", "Te sientas: recuperas fuerzas el doble de rápido." },
        { "you sit by the fire", "Te sientas junto al fuego: recuperas fuerzas el triple de rápido." },
        { "the wait is over", "Pasó el tiempo que querías esperar." },
        { "you waited till sunrise", "Amanece." },
        { "you waited till sunset", "Anochece." },
        { "the stick falls", "El palo cae. Quien lo oiga mirará hacia ahí." },
        { "the dung falls", "La bosta cae. Casi no suena." },
        { "you hit it, and it runs", "¡Le diste con la bosta! No le duele, pero huye." },
        { "it would miss: something in between", "Fallaría: hay algo en medio. Toca otra vez para lanzar igual." },
        { "it would miss: it runs", "Fallaría: está corriendo. Toca otra vez para lanzar igual." },
        { "it would miss: it knows of you", "Fallaría: sabe de ti. Toca otra vez para lanzar igual." },
        { "no stick for a torch", "No tienes un palo para la antorcha: búscalo junto a los troncos." },
        { "the torch is about to burn out", "A la antorcha le quedan 10 minutos." },
        { "the torch has burnt out", "La antorcha se consumió." },
        { "a stone with an edge", "Una piedra con filo, y la llevas en la mano. Junto a un arbusto o un árbol, corta un palo. Está en la Bolsa, en Herramientas." },
        { "a heap of stones by the way", "Una apacheta: cada persona que pasaba dejaba una piedra." },
        { "a place where stone was worked", "Un taller de piedra: el suelo está lleno de lascas." },
        { "a bed of branches", "Un lecho de ramas: alguien durmió aquí." },
        { "both hands hold the bones", "Tienes las dos manos en los huesos: déjalos antes." },
        { "too far for a skeleton: 5 m at most", "Está muy lejos: pesan mucho y llegan a 5 m." },
        { "the skeleton falls and breaks", "Los huesos caen y se rompen, con mucho ruido. Puedes recoger los pedazos." },
        { "the skeleton falls in the water", "Los huesos se hunden." },
        { "you have lost the trail", "Te alejaste del rastro: vuelve la flecha." },
        { "the heat harms you, by day", "El calor te hace daño. Ponte bajo un árbol o mójate; también puedes esperar a que baje el sol, con Descansar." },
        { "the heat harms you, at night", "El calor te hace daño, aun de noche. Mójate, y camina sin correr." },
        { "the photo is kept", "Foto guardada." },
        { "the film is kept", "Video guardado." },
        { "the film could not be kept", "No se pudo guardar el video." },
        { "the stone falls", "La piedra cae. Quien la oiga mirará hacia ahí." },
        { "you missed: there is something in between", "Fallaste: hay algo en medio." },
        { "you missed: it was running", "Fallaste: iba corriendo." },
        { "you missed: it saw it coming", "Fallaste: la vio venir. Que no sepa de ti, o acércate a menos de 6 m." },
        { "it is too hot to stay here", "Hace demasiado calor para quedarse aquí." },
        { "it is too cold to stay here", "Hace demasiado frío para quedarse aquí." },
        { "no strength: wait for it to come back", "Sin fuerzas: espera a que vuelvan." },
        { "the adventure is over", "La aventura terminó." },
        { "no strength left", "te quedaste sin fuerzas" },
        { "your strength is back", "recuperaste las fuerzas" },
        { "the sun has set", "se puso el sol" },
        { "the sun has risen", "salió el sol" },
        { "the water has reached you", "te alcanzó el agua" },
        { "the water has gone from here", "el agua se retiró de aquí" },
    };

    string StonesLeftEs => stones == 0 ? "no te queda ninguna" : stones == 1 ? "te queda 1" : $"te quedan {stones}";

    // What one notices, in lower case and without its point; null = it is not of the senses. Some end with where it is, as CompassNames.
    static string SenseSaid(string note)
    {
        switch (note)
        {
            case "a guanaco has seen you": return "un guanaco te vio";
            case "a guanaco has heard you": return "un guanaco te oyó";
            case "a guanaco smells you": return "un guanaco te olió";
            case "something has heard you": return "algo oyó tus pasos";
            case "something smells you": return "algo sintió tu olor";
            case "something has seen you": return "algo te vio, y tú no lo ves";
        }
        const string knows = " knows of you: ";
        int split = note.IndexOf(knows);
        if (split > 0)
        {
            string by = note.Substring(split);
            return $"{(note.StartsWith("a guanaco") ? "un guanaco" : "algo")} te descubrió: {WithEs((byte)((by.Contains("sight") ? 1 : 0) | (by.Contains("hearing") ? 2 : 0) | (by.Contains("smell") ? 4 : 0)))}";
        }
        int at = note.LastIndexOf(": ");
        int to = at < 0 ? -1 : System.Array.IndexOf(CompassNames, note.Substring(at + 2));
        if (to < 0) return null;
        for (int kind = 0; kind < SignKinds.Length; kind++)
            if (note.StartsWith(SignKinds[kind] + ", ")) return $"{SignKindsEs[kind]}, {AgeEs(note.Substring(SignKinds[kind].Length + 2, at - SignKinds[kind].Length - 2))}: iban al {TowardsEs[to]}";
        if (note.StartsWith(CondorsCircle)) return $"hay cóndores en círculo al {TowardsEs[to]}, a unos {note.Substring(CondorsCircle.Length, at - CondorsCircle.Length)}. Algo murió ahí. Aleja la vista con Zoom ×0,5 para verlos";
        switch (note.Substring(0, at))
        {
            case "you see a guanaco": return $"ves un guanaco al {TowardsEs[to]}";
            case "you hear something": return $"oyes algo al {TowardsEs[to]}";
            case "lights blink": return $"unas luces parpadean al {TowardsEs[to]}";
            case "the frogs go quiet": return $"las ranas del {TowardsEs[to]} callan: algo pasa por ahí";
            case "a smell of carrion": return $"hueles a carne podrida: viene del {TowardsEs[to]}";
            case "a smell of dung": return $"hueles a bosta: viene del {TowardsEs[to]}";
            case "stones set by hand": return $"al {TowardsEs[to]} hay piedras puestas a mano, en medio círculo";
            case "a guanaco calls": return $"un guanaco relincha al {TowardsEs[to]}: avisó a los demás";
            case "there are guanacos": return $"hay guanacos al {TowardsEs[to]}. Busca sus huellas, dale a uno con la piedra y tócalo";
        }
        return null;
    }

    static readonly string[] DoesEs = { "que pasta", "que mira hacia donde sospecha algo", "que te vigila", "que da la alarma", "que huye", "aturdido", "que va a beber" };
    static readonly string[] SignKindsEs = { "huellas de guanaco", "ramas que mordió un guanaco", "bosta de guanaco", "un revolcadero de guanacos", "huellas de puma", "huellas de una persona", "piedras que apiló una persona" };

    // Of SignAge.
    static string AgeEs(string age) => age == "just now" ? "de ahora mismo" : "de hace " + age.Replace(" ago", "");
    string SignEs(Sign s) => $"{SignKindsEs[s.kind]}, {AgeEs(SignAge(walkWorld - s.when))}, hacia el {Towards(s.dx, s.dy)}";

    // A note of the rules, as the game says it.
    static string Said(string note)
    {
        if (string.IsNullOrEmpty(note)) return "";
        if (NotesEs.TryGetValue(note, out string says)) return says;
        const string turns = "by turns: ", blocked = "blocked by a large ", under = "your body is under ", over = "your body is over ", taken = "the river takes you at ";
        if (SenseSaid(note) is string sense) return Capital(sense) + ".";
        if (note.StartsWith(turns)) return "El tiempo se detiene: " + (SenseSaid(note.Substring(turns.Length)) ?? Said(note.Substring(turns.Length))) + ".";
        if (note.StartsWith(blocked))
        {
            int kind = System.Array.IndexOf(KindNames, note.Substring(blocked.Length));
            return kind > 0 && kind < BlocksEs.Length && BlocksEs[kind] != "" ? $"Te cierra el paso {BlocksEs[kind]}." : "Algo te cierra el paso.";
        }
        if (StoryEs(note) is string story) return story; // NoiseLab.Story
        if (note.StartsWith(StrikeNote)) return $"¡Le diste! Queda aturdido {Comma(note.Substring(StrikeNote.Length))}.";
        if (note.StartsWith(HitNote)) return $"¡Le diste! Corre a tocarlo: despierta en {Comma(note.Substring(HitNote.Length))}.";
        if (note.StartsWith(under)) return "tu cuerpo bajó de " + Comma(note.Substring(under.Length));
        if (note.StartsWith(over)) return "tu cuerpo pasó de " + Comma(note.Substring(over.Length));
        if (note.StartsWith(taken)) return "el río te lleva a " + Comma(note.Substring(taken.Length));
        return note;
    }

    static string Comma(string number) => number.Replace('.', ',');
    static string Num(double value, string format) => Comma(value.ToString(format, Inv));
    static string Capital(string text) => text == "" ? text : char.ToUpperInvariant(text[0]) + text.Substring(1);
    static string Towards(double east, double north) => TowardsEs[(Mathf.RoundToInt(Mathf.Atan2((float)north, (float)east) * Mathf.Rad2Deg / 45f) + 8) % 8];

    // ---- What one stands on, and what one looks at

    // The water of a cell of the window: whose it is. With its article, to go after «en».
    string WaterEs(int k)
    {
        byte tide = tideState != null && k < tideState.Length ? tideState[k] : TideJob.NotSea;
        if (tide == TideJob.Pool) return "una poza que dejó la marea";
        if (tide == TideJob.Sea || TideRule.IsSea(cellTypes[k], cellDepths[k], bigHeights[k], threshold, MetresPerHeight)) return "el mar";
        return walkFlowX != null && (walkFlowX[k] != 0f || walkFlowY[k] != 0f) ? "el río" : "agua quieta";
    }

    static string UpTo(double depth) => depth < 0.2 ? "los tobillos" : depth < 0.5 ? "las rodillas" : depth < 0.9 ? "la cintura" : "el pecho";

    string CurrentEs(int k)
    {
        double speed = WalkSpeedAt(k);
        return speed < 0.1 ? "" : $"; corriente {(speed < 0.5 ? "suave" : speed < 1.5 ? "fuerte" : "violenta")} hacia el {Towards(walkFlowX[k], walkFlowY[k])}";
    }

    bool WetAt(int k) => cellTypes[k] <= CellJob.Shallow && cellDepths[k] > 0f;

    string TreadSays()
    {
        int k = WalkWindowReady && bigHeights != null ? WalkerCell : -1;
        if (k < 0) return "";
        if (walkMode[k] == StepRule.Swim) return $"Nadas en {WaterEs(k)}{CurrentEs(k)}.";
        if (WetAt(k)) return $"Vadeas en {WaterEs(k)}, con el agua hasta {UpTo(cellDepths[k])}{CurrentEs(k)}.";
        int kind = cellThings != null ? cellThings[k] & CoverRule.KindBits : 0;
        SlopeAt(k, out double east, out double north);
        double slope = System.Math.Sqrt(east * east + north * north);
        return (walkGoing && walkCareful ? "Bajas con cuidado: así no resbalas. " : walkGoing && walkZigzags ? "Subes en zigzag: de frente resbalarías. " : "") + Capital(CellNamesEs[cellTypes[k]]) + (RoofedAt(k) ? ", bajo un alero de roca" : kind > 0 && kind < KindWithEs.Length ? ", " + KindWithEs[kind] : "")
            + (slope < 0.08 ? "" : $"; {(slope < SlipFrom ? "sube" : "sube muy empinado")} hacia el {Towards(east, north)}") + StaffHelpsEs(k, slope) + (FoundAt(WalkX, WalkY) is Sign s ? "; " + SignEs(s) : "") + (PlaceEs(WalkX, WalkY) is string story && story != "" ? "; " + StoryGold(story) : "") + LyingEs(WalkX, WalkY) + "."; // felt three times as steep: NoiseLab.Slope
    }

    // As WalkOneStep counts it: uphill, whichever way that is.
    string StaffHelpsEs(int k, double slope) => walkMode[k] != StepRule.Walk || slope < 0.08 ? "" : k == WalkerCell ? HoldsEs() : StaffInHand ? "; el palo te sostiene" : "";

    // A cell of the window, seen from where one stands.
    string LookSays(int k)
    {
        int me = WalkWindowReady && bigHeights != null ? WalkerCell : -1;
        if (me < 0 || k < 0 || k >= walkMode.Length) return "";
        int dx = k % walkAcross - me % walkAcross, dy = k / walkAcross - me / walkAcross;
        double metres = WalkMetres * System.Math.Sqrt(dx * dx + dy * dy), higher = HeightAt(k) - HeightAt(me);
        string where = k == me ? "Donde estás: " : $"A {System.Math.Max(1.0, metres):0} m al {Towards(dx, dy)}: ", what;
        int kind = cellThings != null ? cellThings[k] & CoverRule.KindBits : 0;
        if (!storyOn && goalSet && System.Math.Abs(EastOf(closeX / WalkCell + k % walkAcross, goalX)) <= GoalNear && System.Math.Abs(goalY - closeY / WalkCell - k / walkAcross) <= GoalNear) where += "tu destino; ";
        Animal seen = AnimalAt(closeX / WalkCell + k % walkAcross, closeY / WalkCell + k / walkAcross);
        if (seen != null && Shown(seen)) return where + "un guanaco, " + DoesEs[seen.does] + (seen.does == Grazing && seen.ofYou.sure < SenseRule.Hint ? "; no sabe de ti" : "") + ".";
        if (walkMode[k] == StepRule.Blocked) what = (kind < BlocksEs.Length && BlocksEs[kind] != "" ? BlocksEs[kind] : "algo") + ", que cierra el paso";
        else if (WetAt(k)) what = WaterEs(k) + (walkMode[k] == StepRule.Swim ? ", hay que nadar" : $", se vadea con el agua hasta {UpTo(cellDepths[k])}") + CurrentEs(k);
        else what = CellNamesEs[cellTypes[k]] + (RoofedAt(k) ? ", bajo un alero de roca" : kind > 0 && kind < KindIsEs.Length ? ", " + KindIsEs[kind] : "") + (SteepAt(k) ? ", muy empinado" : "");
        if (FoundAt(closeX / WalkCell + k % walkAcross, closeY / WalkCell + k / walkAcross) is Sign s) what = SignEs(s) + "; " + what;
        if (PlaceEs(closeX / WalkCell + k % walkAcross, closeY / WalkCell + k / walkAcross) is string story && story != "") return where + StoryGold(story) + LyingEs(closeX / WalkCell + k % walkAcross, closeY / WalkCell + k / walkAcross) + "."; // NoiseLab.Places
        what += LyingEs(closeX / WalkCell + k % walkAcross, closeY / WalkCell + k / walkAcross); // NoiseLab.Items
        return where + what + (System.Math.Abs(higher) < 2.0 ? "" : $"; {System.Math.Abs(higher):0} m más {(higher > 0.0 ? "arriba" : "abajo")}") + ".";
    }

    // ---- The end

    // In place of what EndAdventure says to the tools. worst: as in the log.
    void EndInSpanish(string cause, string worst, int k)
    {
        double feels = BodyRule.Feels(body, FeltAt(k), UnderAt(k), walkEffort);
        adventureSays.Clear();
        if (cause == Arrived && hunting)
        {
            adventureSays.Add(goalsReached == 0 ? "¡Tocaste un guanaco!" : $"¡Tocaste un guanaco! Manada {goalsReached + 1} con el mismo cuerpo.");
            adventureSays.Add(huntHit ? $"Antes le diste a uno con la piedra; {StonesLeftEs}." : "Y sin darle a ninguno con la piedra.");
            adventureSays.Add($"Estás a {Num(body.celsius, "0.0")} °C y con el {100.0 * body.strength:0} % de tus fuerzas.");
        }
        else if (cause == Arrived)
        {
            adventureSays.Add(goalsReached == 0 ? "¡Llegaste!" : $"¡Llegaste! Destino {goalsReached + 1} con el mismo cuerpo.");
            var hard = new List<string>();
            if (goalClimb >= 5.0) hard.Add($"{goalClimb:0} m de subida");
            if (goalWade >= 1.0) hard.Add($"{goalWade:0} m de vadeo");
            adventureSays.Add($"Estaba a {goalStraight:0} m en línea recta, y a {goalWay:0} m por el camino más rápido" + (hard.Count > 0 ? ", con " + string.Join(" y ", hard) : "") + ".");
            adventureSays.Add($"Llegas a {Num(body.celsius, "0.0")} °C y con el {100.0 * body.strength:0} % de tus fuerzas.");
        }
        else if (cause == "drowned")
        {
            int near = NearestStanding(k);
            adventureSays.Add("Te ahogaste");
            adventureSays.Add("Se te acabaron las fuerzas en el agua, " + (near < 0 ? "sin ningún lugar a la vista donde hacer pie." : $"a {near * WalkMetres:0} m de donde hacías pie."));
            adventureSays.Add("Volver cuesta lo mismo que ir: da la vuelta con media barra.");
        }
        else if (cause == "cold")
        {
            adventureSays.Add("Te venció el frío");
            adventureSays.Add($"Sentías {feels:0} °C, y lo que más calor te quitó fue {(worst == "water" ? "el agua" : worst == "wet clothes" ? "la ropa mojada" : worst == "wind" ? "el viento" : "el aire")}.");
            adventureSays.Add(worst == "water" ? "Sal del agua antes de tiritar con fuerza: quita el calor mucho más rápido que el aire." : worst == "wet clothes" ? "Sécate antes de seguir, al sol o fuera del viento." : worst == "wind" ? "Entre los árboles o junto a la roca, el viento es más débil." : "Muévete: caminar da calor, y de noche hará más frío.");
        }
        else
        {
            adventureSays.Add("Te venció el calor");
            adventureSays.Add(BurnsHere > 0.0 ? "Te quedaste de pie sobre el fuego." : $"Sentías {feels:0} °C, y lo que más calor te dio fue {(worst == "fire" ? "el fuego" : worst == "sun" ? "el sol" : worst == "effort" ? "el esfuerzo" : "el aire")}.");
            adventureSays.Add(worst == "fire" ? "Bastan dos o tres pasos de distancia para calentarse con un fuego." : worst == "sun" ? "Busca sombra al mediodía, o agua." : worst == "effort" ? "Descansa a la sombra antes de seguir subiendo." : "El agua refresca a cualquier hora.");
        }
        if (storyOn) adventureSays.Add(storyFound == 0 ? "No llegaste a encontrar ningún lugar." : storyFound == 1 ? "Encontraste un lugar con historia." : $"Encontraste {storyFound} lugares con historia.");
        if (storyOn && storiesTold > 0) adventureSays.Add(storiesTold == 1 ? "Y seguiste a alguien hasta el final." : $"Y seguiste a {storiesTold} personas hasta el final.");
        int minutes = (int)(walkWorld / 60.0), days = minutes / 1440;
        adventureSays.Add($"Viviste {(days > 0 ? $"{days} d " : "")}{minutes / 60 % 24} h {minutes % 60} min y anduviste {walkMetresGone:0} m en {walkSteps} pasos. Aventura {adventureNo}.");
    }
}
