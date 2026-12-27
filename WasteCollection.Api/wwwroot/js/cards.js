// The pickup row that all three pages use, and the numbers at the top

const MATERIALS = ["Plastic", "Paper", "Glass", "Metal"];

function materialImage(name) {
  const image = element("img");
  image.src = "img/" + (MATERIALS.includes(name) ? name.toLowerCase() : "other") + ".svg";
  image.alt = "";
  return image;
}

// action: an optional button or form at the end of the row
function pickupRow(pickup, details, action) {
  const icon = element("span", "", "icon");
  icon.append(materialImage(pickup.wasteTypeName));

  const weight = pickup.weight ? `, ${pickup.weight} kg` : "";
  const text = element("div", "", "text");
  text.append(element("h3", pickup.wasteTypeName + weight), element("p", details));

  const row = element("article", "", `pickup ${pickup.wasteTypeName} ${pickup.status || "Pending"}`);
  row.append(icon, text, element("strong", money(pickup.price)));
  if (action) row.append(action);
  return row;
}

// Shows how far a request has gone. The row has the material's color, so the steps use it too
const STEPS = { Pending: "Requested", Assigned: "On the way", Completed: "Collected" };

function progress(status) {
  const reached = Object.keys(STEPS).indexOf(status);
  const list = element("ol", "", "steps");
  list.append(...Object.values(STEPS).map((name, index) => element("li", name, index <= reached ? "done" : "")));
  return list;
}

function drawPickups(id, rows, makeRow, emptyText) {
  if (rows.length === 0) return showEmpty(id, emptyText);
  $(id).replaceChildren(...rows.map(makeRow));
}

// numbers: { "Label": value }
function showNumbers(numbers) {
  $("numbers").hidden = false;
  $("numbers").replaceChildren(...Object.entries(numbers).map(([label, value]) => {
    const box = element("div");
    box.append(element("dt", label), element("dd", value));
    return box;
  }));
}
