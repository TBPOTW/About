const languageButton = document.querySelector('#language');
const themeButton = document.querySelector('#theme-toggle');
const translated = document.querySelectorAll('[data-en]');
for (const element of translated) element.dataset.ru = element.textContent;
const screenshots = document.querySelectorAll('[data-alt-en]');
const galleryButtons = document.querySelectorAll('.gallery-next');
for (const image of screenshots) image.dataset.altRu = image.alt;
for (const button of galleryButtons) button.dataset.labelRu = button.getAttribute('aria-label');

function readSetting(key) {
  try { return localStorage.getItem(key); } catch { return null; }
}

function saveSetting(key, value) {
  try { localStorage.setItem(key, value); } catch { /* Settings still apply for this visit. */ }
}

function setLanguage(language) {
  document.documentElement.lang = language;
  for (const element of translated) element.textContent = element.dataset[language];
  for (const image of screenshots) image.alt = language === 'ru' ? image.dataset.altRu : image.dataset.altEn;
  for (const button of galleryButtons) {
    button.setAttribute('aria-label', language === 'ru' ? button.dataset.labelRu : button.dataset.labelEn);
  }
  languageButton.lang = language === 'ru' ? 'en' : 'ru';
  languageButton.textContent = language === 'ru' ? 'English' : 'Русский';
  themeButton.setAttribute('aria-label', language === 'ru' ? 'Тёмная тема' : 'Dark theme');
}

function setTheme(dark) {
  document.body.classList.toggle('dark-theme', dark);
  themeButton.setAttribute('aria-pressed', String(dark));
}

setLanguage(readSetting('language') === 'en' ? 'en' : 'ru');
setTheme(readSetting('theme') === 'dark-theme');
for (const button of galleryButtons) {
  const strip = document.getElementById(button.getAttribute('aria-controls'));
  const updateButton = () => {
    button.hidden = strip.scrollWidth <= strip.clientWidth + 2;
  };
  new ResizeObserver(updateButton).observe(strip);
  updateButton();
  button.addEventListener('click', () => {
    const atEnd = strip.scrollLeft + strip.clientWidth >= strip.scrollWidth - 2;
    strip.scrollTo({
      left: atEnd ? 0 : strip.scrollLeft + strip.clientWidth + parseFloat(getComputedStyle(strip).columnGap),
      behavior: window.matchMedia('(prefers-reduced-motion: reduce)').matches ? 'instant' : 'smooth'
    });
  });
}
document.querySelector('#year').textContent = new Date().getFullYear();

languageButton.addEventListener('click', () => {
  const language = document.documentElement.lang === 'ru' ? 'en' : 'ru';
  setLanguage(language);
  saveSetting('language', language);
});

themeButton.addEventListener('click', () => {
  const dark = !document.body.classList.contains('dark-theme');
  setTheme(dark);
  saveSetting('theme', dark ? 'dark-theme' : 'light-theme');
});
