const stage = document.querySelector("#stage");
const status = document.querySelector("#player-status");
let slides = [];
let currentIndex = 0;
let timer;

function element(tag, className, text) {
  const node = document.createElement(tag);
  if (className) node.className = className;
  if (text) node.textContent = text;
  return node;
}

function addBrand(slide) {
  const brand = element("div", "brand");
  const logo = element("img");
  logo.src = "/brand/master-health-logo.png";
  logo.alt = "Master Health";
  brand.append(logo, element("span", "", "MASTER HEALTH"));
  slide.append(brand);
}

function addFooter(slide) {
  const footer = element("div", "footer");
  footer.append(
    element("span", "", "EXPERIÊNCIA MASTER HEALTH"),
    element("strong", "", "CUIDADO • INFORMAÇÃO • POSSIBILIDADES"));
  slide.append(footer);
}

function addCommonCopy(container, item, showTypeFallback = true) {
  const eyebrow = item.eyebrow || (showTypeFallback ? item.type.toUpperCase() : null);
  if (eyebrow) container.append(element("p", "eyebrow", eyebrow));
  if (item.title) container.append(element("h1", "", item.title));
  if (item.body) container.append(element("p", "body-copy", item.body));
  if (item.callToAction) container.append(element("p", "call-to-action", item.callToAction));
}

function renderLifestyleVideo(slide, content, item) {
  const layout = item.video.layout.toLowerCase();
  const playbackMode = item.video.playbackMode.toLowerCase();
  slide.classList.add(`video-layout-${layout}`, `video-playback-${playbackMode}`);

  const frame = element("div", "video-frame");
  const video = element("video", "lifestyle-video");
  video.src = item.video.sourceUrl;
  video.preload = "metadata";
  video.muted = item.video.isMuted;
  video.defaultMuted = item.video.isMuted;
  video.loop = item.video.loop;
  video.playsInline = true;
  video.controls = false;
  video.disablePictureInPicture = true;
  video.setAttribute("playsinline", "");
  video.setAttribute("muted", "");
  video.setAttribute("controlsList", "nodownload noplaybackrate noremoteplayback");
  video.setAttribute("disableRemotePlayback", "");
  video.setAttribute("aria-hidden", "true");
  if (item.video.posterUrl) video.poster = item.video.posterUrl;
  video.addEventListener("error", () => slide.classList.add("video-unavailable"));
  frame.append(video);
  slide.append(frame);

  if (layout !== "visual" && (item.eyebrow || item.title || item.body || item.callToAction)) {
    content.classList.add("video-copy");
    addCommonCopy(content, item, false);
  }
}

function renderVisualPanel(item) {
  const panel = element("div", "visual-panel");
  if (item.imageUrl) {
    panel.classList.add("has-image");
    panel.style.backgroundImage = `linear-gradient(180deg, transparent 45%, #07191dcc), url("${item.imageUrl}")`;
  } else {
    const initials = (item.personName || item.title)
      .split(" ")
      .filter(Boolean)
      .slice(0, 2)
      .map(part => part[0])
      .join("");
    panel.append(element("div", "portrait-placeholder", initials));
  }

  if (item.personName) {
    const person = element("div", "person-card");
    person.append(element("strong", "", item.personName));
    if (item.specialty) person.append(element("span", "", item.specialty));
    panel.append(person);
  }
  return panel;
}

function renderTestimonial(content, item) {
  const copy = element("div");
  copy.append(element("p", "eyebrow", item.eyebrow || "HISTÓRIA REAL"));
  copy.append(element("h1", "", item.title));
  copy.append(element("blockquote", "quote", item.body));
  const attribution = element("div", "attribution");
  attribution.append(element("strong", "", item.patientDisplayName || "Paciente Master Health"));
  attribution.append(element("span", "", item.professionalName));
  copy.append(attribution);

  const scores = element("div", "scores");
  [["ENFERMAGEM", item.nursingScore], ["MÉDICO", item.medicalScore]].forEach(([label, value]) => {
    if (value === null || value === undefined) return;
    const score = element("div", "score");
    score.append(element("span", "", label), element("strong", "", String(value)));
    scores.append(score);
  });
  content.append(copy, scores);
}

function renderJourney(content, item) {
  addCommonCopy(content, item);
  const steps = element("ol", "steps");
  item.steps.forEach(step => steps.append(element("li", "", step)));
  content.append(steps);
}

function renderSlide(item) {
  const type = item.type.toLowerCase();
  const slide = element("section", `slide slide-${type}`);
  const content = element("div", "content");
  addBrand(slide);
  addFooter(slide);

  if (item.type === "LifestyleVideo") {
    renderLifestyleVideo(slide, content, item);
  } else if (item.type === "Testimonial") {
    renderTestimonial(content, item);
  } else if (item.type === "Journey") {
    renderJourney(content, item);
  } else if (item.type === "Doctor" || item.type === "Procedure") {
    const copy = element("div");
    addCommonCopy(copy, item);
    content.append(copy, renderVisualPanel(item));
  } else {
    addCommonCopy(content, item);
  }

  slide.append(content);
  return slide;
}

function show(index) {
  if (!slides.length) return;
  clearTimeout(timer);
  currentIndex = (index + slides.length) % slides.length;
  slides.forEach((slide, position) => slide.classList.toggle("active", position === currentIndex));
  synchronizeVideoPlayback();
  const item = slideItems[currentIndex];
  status.textContent = `${currentIndex + 1} / ${slides.length} • ${item.type}`;
  timer = setTimeout(() => show(currentIndex + 1), item.durationSeconds * 1000);
}

function synchronizeVideoPlayback() {
  slides.forEach((slide, position) => {
    const video = slide.querySelector("video");
    if (!video) return;

    if (position !== currentIndex) {
      video.pause();
      if (video.readyState > 0) video.currentTime = 0;
      return;
    }

    slide.classList.remove("video-unavailable");
    if (video.readyState > 0) video.currentTime = 0;
    video.play().catch(() => slide.classList.add("video-unavailable"));
  });
}

function pauseEveryVideo() {
  slides.forEach(slide => slide.querySelector("video")?.pause());
}

function fitStage() {
  const scale = Math.min(window.innerWidth / 1920, window.innerHeight / 1080);
  stage.style.transform = `translate(-50%, -50%) scale(${scale})`;
}

let slideItems = [];

async function start() {
  try {
    const response = await fetch("/api/player/playlist", { cache: "no-store" });
    if (!response.ok) throw new Error(`HTTP ${response.status}`);
    const catalog = await response.json();
    slideItems = catalog.items;
    if (!slideItems.length) throw new Error("playlist vazia");

    stage.replaceChildren();
    slides = slideItems.map(renderSlide);
    stage.append(...slides);
    show(0);
  } catch (error) {
    const loading = document.querySelector("#loading");
    loading?.querySelector("p")?.replaceChildren("Conteúdo temporariamente indisponível.");
    status.textContent = String(error);
  }
}

window.addEventListener("resize", fitStage);
document.addEventListener("keydown", event => {
  if (event.key === "ArrowRight") show(currentIndex + 1);
  if (event.key === "ArrowLeft") show(currentIndex - 1);
  if (event.key.toLowerCase() === "f") document.documentElement.requestFullscreen();
});
document.addEventListener("visibilitychange", () => {
  if (document.hidden) {
    clearTimeout(timer);
    pauseEveryVideo();
  } else {
    show(currentIndex);
  }
});

fitStage();
start();
