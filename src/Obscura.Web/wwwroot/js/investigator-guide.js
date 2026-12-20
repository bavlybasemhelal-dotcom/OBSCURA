const guide = document.querySelector("[data-ob-field-guide]");

if (guide) {
  const chapters = [...guide.querySelectorAll("[data-ob-guide-chapter]")];
  const links = new Map([...guide.querySelectorAll("[data-ob-guide-link]")]
    .map(link => [link.hash.slice(1), link]));
  let activeLink;
  let scheduled = false;

  function locateChapter() {
    scheduled = false;
    const readingLine = window.innerHeight * .3;
    let chapter;
    for (const candidate of chapters) {
      if (candidate.getBoundingClientRect().top > readingLine) break;
      chapter = candidate;
    }

    const link = links.get(chapter?.id);
    if (link === activeLink) return;
    activeLink?.removeAttribute("aria-current");
    link?.setAttribute("aria-current", "location");
    activeLink = link;
  }

  function scheduleChapterCheck() {
    if (scheduled) return;
    scheduled = true;
    requestAnimationFrame(locateChapter);
  }

  window.addEventListener("scroll", scheduleChapterCheck, { passive: true });
  window.addEventListener("resize", scheduleChapterCheck);
  window.addEventListener("pageshow", scheduleChapterCheck);
  locateChapter();
}
