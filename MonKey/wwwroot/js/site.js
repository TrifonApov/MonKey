// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

/**
 * Tells the server the browser's time zone (e.g. "Europe/Sofia") in the "tz" cookie, so
 * "today" on the Transactions page and new balance adjustments use the user's local date,
 * not the server's (UserClock.cs). Updated whenever it changes, e.g. after travelling.
 */
(function storeTimeZone() {
  try {
    const timeZone = Intl.DateTimeFormat().resolvedOptions().timeZone;
    if (!timeZone) {
      return;
    }

    const value = encodeURIComponent(timeZone);
    if (document.cookie.split('; ').includes(`tz=${value}`)) {
      return;
    }

    const secure = window.location.protocol === 'https:' ? '; secure' : '';
    document.cookie = `tz=${value}; path=/; max-age=31536000; samesite=lax${secure}`;
  } catch {
    // Very old browser: the server falls back to its default time zone.
  }
})();

/**
 * Keeps the Transactions page's account filter after a save or delete: if the current
 * page is filtered (?accountId=...) and the server redirects back to the Transactions
 * list, the filter is added to that URL. Other redirects (e.g. to My Accounts) are unchanged.
 */
function keepAccountFilter(url) {
  const accountId = new URLSearchParams(window.location.search).get('accountId');
  if (!accountId || !url) {
    return url;
  }

  const target = new URL(url, window.location.origin);
  const isTransactionList = /^\/transaction(\/index)?\/?$/i.test(target.pathname);
  if (!isTransactionList || target.searchParams.has('accountId')) {
    return url;
  }

  target.searchParams.set('accountId', accountId);
  return target.pathname + target.search;
}

/**
 * Confirmation dialog for destructive actions. The confirm button stays disabled
 * until the user ticks the checkbox, so they explicitly acknowledge what will happen.
 * Resolves to true if confirmed, false if cancelled or closed.
 *
 * options: { title, paragraphs: string[], warning?: string, checkboxLabel, confirmText, danger?: boolean }
 * All texts are set with textContent, so user data (e.g. account names) is never treated as HTML.
 */
function showConfirmModal(options) {
  return new Promise((resolve) => {
    const id = `confirm-modal-${Date.now()}`;
    const modalElement = document.createElement('div');
    modalElement.className = 'modal fade account-create-modal confirm-modal';
    modalElement.tabIndex = -1;
    modalElement.setAttribute('aria-labelledby', `${id}-title`);
    modalElement.setAttribute('aria-hidden', 'true');

    const dialog = document.createElement('div');
    dialog.className = 'modal-dialog modal-dialog-centered';
    const content = document.createElement('div');
    content.className = 'modal-content';

    const header = document.createElement('div');
    header.className = 'modal-header';
    const title = document.createElement('h2');
    title.className = 'modal-title fs-5';
    title.id = `${id}-title`;
    title.textContent = options.title;
    const closeButton = document.createElement('button');
    closeButton.type = 'button';
    closeButton.className = 'btn-close';
    closeButton.setAttribute('data-bs-dismiss', 'modal');
    closeButton.setAttribute('aria-label', 'Close');
    header.append(title, closeButton);

    const body = document.createElement('div');
    body.className = 'modal-body';
    (options.paragraphs || []).forEach((text) => {
      const paragraph = document.createElement('p');
      paragraph.textContent = text;
      body.append(paragraph);
    });

    if (options.warning) {
      const warning = document.createElement('div');
      warning.className = 'alert alert-warning';
      warning.setAttribute('role', 'alert');
      warning.textContent = options.warning;
      body.append(warning);
    }

    const check = document.createElement('div');
    check.className = 'form-check confirm-modal-check';
    const checkbox = document.createElement('input');
    checkbox.type = 'checkbox';
    checkbox.className = 'form-check-input';
    checkbox.id = `${id}-check`;
    const checkboxLabel = document.createElement('label');
    checkboxLabel.className = 'form-check-label';
    checkboxLabel.htmlFor = checkbox.id;
    checkboxLabel.textContent = options.checkboxLabel;
    check.append(checkbox, checkboxLabel);
    body.append(check);

    const footer = document.createElement('div');
    footer.className = 'modal-footer';
    const cancelButton = document.createElement('button');
    cancelButton.type = 'button';
    cancelButton.className = 'btn btn-outline-secondary';
    cancelButton.setAttribute('data-bs-dismiss', 'modal');
    cancelButton.textContent = 'Cancel';
    const confirmButton = document.createElement('button');
    confirmButton.type = 'button';
    confirmButton.className = options.danger ? 'btn btn-danger' : 'btn btn-primary';
    confirmButton.textContent = options.confirmText;
    confirmButton.disabled = true;
    footer.append(cancelButton, confirmButton);

    content.append(header, body, footer);
    dialog.append(content);
    modalElement.append(dialog);

    let confirmed = false;
    checkbox.addEventListener('change', () => {
      confirmButton.disabled = !checkbox.checked;
    });
    confirmButton.addEventListener('click', () => {
      if (!checkbox.checked) {
        return;
      }

      confirmed = true;
      confirmButton.disabled = true;
      bootstrap.Modal.getOrCreateInstance(modalElement).hide();
    });

    modalElement.addEventListener('shown.bs.modal', () => checkbox.focus(), { once: true });
    modalElement.addEventListener('hidden.bs.modal', () => {
      modalElement.remove();
      resolve(confirmed);
    }, { once: true });

    document.body.append(modalElement);
    bootstrap.Modal.getOrCreateInstance(modalElement).show();
  });
}

