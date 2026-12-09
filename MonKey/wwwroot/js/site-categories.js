async function openCategoryCreateModal(createUrl, onCreated = null, initialCategoryType = null) {
  try {
    const response = await fetch(createUrl, { headers: { Accept: 'application/json' } });
    if (!response.ok) {
      throw new Error('Could not load the category form. Please try again.');
    }

    const icons = await response.json();
    showCategoryCreateModal(createUrl, icons, null, false, null, onCreated, initialCategoryType);
  } catch (error) {
    showCategoryMessage(error instanceof Error ? error.message : 'Could not load the category form. Please try again.');
  }
}

async function openCategoryEditModal(editUrl) {
  try {
    const response = await fetch(editUrl, { headers: { Accept: 'application/json' } });
    if (!response.ok) {
      throw new Error('Could not load the category for editing. Please try again.');
    }

    const result = await response.json();
    showCategoryCreateModal(editUrl, result.icons, result.category, true, result.deleteUrl);
  } catch (error) {
    showCategoryMessage(error instanceof Error ? error.message : 'Could not load the category for editing. Please try again.');
  }
}

function showCategoryCreateModal(createUrl, icons, category = null, isEdit = false, deleteUrl = null, onCreated = null, initialCategoryType = null) {
  const template = document.querySelector('#category-create-modal-template');
  if (!(template instanceof HTMLTemplateElement)) {
    showCategoryMessage('Could not load the category form. Please try again.');
    return;
  }

  const modalElement = document.createElement('div');
  modalElement.className = 'modal fade category-create-modal';
  modalElement.tabIndex = -1;
  modalElement.setAttribute('aria-labelledby', 'category-create-title');
  modalElement.setAttribute('aria-hidden', 'true');
  modalElement.append(template.content.cloneNode(true));

  const form = modalElement.querySelector('form');
  const iconGrid = modalElement.querySelector('[data-icon-grid]');
  const selectedIconInput = modalElement.querySelector('#category-icon-id');
  form.action = createUrl;

  if (isEdit) {
    modalElement.querySelector('[data-category-kicker]').textContent = 'EDIT CATEGORY';
    modalElement.querySelector('[data-category-title]').textContent = 'Edit category';
    form.querySelector('[data-submit-category]').textContent = 'Save changes';
    const deleteButton = form.querySelector('[data-delete-category]');
    deleteButton.classList.remove('d-none');
    deleteButton.dataset.deleteUrl = deleteUrl;
    form.querySelector('#category-name').value = category.name;
    form.querySelector('#category-type').value = typeof category.categoryType === 'number'
      ? ['', 'Income', 'Outcome'][category.categoryType]
      : category.categoryType;
  } else if (initialCategoryType) {
    form.querySelector('#category-type').value = initialCategoryType;
  }

  icons.forEach((icon) => {
    const button = document.createElement('button');
    button.className = 'category-icon-option';
    button.type = 'button';
    button.setAttribute('aria-label', `Select ${icon.name} icon`);
    button.setAttribute('aria-pressed', 'false');
    button.dataset.iconId = icon.id;

    const image = document.createElement('img');
    image.src = icon.url;
    image.alt = '';
    image.loading = 'lazy';
    button.append(image);

    const name = document.createElement('span');
    name.textContent = icon.name;
    button.append(name);

    button.addEventListener('click', () => {
      iconGrid.querySelectorAll('.category-icon-option').forEach((option) => {
        option.classList.remove('is-selected');
        option.setAttribute('aria-pressed', 'false');
      });
      button.classList.add('is-selected');
      button.setAttribute('aria-pressed', 'true');
      selectedIconInput.value = icon.id;
      clearCategoryFieldError(form, 'IconId');
    });

    iconGrid.append(button);
  });

  if (isEdit) {
    const selectedIcon = iconGrid.querySelector(`[data-icon-id="${category.iconId}"]`);
    if (selectedIcon) {
      selectedIcon.click();
    }
  }

  const deleteButton = form.querySelector('[data-delete-category]');
  deleteButton.addEventListener('click', async () => {
    if (!window.confirm('Delete this category?')) {
      return;
    }

    deleteButton.disabled = true;
    try {
      const response = await fetch(deleteButton.dataset.deleteUrl, {
        method: 'POST',
        body: new FormData(form),
        headers: { Accept: 'application/json' }
      });
      const result = await response.json().catch(() => ({}));

      if (!response.ok) {
        throw new Error(result.message || 'Could not delete the category. Please try again.');
      }

      window.location.assign(result.redirectUrl);
    } catch (error) {
      const formError = form.querySelector('[data-form-error]');
      formError.textContent = error instanceof Error ? error.message : 'Could not delete the category. Please try again.';
      formError.classList.remove('d-none');
      deleteButton.disabled = false;
    }
  });

  form.addEventListener('submit', async (event) => {
    event.preventDefault();
    clearCategoryFormErrors(form);

    if (!form.reportValidity()) {
      return;
    }

    if (!selectedIconInput.value) {
      displayCategoryFormErrors(form, { IconId: ['Select an icon.'] });
      return;
    }

    const submitButton = form.querySelector('[data-submit-category]');
    submitButton.disabled = true;

    try {
      const response = await fetch(createUrl, {
        method: 'POST',
        body: new FormData(form),
        headers: { Accept: 'application/json' }
      });
      const result = await response.json();

      if (!response.ok) {
        displayCategoryFormErrors(form, result.errors || {});
        return;
      }

      if (typeof onCreated === 'function') {
        modalElement.addEventListener('hidden.bs.modal', () => onCreated(result.categoryId), { once: true });
        bootstrap.Modal.getOrCreateInstance(modalElement).hide();
        return;
      }

      window.location.assign(result.redirectUrl);
    } catch {
      const formError = form.querySelector('[data-form-error]');
      formError.textContent = isEdit
        ? 'Could not update the category. Please try again.'
        : 'Could not create the category. Please try again.';
      formError.classList.remove('d-none');
    } finally {
      submitButton.disabled = false;
    }
  });

  modalElement.addEventListener('shown.bs.modal', () => {
    modalElement.querySelector('#category-name').focus();
  }, { once: true });

  modalElement.addEventListener('hidden.bs.modal', () => modalElement.remove(), { once: true });
  document.body.append(modalElement);
  bootstrap.Modal.getOrCreateInstance(modalElement).show();
}

