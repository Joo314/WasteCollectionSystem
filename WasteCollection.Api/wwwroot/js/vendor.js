// Company page: accept requests, schedule drivers, and follow the money

let drivers = [];

async function loadVendor() {
  drivers = (await api("/vendor/drivers")).map(driver => ({ value: driver.id, text: driver.name }));
  fillSelect($("schedule-driver"), drivers);

  const [pending, assigned, earned] = await Promise.all([loadPending(), loadAssigned(), loadMoney()]);
  showNumbers({ "New requests": pending, "In progress": assigned, "Earned": money(earned) });
}

async function loadPending() {
  const requests = newestFirst(await api("/vendor/requests/pending"));
  drawPickups("pending", requests, r =>
    pickupRow(r, `${r.citizenName}, ${localDay(r.createdAt)}`, assignControls(r)),
    "There are no new requests in your area.");
  return requests.length;
}

function assignControls(request) {
  if (drivers.length === 0) return element("p", "No drivers have registered yet.");

  const select = element("select");
  select.ariaLabel = "Driver for " + request.citizenName;
  fillSelect(select, drivers);

  const button = element("button", "Accept and assign");
  button.addEventListener("click", () => run(button, async () => {
    await api("/vendor/accept-request/" + request.id, "POST");
    await api("/vendor/assign-driver/" + request.id, "POST", { driverId: select.value });
    await loadVendor();
    showMessage("The request was accepted and the driver was assigned.");
  }));

  const box = element("div", "", "action");
  box.append(select, button);
  return box;
}

async function loadAssigned() {
  const requests = await api("/vendor/assigned-requests");
  drawPickups("assigned", requests, r => pickupRow(r, r.citizenName), "No pickups are in progress.");
  return requests.length;
}

async function loadMoney() {
  const [transactions, months] = await Promise.all([api("/vendor/transactions"), api("/vendor/payout-summary")]);
  drawTable("transactions", newestFirst(transactions), {
    "Date": t => localDay(t.createdAt),
    "Total": t => money(t.totalAmount),
    "Platform 15%": t => money(t.commission),
    "My share": t => money(t.vendorAmount)
  }, "Completed pickups will appear here.");
  drawTable("earnings", months, {
    "Month": m => m.month + "/" + m.year,
    "Earnings": m => money(m.totalPayout)
  }, "Your monthly earnings will appear here.");
  return transactions.reduce((sum, t) => sum + t.vendorAmount, 0);
}

// A driver cannot be scheduled for a day that has passed
$("schedule-form").elements.date.min = new Date().toLocaleDateString("en-CA");

onSubmit("schedule-form", async data => {
  await api("/driverschedule", "POST", data);
  showMessage("The driver was added to the schedule.");
});
