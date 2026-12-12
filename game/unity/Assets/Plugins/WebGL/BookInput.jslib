mergeInto(LibraryManager.library, {
  BookReducedMotion: function () {
    return window.matchMedia('(prefers-reduced-motion: reduce)').matches ? 1 : 0;
  },
  BookEditName: function (seat, namePtr) {
    var modal = document.querySelector('#book-name');
    if (!modal || modal.open) return;
    // An iframe owns the real text input, so Unity's window-level key capture
    // cannot intercept IME composition in the roster field.
    var frame = modal.querySelector('iframe'), doc = frame.contentDocument;
    var form = doc.querySelector('form'), input = form.querySelector('input');
    input.value = UTF8ToString(namePtr);
    form.querySelector('label').textContent = 'Signature for seat ' + (seat + 1);
    form.onsubmit = function (ev) {
      ev.preventDefault();
      SendMessage('BookDesk','SignRosterName',JSON.stringify({seat:seat, name:input.value}));
      modal.close();
    };
    form.querySelector('[type=button]').onclick = function () { modal.close(); };
    doc.onkeydown = function (ev) {
      if (!ev.isComposing && ev.key === 'Escape') modal.close();
    };
    modal.addEventListener('close', function closed() {
      modal.removeEventListener('close', closed);
      Module.canvas.focus();
    });
    modal.showModal();
    input.focus();
    input.select();
  }
});
