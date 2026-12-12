(() => {
  'use strict';

  if (location.pathname.endsWith('/docs/specs/visual-study.html')) {
    document.getElementById('illustrated-casebook').href = '../../dist/slice/index.html';
  }

  const cases = new Map([...earlyCases, ...lateCases].map(item => [item.id, item]));
  const tiles = [...document.querySelectorAll('button[data-case]')];
  const piece = document.getElementById('piece');
  const start = document.getElementById('start');
  const roll = document.getElementById('roll');
  const dieFace = document.getElementById('die-face');
  const ledger = document.getElementById('ledger');
  const folio = document.getElementById('folio');
  const content = document.getElementById('folio-content');
  const briefing = document.getElementById('briefing');
  const board = document.getElementById('play-board');
  const enterBoard = document.getElementById('enter-board');
  const savedProgress = document.getElementById('saved-progress');
  const soloKey = 'ghost-god-go.board.v1';
  const seatKey = 'ghost-god-go.seats';
  const seatPicker = document.querySelector('.seat-picker');
  const nameBox = document.getElementById('clerk-names');
  const feature = document.getElementById('open-feature');
  const envelope = document.getElementById('open-packet');
  const labels = {
    superstition: ['Superstition', 'Restrict a practice'],
    religion: ['Religion', 'Register worship'],
    state: ['State cult', 'Promote a public rite'],
    folklore: ['Folklore', 'Archive the account']
  };
  const tracks = [
    ['Ministry approval', 'How well the report serves your superiors.'],
    ['Local order', 'How the recommendation affects local trust.'],
    ['Enlightenment image', 'How the bureau appears to people judging Japan’s progress.']
  ];
  const illustrations = {
    ...storyArt,
    sekien: {
      file: 'sekien-tengu.webp', width: 800, height: 1106,
      alt: 'A birdlike tengu perches in branches, its head turned toward the label 天狗 at upper left.',
      credit: 'Toriyama Sekien, “Tengu,” Gazu hyakki yagyō, 1805 printing. Cropped from the National Diet Library, Japan, PID 2553975, image 10.',
      label: 'Full opening at NDL', url: 'https://dl.ndl.go.jp/pid/2553975/1/10'
    },
    shrine: {
      file: 'shohoku-register.jpg', width: 1599, height: 1277,
      alt: 'An open handwritten register lists a village shrine in Niino Higashimura, with columns for its history and buildings.',
      credit: 'Shōhoku district shrine register, November 1879, image 3. 資料提供：岡山県立図書館「デジタル岡山大百科」. Okayama Prefectural Library, M2004093016450042440.',
      label: 'Collection record', url: 'https://adeac.jp/okayama-pref-digioka/catalog/M2004093016450042440',
      license: 'https://creativecommons.org/licenses/by/4.0/', licenseLabel: 'CC BY 4.0'
    }
  };
  const filed = new Map();
  const drafts = new Map();
  const initialScores = [4, 4, 4];
  let seatCount = 2;
  let names = [];
  let scores = [...initialScores];
  let position = -1;
  let face = 1;
  let returnFocus = null;
  let movement = 0;
  let rolling = false;

  function el(tag, value, className) {
    const node = document.createElement(tag);
    if (value != null) node.textContent = value;
    if (className) node.className = className;
    return node;
  }

  function button(label, action, className) {
    const node = el('button', label, className);
    node.type = 'button';
    node.addEventListener('click', action);
    return node;
  }

  function link(label, url) {
    const node = el('a', label);
    node.href = url;
    node.target = '_blank';
    node.rel = 'noopener noreferrer';
    return node;
  }

  function storyFor(item) {
    if (storyFiles[item.id]) return storyFiles[item.id];
    return {
      pages: [
        {label: item.place + ' · ' + item.date, title: 'What the source records', text: item.account, source: item.source, url: item.url,
          art: item.id === 'shrine' ? 'shrine' : undefined},
        {label: item.place, title: 'A second piece of evidence', text: item.extra, source: item.source, url: item.url}
      ],
      annotations: [
        {label: 'Keep the local account', text: item.account, page: 0},
        {label: 'Add the other evidence', text: item.extra, page: 1}
      ]
    };
  }

  function clerkName(seat) {
    const name = names[seat];
    if (!name) return 'Clerk ' + (seat + 1);
    return names.filter(other => other === name).length > 1 ? name + ' (clerk ' + (seat + 1) + ')' : name;
  }

  function pendingItem() {
    if (seatCount > 1) {
      for (const [id, row] of filed) if (!row.review) return cases.get(id);
    }
    return null;
  }

  function currentClerk() { return filed.size % seatCount; }
  function nextSeat(row) { return (row.author + 1) % seatCount; }
  function complete() { return filed.size === tiles.length && !pendingItem(); }

  function record(id, stamp, entry, review = null) {
    const choice = cases.get(id)?.choices[stamp];
    if (!choice || !Object.hasOwn(labels, stamp) || filed.has(id) || pendingItem()) return;
    scores = scores.map((value, i) => Math.min(10, Math.max(0, value + choice.delta[i])));
    const excerpt = typeof entry === 'string' && entry.trim() ? entry.trim().slice(0, 700) : choice.entry;
    filed.set(id, {stamp, entry: excerpt, author: currentClerk(), after: scores, review});
  }

  function keyForDesk() {
    return seatCount === 1 ? soloKey : 'ghost-god-go.shared.v1.' + seatCount;
  }

  function save() {
    try {
      const entries = Array.from(filed, ([id, row]) => [id, row.stamp, row.entry, row.review, row.packet]);
      localStorage.setItem(keyForDesk(), JSON.stringify({ entries, position, face, names, drafts: [...drafts] }));
    } catch {
      // The board also plays in browsers that disable storage for local files.
    }
  }

  function restore() {
    filed.clear();
    drafts.clear();
    scores = [...initialScores];
    position = -1;
    face = 1;
    names = Array(seatCount).fill('');
    let saved;
    try {
      saved = JSON.parse(localStorage.getItem(keyForDesk()));
    } catch {
      return;
    }
    if (!saved || !Array.isArray(saved.entries)) return;
    if (Array.isArray(saved.names)) names = names.map((_, i) =>
      typeof saved.names[i] === 'string' ? saved.names[i].trim().slice(0, 24) : '');
    for (const entry of saved.entries) {
      if (!Array.isArray(entry) || !cases.has(entry[0])) continue;
      const [id, stamp, excerpt, savedReview] = entry;
      let review = null;
      if (seatCount > 1 && Number.isInteger(savedReview?.annotation) &&
          storyFor(cases.get(id)).annotations[savedReview.annotation] && typeof savedReview.text === 'string' && savedReview.text.trim()) {
        review = { annotation: savedReview.annotation, text: savedReview.text.trim().slice(0, 700),
          also: savedReview.also !== stamp && Object.hasOwn(labels, savedReview.also) ? savedReview.also : '' };
      }
      record(id, stamp, excerpt, review);
      const packet = entry[4];
      const row = filed.get(id);
      if (row && (seatCount === 1 || row.review) &&
          Number.isInteger(packet?.index) && opportunityFiles[id]?.options[packet.index] &&
          Number.isInteger(packet.by) && packet.by >= 0 && packet.by < seatCount) {
        row.packet = {index: packet.index, by: packet.by};
      }
    }
    if (Number.isInteger(saved.position) && tiles[saved.position]) position = saved.position;
    if (Number.isInteger(saved.face) && saved.face >= 1 && saved.face <= 6) face = saved.face;
    if (Array.isArray(saved.drafts)) {
      for (const pair of saved.drafts) {
        if (!Array.isArray(pair)) continue;
        const [id, draft] = pair;
        if (!cases.has(id) || !draft || typeof draft !== 'object') continue;
        const row = filed.get(id);
        if (!row && Object.hasOwn(labels, draft.stamp)) {
          const wording = {};
          for (const key of Object.keys(labels)) {
            if (typeof draft.wording?.[key] === 'string') wording[key] = draft.wording[key].slice(0, 700);
          }
          drafts.set(id, {stamp: draft.stamp, wording});
        } else if (row && !row.review && seatCount > 1 && Number.isInteger(draft.annotation) &&
            storyFor(cases.get(id)).annotations[draft.annotation] && typeof draft.text === 'string') {
          drafts.set(id, {annotation: draft.annotation, text: draft.text.slice(0, 700),
            also: draft.also !== row.stamp && Object.hasOwn(labels, draft.also) ? draft.also : ''});
        }
      }
    }
  }

  function updateBoard() {
    for (const tile of tiles) {
      const item = cases.get(tile.dataset.case);
      const row = filed.get(item.id);
      tile.classList.toggle('is-filed', Boolean(row));
      tile.classList.toggle('awaits-review', Boolean(row && seatCount > 1 && !row.review));
      tile.setAttribute('aria-label', row ? item.title + '. Filed as ' + labels[row.stamp][0] + '.' : item.title);
      tile.setAttribute('aria-haspopup', 'dialog');
    }
    (tiles[position] || start).append(piece);
    dieFace.setAttribute('href', '#die-' + face);
    ledger.setAttribute('aria-label', 'Open ledger. ' + filed.size + ' of ' + tiles.length + ' cases filed.');
    roll.setAttribute('aria-label', pendingItem() ? 'Continue the pending review' : complete() ? 'Open completed ledger' : 'Roll the die');
    piece.dataset.seat = currentClerk();
    envelope.classList.toggle('packet-ready', [...filed].some(([id, row]) => opportunityFiles[id] && !row.packet && (seatCount === 1 || row.review)));
  }

  function setupBriefing(fromLedger = false) {
    seatPicker.querySelector('[value="' + seatCount + '"]').checked = true;
    nameBox.replaceChildren();
    for (let i = 0; i < seatCount; i++) {
      const field = el('label', 'Clerk ' + (i + 1));
      const input = el('input');
      input.type = 'text';
      input.maxLength = 24;
      input.placeholder = 'Clerk ' + (i + 1);
      input.value = names[i];
      input.readOnly = filed.size > 0;
      input.addEventListener('input', () => { names[i] = input.value.trim(); save(); });
      field.append(input);
      nameBox.append(field);
    }
    const pending = pendingItem();
    savedProgress.hidden = !filed.size;
    savedProgress.textContent = pending ? 'A signed file is waiting for ' + clerkName(currentClerk()) + ' to review.' :
      filed.size + ' of ' + tiles.length + ' cases signed at this desk.';
    document.getElementById('last-step-title').textContent = seatCount === 1 ? 'Read your case note.' : 'Pass the desk.';
    document.getElementById('last-step-copy').textContent = seatCount === 1 ? 'Compare your entry with the sources. Find your signed cases in the book on the board.' :
      'The next clerk reads your entry, reopens the sources, and signs a margin note. The book keeps both signatures.';
    enterBoard.firstElementChild.textContent = pending ? 'Resume the review' : fromLedger ? 'Back to the board' :
      filed.size ? 'Continue on the board' : 'Unfold the board';
    feature.hidden = Boolean(pending || filed.has('sogoro'));
  }

  function showBriefing(fromLedger = false) {
    if (folio.open) folio.close();
    board.hidden = true;
    briefing.hidden = false;
    setupBriefing(fromLedger);
    if (fromLedger) {
      document.getElementById('briefing-title').focus();
      window.scrollTo(0, 0);
    }
  }

  seatPicker.addEventListener('change', event => {
    seatCount = Number(event.target.value);
    restore();
    updateBoard();
    setupBriefing();
    try { localStorage.setItem(seatKey, String(seatCount)); } catch {}
  });

  function unfold() {
    briefing.hidden = true;
    board.hidden = false;
    roll.classList.toggle('invite-roll', !filed.size);
    (filed.size === tiles.length ? ledger : roll).focus({ preventScroll: true });
    window.scrollTo(0, 0);
  }

  enterBoard.addEventListener('click', () => {
    unfold();
    const pending = pendingItem();
    if (pending) {
      returnFocus = roll;
      handoff(pending);
    }
  });
  feature.addEventListener('click', () => {
    unfold();
    const index = tiles.findIndex(tile => tile.dataset.case === 'sogoro');
    showCase(index, tiles[index]);
  });

  function page(title, eyebrow) {
    content.replaceChildren();
    const top = el('div', null, 'folio-top');
    const close = button('×', () => folio.close(), 'close');
    close.setAttribute('aria-label', 'Close and return to the board');
    top.append(el('p', eyebrow || 'Fictional bureau · Tokyo · June 1912', 'eyebrow'), close);
    const heading = el('h1', title);
    heading.id = 'folio-heading';
    heading.tabIndex = -1;
    content.append(top, heading);
    folio.setAttribute('aria-labelledby', heading.id);
    if (!folio.open) {
      returnFocus?.focus({ preventScroll: true });
      folio.showModal();
    }
    folio.scrollTop = 0;
    content.scrollTop = 0;
    heading.focus({ preventScroll: true });
  }

  function citation(item) {
    const p = el('p', null, 'source');
    p.append(el('strong', 'Historian’s source'), ' ', item.source);
    if (item.url) p.append(' ', link('Source record', item.url));
    return p;
  }

  function readPages(item, index, purpose) {
    const pages = storyFor(item).pages;
    const row = filed.get(item.id);
    const reviewer = purpose === 'review';
    const eyebrow = reviewer ? clerkName(nextSeat(row)) + ' · Source review' :
      purpose === 'reread' ? 'From the ledger · Source pages' : clerkName(currentClerk()) + ' · Tokyo · June 1912';
    page(item.title, eyebrow);
    renderFolioPage({
      content, pages, index, artworks: illustrations,
      onPage: next => readPages(item, next, purpose),
      finishLabel: reviewer ? 'Write a margin note' : purpose === 'reread' ? 'Return to the record' : 'Choose a recommendation',
      onFinish: () => reviewer ? annotate(item) : purpose === 'reread' ? note(item) : testimony(item)
    });
  }

  function actions(...buttons) {
    const footer = el('div', null, 'folio-actions');
    footer.append(...buttons);
    content.append(footer);
  }

  function testimony(item) {
    page(item.title, clerkName(currentClerk()) + ' · Fictional bureau recommendation');
    content.append(el('p', [item.place, item.date].join(' · '), 'dateline'));
    const heading = el('h2', item.prompt, 'case-prompt');
    heading.id = 'stamp-heading';
    const stamps = el('div', null, 'stamps');
    stamps.setAttribute('role', 'group');
    stamps.setAttribute('aria-labelledby', heading.id);
    let selected;
    const working = drafts.get(item.id) || {wording: {}};
    const draft = el('div', null, 'entry-preview');
    const entryLabel = el('label', 'Your entry in the ledger');
    const entry = el('textarea');
    entry.rows = 3;
    entry.maxLength = 700;
    entry.id = 'clerk-entry';
    entryLabel.htmlFor = entry.id;
    draft.append(entryLabel, entry);
    draft.hidden = true;
    const file = button('Sign and file', () => {
      if (!selected || filed.has(item.id) || !entry.value.trim()) return;
      record(item.id, selected, entry.value);
      drafts.delete(item.id);
      save();
      updateBoard();
      if (seatCount === 1) note(item, true);
      else handoff(item);
    }, 'return file-choice');
    entry.addEventListener('input', () => {
      working.wording[selected] = entry.value;
      file.disabled = !entry.value.trim();
      save();
    });
    file.disabled = true;
    for (const [key, [name, action]] of Object.entries(labels)) {
      const stamp = button(null, () => {
        selected = key;
        working.stamp = key;
        drafts.set(item.id, working);
        for (const option of stamps.children) option.setAttribute('aria-pressed', String(option === stamp));
        draft.hidden = false;
        entry.value = working.wording[key] ?? item.choices[key].entry;
        file.disabled = !entry.value.trim();
        save();
      }, 'stamp');
      stamp.dataset.choice = key;
      stamp.setAttribute('aria-pressed', 'false');
      stamp.append(el('span', action), el('small', name));
      stamps.append(stamp);
    }
    if (working.stamp) stamps.querySelector('[data-choice="' + working.stamp + '"]')?.click();
    content.append(heading, el('p', 'Select a stamp to draft a recommendation. You can edit the wording before you sign.', 'stamp-help'), stamps, draft);
    actions(file, button('Reopen the story', () => readPages(item, 0, 'file'), 'secondary'));
  }

  function entryText(title, value) {
    const section = el('section', null, 'case-note');
    section.append(el('h3', title), el('p', value));
    return section;
  }

  function handoff(item) {
    const row = filed.get(item.id);
    const reviewer = clerkName(nextSeat(row));
    page('Pass the desk to ' + reviewer, 'Shared desk · Handoff');
    content.append(el('p', clerkName(row.author) + ' has filed a recommendation. The next clerk will see the signed entry first.'));
    actions(button('Take the desk', () => readSignedEntry(item), 'return take-desk'));
  }

  function readSignedEntry(item) {
    const row = filed.get(item.id);
    page('What reached your desk?', clerkName(nextSeat(row)) + ' · First reading');
    content.append(el('p', 'Filed under ' + labels[row.stamp][0], 'dateline'),
      entryText('Signed by ' + clerkName(row.author), row.entry),
      el('p', 'From these lines alone, whose actions can you identify? Turn back to the sources and choose one detail worth carrying forward.'));
    actions(button('Reopen the sources', () => readPages(item, 0, 'review'), 'return reopen-sources'));
  }

  function annotate(item) {
    const row = filed.get(item.id);
    if (row.review) { note(item); return; }
    const {pages, annotations} = storyFor(item);
    page('Leave a margin note', clerkName(nextSeat(row)) + ' · Source review');
    content.append(entryText('Entry signed by ' + clerkName(row.author), row.entry));
    const form = el('form', null, 'review-form');
    const choiceLabel = el('label', 'Which detail should the next clerk be able to find?');
    choiceLabel.htmlFor = 'evidence-note';
    const select = el('select');
    select.id = 'evidence-note';
    select.append(new Option('Choose a piece of evidence', ''));
    annotations.forEach((option, i) => select.append(new Option(option.label, String(i))));
    const source = el('p', null, 'source review-locator');
    const noteLabel = el('label', 'Your note beside the original entry');
    const margin = el('textarea');
    margin.id = 'margin-text';
    noteLabel.htmlFor = margin.id;
    margin.maxLength = 700;
    margin.rows = 3;
    const indexLabel = el('label', 'Additional index heading (optional)');
    const index = el('select');
    index.id = 'also-index';
    indexLabel.htmlFor = index.id;
    index.append(new Option('Keep the original heading', ''));
    for (const [key, [name]] of Object.entries(labels)) {
      if (key !== row.stamp) index.append(new Option(name, key));
    }
    const sign = el('button', 'Sign the margin note', 'return sign-review');
    sign.type = 'submit';
    sign.disabled = true;
    function valid() { return select.value !== '' && !!margin.value.trim(); }
    function syncDraft() {
      sign.disabled = !valid();
      if (select.value !== '') drafts.set(item.id, {annotation: Number(select.value), text: margin.value, also: index.value});
      else drafts.delete(item.id);
      save();
    }
    function locate() {
      const option = annotations[select.value];
      source.textContent = option ? 'Source page ' + (option.page + 1) + ' · ' + pages[option.page].title : '';
    }
    select.addEventListener('change', () => {
      margin.value = annotations[select.value]?.text || '';
      locate();
      syncDraft();
    });
    margin.addEventListener('input', syncDraft);
    index.addEventListener('change', syncDraft);
    const working = drafts.get(item.id);
    if (working && Number.isInteger(working.annotation)) {
      select.value = String(working.annotation);
      margin.value = working.text;
      index.value = working.also;
      locate();
      sign.disabled = !valid();
    }
    form.addEventListener('submit', event => {
      event.preventDefault();
      if (row.review || !valid()) return;
      row.review = {annotation: Number(select.value), text: margin.value.trim(), also: index.value};
      drafts.delete(item.id);
      save();
      updateBoard();
      note(item, true);
    });
    form.append(choiceLabel, select, source, noteLabel, margin, indexLabel, index, sign);
    content.append(form);
    actions(button('Check the pages again', () => readPages(item, 0, 'review'), 'secondary'));
  }

  function signedSections(item, row) {
    const sections = [entryText('Filed by ' + clerkName(row.author) + ' · ' + labels[row.stamp][0], row.entry)];
    if (row.review) {
      const {pages, annotations} = storyFor(item);
      const option = annotations[row.review.annotation];
      const section = entryText('Margin note by ' + clerkName(nextSeat(row)), row.review.text);
      const locator = el('p', 'Source page ' + (option.page + 1) + ' · ' + pages[option.page].title, 'source');
      if (row.review.also) locator.append(' · Also indexed under ' + labels[row.review.also][0]);
      section.append(locator);
      sections.push(section);
    }
    if (row.packet) {
      const followup = opportunityFiles[item.id];
      const section = entryText('Supplement by ' + clerkName(row.packet.by), followup.options[row.packet.index].entry);
      section.append(el('p', followup.source, 'source'));
      sections.push(section);
    }
    return sections;
  }

  function meters(values, delta) {
    const box = el('div', null, 'meters');
    for (const [i, [name, meaning]] of tracks.entries()) {
      const line = el('div', null, 'meter');
      const bar = el('meter');
      bar.min = 0;
      bar.max = 10;
      bar.value = values[i];
      bar.setAttribute('aria-label', name);
      const change = delta ? ' (' + (delta[i] > 0 ? '+' : '') + delta[i] + ')' : '';
      line.append(el('span', name), el('strong', values[i] + '/10' + change), bar, el('small', meaning));
      box.append(line);
    }
    return box;
  }

  function note(item, freshlyFiled = false) {
    const row = filed.get(item.id);
    const choice = item.choices[row.stamp];
    page(item.title, (row.review ? 'Signed by two clerks' : 'Fictional bureau') + ' · ' + filed.size + ' of ' + tiles.length + ' cases filed');
    const history = el('details', null, 'testimony');
    history.append(el('summary', 'Historical outcome and sources'), entryText('Historian’s note', item.outcome), citation(item));
    const effects = el('details', null, 'testimony');
    effects.append(el('summary', 'How this stamp affected your scores'), meters(row.after, choice.delta));
    content.append(el('p', [item.place, item.date].join(' · '), 'dateline'),
      el('h2', 'Filed as ' + labels[row.stamp][0], freshlyFiled ? 'imprint fresh' : 'imprint'),
      ...signedSections(item, row), entryText('What this heading can leave out', choice.omission),
      entryText('The original account', item.account), history, effects);
    const back = button(seatCount === 1 ? 'Back to the board' : 'Back to the board · ' + clerkName(currentClerk()), () => folio.close(), 'return');
    const reread = button('Reread the story', () => readPages(item, 0, 'reread'), 'secondary');
    if (complete()) {
      actions(button('Read your ending', showLedger, 'return'), back, reread);
    } else {
      actions(back, reread);
    }
    if (opportunityFiles[item.id] && !row.packet) {
      actions(button('Open the supplementary file', () => openPacket(item), 'secondary packet-link'));
    }
  }

  function openPacket(item) {
    const row = filed.get(item.id);
    const packet = opportunityFiles[item.id];
    page(packet.title, 'Opportunity · ' + clerkName(currentClerk()));
    content.append(el('p', packet.label, 'dateline'), el('p', packet.text), citation(packet));
    if (row.packet) {
      content.append(entryText('Cross-reference signed by ' + clerkName(row.packet.by), packet.options[row.packet.index].entry));
    } else {
      content.append(el('h2', packet.question));
      const list = el('div', null, 'packet-options');
      packet.options.forEach((option, index) => {
        const pick = button(null, () => {
          if (row.packet) return;
          row.packet = {index, by: currentClerk()};
          save();
          updateBoard();
          note(item);
        }, 'secondary');
        pick.append(el('strong', option.label), el('span', option.entry));
        list.append(pick);
      });
      content.append(list);
    }
    actions(button('Return to the signed file', () => note(item), 'secondary'));
  }

  function showPackets() {
    page('Supplementary files', 'Opportunity · Archive desk');
    const available = [...filed].filter(([id]) => opportunityFiles[id]);
    if (available.length) {
      content.append(el('p', 'Choose a signed case. A further source can add one cross-reference to its ledger entry.'));
      for (const [id, row] of available) {
        actions(button((row.packet ? 'Reread · ' : 'Open · ') + opportunityFiles[id].title, () => openPacket(cases.get(id)), 'secondary'));
      }
    } else {
      content.append(el('p', 'The archive holds extra evidence for Sōgorō, Dōryō, and Sekien. Sign one of their files to open its supplement.'));
      actions(button('Read the Sōgorō file', () => showCase(tiles.findIndex(tile => tile.dataset.case === 'sogoro'), envelope), 'return'));
    }
    actions(button('Back to the board', () => folio.close(), 'secondary'));
  }

  function ending() {
    const [ministry, local, image] = scores;
    const tolerance = image < 4 ? 0 : image < 7 ? 1 : 2;
    if (ministry - local > tolerance) {
      return entryText('The ministry takes the files',
        'Your superiors adopt your reporting form. Beside each accepted entry, the ledger still names the local details that the form left out.');
    }
    if (local - ministry > tolerance) {
      return entryText('The clerk is reassigned',
        'A new clerk takes the desk. The testimony you kept survives in the local files, though the ministry declines to circulate your reports.');
    }
    return entryText('A volume of local accounts',
      'You bind the reports with the testimony and objections in their margins. What began as a bureau ledger can now be read as a collection of local traditions.');
  }

  function showLedger() {
    const finished = complete();
    const pending = pendingItem();
    page(finished ? 'The completed ledger' : 'Case ledger', seatCount > 1 ? 'Shared desk · ' + names.map((_, i) => clerkName(i)).join(' / ') : undefined);
    content.append(el('p', filed.size + ' of ' + tiles.length + ' cases filed', 'dateline'));
    if (finished) content.append(ending());
    if (pending) {
      content.append(el('p', 'A signed entry awaits review by ' + clerkName(currentClerk()) + '.'));
      actions(button('Take the desk', () => readSignedEntry(pending), 'return'));
    }
    content.append(el('h2', 'Simulated scores'), meters(scores));
    if (!finished) content.append(el('p', 'Finish ten cases to see how the ministry responds to this ledger.'));
    if (filed.size) {
      const list = el('ol', null, 'ledger-list');
      for (const [id, row] of filed) {
        const item = cases.get(id);
        const li = el('li');
        const details = el('details', null, 'ledger-entry');
        const reviewed = seatCount === 1 || row.review;
        details.append(el('summary', (reviewed ? item.title : 'Awaiting review') + ' · ' + labels[row.stamp][0]), ...signedSections(item, row));
        if (reviewed) details.append(entryText('Account in the file', item.account),
          entryText('What this heading can leave out', item.choices[row.stamp].omission), citation(item));
        li.append(details);
        list.append(li);
      }
      content.append(list);
    } else {
      content.append(el('p', 'Roll the die or choose a case on the board. The ledger keeps each recommendation beside the account you read.'));
    }
    const back = button('Return to board', () => folio.close(), 'return');
    const guide = button('How to play', () => showBriefing(true), 'secondary how-to-play');
    if (finished) actions(back, button('Play again', confirmRestart, 'secondary'), guide);
    else actions(back, guide);
  }

  function confirmRestart() {
    page('Start a new ledger?');
    content.append(el('p', 'Starting again clears the signed entries and supplements at this desk and returns its three scores to four.'));
    actions(button('Keep this ledger', showLedger, 'secondary'), button('Start again', () => {
      filed.clear();
      drafts.clear();
      scores = [...initialScores];
      position = -1;
      face = 1;
      save();
      updateBoard();
      returnFocus = roll;
      folio.close();
    }, 'return'));
  }

  function showCase(index, trigger) {
    returnFocus = trigger;
    const pending = pendingItem();
    if (pending) { handoff(pending); return; }
    position = index;
    save();
    updateBoard();
    const item = cases.get(tiles[index].dataset.case);
    if (filed.has(item.id)) note(item);
    else readPages(item, 0, 'file');
  }

  function stopMovement() {
    movement++;
    rolling = false;
    roll.classList.remove('rolling', 'invite-roll');
    roll.removeAttribute('aria-disabled');
    (tiles[position] || start).append(piece);
  }

  async function rollDie() {
    if (rolling) return;
    roll.classList.remove('invite-roll');
    returnFocus = roll;
    const pending = pendingItem();
    if (pending) { handoff(pending); return; }
    if (complete()) {
      showLedger();
      return;
    }
    const token = ++movement;
    const immediate = window.matchMedia('(prefers-reduced-motion: reduce)').matches;
    const wait = ms => new Promise(resolve => setTimeout(resolve, ms));
    rolling = true;
    roll.classList.add('rolling');
    roll.setAttribute('aria-disabled', 'true');
    try {
      face = Math.floor(Math.random() * 6) + 1;
      dieFace.setAttribute('href', '#die-' + face);
      let steps = face;
      while (filed.has(tiles[(position + steps) % tiles.length].dataset.case)) steps++;
      if (!immediate) {
        await wait(260);
        for (let n = 1; n <= steps; n++) {
          if (token !== movement) return;
          tiles[(position + n) % tiles.length].append(piece);
          await wait(95);
        }
      }
      if (token === movement) showCase((position + steps) % tiles.length, roll);
    } finally {
      if (token === movement) stopMovement();
    }
  }

  tiles.forEach((tile, i) => tile.addEventListener('click', () => {
    stopMovement();
    showCase(i, tile);
  }));
  ledger.addEventListener('click', () => {
    stopMovement();
    returnFocus = ledger;
    showLedger();
  });
  roll.addEventListener('click', rollDie);
  envelope.addEventListener('click', () => {
    stopMovement();
    returnFocus = envelope;
    const pending = pendingItem();
    if (pending) handoff(pending);
    else showPackets();
  });
  folio.addEventListener('close', () => {
    if (!folio.open && briefing.hidden) returnFocus?.focus({ preventScroll: true });
  });
  folio.addEventListener('click', event => {
    if (event.target === folio) {
      const bounds = folio.getBoundingClientRect();
      if (event.clientX < bounds.left || event.clientX > bounds.right ||
        event.clientY < bounds.top || event.clientY > bounds.bottom) folio.close();
    }
  });
  try {
    const lastSeats = Number(localStorage.getItem(seatKey));
    if ([1, 2, 3, 4].includes(lastSeats)) seatCount = lastSeats;
    else if (localStorage.getItem(soloKey) && !localStorage.getItem(keyForDesk())) seatCount = 1;
  } catch {}
  restore();
  updateBoard();
  showBriefing();
})();
