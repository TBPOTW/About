document.querySelector('#year').textContent = new Date().getFullYear();
const languageButton = document.querySelector('#language');
const themeButton = document.querySelector('#theme-toggle');
const translated = document.querySelectorAll('[data-en]');
for (const element of translated) element.dataset.ru = element.textContent;
const screenshots = document.querySelectorAll('[data-alt-en]');
const galleryButtons = document.querySelectorAll('.gallery-next');
const hintButtons = document.querySelectorAll('.task-hint');
for (const button of hintButtons) button.dataset.labelRu = button.getAttribute('aria-label');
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
  for (const button of [...galleryButtons, ...hintButtons]) {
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
let activeHint = null;
function positionHint(button) {
  button.parentElement.style.setProperty('--hint-x', button.offsetLeft + 'px');
}

function showHint(button) {
  if (activeHint) document.getElementById(activeHint.getAttribute('aria-describedby')).hidden = true;
  activeHint = button;
  if (button) {
    positionHint(button);
    document.getElementById(button.getAttribute('aria-describedby')).hidden = false;
  }
}

for (const button of hintButtons) {
  button.addEventListener('pointerenter', event => {
    if (event.pointerType !== 'touch') showHint(button);
  });
  button.addEventListener('pointerleave', event => {
    if (event.pointerType !== 'touch' && activeHint === button) showHint(null);
  });
  button.addEventListener('focus', () => {
    if (button.matches(':focus-visible')) showHint(button);
  });
  button.addEventListener('blur', () => {
    if (activeHint === button) showHint(null);
  });
  button.addEventListener('pointerup', event => {
    if (event.pointerType === 'touch') showHint(activeHint === button ? null : button);
  });
}
document.addEventListener('pointerdown', event => {
  if (activeHint && !activeHint.contains(event.target)) showHint(null);
});
window.addEventListener('resize', () => {
  if (activeHint) positionHint(activeHint);
});
document.addEventListener('keydown', event => {
  if (event.key === 'Escape' && activeHint) showHint(null);
});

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

const sourceFiles = {
  'dementia': ['Monster.cs', 'NPC.cs', 'PlayerInteract.cs', 'quests.cs', 'RandomSpawner.cs'],
  'night with obunga': ['AnxietyScript.cs', 'AnxietyUI.cs', 'Clock.cs', 'Energy.cs', 'GameController.cs', 'MonsterMove.cs', 'Switcher.cs'],
  'sewerage': ['Chunk.cs', 'ChunkPlacer.cs', 'LampFlicker.cs', 'NotLooking.cs', 'OdometerUI.cs', 'PlayerInteract.cs', 'PlayerMove.cs'],
  'sins on the line': ['AreasRandomizer.cs', 'ColorChanger.cs', 'MarkData.cs', 'MarkManager.cs', 'Npc.cs', 'ScoreUI.cs', 'TasksDifficultyBehaviour.cs']
};

const viewer = document.querySelector('#source-viewer');
const scriptIcon = viewer.querySelector('#script-icon');
const downloadIcon = viewer.querySelector('#download-icon');
for (const button of document.querySelectorAll('[data-source]')) {
  button.addEventListener('click', () => {
    const folder = button.dataset.source;
    const heading = button.closest('article, aside').querySelector('h3');
    viewer.querySelector('h3').textContent = heading.textContent.split('·')[0].replace('↗', '').trim();
    const files = sourceFiles[folder].map(name => {
      const link = document.createElement('a');
      link.href = './github/' + encodeURIComponent(folder) + '/' + encodeURIComponent(name);
      link.download = name;
      link.append(scriptIcon.content.cloneNode(true), name);
      const download = link.cloneNode(false);
      download.className = 'file-download';
      download.title = (document.documentElement.lang === 'ru' ? 'Скачать ' : 'Download ') + name;
      download.setAttribute('aria-label', download.title);
      download.append(downloadIcon.content.cloneNode(true));
      const item = document.createElement('li');
      item.append(link, download);
      return item;
    });
    viewer.querySelector('.source-files').replaceChildren(...files);
    viewer.showModal();
  });
}
