
/* ============================================================
   1. ADATOK (sablon adatok)
   ============================================================ */

const TERRAIN = {
  forest:   { name:'Erdő',     color:'#2f7d3a', cost:2,        icon:'🌲' },
  field:    { name:'Mező',     color:'#7cbf4a', cost:1,        icon:''   },
  desert:   { name:'Sivatag',  color:'#d8c069', cost:1,        icon:'🌵' },
  water:    { name:'Víz',      color:'#1d4fa8', cost:Infinity, icon:''   },
  jungle:   { name:'Dzsungel', color:'#1d5c2b', cost:2,        icon:'🌴' },
  ice:      { name:'Jég',      color:'#a9cfe0', cost:2,        icon:''   },
  tundra:   { name:'Tundra',   color:'#8fadb8', cost:1,        icon:''   },
  mountain: { name:'Hegy',     color:'#5c6470', cost:3,        icon:'⛰️' }
};

const TERRAIN_WEIGHTS = [
  ['forest', 15], ['field', 20], ['desert', 5], ['water', 25],
  ['jungle', 10], ['tundra', 5], ['mountain', 10]
];

const RESOURCES = {
  wood:   { name:'Fa',        icon:'🪵' },
  stone:  { name:'Kő',        icon:'🪨' },
  iron:   { name:'Vas',       icon:'⚙️' },
  gold:   { name:'Nemesfém',  icon:'💰' },
  food:   { name:'Élelem',    icon:'🍖' },
  animal: { name:'Állatok',   icon:'🐄' }
};

const UNIT_TYPES = {
  warrior: { name:'Barbár',    icon:'⚔️', hp:100, dmg:[30,40], move:3, cost:{food:50, iron:20} },
  scout:   { name:'Felderítő', icon:'🔭', hp:150, dmg:[10,10], move:5, cost:{food:30, wood:20} },
  settler: { name:'Telepes',   icon:'🛖', hp:100, dmg:[0,0],   move:3, cost:{food:60, wood:40} },
  archer:  { name:'Íjász',     icon:'🏹', hp:120, dmg:[50,60], move:3, cost:{food:40, iron:25} }
};

const BUILDING_TYPES = {
  townhall: { name:'Városháza',        baseCost:{wood:200, stone:200}, desc:'A település központja, a diplomácia alapja.' },
  barracks: { name:'Laktanya',         baseCost:{wood:100, stone:50},  desc:'Katonai egységek képzése.' },
  farm:     { name:'Farm',             baseCost:{wood:30,  stone:20},  desc:'+10 Élelem / kör.' },
  market:   { name:'Piac',             baseCost:{wood:80,  stone:60},  desc:'Kereskedelmi lehetőségek.' },
  temple:   { name:'Lombkorona Szentély', baseCost:{wood:120, stone:90}, desc:'Frakció-specifikus: a környék rejtve az AI elől.' }
};

const TECHS = [
  { id:'agri',    name:'Agrikultúra',          era:'Ókor',              cost:20,  req:[],                 effect:'Farmok építése mező cellákon.' },
  { id:'pyth',    name:'Pitagoraszi elmélet',  era:'Ókor',              cost:25,  req:[],                 effect:'Egységek átlós mozgása a cellák között.' },
  { id:'wheel',   name:'A kerék',              era:'Ókor',              cost:35,  req:['agri'],           effect:'Gyorsabb egységmozgás.' },
  { id:'sail',    name:'Hajóépítés',           era:'Középkor',          cost:60,  req:['pyth'],           effect:'Egységek áthaladhatnak víz cellákon.' },
  { id:'dom',     name:'Domesztikálás',        era:'Középkor',          cost:70,  req:['agri'],           effect:'Lovas egységek kifejlesztése.' },
  { id:'powder',  name:'Lőpor',                era:'Reneszánsz',        cost:120, req:['dom'],            effect:'Ágyúk és muskétások kifejlesztése.' },
  { id:'guild',   name:'Céhek',                era:'Reneszánsz',        cost:130, req:['wheel'],          effect:'A városi épületek növelik a termelést.' },
  { id:'steam',   name:'Gőzgép',               era:'Ipari forradalom',  cost:200, req:['powder'],         effect:'A bányászat fejlesztése, vonatok.' },
  { id:'factory', name:'Gyárak',               era:'Ipari forradalom',  cost:210, req:['guild'],          effect:'Gyárak létrehozása a városokban.' },
  { id:'internet',name:'Internet',             era:'Technológiai kor',  cost:320, req:['steam','factory'],effect:'Kereskedelem és kommunikáció fejlesztése.' },
  { id:'atom',    name:'Atom technológia',     era:'Technológiai kor',  cost:350, req:['steam'],          effect:'Atomenergia, atombombák kifejlesztése.' }
];

const ERAS = ['Ókor', 'Középkor', 'Reneszánsz', 'Ipari forradalom', 'Technológiai kor'];

const MAP_SIZES = {
  small:  { rows:10, cols:30, label:'Kicsi (10×30) – 2-3 játékos' },
  medium: { rows:15, cols:50, label:'Közepes (15×50) – 3-4 játékos' },
  large:  { rows:20, cols:80, label:'Nagy (20×80) – 4-6 játékos' }
};

const FACTIONS = {
  land:    { name:'Szárazföldi Civilizáció', icon:'🏰' },
  desert:  { name:'Sivatagi Nép',            icon:'🐪' },
  jungle:  { name:'Dzsungel Törzsek',        icon:'🦍' }
};

/* ============================================================
   2. ÁLLAPOT
   ============================================================ */

const state = {
  user: null,
  faction: 'land',
  mapSize: 'small',
  rows: 10,
  cols: 30,
  map: [],
  units: [],
  cities: [],
  resources: { food:120, wood:200, stone:150, iron:40, gold:30, science:0 },
  production: { food:0, wood:0, stone:0, iron:0, gold:0, science:0 },
  techs: [],
  turn: 1,
  selected: null,        // { type:'unit'|'city', id }
  reach: new Map(),      // "r,c" -> költség
  gameOver: false,
  settings: { cellSize: 40, animations: true, difficulty: 'normal' }
};

let unitIdSeq = 1;
let cityIdSeq = 1;

/* ============================================================
   3. SEGÉDFÜGGVÉNYEK
   ============================================================ */

const $ = (id) => document.getElementById(id);
const rand = (n) => Math.floor(Math.random() * n);
const randInt = (a, b) => a + Math.floor(Math.random() * (b - a + 1));

function toast(msg, type = 'info') {
  const el = document.createElement('div');
  el.className = 'toast ' + type;
  el.textContent = msg;
  $('toasts').appendChild(el);
  setTimeout(() => {
    el.style.transition = 'opacity .3s';
    el.style.opacity = '0';
    setTimeout(() => el.remove(), 300);
  }, 2600);
}

