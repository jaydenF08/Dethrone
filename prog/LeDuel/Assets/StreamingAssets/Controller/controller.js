// LE DUEL — manette téléphone.
// Page servie par le jeu Unity lui-même (composant PmcHost du package Phone Mass Controllers).
//
// Téléphone -> jeu :  {type:"select",  choice:"attaque"|"parade"|"feinte"}
//                     {type:"confirm", choice}
//                     {type:"replay"}
//                     {type:"hello"}   (demande l'état actuel)
// Jeu -> téléphone :  {type:"state", phase:"choose"|"reveal"|"result", selected, player, cpu, result, explain, you, computer}
import { connect, vibrate, keepScreenOn } from './pmc.js';

const $ = (id) => document.getElementById(id);
const cards = [...document.querySelectorAll('.carte')];
let state = { phase: 'choose', selected: '' };
let selected = '';

const pmc = connect({ name: 'Joueur' });
window.pmc = pmc; // pratique pour déboguer

pmc.on('status', (s) => {
  const el = $('status');
  el.dataset.s = s;
  el.textContent = { open: 'Connecté au jeu', connecting: 'Connexion au jeu…', reconnecting: 'Reconnexion…', closed: 'Déconnecté — rechargez la page' }[s] ?? s;
});
pmc.on('welcome', () => pmc.send({ type: 'hello' }));
pmc.on('reject', (r) => { $('status').textContent = 'Refusé par le jeu : ' + (r?.reason ?? ''); });
pmc.on('message', (d) => { if (d && d.type === 'state') render(d); });

// ---- actions du joueur ----------------------------------------------------------
for (const c of cards) {
  c.addEventListener('click', () => {
    if (state.phase !== 'choose') return;
    selected = c.dataset.choice;
    paintSelection();
    vibrate(12);
    pmc.send({ type: 'select', choice: selected });
    keepScreenOn();
  });
}

$('confirm').addEventListener('click', () => {
  if (state.phase !== 'choose' || !selected) return;
  vibrate([20, 40, 20]);
  pmc.send({ type: 'confirm', choice: selected });
});

$('replay').addEventListener('click', () => {
  vibrate(12);
  pmc.send({ type: 'replay' });
});

// ---- affichage ------------------------------------------------------------------
function show(screen) {
  for (const s of ['choose', 'reveal', 'result']) $(s).hidden = s !== screen;
}

function paintSelection() {
  for (const c of cards) c.classList.toggle('on', c.dataset.choice === selected);
  $('choose').querySelector('.cartes').classList.toggle('choisi', !!selected);
  $('confirm').disabled = !selected;
}

function render(s) {
  const prevPhase = state.phase;
  state = s;
  show(s.phase);
  $('score').textContent = `Vous ${s.you} – ${s.computer} Ordinateur`;

  if (s.phase === 'choose') {
    // la sélection peut aussi venir de la souris / du clavier sur l'ordinateur
    selected = s.selected || '';
    paintSelection();
  } else if (s.phase === 'reveal') {
    $('reveal-player').src = `img/${s.player}.png`;
  } else if (s.phase === 'result') {
    $('plate').src = `img/${s.result}.png`;
    $('plate').alt = s.result;
    $('explain').textContent = s.explain;
    $('res-player').src = `img/${s.player}.png`;
    $('res-cpu').src = `img/${s.cpu}.png`;
    if (prevPhase !== 'result') vibrate(s.result === 'victoire' ? [30, 60, 30, 60, 80] : s.result === 'defaite' ? 250 : 60);
  }
}
