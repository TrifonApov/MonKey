async function openAccountCreateModal(createUrl) {
  try {
    const response = await fetch(createUrl, { headers: { Accept: 'application/json' } });
    if (!response.ok) {
      throw new Error('Could not load the account form. Please try again.');
    }

    const currencies = await response.json();
    showAccountCreateModal(createUrl, currencies);
  } catch (error) {
    showAccountMessage(error instanceof Error ? error.message : 'Could not load the account form. Please try again.');
  }
}

function showAccountCreateModal(createUrl, currencies) {
  const template = document.querySelector('#account-create-modal-template');
  if (!(template instanceof HTMLTemplateElement)) {
    showAccountMessage('Could not load the account form. Please try again.');
    return;
  }

  const modalElement = document.createElement('div');
  modalElement.className = 'modal fade account-create-modal';
  modalElement.tabIndex = -1;
  modalElement.setAttribute('aria-labelledby', 'account-create-title');
  modalElement.setAttribute('aria-hidden', 'true');
  modalElement.append(template.content.cloneNode(true));

  const form = modalElement.querySelector('form');
  const currencySelect = modalElement.querySelector('#account-currency');
  form.action = createUrl;

  currencies.forEach((currency) => {
    const option = document.createElement('option');
    option.value = currency.id;
    option.textContent = `${currency.name} (${currency.code})`;
    currencySelect.append(option);
  });

  form.addEventListener('submit', async (event) => {
    event.preventDefault();
    clearAccountFormErrors(form);

    if (!form.reportValidity()) {
      return;
    }

    const submitButton = form.querySelector('[data-submit-account]');
    submitButton.disabled = true;

    try {
      const response = await fetch(createUrl, {
        method: 'POST',
        body: new FormData(form),
        headers: { Accept: 'application/json' }
      });
      const result = await response.json();

      if (!response.ok) {
        displayAccountFormErrors(form, result.errors || {});
        return;
      }

      window.location.assign(result.redirectUrl);
    } catch {
      const formError = form.querySelector('[data-form-error]');
      formError.textContent = 'Could not create the account. Please try again.';
      formError.classList.remove('d-none');
    } finally {
      submitButton.disabled = false;
    }
  });

  modalElement.addEventListener('shown.bs.modal', () => {
    modalElement.querySelector('#account-name').focus();
  }, { once: true });

  modalElement.addEventListener('hidden.bs.modal', () => modalElement.remove(), { once: true });
  document.body.append(modalElement);
  bootstrap.Modal.getOrCreateInstance(modalElement).show();
}

function clearAccountFormErrors(form) {
  form.querySelectorAll('.is-invalid').forEach((input) => input.classList.remove('is-invalid'));
  form.querySelectorAll('[data-validation-for]').forEach((message) => { message.textContent = ''; });

  const formError = form.querySelector('[data-form-error]');
  formError.textContent = '';
  formError.classList.add('d-none');
}

function displayAccountFormErrors(form, errors) {
  const formError = form.querySelector('[data-form-error]');
  const unassignedErrors = [];

  Object.entries(errors).forEach(([field, messages]) => {
    const input = form.elements.namedItem(field);
    const validationMessage = form.querySelector(`[data-validation-for="${field}"]`);
    const message = Array.isArray(messages) ? messages.join(' ') : String(messages);

    if (input instanceof HTMLElement && validationMessage) {
      input.classList.add('is-invalid');
      validationMessage.textContent = message;
    } else {
      unassignedErrors.push(message);
    }
  });

  if (unassignedErrors.length) {
    formError.textContent = unassignedErrors.join(' ');
    formError.classList.remove('d-none');
  }
}

document.addEventListener('submit', (event) => {
  if (!(event.target instanceof HTMLFormElement) || !event.target.matches('[data-delete-account]')) {
    return;
  }

  const accountName = event.target.dataset.accountName || 'this account';
  const transactionCount = Number(event.target.dataset.transactionCount) || 0;
  const transactionsText = transactionCount === 1 ? '1 transaction' : `${transactionCount} transactions`;

  confirmThenSubmit(event, {
    title: `Delete "${accountName}" permanently?`,
    paragraphs: [
      transactionCount > 0
        ? `The account and its ${transactionsText} will be deleted.`
        : 'The account will be deleted.',
      'If you only want to stop using it but keep its history, use Archive instead.'
    ],
    warning: 'This cannot be undone. Deleted data can\'t be recovered.',
    checkboxLabel: transactionCount > 0
      ? `I understand that "${accountName}" and its ${transactionsText} will be permanently deleted and cannot be recovered.`
      : `I understand that "${accountName}" will be permanently deleted and cannot be recovered.`,
    confirmText: 'Delete permanently',
    danger: true
  });
});

document.addEventListener('submit', (event) => {
  if (!(event.target instanceof HTMLFormElement) || !event.target.matches('[data-archive-account]')) {
    return;
  }

  const accountName = event.target.dataset.accountName || 'this account';
  const remainingBalance = event.target.dataset.balance;

  confirmThenSubmit(event, {
    title: `Archive "${accountName}"?`,
    paragraphs: [
      'It will be hidden from your accounts and totals, and it can\'t be changed while archived. '
        + 'Its transactions stay in your history, and you can restore it at any time.'
    ],
    warning: remainingBalance
      ? `It still has ${remainingBalance}, which will no longer count in your totals. `
        + 'To keep it, press Cancel and first move the money with "Transfer money", '
        + 'or set the balance to 0 with "Adjust balance" if the money is no longer there.'
      : null,
    checkboxLabel: remainingBalance
      ? `I understand that ${remainingBalance} will no longer count in my totals while "${accountName}" is archived.`
      : `I understand that "${accountName}" will be hidden and read-only until I restore it.`,
    confirmText: 'Archive account'
  });
});

// Adjust balance page: preview the adjustment that will be recorded.
document.addEventListener('input', (event) => {
  if (!(event.target instanceof HTMLInputElement)) {
    return;
  }

  const form = event.target.closest('[data-adjust-balance]');
  if (!form || event.target.name !== 'ActualBalance') {
    return;
  }

  const preview = form.querySelector('[data-adjust-difference]');
  const currentBalance = Number(form.dataset.currentBalance);
  const actualBalance = Number(event.target.value);
  const currencyCode = form.dataset.currencyCode || '';

  if (event.target.value === '' || Number.isNaN(actualBalance) || Number.isNaN(currentBalance)) {
    preview.textContent = 'An adjustment transaction will be recorded for the difference. Your income and expense totals are not affected.';
    return;
  }

  // Work in cents to avoid floating-point noise such as 0.1 + 0.2.
  const differenceInCents = Math.round(actualBalance * 100) - Math.round(currentBalance * 100);
  if (differenceInCents === 0) {
    preview.textContent = 'This matches the current balance. Nothing to adjust.';
    return;
  }

  const sign = differenceInCents > 0 ? '+' : '−';
  const amount = (Math.abs(differenceInCents) / 100).toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 });
  preview.textContent = `An adjustment of ${sign}${amount} ${currencyCode} will be recorded. Your income and expense totals are not affected.`;
});

function showAccountMessage(message) {
  const alert = document.createElement('div');
  alert.className = 'alert alert-danger account-create-alert';
  alert.setAttribute('role', 'alert');
  alert.textContent = message;
  document.querySelector('.account-page').prepend(alert);
}