/**
 * Hooks a form up to showConfirmModal: the first submit opens the dialog, and the
 * form is only really submitted after the user ticks the box and confirms.
 */
async function confirmThenSubmit(event, options) {
  const form = event.target;
  event.preventDefault();

  if (!(await showConfirmModal(options))) {
    return;
  }

  const submitButton = form.querySelector('button[type="submit"]');
  if (submitButton) {
    submitButton.disabled = true;
  }

  // form.submit() does not fire the submit event again, so no loop.
  form.submit();
}

document.addEventListener('click', (event) => {
  if (!(event.target instanceof Element)) {
    return;
  }

  const createAccountLink = event.target.closest('[data-create-account]');
  if (createAccountLink instanceof HTMLAnchorElement) {
    event.preventDefault();
    openAccountCreateModal(createAccountLink.href);
    return;
  }

  const createTransactionLink = event.target.closest('[data-create-transaction]');
  if (createTransactionLink instanceof HTMLAnchorElement) {
    event.preventDefault();
    openTransactionCreateModal(createTransactionLink.href);
    return;
  }

  const editTransactionLink = event.target.closest('[data-edit-transaction]');
  if (editTransactionLink instanceof HTMLAnchorElement) {
    event.preventDefault();
    openTransactionEditModal(editTransactionLink.href);
    return;
  }

  const createTransferLink = event.target.closest('[data-create-transfer]');
  if (createTransferLink instanceof HTMLAnchorElement) {
    event.preventDefault();
    openTransferModal(createTransferLink.href);
    return;
  }

  const editTransferLink = event.target.closest('[data-edit-transfer]');
  if (editTransferLink instanceof HTMLAnchorElement) {
    event.preventDefault();
    openTransferEditModal(editTransferLink.href);
    return;
  }

  const button = event.target.closest('[data-password-toggle]');
  if (!(button instanceof HTMLButtonElement)) {
    return;
  }

  const input = button.parentElement.querySelector('[data-password-toggle-input]');
  if (!(input instanceof HTMLInputElement)) {
    return;
  }

  const isVisible = input.type === 'password';
  input.type = isVisible ? 'text' : 'password';
  button.setAttribute('aria-label', isVisible ? 'Hide password' : 'Show password');
  button.setAttribute('aria-pressed', String(isVisible));
});
