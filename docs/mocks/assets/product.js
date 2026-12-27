/* product.js: the behaviour of the designs that static HTML cannot express on its own.
   - data-href: a button that leads to another mock
   - Escape: closes the open dialog or drawer (body[data-escape])
   - Tab stays inside the open dialog or drawer; Enter in a field presses its primary button
   - the product theme button
   Links and buttons keep the chosen theme and the hidden mock bar. */
(function () {
  var root = document.documentElement;

  function target(href) {
    var url = new URL(href, location.href);
    if (root.dataset.theme) url.searchParams.set('theme', root.dataset.theme);
    if (root.dataset.chrome === 'off') url.searchParams.set('chrome', '0');
    return url.href;
  }

  function openPanel() {
    var panels = Array.prototype.filter.call(document.querySelectorAll('[role="dialog"]'), function (panel) {
      return !panel.closest('[inert]');
    });
    return panels[panels.length - 1];
  }

  var OPENER = 'mock-opener';

  function name(element) {
    return (element.getAttribute('aria-label') || element.textContent).trim();
  }

  /* Closing an overlay returns focus to the control that opened it. */
  function returnFocus() {
    if (openPanel()) return;
    var opener = sessionStorage.getItem(OPENER);
    if (!opener) return;
    sessionStorage.removeItem(OPENER);
    var match = Array.prototype.find.call(document.querySelectorAll('button[data-href]'), function (button) {
      return name(button) === opener;
    });
    if (match) match.focus();
  }

  document.addEventListener('click', function (event) {
    var toggle = event.target.closest('[data-product-theme-toggle]');
    if (toggle) {
      root.dataset.theme = root.dataset.theme === 'light' ? 'dark' : 'light';
      return;
    }
    var button = event.target.closest('[data-href]');
    if (button && !button.disabled) {
      if (!openPanel() && button.dataset.href.indexOf('/dialogs/') !== -1) sessionStorage.setItem(OPENER, name(button));
      location.assign(target(button.dataset.href));
      return;
    }
    var link = event.target.closest('a[href]');
    if (link && !link.closest('.mock-bar') && !link.getAttribute('href').startsWith('#')) {
      event.preventDefault();
      location.assign(target(link.getAttribute('href')));
    }
  });

  document.addEventListener('keydown', function (event) {
    if (event.key === 'Escape' && document.body.dataset.escape) {
      location.assign(target(document.body.dataset.escape));
      return;
    }
    var panel = openPanel();
    if (!panel) return;
    if (event.key === 'Enter' && event.target.matches('input:not([type="checkbox"]):not([type="radio"])')) {
      var primary = panel.querySelector('.dialog__footer .btn--primary, .drawer__footer .btn--primary');
      if (primary) {
        event.preventDefault();
        primary.click();
      }
      return;
    }
    if (event.key !== 'Tab') return;
    var stops = Array.prototype.filter.call(
      panel.querySelectorAll('a[href], button, input, select, textarea, [tabindex]:not([tabindex="-1"])'),
      function (element) { return !element.disabled && element.getClientRects().length > 0; }
    );
    if (stops.length === 0) {
      event.preventDefault();
      panel.focus();
      return;
    }
    var index = stops.indexOf(document.activeElement);
    var next = event.shiftKey ? (index <= 0 ? stops.length - 1 : index - 1) : (index < 0 || index === stops.length - 1 ? 0 : index + 1);
    event.preventDefault();
    stops[next].focus();
  });

  /* A focused field starts with the caret after its value, as it does in the product. */
  var field = document.querySelector('input[autofocus]:not([type="checkbox"]):not([type="radio"]):not([type="date"])');
  if (field) {
    field.focus();
    field.setSelectionRange(field.value.length, field.value.length);
    field.scrollLeft = field.scrollWidth;
  }

  returnFocus();
})();