function log(msg) { $('log').textContent = msg; }

function wrapCol(c) {
  return ((c % state.cols) + state.cols) % state.cols;
}

function unitAt(r, c) { return state.units.find(u => u.r === r && u.c === c); }
function cityAt(r, c) { return state.cities.find(x => x.r === r && x.c === c); }
function getUnit(id) { return state.units.find(u => u.id === id); }
function getCity(id) { return state.cities.find(x => x.id === id); }

function weightedPick(list) {
  const total = list.reduce((s, [, w]) => s + w, 0);
  let r = Math.random() * total;
  for (const [key, w] of list) {
    r -= w;
    if (r <= 0) return key;
  }
  return list[0][0];
}

function isAdjacent(a, r, c) {
  const dr = Math.abs(a.r - r);
  const dc = Math.min(Math.abs(a.c - c), state.cols - Math.abs(a.c - c));
  return (dr + dc) === 1;
}

/* ============================================================
   4. AUTHENTIKÁCIÓ (pszeudó)
   ============================================================ */

function loadUsers() {
  return JSON.parse(localStorage.getItem('foundation_users') || '[]');
}
function saveUsers(users) {
  localStorage.setItem('foundation_users', JSON.stringify(users));
}
function seedDemoUser() {
  const users = loadUsers();
  if (!users.find(u => u.username === 'demo')) {
    users.push({ username:'demo', email:'demo@foundation.hu', password:'demo', role:'player' });
    saveUsers(users);
  }
}

function showAuthTab(tab) {
  document.querySelectorAll('[data-auth-tab]').forEach(b => {
    b.classList.toggle('active', b.dataset.authTab === tab);
  });
  $('form-login').classList.toggle('hidden', tab !== 'login');
  $('form-register').classList.toggle('hidden', tab !== 'register');
  $('auth-msg').textContent = '';
  $('auth-msg').className = 'msg';
}

function authMessage(text, ok = false) {
  const el = $('auth-msg');
  el.textContent = text;
  el.className = 'msg ' + (ok ? 'ok' : 'error');
}

document.querySelectorAll('[data-auth-tab]').forEach(btn => {
  btn.addEventListener('click', () => showAuthTab(btn.dataset.authTab));
});

$('form-login').addEventListener('submit', (e) => {
  e.preventDefault();
  const username = $('login-user').value.trim();
  const password = $('login-pass').value;

  if (username.length < 3) return authMessage('A felhasználónév legalább 3 karakter legyen!');
  if (password.length < 3) return authMessage('A jelszó legalább 3 karakter legyen!');

  const user = loadUsers().find(u => u.username === username || u.email === username);
  if (!user) return authMessage('Nincs ilyen felhasználó. Regisztrálj előbb!');
  if (user.password !== password) return authMessage('Hibás felhasználónév vagy jelszó!');

  authMessage('Sikeres bejelentkezés...', true);
  setTimeout(() => enterMenu(user), 350);
});

$('form-register').addEventListener('submit', (e) => {
  e.preventDefault();
  const username = $('reg-user').value.trim();
  const email = $('reg-email').value.trim();
  const password = $('reg-pass').value;

  if (username.length < 3) return authMessage('A felhasználónév legalább 3 karakter legyen!');
  if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email)) return authMessage('Érvénytelen e-mail formátum!');
  if (password.length < 6) return authMessage('A jelszó legalább 6 karakter legyen!');

  const users = loadUsers();
  if (users.find(u => u.username === username)) return authMessage('Ez a felhasználónév már létezik!');
  if (users.find(u => u.email === email)) return authMessage('Ez az e-mail cím már regisztrált!');

  const user = { username, email, password, role:'player' };
  users.push(user);
  saveUsers(users);
  authMessage('Sikeres regisztráció! Belépés...', true);
  setTimeout(() => enterMenu(user), 500);
});

/* ============================================================
   5. KÉPERNYŐVÁLTÁS
   ============================================================ */

function showScreen(id) {
  document.querySelectorAll('.screen').forEach(s => s.classList.remove('active'));
  $(id).classList.add('active');
}

function enterMenu(user) {
  state.user = user;
  $('welcome').innerHTML = `Üdv újra, <b style="color:var(--gold)">${user.username}</b>! Készen állsz a birodalomépítésre?`;
  showScreen('screen-menu');
}

function backToMenu() {
  showScreen('screen-menu');
  closeModal();
}

$('btn-logout').addEventListener('click', () => {
  state.user = null;
  showScreen('screen-auth');
  $('login-user').value = '';
  $('login-pass').value = '';
  showAuthTab('login');
});

/* ============================================================
   6. TÉRKÉPGENERÁLÁS
   ============================================================ */

function generateMap(rows, cols) {
  const map = [];
  for (let r = 0; r < rows; r++) {
    const row = [];
    for (let c = 0; c < cols; c++) {
      let t = weightedPick(TERRAIN_WEIGHTS);

      // Sarki jég
      if (r === 0 || r === rows - 1) {
        if (Math.random() < 0.65) t = 'ice';
      }

      row.push({ terrain: t, resource: maybeResource(t) });
    }
    map.push(row);
  }

  // Szomszédsági szabályok (egyszerűsített, 2 pass)
  for (let pass = 0; pass < 2; pass++) {
    for (let r = 0; r < rows; r++) {
      for (let c = 0; c < cols; c++) {
        const t = map[r][c].terrain;
        const neighbors = [
          map[Math.max(0, r - 1)][c].terrain,
          map[Math.min(rows - 1, r + 1)][c].terrain,
          map[r][wrapCol(c - 1)].terrain,
          map[r][wrapCol(c + 1)].terrain
        ];
        if (t === 'forest' && (neighbors.includes('ice') || neighbors.includes('desert'))) {
          map[r][c].terrain = 'field';
        }
        if (t === 'desert' && (neighbors.includes('ice') || neighbors.includes('tundra'))) {
          map[r][c].terrain = 'field';
        }
        if (t === 'jungle' && (neighbors.includes('ice') || neighbors.includes('desert'))) {
          map[r][c].terrain = 'field';
        }
      }
    }
  }

  return map;
}

function maybeResource(terrain) {
  const r = Math.random();
  switch (terrain) {
    case 'forest':   return r < 0.35 ? 'wood'   : null;
    case 'jungle':   return r < 0.35 ? 'wood'   : null;
    case 'mountain': return r < 0.25 ? 'stone'  : r < 0.40 ? 'iron' : null;
    case 'field':    return r < 0.20 ? 'food'   : r < 0.28 ? 'animal' : null;
    case 'desert':   return r < 0.12 ? 'gold'   : null;
    case 'tundra':   return r < 0.10 ? 'animal' : null;
    default:         return null;
  }
}

