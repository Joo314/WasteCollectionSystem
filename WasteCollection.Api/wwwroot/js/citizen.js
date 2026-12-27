// Citizen page: choose a material, request a pickup, and follow my requests

const requestForm = $("request-form");

async function loadCitizen() {
  const types = await api("/requests/waste-types");
  $("waste-types").replaceChildren(...types.map(materialChoice));
  showPrice();
  await loadMyRequests();
}

// One big colored choice. It is a radio button with a drawing
function materialChoice(type, index) {
  const input = element("input");
  input.type = "radio";
  input.name = "wasteTypeId";
  input.value = type.id;
  input.checked = index === 0;
  input.dataset.price = type.basePricePerKg;

  const label = element("label", "", "material " + type.name);
  label.append(input, element("strong", type.name), element("span", money(type.basePricePerKg) + " per kg"),
    materialImage(type.name), element("span", "", "check"));
  return label;
}

// Price = price per kg x weight, updated while the citizen chooses
function showPrice() {
  const type = requestForm.querySelector("[name=wasteTypeId]:checked");
  const weight = Number(requestForm.elements.weight.value);
  $("request-button").textContent = type && weight > 0
    ? "Collect it for " + money(type.dataset.price * weight)
    : "Collect it";
}

function changeWeight(step) {
  const input = requestForm.elements.weight;
  input.value = Math.max(0.5, Number(input.value) + step);
  showPrice();
}

requestForm.addEventListener("input", showPrice);
$("less").addEventListener("click", () => changeWeight(-0.5));
$("more").addEventListener("click", () => changeWeight(0.5));

function statusText(request) {
  if (request.status === "Pending") return `Waiting for a company in ${request.location}`;
  const people = `${request.driverName} from ${request.vendorName}`;
  return request.status === "Assigned" ? `${people} is on the way` : `Collected by ${people}`;
}

async function loadMyRequests() {
  const requests = newestFirst(await api("/requests/my"));
  drawPickups("my-requests", requests, r => pickupRow(r, `${statusText(r)}, ${localDay(r.createdAt)}`, progress(r.status)),
    "You have no requests yet. Choose a material above to send your first one.");
}

onSubmit("request-form", async data => {
  await api("/requests", "POST", { ...data, weight: Number(data.weight) });
  await loadMyRequests();
  showMessage("Your request was sent.");
});
