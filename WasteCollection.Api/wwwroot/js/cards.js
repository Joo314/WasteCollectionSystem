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
  const icon = element("span", "", "icon " + pickup.wasteTypeName);
  icon.append(materialImage(pickup.wasteTypeName));

  const weight = pickup.weight ? `, ${pickup.weight} kg` : "";
  const text = element("div", "", "text");
  text.append(element("h2", pickup.wasteTypeName + weight), element("p", details));

  const row = element("article", "", "pickup " + (pickup.status || "Pending"));
  row.append(icon, text, element("strong", money(pickup.price)));
  if (action) row.append(action);
  return row;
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