function ensureLand(map, r, c) {
  const t = map[r][c].terrain;
  if (t === 'water' || t === 'mountain' || t === 'ice') {
    map[r][c].terrain = 'field';
  }
}

/* ============================================================
   7. ÚJ JÁTÉK
   ============================================================ */

function startNewGame(opts) {
  const size = MAP_SIZES[opts.mapSize];
  state.mapSize  = opts.mapSize;
  state.rows     = size.rows;
  state.cols     = size.cols;
  state.faction  = opts.faction;
  state.turn     = 1;
  state.gameOver = false;
  state.units    = [];
  state.cities   = [];
  state.techs    = [];
  state.selected = null;
  state.reach    = new Map();
  state.resources = { food:120, wood:200, stone:150, iron:40, gold:30, science:0 };

  state.map = generateMap(state.rows, state.cols);

  // Kezdőpozíciók
  const startR = Math.floor(state.rows / 2);
  const startC = 3;
  const aiR = Math.floor(state.rows / 2);
  const aiC = state.cols - 4;

  for (let dr = -1; dr <= 1; dr++) {
    for (let dc = -1; dc <= 1; dc++) {
      ensureLand(state.map, Math.min(state.rows - 1, Math.max(0, startR + dr)), wrapCol(startC + dc));
      ensureLand(state.map, Math.min(state.rows - 1, Math.max(0, aiR + dr)), wrapCol(aiC + dc));
    }
  }

  // Játékos város
  state.cities.push({
    id: cityIdSeq++, name: 'Főváros', owner: 'player',
    r: startR, c: startC, level: 1, population: 2,
    buildings: { townhall: 1, barracks: 1, farm: 1 },
    production: 0, productionGoal: 60
  });

  // Játékos egységek
  state.units.push({
    id: unitIdSeq++, type: 'warrior', owner: 'player',
    r: startR, c: wrapCol(startC + 1), hp: 100, maxHp: 100, moveLeft: 3
  });
  state.units.push({
    id: unitIdSeq++, type: 'settler', owner: 'player',
    r: wrapCol(startC - 1 < 0 ? state.cols - 1 : startC - 1), c: wrapCol(startC - 1),
    hp: 100, maxHp: 100, moveLeft: 3
  });
  state.units.push({
    id: unitIdSeq++, type: 'scout', owner: 'player',
    r: Math.max(0, startR - 1), c: startC, hp: 150, maxHp: 150, moveLeft: 5
  });

  // AI város + egységek
  state.cities.push({
    id: cityIdSeq++, name: 'Ellenséges város', owner: 'ai',
    r: aiR, c: aiC, level: 2, population: 3,
    buildings: { townhall: 2, barracks: 1 },
    production: 0, productionGoal: 80
  });
  state.units.push({
    id: unitIdSeq++, type: 'warrior', owner: 'ai',
    r: aiR, c: wrapCol(aiC - 1), hp: 100, maxHp: 100, moveLeft: 3
  });
  state.units.push({
    id: unitIdSeq++, type: 'archer', owner: 'ai',
    r: Math.max(0, aiR - 1), c: aiC, hp: 120, maxHp: 120, moveLeft: 3
  });

  recomputeProduction();
  showScreen('screen-game');
  renderAll();
  log('Új játék indult – ' + size.label);
  toast('Új játék elindítva: ' + size.label, 'ok');
}

/* ============================================================
   8. RENDERELÉS
   ============================================================ */

function renderAll() {
  renderTopbar();
  renderMap();
  renderLeftPanel();
  renderSelectionPanel();
  renderMinimap();
  $('turn-num').textContent = state.turn;
}

/* --- TOPBAR --- */
function renderTopbar() {
  const r = state.resources;
  const p = state.production;
  const items = [
    ['food',   '🍖', r.food,   p.food],
    ['wood',   '🪵', r.wood,   p.wood],
    ['stone',  '🪨', r.stone,  p.stone],
    ['iron',   '⚙️', r.iron,   p.iron],
    ['gold',   '💰', r.gold,   p.gold],
    ['science','🔬', r.science, p.science]
  ];
  $('resources').innerHTML = items.map(([k, ic, val, delta]) => `
    <div class="res-item" title="${RESOURCES[k] ? RESOURCES[k].name : 'Tudomány'}">
      <span>${ic}</span><span>${Math.floor(val)}</span>
      ${delta > 0 ? `<span class="delta">+${delta}</span>` : ''}
    </div>
  `).join('');
}

/* --- TÉRKÉP --- */
function renderMap() {
  const mapEl = $('map');
  mapEl.style.gridTemplateColumns = `repeat(${state.cols}, var(--cell))`;

  const selectedUnit = state.selected?.type === 'unit' ? getUnit(state.selected.id) : null;

  let html = '';
  for (let r = 0; r < state.rows; r++) {
    for (let c = 0; c < state.cols; c++) {
      const tile = state.map[r][c];
      const def = TERRAIN[tile.terrain];
      const classes = ['cell'];

      if (state.reach.has(`${r},${c}`)) classes.push('reach');

      const city = cityAt(r, c);
      const unit = unitAt(r, c);

      if (selectedUnit && selectedUnit.r === r && selectedUnit.c === c) classes.push('sel');

      let inner = '';
      if (city) {
        inner = `<span class="ico ${city.owner}">🏙️</span>`;
      } else if (unit) {
        inner = `<span class="ico ${unit.owner}">${UNIT_TYPES[unit.type].icon}</span>`;
      } else if (tile.resource) {
        inner = `<span class="res ${tile.resource}"></span>`;
      }

      const title = `${def.name}${tile.resource ? ' • ' + RESOURCES[tile.resource].name : ''}`;
      html += `<div class="${classes.join(' ')}" style="background:${def.color}"
                    data-r="${r}" data-c="${c}" title="${title}">${inner}</div>`;
    }
  }
  mapEl.innerHTML = html;
}

/* --- BAL PANEL --- */
function renderLeftPanel() {
  const faction = FACTIONS[state.faction];
  const myCities = state.cities.filter(c => c.owner === 'player');
  const myUnits  = state.units.filter(u => u.owner === 'player');

  $('empire-info').innerHTML = `
    <div class="stat-row"><span>Frakció</span><span>${faction.icon} ${faction.name.split(' ')[0]}</span></div>
    <div class="stat-row"><span>Városok</span><span>${myCities.length}</span></div>
    <div class="stat-row"><span>Egységek</span><span>${myUnits.length}</span></div>
    <div class="stat-row"><span>Korszak</span><span>${currentEra()}</span></div>
  `;

  $('stats').innerHTML = `
    <div class="stat-row"><span>Kifejlesztett tech</span><span>${state.techs.length}/${TECHS.length}</span></div>
    <div class="stat-row"><span>Össz. népesség</span><span>${myCities.reduce((s, c) => s + c.population, 0)}</span></div>
    <div class="stat-row"><span>Ellenséges egység</span><span>${state.units.filter(u => u.owner === 'ai').length}</span></div>
  `;
}

