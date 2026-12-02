(() => {
  "use strict";

  document.documentElement.classList.add("js");

  /* Mobile menu */

  const menuButton = document.querySelector(".menu-button");
  const nav = document.querySelector("#site-nav");
  const setMenu = (open) => {
    menuButton.setAttribute("aria-expanded", String(open));
    nav.classList.toggle("open", open);
  };
  menuButton.addEventListener("click", () => setMenu(menuButton.getAttribute("aria-expanded") !== "true"));
  nav.addEventListener("click", (event) => {
    if (event.target.closest("a")) setMenu(false);
  });
  document.addEventListener("keydown", (event) => {
    if (event.key === "Escape" && menuButton.getAttribute("aria-expanded") === "true") {
      setMenu(false);
      menuButton.focus();
    }
  });

  /* The download button names the visitor's system. Windows gets the installer; others go to the list. */

  const platform = `${navigator.userAgentData?.platform || ""} ${navigator.userAgent}`;
  const system = /android|iphone|ipad/i.test(platform) ? "mobile" : /mac/i.test(platform) ? "macOS" : /linux|x11/i.test(platform) ? "Linux" : "Windows";
  if (system !== "Windows") {
    document.querySelectorAll("[data-download]").forEach((link) => {
      link.textContent = system === "mobile" ? "See downloads" : `Download for ${system}`;
      link.href = link.closest("#download") ? "#builds" : "#download";
    });
    document.querySelector(".builds").id = "builds";
    const other = document.querySelector(".hero .button.quiet");
    if (other) other.hidden = true;
  }

  /* Point at a name to find that panel on the table */

  const felt = document.querySelector(".felt");
  const buttons = Array.from(document.querySelectorAll(".legend button"));
  let pinned = null;

  const light = (name) => {
    felt.classList.toggle("focusing", name !== null);
    felt.querySelectorAll(".layer").forEach((layer) => layer.classList.toggle("lit", layer.dataset.layer === name));
  };

  buttons.forEach((button) => {
    const name = button.dataset.show;
    button.addEventListener("pointerenter", () => light(name));
    button.addEventListener("pointerleave", () => light(pinned));
    button.addEventListener("focus", () => light(name));
    button.addEventListener("blur", () => light(pinned));
    button.addEventListener("click", () => {
      pinned = pinned === name ? null : name;
      buttons.forEach((other) => other.setAttribute("aria-pressed", String(other.dataset.show === pinned)));
      light(pinned);
    });
  });

  /* App screen tabs */

  const tabs = Array.from(document.querySelectorAll(".tabs [role='tab']"));
  const screen = document.querySelector("#screen");
  const image = document.querySelector("#screen-image");
  const zoomScreen = screen.querySelector(".zoom");

  const select = (tab, focus) => {
    tabs.forEach((other) => {
      other.setAttribute("aria-selected", String(other === tab));
      other.tabIndex = other === tab ? 0 : -1;
    });
    image.src = tab.dataset.src;
    image.alt = tab.dataset.alt;
    zoomScreen.dataset.zoom = tab.dataset.src;
    screen.setAttribute("aria-labelledby", tab.id);
    if (focus) tab.focus();
  };

  tabs.forEach((tab, index) => {
    tab.addEventListener("click", () => select(tab, false));
    tab.addEventListener("keydown", (event) => {
      const next = {
        ArrowRight: (index + 1) % tabs.length,
        ArrowLeft: (index - 1 + tabs.length) % tabs.length,
        Home: 0,
        End: tabs.length - 1,
      }[event.key];
      if (next === undefined) return;
      event.preventDefault();
      select(tabs[next], true);
    });
  });

  /* Click a screenshot to read it full size */

  const viewer = document.querySelector(".viewer");
  const viewerImage = viewer.querySelector("img");
  if (typeof viewer.showModal === "function") {
    document.querySelectorAll(".zoom").forEach((button) => {
      button.addEventListener("click", () => {
        viewerImage.src = button.dataset.zoom;
        viewerImage.alt = button.querySelector("img").alt;
        viewer.showModal();
      });
    });
    viewer.addEventListener("click", (event) => {
      if (event.target === viewer) viewer.close();
    });
  }

  /* Live pool size, shown only if it loads */

  const line = document.querySelector("#pool-line");
  fetch("https://hearthlens-pool.nebula-auth-relay.workers.dev/v1/heroes?mode=solo", { signal: AbortSignal.timeout?.(8000) })
    .then((response) => (response.ok ? response.json() : null))
    .then((stats) => {
      if (!Number.isFinite(stats?.games) || stats.games < 1) return;
      line.textContent = `Shared solo games in the last 30 days: ${stats.games.toLocaleString("en-US")}.`;
      line.hidden = false;
    })
    .catch(() => {});
})();
