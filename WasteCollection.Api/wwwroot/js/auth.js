// Log in, create an account, and log out

function saveUser(result) {
  sessionStorage.setItem("user", JSON.stringify({ name: result.name, role: result.role, token: result.token }));
  showPage();
}

function showForm(name) {
  $("login-form").hidden = name !== "login";
  $("register-form").hidden = name !== "register";
  showMessage("");
}

$("show-register").addEventListener("click", () => showForm("register"));
$("show-login").addEventListener("click", () => showForm("login"));

// Only a company has an operating area
$("register-form").addEventListener("change", event => {
  if (event.target.name === "role") $("area-field").hidden = event.target.value !== "VendorAdmin";
});

onSubmit("login-form", async (data, form) => {
  saveUser(await api("/auth/login", "POST", data));
  form.reset();
});

onSubmit("register-form", async (data, form) => {
  if (data.role !== "VendorAdmin") delete data.operatingArea;
  saveUser(await api("/auth/register", "POST", data));
  form.reset();
  $("area-field").hidden = true;
  showForm("login");
});

$("logout").addEventListener("click", () => {
  sessionStorage.removeItem("user");
  showMessage("");
  showPage();
});