/* --- MINIMAP --- */
function renderMinimap() {
  const cv = $('minimap');
  const targetW = 200;
  cv.width  = targetW;
  cv.height = Math.max(40, Math.round(targetW * state.rows / state.cols));

  const ctx = cv.getContext('2d');
  const cw = cv.width / state.cols;
  const ch = cv.height / state.rows;

  ctx.clearRect(0, 0, cv.width, cv.height);
  for (let r = 0; r < state.rows; r++) {
    for (let c = 0; c < state.cols; c++) {
      ctx.fillStyle = TERRAIN[state.map[r][c].terrain].color;
      ctx.fillRect(Math.floor(c * cw), Math.floor(r * ch), Math.ceil(cw), Math.ceil(ch));
    }
  }

  state.cities.forEach(city => {
    ctx.fillStyle = city.owner === 'player' ? '#ffd76e' : '#ff5c5c';
    ctx.fillRect(Math.floor(city.c * cw) - 1, Math.floor(city.r * ch) - 1, Math.ceil(cw) + 2, Math.ceil(ch) + 2);
  });
  state.units.forEach(u => {
    if (u.owner !== 'player') return;
    ctx.fillStyle = '#ffffff';
    ctx.fillRect(Math.floor(u.c * cw), Math.floor(u.r * ch), Math.max(1, Math.ceil(cw)), Math.max(1, Math.ceil(ch)));
  });
}

/* --- JOBB PANEL --- */
function renderSelectionPanel() {
  const panel = $('selection-panel');

  if (state.selected?.type === 'unit') {
    const u = getUnit(state.selected.id);
    if (!u) { state.selected = null; return renderSelectionPanel(); }
    const def = UNIT_TYPES[u.type];
    const dmg = def.dmg[0] === def.dmg[1] ? `${def.dmg[0]}` : `${def.dmg[0]}-${def.dmg[1]}`;
    const hpPct = Math.max(0, (u.hp / u.maxHp) * 100);

    panel.innerHTML = `
      <div class="unit-card">
        <h4>${def.icon} ${def.name}</h4>
        <div class="type">Saját egység</div>

        <div class="bar hp"><div style="width:${hpPct}%"></div></div>
        <div class="stat-row"><span>Életerő</span><span>${u.hp} / ${u.maxHp}</span></div>
        <div class="stat-row"><span>Sebzés</span><span>${dmg}</span></div>
        <div class="stat-row"><span>Mozgáspont</span><span>${u.moveLeft} / ${def.move}</span></div>

        <div class="action-list">
          ${u.type === 'settler'
            ? `<button class="btn" onclick="foundCity()">🏙️ Város alapítása</button>`
            : ''}
          <button class="btn" onclick="restUnit()">🛌 Egység körének vége</button>
        </div>
      </div>
      <p class="hint-text">A kiemelt cellákra kattintva mozgathatod az egységet. Szomszédos ellenséges egységre kattintva támadhatsz.</p>
    `;
    return;
  }

  panel.innerHTML = `
    <p class="hint-text">
      Kattints egy egységre a kiválasztáshoz, majd egy kiemelt cellára a mozgatáshoz.
      Kattints a városra az irányítási panel megnyitásához.
    </p>
  `;
}

/* ============================================================
   9. MOZGÁS ÉS HARC
   ============================================================ */

function isBlocked(r, c) {
  return !!(unitAt(r, c) || cityAt(r, c));
}

function reachableCells(unit) {
  const result = new Map();
  result.set(`${unit.r},${unit.c}`, 0);
  const queue = [[unit.r, unit.c, 0]];
  const dirs = [[-1, 0], [1, 0], [0, -1], [0, 1]];

  while (queue.length) {
    const [r, c, cost] = queue.shift();
    if (cost >= unit.moveLeft) continue;

    for (const [dr, dc] of dirs) {
      const nr = r + dr;
      const nc = wrapCol(c + dc);
      if (nr < 0 || nr >= state.rows) continue;
      if (isBlocked(nr, nc)) continue;

      const terrainCost = TERRAIN[state.map[nr][nc].terrain].cost;
      if (!isFinite(terrainCost)) continue;

      const newCost = cost + terrainCost;
      if (newCost > unit.moveLeft) continue;

      const key = `${nr},${nc}`;
      if (!result.has(key) || result.get(key) > newCost) {
        result.set(key, newCost);
        queue.push([nr, nc, newCost]);
      }
    }
  }
  return result;
}

function selectUnit(unit) {
  state.selected = { type: 'unit', id: unit.id };
  state.reach = reachableCells(unit);
  renderMap();
  renderSelectionPanel();
}

function deselect() {
  state.selected = null;
  state.reach = new Map();
  renderMap();
  renderSelectionPanel();
}

function moveUnit(unit, r, c) {
  const cost = state.reach.get(`${r},${c}`);
  if (cost === undefined) return;

  unit.r = r;
  unit.c = c;
  unit.moveLeft = Math.max(0, unit.moveLeft - cost);

  state.reach = reachableCells(unit);
  renderMap();
  renderSelectionPanel();
  renderMinimap();
  log(`${UNIT_TYPES[unit.type].name} elmozdult (${r}, ${c}) – maradék mozgás: ${unit.moveLeft}`);
}

function attack(attacker, defender) {
  if (attacker.moveLeft <= 0) {
    toast('Nincs elég mozgáspont a támadáshoz!', 'err');
    return;
  }

  const aDef = UNIT_TYPES[attacker.type];
  const dDef = UNIT_TYPES[defender.type];
  const dmg = randInt(aDef.dmg[0], aDef.dmg[1]) || 5;

  defender.hp -= dmg;
  attacker.moveLeft = 0;

  let msg = `${aDef.name} megtámadta a(z) ${dDef.name} egységet – ${dmg} sebzés.`;

  if (defender.hp <= 0) {
    state.units = state.units.filter(u => u.id !== defender.id);
    msg += ' Az egység megsemmisült!';
    toast('Ellenséges egység megsemmisítve!', 'ok');
  } else {
    // Ellencsapás
    const counter = Math.floor((randInt(dDef.dmg[0], dDef.dmg[1]) || 0) * 0.5);
    attacker.hp -= counter;
    msg += ` Ellencsapás: ${counter} sebzés.`;
    if (attacker.hp <= 0) {
      state.units = state.units.filter(u => u.id !== attacker.id);
      state.selected = null;
      state.reach = new Map();
      msg += ' Az egységed elesett!';
      toast('Egységed megsemmisült a harcban!', 'err');
    }
  }

  log(msg);
  renderAll();
}

