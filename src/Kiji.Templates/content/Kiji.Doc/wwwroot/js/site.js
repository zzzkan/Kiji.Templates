if (navigator.clipboard) {
    for (const pre of document.querySelectorAll('pre:has(> code)')) {
        const button = document.createElement('button');
        button.type = 'button';
        button.textContent = 'Copy';
        button.addEventListener('click', async () => {
            await navigator.clipboard.writeText(pre.textContent.trimEnd());
            button.textContent = 'Copied';
            setTimeout(() => { button.textContent = 'Copy'; }, 2000);
        });

        const block = document.createElement('div');
        block.className = 'code-block';
        pre.replaceWith(block);
        block.append(pre, button);
    }
}

document.querySelector('.side-nav [aria-current]')?.scrollIntoView({ block: 'nearest' });

const outline = [...document.querySelectorAll('.outline a')].map(link => ({
    link,
    heading: document.getElementById(decodeURIComponent(link.hash.slice(1))),
}));

function markCurrentHeading() {
    const readingLine = innerHeight / 4;
    const atEnd = scrollY > 0 && innerHeight + scrollY >= document.documentElement.scrollHeight - 2;
    const current = atEnd
        ? outline.at(-1)
        : outline.findLast(({ heading }) => heading.getBoundingClientRect().top < readingLine) ?? outline[0];
    for (const { link } of outline) {
        if (link === current.link) {
            link.setAttribute('aria-current', 'true');
        } else {
            link.removeAttribute('aria-current');
        }
    }
}

if (outline.length > 0) {
    addEventListener('scroll', markCurrentHeading, { passive: true });
    markCurrentHeading();
}
