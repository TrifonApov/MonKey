// Admin > Users: ask for confirmation before locking a user (confirmThenSubmit is in site.js).
document.addEventListener('submit', (event) => {
  if (!(event.target instanceof HTMLFormElement) || !event.target.matches('[data-lock-user]')) {
    return;
  }

  const email = event.target.dataset.userEmail || 'this user';

  confirmThenSubmit(event, {
    title: `Lock ${email}?`,
    paragraphs: [
      'They will be signed out within a few minutes and can\'t sign in until an admin unlocks them.',
      'Their data is not changed or deleted.'
    ],
    checkboxLabel: `I understand that ${email} will lose access to the app.`,
    confirmText: 'Lock user',
    danger: true
  });
});

// Admin > Currencies: ask for confirmation before deleting an unused currency.
document.addEventListener('submit', (event) => {
  if (!(event.target instanceof HTMLFormElement) || !event.target.matches('[data-delete-currency]')) {
    return;
  }

  const code = event.target.dataset.currencyCode || 'this currency';

  confirmThenSubmit(event, {
    title: `Delete ${code}?`,
    paragraphs: ['No account uses it. Users will no longer be able to choose it for a new account.'],
    checkboxLabel: `I understand that ${code} will be deleted.`,
    confirmText: 'Delete currency',
    danger: true
  });
});