/* --- TÉRKÉP KATTINTÁS --- */
$('map').addEventListener('click', (e) => {
  const cell = e.target.closest('.cell');
  if (!cell) return;
  const r = +cell.dataset.r;
  const c = +cell.dataset.c;

  const selUnit = state.selected?.type === 'unit' ? getUnit(state.selected.id) : null;

  // 1) Mozgatás kiemelt cellára
  if (selUnit && state.reach.has(`${r},${c}`) && !(selUnit.r === r && selUnit.c === c)) {
    moveUnit(selUnit, r, c);
    return;
  }

  // 2) Támadás szomszédos ellenségre
  if (selUnit) {
    const enemy = unitAt(r, c);
    if (enemy && enemy.owner !== 'player' && isAdjacent(selUnit, r, c)) {
      attack(selUnit, enemy);
      return;
    }
  }

  // 3) Saját egység kijelölése
  const u = unitAt(r, c);
  if (u && u.owner === 'player') {
    selectUnit(u);
    return;
  }

  // 4) Saját város megnyitása
  const city = cityAt(r, c);
  if (city && city.owner === 'player') {
    openCity(city.id);
    return;
  }

  if (city && city.owner === 'ai') {
    toast('Ez egy ellenséges város. Támadáshoz közelíts egy egységgel!', 'info');
    return;
  }

  deselect();
});

/* ============================================================
   10. EGYSÉG AKCIÓK
   ============================================================ */

function restUnit() {
  const u = getUnit(state.selected.id);
  if (!u) return;
  u.moveLeft = 0;
  toast(`${UNIT_TYPES[u.type].name} befejezte a körét.`, 'info');
  renderAll();
}

function foundCity() {
  const u = getUnit(state.selected.id);
  if (!u || u.type !== 'settler') return;
  if (cityAt(u.r, u.c)) { toast('Itt már áll város!', 'err'); return; }

  const name = 'Város ' + (state.cities.filter(c => c.owner === 'player').length + 1);
  state.cities.push({
    id: cityIdSeq++, name, owner: 'player',
    r: u.r, c: u.c, level: 1, population: 1,
    buildings: { townhall: 1 },
    production: 0, productionGoal: 60
  });
  state.units = state.units.filter(x => x.id !== u.id);
  state.selected = null;
  state.reach = new Map();

  recomputeProduction();
  renderAll();
  toast(`Új város alapítva: ${name}`, 'ok');
  log(`${name} megalapítva (${u.r}, ${u.c})`);
}

/* ============================================================
   11. VÁROSKEZELÉS
   ============================================================ */

function openCity(cityId) {
  const city = getCity(cityId);
  if (!city) return;

  const buildingsHtml = Object.entries(city.buildings).map(([key, lvl]) => {
    const b = BUILDING_TYPES[key];
    if (!b) return '';
    const nextCost = Math.round((b.baseCost.wood || 0) * Math.pow(1.5, lvl));
    const nextCostStone = Math.round((b.baseCost.stone || 0) * Math.pow(1.5, lvl));
    return `
      <div class="build-row">
        <div class="info">
          <b>${b.name}</b>
          <div>Szint: ${lvl} / 10 — ${b.desc}</div>
        </div>
        <button class="btn small" onclick="upgradeBuilding('${city.id}','${key}')"
          ${lvl >= 10 ? 'disabled' : ''}>
          ${lvl >= 10 ? 'MAX' : `Fejlesztés (🪵${nextCost} 🪨${nextCostStone})`}
        </button>
      </div>
    `;
  }).join('');

  const recruitHtml = Object.entries(UNIT_TYPES).map(([key, u]) => `
    <div class="build-row">
      <div class="info">
        <b>${u.icon} ${u.name}</b>
        <div>HP ${u.hp} • DMG ${u.dmg[0]}-${u.dmg[1]} • Mozgás ${u.move}</div>
      </div>
      <button class="btn small" onclick="recruitUnit('${city.id}','${key}')">
        Toborzás (🍖${u.cost.food} ⚙️${u.cost.iron || 0} 🪵${u.cost.wood || 0})
      </button>
    </div>
  `).join('');

  openModal(`🏙️ ${city.name}`, `
    <div class="city-head">
      <div>
        <h4>${city.name}</h4>
        <small>Szint ${city.level} • Népesség ${city.population} • Pozíció (${city.r}, ${city.c})</small>
      </div>
      <div style="text-align:right">
        <div style="font-size:12px;color:var(--muted)">Termelés</div>
        <div style="color:var(--gold);font-weight:700">+${(city.level * 5)} 🍖 / kör</div>
      </div>
    </div>

    <div class="section-label">Épületek</div>
    ${buildingsHtml}

    <div class="section-label">Egységek toborzása</div>
    ${recruitHtml}
  `, 'wide');
}

function upgradeBuilding(cityId, key) {
  const city = getCity(cityId);
  if (!city) return;
  const lvl = city.buildings[key] || 0;
  if (lvl >= 10) return;

  const b = BUILDING_TYPES[key];
  const costWood  = Math.round((b.baseCost.wood  || 0) * Math.pow(1.5, lvl));
  const costStone = Math.round((b.baseCost.stone || 0) * Math.pow(1.5, lvl));

  if (state.resources.wood < costWood || state.resources.stone < costStone) {
    toast('Nincs elég nyersanyag a fejlesztéshez!', 'err');
    return;
  }

  state.resources.wood  -= costWood;
  state.resources.stone -= costStone;
  city.buildings[key] = lvl + 1;
  if (key === 'townhall') city.level = Math.max(city.level, lvl + 1);

  recomputeProduction();
  renderAll();
  openCity(cityId);
  toast(`${b.name} fejlesztve: Szint ${lvl + 1}`, 'ok');
}

