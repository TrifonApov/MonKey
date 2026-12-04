async function openTransactionCreateModal(createUrl) {
  try {
    const response = await fetch(createUrl, { headers: { Accept: 'application/json' } });
    if (!response.ok) {
      throw new Error('Could not load the transaction form. Please try again.');
    }

    const options = await response.json();
    showTransactionCreateModal(createUrl, options);
  } catch (error) {
    showTransactionMessage(error instanceof Error ? error.message : 'Could not load the transaction form. Please try again.');
  }
}

async function openTransactionEditModal(editUrl) {
  try {
    const response = await fetch(editUrl, { headers: { Accept: 'application/json' } });
    if (!response.ok) {
      throw new Error('Could not load this transaction. Please try again.');
    }

    const options = await response.json();
    showTransactionCreateModal(editUrl, options, options.transaction);
  } catch (error) {
    showTransactionMessage(error instanceof Error ? error.message : 'Could not load this transaction. Please try again.');
  }
}

function showTransactionCreateModal(createUrl, options, transaction = null) {
  const template = document.querySelector('#transaction-create-modal-template');
  if (!(template instanceof HTMLTemplateElement)) {
    showTransactionMessage('Could not load the transaction form. Please try again.');
    return;
  }

  const modalElement = document.createElement('div');
  modalElement.className = 'modal fade transaction-create-modal';
  modalElement.tabIndex = -1;
  modalElement.setAttribute('aria-labelledby', 'transaction-create-title');
  modalElement.setAttribute('aria-hidden', 'true');
  modalElement.append(template.content.cloneNode(true));

  const form = modalElement.querySelector('form');
  const accountSelect = modalElement.querySelector('#transaction-account');
  const categorySelect = modalElement.querySelector('#transaction-category');
  const formError = form.querySelector('[data-form-error]');
  const isEdit = transaction !== null;
  form.action = createUrl;

  if (isEdit) {
    modalElement.querySelector('.section-kicker').textContent = 'EDIT TRANSACTION';
    modalElement.querySelector('#transaction-create-title').textContent = 'Edit transaction';
    form.querySelector('[data-submit-transaction]').textContent = 'Save changes';
  }

  options.accounts.forEach((account) => {
    const option = document.createElement('option');
    option.value = account.id;
    option.textContent = `${account.name} - ${Number(account.balance).toFixed(2)} ${account.currencyCode}`;
    accountSelect.append(option);
  });

  options.categories.forEach((category) => {
    const option = document.createElement('option');
    option.value = category.id;
    option.textContent = category.name;
    categorySelect.append(option);
  });

  const dateInput = modalElement.querySelector('#transaction-date');
  const now = new Date();
  dateInput.value = new Date(now.getTime() - now.getTimezoneOffset() * 60000).toISOString().slice(0, 16);

  if (isEdit) {
    modalElement.querySelector('#transaction-type').value = String(transaction.transactionType);
    modalElement.querySelector('#transaction-amount').value = Math.abs(Number(transaction.amount)).toFixed(2);
    accountSelect.value = transaction.accountId;
    categorySelect.value = transaction.categoryId || '';
    dateInput.value = new Date(new Date(transaction.dateCreated).getTime() - new Date(transaction.dateCreated).getTimezoneOffset() * 60000).toISOString().slice(0, 16);
    modalElement.querySelector('#transaction-description').value = transaction.description || '';
  }

  if (options.accounts.length === 0 || options.categories.length === 0) {
    formError.textContent = options.accounts.length === 0
      ? 'Create an account before adding a transaction.'
      : 'No transaction categories are available yet.';
    formError.classList.remove('d-none');
    form.querySelector('[data-submit-transaction]').disabled = true;
  }

  form.addEventListener('submit', async (event) => {
    event.preventDefault();
    clearTransactionFormErrors(form);

    if (!form.reportValidity()) {
      return;
    }

    const submitButton = form.querySelector('[data-submit-transaction]');
    submitButton.disabled = true;

    try {
      const response = await fetch(createUrl, {
        method: 'POST',
        body: new FormData(form),
        headers: { Accept: 'application/json' }
      });
      const result = await response.json();

      if (!response.ok) {
        displayTransactionFormErrors(form, result.errors || {});
        return;
      }

      window.location.assign(result.redirectUrl);
    } catch {
      formError.textContent = isEdit
        ? 'Could not save the transaction changes. Please try again.'
        : 'Could not create the transaction. Please try again.';
      formError.classList.remove('d-none');
    } finally {
      if (options.accounts.length > 0 && options.categories.length > 0) {
        submitButton.disabled = false;
      }
    }
  });

  modalElement.addEventListener('shown.bs.modal', () => {
    modalElement.querySelector('#transaction-type').focus();
  }, { once: true });
  modalElement.addEventListener('hidden.bs.modal', () => modalElement.remove(), { once: true });
  document.body.append(modalElement);
  bootstrap.Modal.getOrCreateInstance(modalElement).show();
}

document.addEventListener('submit', async (event) => {
  if (!(event.target instanceof HTMLFormElement) || !event.target.matches('[data-delete-transaction], [data-delete-transfer]')) {
    return;
  }

  event.preventDefault();
  const isTransfer = event.target.matches('[data-delete-transfer]');
  if (!window.confirm(isTransfer
    ? 'Delete this transfer? Both account balances will be updated.'
    : 'Delete this transaction? This will update the account balance.')) {
    return;
  }

  const form = event.target;
  const submitButton = form.querySelector('button[type="submit"]');
  submitButton.disabled = true;

  try {
    const response = await fetch(form.action, {
      method: 'POST',
      body: new FormData(form),
      headers: { Accept: 'application/json' }
    });

    if (!response.ok) {
      throw new Error('Could not delete the transaction. Please try again.');
    }

    const result = await response.json();
    window.location.assign(result.redirectUrl);
  } catch (error) {
    showTransactionMessage(error instanceof Error ? error.message : 'Could not delete the transaction. Please try again.');
    submitButton.disabled = false;
  }
});

function clearTransactionFormErrors(form) {
  form.querySelectorAll('.is-invalid').forEach((input) => input.classList.remove('is-invalid'));
  form.querySelectorAll('[data-validation-for]').forEach((message) => { message.textContent = ''; });

  const formError = form.querySelector('[data-form-error]');
  formError.textContent = '';
  formError.classList.add('d-none');
}

function displayTransactionFormErrors(form, errors) {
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

function showTransactionMessage(message) {
  const page = document.querySelector('.transaction-page, .account-page');
  if (!page) {
    return;
  }

  const alert = document.createElement('div');
  alert.className = 'alert alert-danger transaction-create-alert';
  alert.setAttribute('role', 'alert');
  alert.textContent = message;
  page.prepend(alert);
}

