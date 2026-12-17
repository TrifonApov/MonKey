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
  const categoryInput = modalElement.querySelector('#transaction-category');
  const categoryShortlist = modalElement.querySelector('[data-category-shortlist]');
  const selectedCategorySummary = modalElement.querySelector('[data-selected-category]');
  const categoryPickerButton = modalElement.querySelector('[data-open-category-picker]');
  const transactionTypeSelect = modalElement.querySelector('#transaction-type');
  const formError = form.querySelector('[data-form-error]');
  const isEdit = transaction !== null;
  let categories = options.categories;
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

  const dateInput = modalElement.querySelector('#transaction-date');
  const now = new Date();
  dateInput.value = new Date(now.getTime() - now.getTimezoneOffset() * 60000).toISOString().slice(0, 16);

  if (isEdit) {
    modalElement.querySelector('#transaction-type').value = String(transaction.transactionType);
    modalElement.querySelector('#transaction-amount').value = Math.abs(Number(transaction.amount)).toFixed(2);
    accountSelect.value = transaction.accountId;
    categoryInput.value = transaction.categoryId || '';
    dateInput.value = new Date(new Date(transaction.dateCreated).getTime() - new Date(transaction.dateCreated).getTimezoneOffset() * 60000).toISOString().slice(0, 16);
    modalElement.querySelector('#transaction-description').value = transaction.description || '';
  }

  const getMatchingCategories = () => {
    const selectedType = transactionTypeSelect.value === '1' ? 'Income' : 'Outcome';
    return categories.filter((category) => category.categoryType === selectedType);
  };
  const renderShortlist = () => {
    const matchingCategories = getMatchingCategories();
    renderTransactionCategoryButtons(
      matchingCategories.slice(0, 5),
      categoryInput.value,
      categoryShortlist,
      (category) => selectTransactionCategory(category, categoryInput, renderShortlist)
    );
    renderSelectedTransactionCategory(matchingCategories, categoryInput.value, selectedCategorySummary);
  };
  if (!getMatchingCategories().some((category) => category.id === categoryInput.value)) {
    categoryInput.value = '';
  }
  renderShortlist();
  transactionTypeSelect.addEventListener('change', () => {
    categoryInput.value = '';
    renderShortlist();
  });
  categoryPickerButton.addEventListener('click', () => {
    const matchingCategories = getMatchingCategories();
    const categoryType = transactionTypeSelect.value === '1' ? 'Income' : 'Outcome';
    showTransactionCategoryPicker(matchingCategories, categoryInput.value, form.dataset.categoryCreateUrl, categoryType, {
      select: (category) => {
        selectTransactionCategory(category, categoryInput, renderShortlist);
      },
      create: async (categoryId) => {
        try {
          const response = await fetch(createUrl, { headers: { Accept: 'application/json' } });
          if (!response.ok) {
            throw new Error('Could not reload categories. Please try again.');
          }

          const refreshedOptions = await response.json();
          categories = refreshedOptions.categories;
          const createdCategory = categories.find((category) => category.id === categoryId);
          if (createdCategory) {
            const selectedType = transactionTypeSelect.value === '1' ? 'Income' : 'Outcome';
            if (createdCategory.categoryType !== selectedType) {
              transactionTypeSelect.value = createdCategory.categoryType === 'Income' ? '1' : '2';
            }
          }
          renderShortlist();
          if (createdCategory) {
            selectTransactionCategory(createdCategory, categoryInput, renderShortlist);
          }
        } catch (error) {
          formError.textContent = error instanceof Error ? error.message : 'Could not reload categories. Please try again.';
          formError.classList.remove('d-none');
        }
      }
    });
  });

  if (options.accounts.length === 0) {
    formError.textContent = 'Create an account before adding a transaction.';
    formError.classList.remove('d-none');
    form.querySelector('[data-submit-transaction]').disabled = true;
  }

  form.addEventListener('submit', async (event) => {
    event.preventDefault();
    clearTransactionFormErrors(form);

    if (!form.reportValidity()) {
      return;
    }

    if (!categoryInput.value) {
      const validationMessage = form.querySelector('[data-validation-for="CategoryId"]');
      categoryInput.classList.add('is-invalid');
      validationMessage.textContent = 'Select a category.';
      validationMessage.classList.add('d-block');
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

      window.location.assign(keepAccountFilter(result.redirectUrl));
    } catch {
      formError.textContent = isEdit
        ? 'Could not save the transaction changes. Please try again.'
        : 'Could not create the transaction. Please try again.';
      formError.classList.remove('d-none');
    } finally {
      if (options.accounts.length > 0) {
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

function renderTransactionCategoryButtons(categories, selectedCategoryId, container, onSelect) {
  container.replaceChildren();
  categories.forEach((category) => {
    const button = document.createElement('button');
    button.className = 'transaction-category-option';
    button.type = 'button';
    button.title = category.name;
    button.setAttribute('aria-label', `Select ${category.name} category`);
    button.setAttribute('aria-pressed', String(category.id === selectedCategoryId));
    if (category.id === selectedCategoryId) {
      button.classList.add('is-selected');
    }

    const image = document.createElement('img');
    image.src = category.iconUrl;
    image.alt = '';
    image.loading = 'lazy';
    button.append(image);

    const name = document.createElement('span');
    name.textContent = category.name;
    button.append(name);
    button.addEventListener('click', () => onSelect(category));
    container.append(button);
  });
}

function selectTransactionCategory(category, input, renderShortlist) {
  input.value = category.id;
  input.classList.remove('is-invalid');
  const validationMessage = input.form.querySelector('[data-validation-for="CategoryId"]');
  validationMessage.textContent = '';
  validationMessage.classList.remove('d-block');
  renderShortlist();
}

function renderSelectedTransactionCategory(categories, selectedCategoryId, container) {
  container.replaceChildren();
  const category = categories.find((item) => item.id === selectedCategoryId);
  if (!category || categories.slice(0, 5).some((item) => item.id === category.id)) {
    container.classList.add('d-none');
    return;
  }

  const image = document.createElement('img');
  image.src = category.iconUrl;
  image.alt = '';
  const name = document.createElement('span');
  name.textContent = `Selected: ${category.name}`;
  container.append(image, name);
  container.classList.remove('d-none');
}

function showTransactionCategoryPicker(categories, selectedCategoryId, createCategoryUrl, categoryType, actions) {
  const modalElement = document.createElement('div');
  modalElement.className = 'modal fade transaction-category-picker-modal';
  modalElement.tabIndex = -1;
  modalElement.setAttribute('aria-labelledby', 'transaction-category-picker-title');
  modalElement.setAttribute('aria-hidden', 'true');
  modalElement.innerHTML = '<div class="modal-dialog modal-dialog-centered"><div class="modal-content"><div class="modal-header"><h2 class="modal-title fs-5" id="transaction-category-picker-title">Choose a category</h2><button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button></div><div class="modal-body"><div class="transaction-category-all-list" role="group" aria-label="All categories"></div></div><div class="modal-footer"><button type="button" class="btn btn-outline-secondary me-auto" data-create-transaction-category>Create new category</button><button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal">Done</button></div></div></div>';

  const categoryList = modalElement.querySelector('.transaction-category-all-list');
  renderTransactionCategoryButtons(categories, selectedCategoryId, categoryList, (category) => {
    actions.select(category);
    bootstrap.Modal.getOrCreateInstance(modalElement).hide();
  });

  modalElement.querySelector('[data-create-transaction-category]').addEventListener('click', () => {
    modalElement.addEventListener('hidden.bs.modal', () => {
      if (typeof window.openCategoryCreateModal !== 'function') {
        showTransactionMessage('Could not load the category form. Please try again.');
        return;
      }
      window.openCategoryCreateModal(createCategoryUrl, actions.create, categoryType);
    }, { once: true });
    bootstrap.Modal.getOrCreateInstance(modalElement).hide();
  });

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
    window.location.assign(keepAccountFilter(result.redirectUrl));
  } catch (error) {
    showTransactionMessage(error instanceof Error ? error.message : 'Could not delete the transaction. Please try again.');
    submitButton.disabled = false;
  }
});

function clearTransactionFormErrors(form) {
  form.querySelectorAll('.is-invalid').forEach((input) => input.classList.remove('is-invalid'));
  form.querySelectorAll('[data-validation-for]').forEach((message) => {
    message.textContent = '';
    message.classList.remove('d-block');
  });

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


// Transactions page: apply the account filter as soon as an account is chosen.
document.addEventListener('change', (event) => {
  if (!(event.target instanceof HTMLSelectElement)) {
    return;
  }

  const form = event.target.closest('[data-account-filter]');
  if (form instanceof HTMLFormElement) {
    form.requestSubmit();
  }
});