function recruitUnit(cityId, unitKey) {
  const city = getCity(cityId);
  const def = UNIT_TYPES[unitKey];
  if (!city || !def) return;

  const costFood = def.cost.food || 0;
  const costIron = def.cost.iron || 0;
  const costWood = def.cost.wood || 0;

  if (state.resources.food < costFood ||
      state.resources.iron < costIron ||
      state.resources.wood < costWood) {
    toast('Nincs elég nyersanyag a toborzáshoz!', 'err');
    return;
  }

  // Szabad cella keresése a város körül
  const dirs = [[0, 1], [0, -1], [1, 0], [-1, 0], [1, 1], [-1, -1]];
  let spot = null;
  for (const [dr, dc] of dirs) {
    const nr = city.r + dr;
    const nc = wrapCol(city.c + dc);
    if (nr < 0 || nr >= state.rows) continue;
    if (isBlocked(nr, nc)) continue;
    if (!isFinite(TERRAIN[state.map[nr][nc].terrain].cost)) continue;
    spot = { r: nr, c: nc };
    break;
  }

  if (!spot) { toast('Nincs szabad hely a város körül!', 'err'); return; }

  state.resources.food -= costFood;
  state.resources.iron -= costIron;
  state.resources.wood -= costWood;

  state.units.push({
    id: unitIdSeq++, type: unitKey, owner: 'player',
    r: spot.r, c: spot.c, hp: def.hp, maxHp: def.hp, moveLeft: def.move
  });

  renderAll();
  openCity(cityId);
  toast(`${def.name} toborozva!`, 'ok');
  log(`${city.name}: ${def.name} toborozva.`);
}

/* ============================================================
   12. TECHNOLÓGIAI FA
   ============================================================ */

function currentEra() {
  let era = 'Ókor';
  for (const e of ERAS) {
    const techsOfEra = TECHS.filter(t => t.era === e);
    if (techsOfEra.length && techsOfEra.every(t => state.techs.includes(t.id))) era = e;
    else break;
  }
  return era;
}

function openTechTree() {
  const html = ERAS.map(era => {
    const techs = TECHS.filter(t => t.era === era);
    if (!techs.length) return '';
    return `
      <div class="tech-era">
        <h4>${era}</h4>
        <div class="tech-grid">
          ${techs.map(t => techCardHtml(t)).join('')}
        </div>
      </div>
    `;
  }).join('');

  openModal('🔬 Technológiai fa', `
    <div style="display:flex;justify-content:space-between;align-items:center;margin-bottom:14px">
      <span style="color:var(--muted);font-size:12.5px">Korszak: <b style="color:var(--gold)">${currentEra()}</b></span>
      <span style="font-size:13px">🔬 Tudomány: <b style="color:var(--blue)">${Math.floor(state.resources.science)}</b></span>
    </div>
    ${html}
  `, 'wide');
}

function techCardHtml(t) {
  const researched = state.techs.includes(t.id);
  const reqsMet = t.req.every(r => state.techs.includes(r));
  const affordable = state.resources.science >= t.cost;

  let cls = 'tech-card';
  let btn = '';

  if (researched) {
    cls += ' researched';
    btn = `<span class="cost" style="color:var(--green)">✔ Kifejlesztve</span>`;
  } else if (!reqsMet) {
    cls += ' locked';
    btn = `<span class="cost">🔒 Előfeltétel: ${t.req.map(r => TECHS.find(x => x.id === r).name).join(', ')}</span>`;
  } else {
    cls += ' available';
    btn = `<button class="btn small ${affordable ? 'primary' : ''}" onclick="researchTech('${t.id}')"
             ${affordable ? '' : 'disabled'}>Kutatás (${t.cost} 🔬)</button>`;
  }

  return `
    <div class="${cls}">
      <h5>${t.name}</h5>
      <p>${t.effect}</p>
      ${btn}
    </div>
  `;
}

function researchTech(id) {
  const t = TECHS.find(x => x.id === id);
  if (!t || state.techs.includes(id)) return;
  if (!t.req.every(r => state.techs.includes(r))) { toast('Hiányzó előfeltétel!', 'err'); return; }
  if (state.resources.science < t.cost) { toast('Nincs elég tudománypont!', 'err'); return; }

  state.resources.science -= t.cost;
  state.techs.push(id);

  toast(`Kutatás befejezve: ${t.name}`, 'ok');
  log(`Új technológia kifejlesztve: ${t.name}`);
  renderAll();
  openTechTree();
}

/* ============================================================
   13. KÖRKEZELÉS
   ============================================================ */

function recomputeProduction() {
  const p = { food:0, wood:0, stone:0, iron:0, gold:0, science:0 };
  state.cities.filter(c => c.owner === 'player').forEach(city => {
    p.food += (city.buildings.farm || 0) * 10;
    p.wood += city.level * 2;
    p.stone += city.level * 1;
    p.science += city.level * 2;
    if (city.buildings.market) p.gold += city.buildings.market * 2;
  });
  p.science += 5;
  state.production = p;
}

function endTurn() {
  if (state.gameOver) return;

  const pending = state.units.filter(u => u.owner === 'player' && u.moveLeft > 0);
  if (pending.length > 0) {
    showConfirm(
      'Kör befejezése',
      `${pending.length} egységednek még van mozgáspontja. Biztosan befejezed a kört?`,
      () => doEndTurn()
    );
    return;
  }
  doEndTurn();
}

function doEndTurn() {
  closeModal();

  // 1) Nyersanyagok begyűjtése
  recomputeProduction();
  for (const k in state.production) {
    state.resources[k] = (state.resources[k] || 0) + state.production[k];
  }

  // 2) AI lépések
  aiTurn();

  // 3) Következő kör
  state.turn++;
  state.units.forEach(u => { u.moveLeft = UNIT_TYPES[u.type].move; });
  state.cities.filter(c => c.owner === 'player').forEach(c => { c.population++; });

  state.selected = null;
  state.reach = new Map();

  // 4) Győzelmi feltételek ellenőrzése
  checkVictory();

  renderAll();
  log(`Kör ${state.turn} elkezdődött.`);
  toast(`Kör ${state.turn}`, 'info');
}

function aiTurn() {
  const playerCity = state.cities.find(c => c.owner === 'player');
  const aiUnits = state.units.filter(u => u.owner === 'ai');

  aiUnits.forEach(u => {
    u.moveLeft = UNIT_TYPES[u.type].move;

    for (let step = 0; step < u.moveLeft; step++) {
      const dirs = [[-1, 0], [1, 0], [0, -1], [0, 1]];
      let best = null;
      let bestDist = Infinity;

      for (const [dr, dc] of dirs) {
        const nr = u.r + dr;
        const nc = wrapCol(u.c + dc);
        if (nr < 0 || nr >= state.rows) continue;
        if (isBlocked(nr, nc)) continue;
        if (!isFinite(TERRAIN[state.map[nr][nc].terrain].cost)) continue;

        let dist = 999;
        if (playerCity) {
          const dr2 = Math.abs(nr - playerCity.r);
          const dc2 = Math.min(Math.abs(nc - playerCity.c), state.cols - Math.abs(nc - playerCity.c));
          dist = dr2 + dc2;
        }
        if (dist < bestDist) { bestDist = dist; best = { r: nr, c: nc }; }
      }

      if (best && Math.random() < 0.75) {
        u.r = best.r; u.c = best.c;
      } else if (best) {
        u.r = best.r; u.c = best.c;
      } else {
        break;
      }
    }
  });
}

