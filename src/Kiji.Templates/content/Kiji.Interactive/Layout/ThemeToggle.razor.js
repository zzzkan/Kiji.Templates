const toggle = document.querySelector('[data-theme-toggle]');

// PageHead.razor defines applyTheme, so the saved theme is set before the first paint.
function showTheme() {
    const saved = localStorage.getItem('theme') ?? 'auto';
    for (const input of toggle.querySelectorAll('input')) {
        input.checked = input.value === saved;
    }
    applyTheme();
}

toggle.addEventListener('change', (event) => {
    localStorage.setItem('theme', event.target.value);
    applyTheme();
});

showTheme();
// The Back button can restore a page that still shows an earlier choice.
window.addEventListener('pageshow', showTheme);
window.matchMedia('(prefers-color-scheme: dark)').addEventListener('change', applyTheme);
