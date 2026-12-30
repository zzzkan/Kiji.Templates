const weather = document.querySelector('[data-weather]');
const status = weather.querySelector('[role="status"]');
const retry = weather.querySelector('[data-retry]');
const forecast = weather.querySelector('[data-forecast]');
const rows = weather.querySelector('tbody');
const language = document.documentElement.lang;
const dateFormat = new Intl.DateTimeFormat(language, {
    weekday: 'short', month: 'short', day: 'numeric', timeZone: 'UTC',
});
let days = [];

function showDays() {
    const unit = forecast.querySelector('input:checked').value;
    const temperatureFormat = new Intl.NumberFormat(language, {
        style: 'unit', unit, maximumFractionDigits: 0,
    });

    rows.replaceChildren(...days.map((day) => {
        const temperature = unit === 'celsius' ? day.temperatureC : day.temperatureC * 1.8 + 32;
        const row = document.createElement('tr');
        for (const value of [dateFormat.format(new Date(day.date)), temperatureFormat.format(temperature), day.summary]) {
            row.insertCell().textContent = value;
        }
        return row;
    }));
}

async function load() {
    status.textContent = 'Loading...';
    try {
        const response = await fetch(weather.dataset.url);
        if (!response.ok) {
            throw new Error(`Weather request failed: ${response.status}`);
        }

        days = await response.json();
        showDays();
        status.textContent = '';
        retry.hidden = true;
        forecast.hidden = false;
    } catch (error) {
        console.error(error);
        status.textContent = 'Unable to load the weather forecast.';
        retry.hidden = false;
    }
}

forecast.addEventListener('change', showDays);
retry.addEventListener('click', load);
await load();
