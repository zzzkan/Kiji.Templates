const cards = [...document.querySelectorAll('[data-resource]')];
const filters = [...document.querySelectorAll('[data-category-filter]')];
const search = document.getElementById('resource-search');
const status = document.querySelector('[data-result-count]');
const empty = document.querySelector('[data-empty]');
const url = new URL(location.href);
let category = url.searchParams.get('category');

function filterResources() {
    const query = search.value.trim();
    let count = 0;
    for (const card of cards) {
        card.hidden = !(category === 'All' || card.dataset.category === category)
            || !card.textContent.toLowerCase().includes(query.toLowerCase());
        if (!card.hidden) count++;
    }
    status.textContent = `${count} ${count === 1 ? 'resource' : 'resources'}`;
    empty.hidden = count !== 0;
    for (const button of filters) {
        const active = button.dataset.categoryFilter === category;
        button.setAttribute('aria-pressed', String(active));
        button.setAttribute('appearance', active ? 'primary' : 'outline');
    }

    url.searchParams.delete('category');
    url.searchParams.delete('q');
    if (category !== 'All') url.searchParams.set('category', category);
    if (query) url.searchParams.set('q', query);
    history.replaceState(null, '', url);
}

filters.forEach(button => button.addEventListener('click', () => {
    category = button.dataset.categoryFilter;
    filterResources();
}));
search.addEventListener('input', filterResources);
document.querySelector('[data-reset]').addEventListener('click', () => {
    category = 'All';
    search.value = '';
    filterResources();
    search.focus();
});

if (!filters.some(button => button.dataset.categoryFilter === category)) category = 'All';
search.value = url.searchParams.get('q') ?? '';
filterResources();
