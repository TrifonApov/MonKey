async function openTransferModal(transferUrl) {
  try {
    const response = await fetch(transferUrl, { headers: { Accept: 'application/json' } });
    if (!response.ok) {
      throw new Error('Could not load the transfer form. Please try again.');
    }

    showTransferForm(transferUrl, await response.json());
  } catch (error) {
    showTransactionMessage(error instanceof Error ? error.message : 'Could not load the transfer form. Please try again.');
  }
}

async function openTransferEditModal(editUrl) {
  try {
    const response = await fetch(editUrl, { headers: { Accept: 'application/json' } });
    if (!response.ok) {
      throw new Error('Could not load this transfer. Please try again.');
    }

    const data = await response.json();
    showTransferForm(editUrl, data, data.transfer);
  } catch (error) {
    showTransactionMessage(error instanceof Error ? error.message : 'Could not load this transfer. Please try again.');
  }
}

function showTransferForm(actionUrl, data, transfer = null) {
  const template = document.querySelector('#transfer-modal-template');
  if (!(template instanceof HTMLTemplateElement)) {
    showTransactionMessage('Could not load the transfer form. Please try again.');
    return;
  }

  const modalElement = document.createElement('div');
  modalElement.className = 'modal fade transaction-create-modal';
  modalElement.tabIndex = -1;
  modalElement.setAttribute('aria-labelledby', 'transfer-title');
  modalElement.setAttribute('aria-hidden', 'true');
  modalElement.append(template.content.cloneNode(true));

  const form = modalElement.querySelector('form');
  const sourceSelect = modalElement.querySelector('#transfer-source');
  const destinationSelect = modalElement.querySelector('#transfer-destination');
  const exchangeRate = modalElement.querySelector('#transfer-exchange-rate');
  const exchangeRateGroup = modalElement.querySelector('[data-exchange-rate-group]');
  const formError = form.querySelector('[data-form-error]');
  const isEdit = transfer !== null;
  form.action = actionUrl;
  form.elements.namedItem('ReturnTo').value = data.returnTo || 'Transactions';

  if (isEdit) {
    modalElement.querySelector('[data-transfer-kicker]').textContent = 'EDIT TRANSFER';
    modalElement.querySelector('#transfer-title').textContent = 'Edit transfer';
    form.querySelector('[data-submit-transfer]').textContent = 'Save changes';
  }

  data.accounts.forEach((account) => {
    [sourceSelect, destinationSelect].forEach((select) => {
      const option = document.createElement('option');
      option.value = account.id;
      option.textContent = `${account.name} - ${Number(account.balance).toFixed(2)} ${account.currencyCode}`;
      option.dataset.currencyCode = account.currencyCode;
      select.append(option);
    });
  });

  const dateInput = modalElement.querySelector('#transfer-date');
  dateInput.value = toLocalDateTimeValue(new Date());
  if (data.sourceAccountId) {
    sourceSelect.value = data.sourceAccountId;
  }

  if (isEdit) {
    sourceSelect.value = transfer.sourceAccountId;
    destinationSelect.value = transfer.destinationAccountId;
    modalElement.querySelector('#transfer-amount').value = Number(transfer.amount).toFixed(2);
    exchangeRate.value = Number(transfer.exchangeRate).toString();
    dateInput.value = toLocalDateTimeValue(transfer.dateCreated);
    modalElement.querySelector('#transfer-description').value = transfer.description || '';
  }

  const updateExchangeRateState = (clearRate = false) => {
    const sourceCurrency = sourceSelect.selectedOptions[0]?.dataset.currencyCode;
    const destinationCurrency = destinationSelect.selectedOptions[0]?.dataset.currencyCode;
    const currenciesMatch = sourceCurrency && destinationCurrency && sourceCurrency === destinationCurrency;
    exchangeRateGroup.classList.toggle('d-none', Boolean(currenciesMatch));
    exchangeRate.disabled = false;
    exchangeRate.required = !currenciesMatch;
    if (currenciesMatch || clearRate || !exchangeRate.value) {
      exchangeRate.value = '1';
    }
  };

  sourceSelect.addEventListener('change', () => updateExchangeRateState(true));
  destinationSelect.addEventListener('change', () => updateExchangeRateState(true));
  updateExchangeRateState(!isEdit);

  if (data.accounts.length < 2) {
    formError.textContent = 'You need at least two accounts to make a transfer.';
    formError.classList.remove('d-none');
    form.querySelector('[data-submit-transfer]').disabled = true;
  }

  form.addEventListener('submit', async (event) => {
    event.preventDefault();
    clearTransactionFormErrors(form);
    if (!form.reportValidity()) {
      return;
    }

    const submitButton = form.querySelector('[data-submit-transfer]');
    submitButton.disabled = true;
    try {
      const response = await fetch(actionUrl, {
        method: 'POST',
        body: new FormData(form),
        headers: { Accept: 'application/json' }
      });
      const result = await response.json().catch(() => null);
      if (!response.ok) {
        if (result?.errors) {
          displayTransactionFormErrors(form, result.errors);
        } else {
          formError.textContent = isEdit
            ? 'The transfer could not be updated. Please try again.'
            : 'The transfer could not be created. Please try again.';
          formError.classList.remove('d-none');
        }
        return;
      }

      if (!result?.redirectUrl) {
        throw new Error('The server did not return a confirmation for the transfer.');
      }

      window.location.assign(keepAccountFilter(result.redirectUrl));
    } catch (error) {
      formError.textContent = error instanceof Error
        ? error.message
        : (isEdit ? 'Could not save this transfer. Please try again.' : 'Could not create the transfer. Please try again.');
      formError.classList.remove('d-none');
    } finally {
      if (data.accounts.length >= 2) {
        submitButton.disabled = false;
      }
    }
  });

  modalElement.addEventListener('shown.bs.modal', () => sourceSelect.focus(), { once: true });
  modalElement.addEventListener('hidden.bs.modal', () => modalElement.remove(), { once: true });
  document.body.append(modalElement);
  bootstrap.Modal.getOrCreateInstance(modalElement).show();
}

function toLocalDateTimeValue(value) {
  if (typeof value === 'string' && !/[zZ]|[+-]\d{2}:?\d{2}$/.test(value)) {
    return value.slice(0, 16);
  }

  const date = value instanceof Date ? value : new Date(value);
  const localDate = new Date(date.getTime() - date.getTimezoneOffset() * 60000);
  return localDate.toISOString().slice(0, 16);
}
