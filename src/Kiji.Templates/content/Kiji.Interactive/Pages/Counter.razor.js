const counter = document.querySelector('[data-counter]');
const count = counter.querySelector('[data-count]');
const increment = counter.querySelector('[data-increment]');
const reset = counter.querySelector('[data-reset]');
let currentCount = 0;

function setCount(value) {
    currentCount = value;
    count.textContent = String(value);
    reset.disabled = value === 0;
}

increment.addEventListener('click', () => setCount(currentCount + 1));
reset.addEventListener('click', () => setCount(0));
increment.disabled = false;