function clearCategoryFormErrors(form) {
  form.querySelectorAll('.is-invalid').forEach((input) => input.classList.remove('is-invalid'));
  form.querySelectorAll('[data-validation-for]').forEach((message) => {
    message.textContent = '';
    message.classList.remove('d-block');
  });

  const formError = form.querySelector('[data-form-error]');
  formError.textContent = '';
  formError.classList.add('d-none');
}

function clearCategoryFieldError(form, field) {
  const validationMessage = form.querySelector(`[data-validation-for="${field}"]`);
  validationMessage.textContent = '';
  validationMessage.classList.remove('d-block');
  form.querySelector('[data-icon-grid]').classList.remove('is-invalid');
}

function displayCategoryFormErrors(form, errors) {
  const formError = form.querySelector('[data-form-error]');
  const unassignedErrors = [];

  Object.entries(errors).forEach(([field, messages]) => {
    const input = form.elements.namedItem(field);
    const validationMessage = form.querySelector(`[data-validation-for="${field}"]`);
    const message = Array.isArray(messages) ? messages.join(' ') : String(messages);

    if (field === 'IconId') {
      form.querySelector('[data-icon-grid]').classList.add('is-invalid');
    } else if (input instanceof HTMLElement) {
      input.classList.add('is-invalid');
    }

    if (validationMessage) {
      validationMessage.textContent = message;
      validationMessage.classList.add('d-block');
    } else {
      unassignedErrors.push(message);
    }
  });

  if (unassignedErrors.length) {
    formError.textContent = unassignedErrors.join(' ');
    formError.classList.remove('d-none');
  }
}

function showCategoryMessage(message) {
  const page = document.querySelector('.category-page, .transaction-page');
  if (!page) {
    return;
  }

  const alert = document.createElement('div');
  alert.className = 'alert alert-danger category-create-alert';
  alert.setAttribute('role', 'alert');
  alert.textContent = message;
  page.prepend(alert);
}

document.addEventListener('click', (event) => {
  const createTrigger = event.target.closest('[data-create-category]');
  if (createTrigger) {
    event.preventDefault();
    openCategoryCreateModal(createTrigger.href);
    return;
  }

  const editTrigger = event.target.closest('[data-edit-category]');
  if (editTrigger) {
    event.preventDefault();
    openCategoryEditModal(editTrigger.href);
  }
});