function checkVictory() {
  const playerUnits = state.units.filter(u => u.owner === 'player').length;
  const playerCities = state.cities.filter(c => c.owner === 'player').length;
  const aiUnits = state.units.filter(u => u.owner === 'ai').length;
  const aiCities = state.cities.filter(c => c.owner === 'ai').length;

  if (aiUnits === 0 && aiCities === 0) {
    state.gameOver = true;
    showVictory('🏆 KATONAI GYŐZELEM', 'Minden ellenséges várost és egységet legyőztél!');
    return;
  }

  if (playerUnits === 0 && playerCities === 0) {
    state.gameOver = true;
    showVictory('💀 VERESÉG', 'Minden egységed és városod elveszett.');
    return;
  }

  if (state.techs.length === TECHS.length) {
    state.gameOver = true;
    showVictory('🔬 TECHNOLÓGIAI GYŐZELEM', 'Kifejlesztetted az összes technológiát!');
    return;
  }

  if (state.resources.gold >= 1000) {
    state.gameOver = true;
    showVictory('💰 GAZDASÁGI GYŐZELEM', 'Elérted a Nemesfém célértéket (1000)!');
  }
}

function showVictory(title, text) {
  openModal(title, `
    <div style="text-align:center;padding:20px 0">
      <p style="font-size:15px;line-height:1.7;margin-bottom:24px">${text}</p>
      <p style="color:var(--muted);font-size:13px;margin-bottom:24px">
        Körök száma: <b>${state.turn}</b> • Kifejlesztett tech: <b>${state.techs.length}</b>
      </p>
      <button class="btn primary" onclick="closeModal();backToMenu()">Vissza a főmenübe</button>
    </div>
  `, 'small');
}

$('btn-endturn').addEventListener('click', endTurn);

/* ============================================================
   14. MENTÉS / BETÖLTÉS
   ============================================================ */

function snapshot() {
  return {
    map: state.map,
    units: state.units,
    cities: state.cities,
    resources: state.resources,
    techs: state.techs,
    turn: state.turn,
    rows: state.rows,
    cols: state.cols,
    mapSize: state.mapSize,
    faction: state.faction
  };
}

function restore(snap) {
  state.map       = snap.map;
  state.units     = snap.units;
  state.cities    = snap.cities;
  state.resources = snap.resources;
  state.techs     = snap.techs;
  state.turn      = snap.turn;
  state.rows      = snap.rows;
  state.cols      = snap.cols;
  state.mapSize   = snap.mapSize;
  state.faction   = snap.faction;
  state.selected  = null;
  state.reach     = new Map();
  state.gameOver  = false;

  unitIdSeq = Math.max(0, ...state.units.map(u => u.id)) + 1;
  cityIdSeq = Math.max(0, ...state.cities.map(c => c.id)) + 1;

  recomputeProduction();
  showScreen('screen-game');
  renderAll();
}

function loadSaves() {
  return JSON.parse(localStorage.getItem('foundation_saves') || '[]');
}
function persistSaves(saves) {
  localStorage.setItem('foundation_saves', JSON.stringify(saves));
}

function openSaveModal(mode) {
  if (mode === 'save') {
    openModal('💾 Játék mentése', `
      <label>Mentés neve</label>
      <input id="save-name" type="text" value="Mentés – Kör ${state.turn}">
      <p class="hint-text" style="margin-top:14px">
        A jelenlegi játékállapot (térkép, egységek, városok, nyersanyagok, technológiák)
        elmentésre kerül a böngésző tárolójába.
      </p>
      <div style="display:flex;gap:8px;margin-top:20px;justify-content:flex-end">
        <button class="btn" onclick="closeModal()">Mégse</button>
        <button class="btn primary" onclick="doSave()">Mentés</button>
      </div>
    `, 'small');
    return;
  }

  const saves = loadSaves();
  const body = saves.length === 0
    ? `<p class="hint-text">Még nincs mentett játékod.</p>`
    : saves.map(s => `
        <div class="save-row">
          <div>
            <b>${s.name}</b>
            <div class="meta">${s.date} • Kör ${s.snapshot.turn} • ${MAP_SIZES[s.snapshot.mapSize].label.split(' ')[0]}</div>
          </div>
          <div style="display:flex;gap:6px">
            <button class="btn small primary" onclick="doLoad('${s.id}')">Betöltés</button>
            <button class="btn small danger" onclick="doDeleteSave('${s.id}')">Törlés</button>
          </div>
        </div>
      `).join('');

  openModal('📂 Játék betöltése', body);
}

function doSave() {
  const name = $('save-name').value.trim() || ('Mentés – Kör ' + state.turn);
  const saves = loadSaves();
  saves.push({
    id: 'save_' + Date.now(),
    name,
    date: new Date().toLocaleString('hu-HU'),
    snapshot: snapshot()
  });
  persistSaves(saves);
  closeModal();
  toast('Játék elmentve: ' + name, 'ok');
  log('Játékállapot elmentve.');
}

function doLoad(id) {
  const saves = loadSaves();
  const s = saves.find(x => x.id === id);
  if (!s) { toast('A mentés nem található!', 'err'); return; }
  closeModal();
  restore(s.snapshot);
  toast('Játék betöltve: ' + s.name, 'ok');
  log('Játékállapot betöltve: ' + s.name);
}

function doDeleteSave(id) {
  showConfirm('Mentés törlése', 'Biztosan törlöd ezt a mentést? A művelet végleges.', () => {
    persistSaves(loadSaves().filter(x => x.id !== id));
    toast('Mentés törölve.', 'info');
    openSaveModal('load');
  });
}

/* ============================================================
   15. ÚJ JÁTÉK BEÁLLÍTÓ MODAL
   ============================================================ */

