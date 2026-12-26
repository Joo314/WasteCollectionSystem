// Driver page: my pickups and my schedule

async function loadDriver() {
  await Promise.all([loadPickups(), loadSchedule()]);
}

async function loadPickups() {
  const pickups = (await api("/driver/my-requests")).sort((a, b) => a.status.localeCompare(b.status));
  const left = pickups.filter(p => p.status === "Assigned").length;
  showNumbers({ "To collect": left, "Collected": pickups.length - left });

  drawPickups("driver-pickups", pickups, p =>
    pickupRow(p, `${p.location}, for ${p.citizenName}`, p.status === "Assigned" ? completeButton(p) : element("span", "Collected")),
    "No pickups are assigned to you yet.");
}

function completeButton(request) {
  const button = element("button", "Complete pickup");
  button.addEventListener("click", () => run(button, async () => {
    await api("/driver/complete-pickup/" + request.id, "POST");
    await loadPickups();
    showMessage("The pickup was completed.");
  }));
  return button;
}

async function loadSchedule() {
  const schedule = await api("/driver/schedule");
  drawTable("driver-schedule", schedule.sort((a, b) => a.date.localeCompare(b.date)), {
    "Date": s => day(s.date),
    "Area": s => s.area
  }, "Nothing is scheduled for you yet.");
}
