'use strict';

function renderFolioPage({ content, pages, index, artworks, onPage, onFinish, finishLabel }) {
  const page = pages[index];
  const artwork = artworks[page.art];

  function element(tag, className, value) {
    const node = document.createElement(tag);
    if (className) node.className = className;
    if (value) node.textContent = value;
    return node;
  }

  function button(label, className, action) {
    const node = element('button', className, label);
    node.type = 'button';
    node.addEventListener('click', action);
    return node;
  }

  function link(label, url) {
    const node = element('a', null, label);
    node.href = url;
    node.target = '_blank';
    node.rel = 'noopener noreferrer';
    return node;
  }

  function citation(label, text, links) {
    const details = element('details', 'fr-citation');
    const body = element('div', 'fr-reference', text);
    if (links.length) {
      const records = element('div', 'fr-links');
      records.append(...links);
      body.append(records);
    }
    details.append(element('summary', null, label), body);
    return details;
  }

  function sourcePlate() {
    const figure = element('figure', 'fr-plate');
    const image = element('img');
    image.src = 'assets/' + artwork.file;
    image.alt = artwork.alt;
    if (artwork.width && artwork.height) {
      image.width = artwork.width;
      image.height = artwork.height;
    }
    const viewer = element('dialog', 'fr-viewer');
    viewer.setAttribute('aria-label', 'Full-size illustration');
    const viewport = element('div', 'fr-image-viewport');
    viewport.tabIndex = 0;
    viewport.setAttribute('role', 'region');
    viewport.setAttribute('aria-label', 'Full-size illustration. Scroll to explore the image.');
    viewport.append(image.cloneNode());
    const close = button('Close image', 'fr-viewer-close', () => viewer.close());
    viewer.append(close, viewport);

    const enlarge = button(null, 'fr-image-button', () => viewer.showModal());
    enlarge.setAttribute('aria-haspopup', 'dialog');
    enlarge.setAttribute('aria-label', 'Enlarge illustration. ' + artwork.alt);
    enlarge.append(image, element('span', 'fr-zoom-label', 'Enlarge image'));
    const caption = element('figcaption');
    const links = [];
    if (artwork.url) links.push(link(artwork.label || 'Collection record', artwork.url));
    if (artwork.license) links.push(link(artwork.licenseLabel || 'Image license', artwork.license));
    caption.append(citation('Image credit', artwork.credit, links));
    figure.append(enlarge, caption, viewer);
    return figure;
  }

  const reader = element('section', 'folio-reader');
  const spread = element('article', 'fr-spread ' + (artwork ? 'fr-has-art' : 'fr-type-only'));
  const head = element('header', 'fr-page-head');
  const label = element('p', 'fr-label', page.label);
  label.id = 'fr-page-label';
  const title = element('h2', 'fr-title', page.title);
  title.id = 'fr-page-title';
  title.tabIndex = -1;
  title.setAttribute('aria-describedby', 'fr-page-label fr-page-count');
  spread.setAttribute('aria-labelledby', title.id);
  head.append(label, title);

  const body = element('div', 'fr-body');
  body.append(element('p', 'fr-prose', page.text));
  if (page.source || page.url) {
    body.append(citation('Source for this page', page.source, page.url ? [link('Source record', page.url)] : []));
  }
  spread.append(head);
  if (artwork) spread.append(sourcePlate());
  spread.append(body);

  function turn(nextIndex) {
    onPage(nextIndex);
    const nextSpread = content.querySelector('.fr-spread');
    if (nextSpread) {
      nextSpread.classList.toggle('fr-turned-back', nextIndex < index);
      nextSpread.querySelector('.fr-title').focus({ preventScroll: true });
    }
  }

  const nav = element('nav', 'fr-nav');
  nav.setAttribute('aria-label', 'Case file pages');
  const previous = button('Previous', 'fr-prev', () => turn(index - 1));
  previous.disabled = index === 0;
  const count = element('span', 'fr-page-count', 'Page ' + (index + 1) + ' of ' + pages.length);
  count.id = 'fr-page-count';
  const last = index === pages.length - 1;
  const next = button(last ? finishLabel : 'Next page', 'fr-next', last ? onFinish : () => turn(index + 1));
  nav.append(previous, count, next);
  reader.append(spread, nav);
  content.append(reader);
}
