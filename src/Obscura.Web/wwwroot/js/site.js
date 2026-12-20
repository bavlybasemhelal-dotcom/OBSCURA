function setupTabs(root) {
  const list = root.querySelector("[data-tab-list]");
  if (!list) return;

  const tabs = [...list.querySelectorAll("button[aria-controls]")];
  const panels = tabs.map(tab => document.getElementById(tab.getAttribute("aria-controls")));
  if (!tabs.length || panels.some(panel => !panel || !root.contains(panel))) return;

  function select(index, moveFocus = false) {
    for (const [position, tab] of tabs.entries()) {
      const active = position === index;
      tab.setAttribute("aria-selected", String(active));
      tab.tabIndex = active ? 0 : -1;
      panels[position].hidden = !active;
    }
    if (moveFocus) tabs[index].focus();
  }

  list.setAttribute("role", "tablist");
  for (const [index, tab] of tabs.entries()) {
    tab.setAttribute("role", "tab");
    panels[index].setAttribute("role", "tabpanel");
    panels[index].setAttribute("aria-labelledby", tab.id);
    panels[index].tabIndex = 0;

    tab.addEventListener("click", () => select(index));
    tab.addEventListener("keydown", event => {
      const right = getComputedStyle(list).direction === "rtl" ? -1 : 1;
      let next;
      switch (event.key) {
        case "Home": next = 0; break;
        case "End": next = tabs.length - 1; break;
        case "ArrowRight": next = index + right; break;
        case "ArrowLeft": next = index - right; break;
        default: return;
      }
      event.preventDefault();
      select((next + tabs.length) % tabs.length, true);
    });
  }

  select(0);
  list.hidden = false;
}

function setupDialogs() {
  const openers = new WeakMap();
  for (const trigger of document.querySelectorAll("[data-ob-dialog]")) {
    const dialog = document.getElementById(trigger.dataset.obDialog);
    if (!dialog || typeof dialog.showModal !== "function") continue;

    if (!openers.has(dialog)) {
      openers.set(dialog, null);
      dialog.addEventListener("close", () => openers.get(dialog)?.focus());
    }

    trigger.addEventListener("click", () => {
      if (!dialog.open) {
        openers.set(dialog, trigger);
        dialog.showModal();
      }
    });
    trigger.hidden = false;
  }
}

function setupValidation(form) {
  form.addEventListener("invalid", event => {
    const field = event.target;
    const feedback = document.getElementById(field.dataset.obError);
    if (!feedback || !form.contains(feedback)) return;

    const message = field.validity.valueMissing
      ? field.dataset.requiredMessage
      : field.dataset.invalidMessage;
    if (message) field.setCustomValidity(message);

    field.setAttribute("aria-invalid", "true");
    feedback.textContent = field.validationMessage;
  }, true);

  form.addEventListener("input", event => {
    const field = event.target;
    const feedback = document.getElementById(field.dataset.obError);
    if (!feedback || !form.contains(feedback)) return;

    field.setCustomValidity("");
    field.removeAttribute("aria-invalid");
    feedback.textContent = "";
  });
}

function setupLocaleNavigation(form) {
  form.addEventListener("submit", () => {
    const destination = form.elements.namedItem("returnUrl");
    if (destination) destination.value = destination.defaultValue + window.location.hash;
  });
}

document.querySelectorAll("[data-ob-tabs]").forEach(setupTabs);
document.querySelectorAll("[data-ob-validation]").forEach(setupValidation);
document.querySelectorAll("[data-ob-locale]").forEach(setupLocaleNavigation);
setupDialogs();

function setupPasswordToggle(button) {
  const field = document.getElementById(button.getAttribute("aria-controls"));
  const label = button.querySelector("[data-ob-password-label]");
  if (!(field instanceof HTMLInputElement) || !label) return;

  const showLabel = label.textContent.trim();
  button.addEventListener("click", () => {
    const reveal = field.type === "password";
    field.type = reveal ? "text" : "password";
    const nextLabel = reveal ? button.dataset.hideLabel : showLabel;
    button.title = nextLabel;
    label.textContent = nextLabel;
  });
  button.hidden = false;
}

function setupAdminShortcut(logo) {
  let firstTap = null;
  const openAdminLogin = () => window.location.assign(logo.href);

  logo.addEventListener("click", event => {
    if (event.detail > 0) event.preventDefault();
  });
  logo.addEventListener("dblclick", event => {
    event.preventDefault();
    openAdminLogin();
  });
  logo.addEventListener("pointerup", event => {
    if (event.pointerType !== "touch" || !event.isPrimary) return;

    const now = performance.now();
    if (firstTap && now - firstTap.time <= 420 &&
        Math.hypot(event.clientX - firstTap.x, event.clientY - firstTap.y) < 28) {
      firstTap = null;
      openAdminLogin();
      return;
    }
    firstTap = { time: now, x: event.clientX, y: event.clientY };
  });
}

function setupSessionControls() {
  for (const logout of document.querySelectorAll("[data-ob-logout]")) {
    logout.addEventListener("submit", () => document.dispatchEvent(new Event("obscura:signing-out")));
  }

  if (document.body.dataset.obSignedIn === "true") {
    window.addEventListener("pageshow", event => {
      if (event.persisted) window.location.reload();
    });
  }
}

function setupCaseNavigation(toggle) {
  const navigation = document.getElementById(toggle.getAttribute("aria-controls"));
  if (!navigation) return;

  const narrow = window.matchMedia("(max-width: 52rem)");
  const currentLink = navigation.querySelector('[aria-current="page"]');

  function revealCurrentLink() {
    if (!currentLink || navigation.scrollHeight <= navigation.clientHeight) return;
    const viewport = navigation.getBoundingClientRect();
    const item = currentLink.getBoundingClientRect();
    if (item.top < viewport.top || item.bottom > viewport.bottom) {
      navigation.scrollTop += item.top - viewport.top - navigation.clientHeight / 3;
    }
  }

  function setExpanded(expanded) {
    if (!expanded && navigation.contains(document.activeElement)) toggle.focus();
    navigation.hidden = !expanded;
    toggle.setAttribute("aria-expanded", String(expanded));
  }

  function adaptToWidth() {
    if (narrow.matches) {
      toggle.hidden = false;
      setExpanded(false);
    } else {
      setExpanded(true);
      revealCurrentLink();
      if (document.activeElement === toggle) {
        (currentLink ?? navigation.querySelector("a"))?.focus({ preventScroll: true });
      }
      toggle.hidden = true;
    }
  }

  toggle.addEventListener("click", () => setExpanded(navigation.hidden));
  toggle.parentElement.addEventListener("keydown", event => {
    if (event.key !== "Escape" || !narrow.matches || navigation.hidden) return;
    setExpanded(false);
  });
  narrow.addEventListener("change", adaptToWidth);
  adaptToWidth();
}

document.querySelectorAll("[data-ob-password-toggle]").forEach(setupPasswordToggle);
document.querySelectorAll('[data-ob-admin-shortcut="true"]').forEach(setupAdminShortcut);
document.querySelectorAll("[data-ob-case-nav-toggle]").forEach(setupCaseNavigation);
setupSessionControls();
