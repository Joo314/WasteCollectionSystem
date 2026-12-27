// Shared helpers: calling the API, showing messages, and drawing tables

const AREAS = ["Banha", "Nasr City", "Maadi", "Heliopolis", "Dokki", "6th of October"];

const $ = id => document.getElementById(id);

function getUser() {
  return JSON.parse(sessionStorage.getItem("user"));
}

async function api(path, method = "GET", body = null) {
  const headers = { "Content-Type": "application/json" };
  const user = getUser();
  if (user) headers.Authorization = "Bearer " + user.token;

  const response = await fetch("/api" + path, { method, headers, body: body && JSON.stringify(body) });

  if (response.status === 401) {
    sessionStorage.removeItem("user");
    showPage();
    throw new Error("Your session has ended. Please log in again.");
  }

  const text = await response.text();
  let data = text;
  try { data = JSON.parse(text); } catch { /* some endpoints return plain text */ }

  if (!response.ok) throw new Error(data.message || data.title || text || "Something went wrong. Please try again.");
  return data;
}

let messageTimer;

// Good news leaves after 6 seconds. An error stays until the next action
function showMessage(text, isError = false) {
  clearTimeout(messageTimer);
  if (text && !isError) messageTimer = setTimeout(() => showMessage(""), 6000);
  $("message").textContent = text;
  $("message").className = isError ? "error" : "";
  $("message").hidden = !text;
}

// Runs an action once, with its button disabled, and shows the error if it fails
async function run(button, action) {
  button.disabled = true;
  showMessage("");
  try {
    await action();
  } catch (error) {
    showMessage(error.message, true);
  } finally {
    button.disabled = false;
  }
}

function onSubmit(formId, action) {
  $(formId).addEventListener("submit", event => {
    event.preventDefault();
    const form = event.target;
    run(event.submitter || form.querySelector("button"), () =>
      action(Object.fromEntries(new FormData(form)), form));
  });
}

// textContent is used everywhere, so text typed by users cannot run as HTML
function element(tag, text = "", className = "") {
  const node = document.createElement(tag);
  node.textContent = text;
  node.className = className;
  return node;
}

function fillSelect(select, items) {
  select.replaceChildren(...items.map(item => new Option(item.text, item.value)));
}

function showEmpty(id, text) {
  $(id).replaceChildren(element("p", text, "empty"));
}

// columns: { "Column title": row => text }
function drawTable(id, rows, columns, emptyText) {
  if (rows.length === 0) return showEmpty(id, emptyText);

  const table = element("table");
  const head = table.createTHead().insertRow();
  Object.keys(columns).forEach(title => head.append(element("th", title)));

  const body = table.createTBody();
  rows.forEach(row => {
    const line = body.insertRow();
    Object.values(columns).forEach(getValue => line.insertCell().append(getValue(row)));
  });

  const scroll = element("div", "", "scroll");
  scroll.append(table);
  $(id).replaceChildren(scroll);
}

const money = value => value.toFixed(2) + " EGP";
const day = value => new Date(value).toLocaleDateString("en-GB");
const localDay = utc => day(utc.endsWith("Z") ? utc : utc + "Z"); // the API saves times in UTC
const newestFirst = rows => rows.sort((a, b) => b.createdAt.localeCompare(a.createdAt));
