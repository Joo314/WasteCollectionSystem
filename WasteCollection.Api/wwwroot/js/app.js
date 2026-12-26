// Starts the site and opens the right page for the logged in user

const PAGES = {
  Citizen: { id: "citizen", load: loadCitizen, refresh: loadMyRequests },
  VendorAdmin: { id: "vendor", load: loadVendor },
  Driver: { id: "driver", load: loadDriver, refresh: loadDriver }
};

function showPage() {
  const user = getUser();
  const page = user && PAGES[user.role];

  $("auth").hidden = Boolean(page);
  Object.values(PAGES).forEach(p => $(p.id).hidden = p !== page);

  $("user-bar").hidden = !page;
  $("hello").textContent = user ? "Hello, " + user.name : "";
  $("numbers").hidden = true;

  // Clear what the last user was seeing
  document.querySelectorAll(".list").forEach(list => list.replaceChildren());

  if (page) page.load().catch(error => showMessage(error.message, true));
}

// Bring in new statuses every 20 seconds, without reloading the page
setInterval(() => {
  const user = getUser();
  const page = user && PAGES[user.role];
  if (page && page.refresh && !document.hidden) page.refresh().catch(error => showMessage(error.message, true));
}, 20000);

document.querySelectorAll(".areas").forEach(select =>
  fillSelect(select, AREAS.map(area => ({ value: area, text: area }))));

showPage();
