// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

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
