const $ = (id) => document.getElementById(id);
const formulario = $("formulario");
const lempiras = new Intl.NumberFormat("es-HN", { minimumFractionDigits: 2, maximumFractionDigits: 2 });
const sinTildes = (texto) => texto.normalize("NFD").replace(/\p{Diacritic}/gu, "").toLowerCase();

let pizzas = [];
let actual = null; // pizza que se está editando o borrando

$("modo").textContent = ES_DEMO
  ? "Demo: tus cambios se guardan solo en este navegador."
  : "Conectada a la API, con los datos en SQLite.";

function crear(etiqueta, clase, texto) {
  const elemento = document.createElement(etiqueta);
  if (clase) elemento.className = clase;
  if (texto) elemento.textContent = texto;
  return elemento;
}

function boton(texto, pizza, accion) {
  const b = crear("button", "", texto);
  b.type = "button";
  b.setAttribute("aria-label", `${texto} ${pizza.name}`);
  b.addEventListener("click", () => accion(pizza));
  return b;
}

function pintar() {
  const busqueda = sinTildes($("buscar").value.trim());
  const visibles = pizzas.filter((p) =>
    (!$("solo-sin-gluten").checked || p.isGlutenFree) &&
    sinTildes(`${p.name} ${p.ingredients}`).includes(busqueda));

  $("aviso").textContent = !pizzas.length
    ? "La carta está vacía. Agregá la primera pizza."
    : !visibles.length ? "Ninguna pizza coincide con tu búsqueda." : "";

  $("lista").replaceChildren(...visibles.map((pizza) => {
    const li = crear("li");
    const renglon = crear("div", "renglon");
    renglon.append(crear("h2", "nombre", pizza.name), crear("span", "puntos"), crear("span", "precio", `L ${lempiras.format(pizza.price)}`));
    const pie = crear("div", "pie");
    if (pizza.isGlutenFree) pie.append(crear("span", "sin-gluten", "Sin gluten"));
    const botones = crear("div", "botones");
    botones.append(boton("Editar", pizza, abrirEditor), boton("Borrar", pizza, abrirBorrar));
    pie.append(botones);
    li.append(renglon, crear("p", "ingredientes", pizza.ingredients), pie);
    return li;
  }));
}

async function cargar() {
  try {
    pizzas = await datos.listar();
    pintar();
  } catch {
    $("lista").replaceChildren();
    $("aviso").textContent = "No se pudo cargar la carta. Revisá que la API esté corriendo y recargá la página.";
  }
}

function mostrarErrores(errores) {
  for (const campo of ["name", "ingredients", "price"]) {
    $(`error-${campo}`).textContent = errores[campo] ?? "";
    formulario.elements[campo].setAttribute("aria-invalid", String(Boolean(errores[campo])));
  }
  $("error-general").textContent = errores.general ?? "";
  formulario.querySelector("[aria-invalid=true]")?.focus();
}

function validar(pizza) {
  const errores = {};
  if (!pizza.name) errores.name = "Escribí el nombre de la pizza.";
  if (!pizza.ingredients) errores.ingredients = "Escribí los ingredientes.";
  if (!(pizza.price >= 1 && pizza.price <= 9999.99)) errores.price = "El precio debe estar entre 1 y 9999.99.";
  return errores;
}

function abrirEditor(pizza) {
  actual = pizza;
  formulario.reset();
  mostrarErrores({});
  $("editor-titulo").textContent = pizza ? `Editar ${pizza.name}` : "Agregar pizza";
  if (pizza) {
    for (const campo of ["name", "ingredients", "price"]) formulario.elements[campo].value = pizza[campo];
    formulario.elements.isGlutenFree.checked = pizza.isGlutenFree;
  }
  $("editor").showModal();
}

function abrirBorrar(pizza) {
  actual = pizza;
  $("borrar-titulo").textContent = `¿Borrar ${pizza.name}?`;
  $("error-borrar").textContent = "";
  $("borrar").showModal();
}

formulario.addEventListener("submit", async (evento) => {
  evento.preventDefault();
  const campos = formulario.elements;
  const pizza = {
    id: actual?.id ?? 0,
    name: campos.name.value.trim(),
    ingredients: campos.ingredients.value.trim(),
    price: Math.round(campos.price.valueAsNumber * 100) / 100,
    isGlutenFree: campos.isGlutenFree.checked,
  };
  const errores = validar(pizza);
  mostrarErrores(errores);
  if (Object.keys(errores).length) return;

  const guardar = formulario.querySelector("[type=submit]");
  guardar.disabled = true;
  try {
    await (actual ? datos.editar(pizza) : datos.crear(pizza));
    $("editor").close();
    await cargar();
  } catch (error) {
    const recibidos = Object.entries(error.campos ?? {}).map(([campo, textos]) => [campo.toLowerCase(), textos[0]]);
    mostrarErrores(recibidos.length ? Object.fromEntries(recibidos) : { general: "No se pudo guardar. Revisá que la API esté corriendo e intentá de nuevo." });
  } finally {
    guardar.disabled = false;
  }
});

$("confirmar-borrar").addEventListener("click", async () => {
  try {
    await datos.borrar(actual.id);
    $("borrar").close();
    await cargar();
  } catch {
    $("error-borrar").textContent = "No se pudo borrar. Revisá que la API esté corriendo e intentá de nuevo.";
  }
});

document.querySelectorAll("[data-cerrar]").forEach((b) => b.addEventListener("click", () => b.closest("dialog").close()));
$("nueva").addEventListener("click", () => abrirEditor(null));
$("buscar").addEventListener("input", pintar);
$("solo-sin-gluten").addEventListener("change", pintar);
cargar();
