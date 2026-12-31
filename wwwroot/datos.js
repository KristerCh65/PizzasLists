// Dónde se guardan las pizzas:
// - con la API en C# corriendo: en SQLite, por medio de /pizza
// - en la demo de GitHub Pages, que no corre C#: en este navegador
const ES_DEMO = location.hostname.endsWith("github.io");

const api = {
  async pedir(ruta, metodo = "GET", datos) {
    const respuesta = await fetch(`pizza${ruta}`, {
      method: metodo,
      headers: datos ? { "Content-Type": "application/json" } : {},
      body: datos && JSON.stringify(datos),
    });
    if (respuesta.status === 400) {
      const problema = await respuesta.json().catch(() => ({}));
      throw { campos: problema.errors ?? {} };
    }
    if (!respuesta.ok) throw new Error(`La API respondió ${respuesta.status}`);
    return respuesta.status === 204 ? null : respuesta.json();
  },
  listar: () => api.pedir(""),
  crear: (pizza) => api.pedir("", "POST", pizza),
  editar: (pizza) => api.pedir(`/${pizza.id}`, "PUT", pizza),
  borrar: (id) => api.pedir(`/${id}`, "DELETE"),
};

const demo = {
  clave: "pizzas-demo",
  memoria: [
    { id: 1, name: "Classic Italian", ingredients: "Salsa de tomate, mozzarella, pepperoni, albahaca", price: 189, isGlutenFree: false },
    { id: 2, name: "Veggie", ingredients: "Salsa de tomate, mozzarella, chile verde, cebolla, hongos", price: 175, isGlutenFree: true },
  ],
  leer() {
    try {
      const guardadas = JSON.parse(localStorage.getItem(demo.clave));
      if (Array.isArray(guardadas)) demo.memoria = guardadas;
    } catch { /* sin almacenamiento: se usa la memoria */ }
    return demo.memoria;
  },
  guardar(pizzas) {
    demo.memoria = pizzas;
    try { localStorage.setItem(demo.clave, JSON.stringify(pizzas)); } catch { /* igual que arriba */ }
  },
  async listar() { return demo.leer(); },
  async crear(pizza) {
    const pizzas = demo.leer();
    const id = Math.max(0, ...pizzas.map((p) => p.id)) + 1;
    demo.guardar([...pizzas, { ...pizza, id }]);
  },
  async editar(pizza) { demo.guardar(demo.leer().map((p) => (p.id === pizza.id ? pizza : p))); },
  async borrar(id) { demo.guardar(demo.leer().filter((p) => p.id !== id)); },
};

const datos = ES_DEMO ? demo : api;