function openNewGameModal() {
  openModal('🎮 Új játék', `
    <label>Térkép mérete</label>
    <select id="opt-mapsize">
      ${Object.entries(MAP_SIZES).map(([k, v]) =>
        `<option value="${k}" ${k === 'small' ? 'selected' : ''}>${v.label}</option>`).join('')}
    </select>

    <label>Frakció</label>
    <select id="opt-faction">
      ${Object.entries(FACTIONS).map(([k, v]) =>
        `<option value="${k}">${v.icon} ${v.name}</option>`).join('')}
    </select>

    <label>AI ellenfelek száma</label>
    <select id="opt-ai">
      <option value="1" selected>1 ellenfél</option>
      <option value="2">2 ellenfél</option>
      <option value="3">3 ellenfél</option>
    </select>

    <label>Nehézségi szint</label>
    <select id="opt-difficulty">
      <option value="easy">Könnyű</option>
      <option value="normal" selected>Normál</option>
      <option value="hard">Nehéz</option>
    </select>

    <p class="hint-text" style="margin-top:16px">
      A pálya a megadott méret és a terep-eloszlási szabályok alapján generálódik.
      A kezdő egységeid és a városod a pálya nyugati részén kapnak helyet.
    </p>

    <div style="display:flex;gap:8px;margin-top:22px;justify-content:flex-end">
      <button class="btn" onclick="closeModal()">Mégse</button>
      <button class="btn primary" onclick="startFromModal()">Játék indítása</button>
    </div>
  `);
}

function startFromModal() {
  const opts = {
    mapSize: $('opt-mapsize').value,
    faction: $('opt-faction').value,
    aiCount: +$('opt-ai').value,
    difficulty: $('opt-difficulty').value
  };
  closeModal();
  startNewGame(opts);
}

/* ============================================================
   16. BEÁLLÍTÁSOK
   ============================================================ */

function openSettings() {
  openModal('⚙️ Beállítások', `
    <div class="setting-row">
      <label>Cella méret</label>
      <input type="range" id="set-cell" min="24" max="64" step="4" value="${state.settings.cellSize}">
    </div>
    <div class="setting-row">
      <label>Animációk</label>
      <input type="checkbox" id="set-anim" ${state.settings.animations ? 'checked' : ''}>
    </div>
    <div class="setting-row">
      <label>Hangeffektek</label>
      <input type="checkbox" id="set-sound">
    </div>
    <div class="setting-row" style="border-bottom:none">
      <label>Nehézség</label>
      <select id="set-diff" style="width:160px">
        <option value="easy"   ${state.settings.difficulty === 'easy' ? 'selected' : ''}>Könnyű</option>
        <option value="normal" ${state.settings.difficulty === 'normal' ? 'selected' : ''}>Normál</option>
        <option value="hard"   ${state.settings.difficulty === 'hard' ? 'selected' : ''}>Nehéz</option>
      </select>
    </div>

    <div style="display:flex;gap:8px;margin-top:22px;justify-content:flex-end">
      <button class="btn" onclick="closeModal()">Bezárás</button>
      <button class="btn primary" onclick="applySettings()">Alkalmazás</button>
    </div>
  `, 'small');

  $('set-cell').addEventListener('input', (e) => {
    document.documentElement.style.setProperty('--cell', e.target.value + 'px');
  });
}

function applySettings() {
  state.settings.cellSize   = +$('set-cell').value;
  state.settings.animations = $('set-anim').checked;
  state.settings.difficulty = $('set-diff').value;
  document.documentElement.style.setProperty('--cell', state.settings.cellSize + 'px');
  localStorage.setItem('foundation_settings', JSON.stringify(state.settings));
  closeModal();
  toast('Beállítások elmentve.', 'ok');
  if ($('screen-game').classList.contains('active')) renderMap();
}

/* ============================================================
   17. HELP
   ============================================================ */

function openHelp() {
  openModal('❓ Súgó – Civilopédia', `
    <div class="section-label">Irányítás</div>
    <ul style="line-height:1.9;font-size:13px;padding-left:18px">
      <li>Kattints egy egységre a kiválasztáshoz.</li>
      <li>A kiemelt cellákra kattintva mozgathatod az egységet.</li>
      <li>Szomszédos ellenséges egységre kattintva támadhatsz.</li>
      <li>A városra kattintva megnyílik az irányítási panel.</li>
      <li>A „Kör befejezése” gombbal adod át az irányítást az AI-nak.</li>
    </ul>

    <div class="section-label">Terep típusok</div>
    <ul style="line-height:1.9;font-size:13px;padding-left:18px">
      ${Object.values(TERRAIN).map(t =>
        `<li><span style="display:inline-block;width:12px;height:12px;background:${t.color};border-radius:2px;margin-right:6px"></span>
         ${t.name} – mozgás költség: ${isFinite(t.cost) ? t.cost : 'járhatatlan'}</li>`).join('')}
    </ul>

    <div class="section-label">Győzelmi feltételek</div>
    <ul style="line-height:1.9;font-size:13px;padding-left:18px">
      <li><b>Katonai:</b> minden ellenséges egység és város megsemmisítése.</li>
      <li><b>Gazdasági:</b> 1000 Nemesfém összegyűjtése.</li>
      <li><b>Technológiai:</b> az összes technológia kifejlesztése.</li>
    </ul>
  `, 'wide');
}

/* ============================================================
   18. MODAL KEZELÉS
   ============================================================ */

function openModal(title, html, size = '') {
  $('modal-title').textContent = title;
  $('modal-body').innerHTML = html;
  $('modal').className = size;
  $('modal-overlay').classList.add('show');
}

function closeModal() {
  $('modal-overlay').classList.remove('show');
}

$('modal-overlay').addEventListener('click', (e) => {
  if (e.target.id === 'modal-overlay') closeModal();
});

document.addEventListener('keydown', (e) => {
  if (e.key === 'Escape') closeModal();
});

/* Megerősítő dialógus */
let confirmCallback = null;

function showConfirm(title, text, onYes) {
  confirmCallback = onYes;
  openModal(title, `
    <p style="line-height:1.7;font-size:14px">${text}</p>
    <div style="display:flex;gap:8px;margin-top:22px;justify-content:flex-end">
      <button class="btn" onclick="closeModal()">Mégse</button>
      <button class="btn primary" onclick="confirmYes()">Megerősítés</button>
    </div>
  `, 'small');
}

function confirmYes() {
  const cb = confirmCallback;
  confirmCallback = null;
  closeModal();
  if (cb) cb();
}

/* ============================================================
   19. ESEMÉNYEK BEKÖTÉSE
   ============================================================ */

$('btn-newgame').addEventListener('click', openNewGameModal);
$('btn-loadgame').addEventListener('click', () => openSaveModal('load'));
$('btn-settings-menu').addEventListener('click', openSettings);

/* ============================================================
   20. INICIALIZÁLÁS
   ============================================================ */

(function init() {
  seedDemoUser();

  // Betöltött beállítások
  const savedSettings = localStorage.getItem('foundation_settings');
  if (savedSettings) {
    try {
      state.settings = { ...state.settings, ...JSON.parse(savedSettings) };
    } catch (e) { /* ignore */ }
  }
  document.documentElement.style.setProperty('--cell', state.settings.cellSize + 'px');

  showAuthTab('login');
})();
