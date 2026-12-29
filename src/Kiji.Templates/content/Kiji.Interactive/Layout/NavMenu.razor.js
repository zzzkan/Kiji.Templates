const menu = document.querySelector('[data-nav-menu]');
const toggle = menu.querySelector('button');
const navigation = menu.querySelector('.nav-scrollable');

function setExpanded(expanded) {
    toggle.setAttribute('aria-expanded', String(expanded));
    navigation.classList.toggle('show', expanded);
}

toggle.addEventListener('click', () => {
    setExpanded(toggle.getAttribute('aria-expanded') !== 'true');
});

navigation.addEventListener('click', (event) => {
    if (event.target.closest('a')) {
        setExpanded(false);
    }
});
