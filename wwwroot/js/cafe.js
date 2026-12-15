const api = '/api';
const claves = {
  carrito: 'cafeqr_carrito',
  filtro: 'cafeqr_categoria'
};

const leer = (clave, valorInicial) => JSON.parse(localStorage.getItem(clave) || JSON.stringify(valorInicial));
const guardar = (clave, valor) => localStorage.setItem(clave, JSON.stringify(valor));
const dinero = (valor) => new Intl.NumberFormat('es-CO', { style: 'currency', currency: 'COP', maximumFractionDigits: 0 }).format(valor);
const carritoActual = () => leer(claveCarrito(), []);

function mostrarAviso(texto, tipo = 'info') {
  const aviso = document.querySelector('#aviso');
  if (!aviso) return;

  aviso.textContent = texto;
  aviso.className = `aviso ${tipo}`;
  aviso.hidden = false;
  window.setTimeout(() => { aviso.hidden = true; }, 3500);
}

async function solicitud(ruta, opciones = {}) {
  const respuesta = await fetch(`${api}${ruta}`, {
    headers: { 'Content-Type': 'application/json', ...opciones.headers },
    cache: 'no-store',
    ...opciones
  });

  if (!respuesta.ok) {
    const error = await respuesta.json().catch(() => ({}));
    throw new Error(error.mensaje || 'No fue posible completar la solicitud.');
  }

  return respuesta.status === 204 ? null : respuesta.json();
}

function agregarProducto(producto) {
  const carrito = carritoActual();
  const existente = carrito.find(item => item.id === producto.id);
  if (existente) existente.cantidad += 1;
  else carrito.push({ ...producto, cantidad: 1 });
  guardar(claveCarrito(), carrito);
  mostrarAviso(`${producto.nombre} fue agregado al carrito.`, 'exito');
}

function fotoProducto(producto) {
  const marco = document.createElement('div');
  marco.className = 'foto-producto';
  marco.setAttribute('aria-hidden', 'true');
  marco.textContent = '☕';
  if (!producto.imagenRuta?.startsWith('/images/products/')) return marco;

  const imagen = document.createElement('img');
  imagen.alt = '';
  imagen.width = 640;
  imagen.height = 640;
  imagen.loading = 'lazy';
  imagen.decoding = 'async';
  imagen.addEventListener('error', () => { marco.textContent = '☕'; }, { once: true });
  imagen.src = producto.imagenRuta;
  marco.replaceChildren(imagen);
  return marco;
}

function crearProducto(producto) {
  const articulo = document.createElement('article');
  articulo.className = 'producto';
  articulo.innerHTML = '<div class="producto-info"><h3></h3><p></p><strong></strong></div><div class="acciones-producto"><button class="agregar" type="button" aria-label="Agregar producto">+</button></div>';
  articulo.prepend(fotoProducto(producto));
  articulo.querySelector('h3').textContent = producto.nombre;
  articulo.querySelector('p').textContent = producto.categoria;
  articulo.querySelector('strong').textContent = dinero(producto.precio);
  articulo.querySelector('button').addEventListener('click', () => agregarProducto(producto));
  if (cliente && favoritos !== null) {
    const boton = document.createElement('button');
    boton.type = 'button';
    boton.className = 'boton-secundario';
    const actualizar = () => {
      const marcado = favoritos.has(producto.id);
      boton.textContent = marcado ? '♥' : '♡';
      boton.setAttribute('aria-pressed', marcado);
      boton.setAttribute('aria-label', 'Favorito: ' + producto.nombre);
    };
    actualizar();
    boton.addEventListener('click', async () => {
      boton.disabled = true;
      try {
        const quitar = favoritos.has(producto.id);
        await solicitud('/favoritos/' + producto.id, { method: quitar ? 'DELETE' : 'PUT' });
        if (quitar) favoritos.delete(producto.id);
        else favoritos.add(producto.id);
        actualizar();
        if (filtroActual === 'favoritos') listaActual();
      } catch (error) {
        mostrarAviso(error.message, 'error');
      } finally {
        boton.disabled = false;
      }
    });
    articulo.querySelector('.acciones-producto').append(boton);
  }
  return articulo;
}

let filtroActual = '';
let listaActual = () => {};

async function cargarCatalogo() {
  const lista = document.querySelector('#lista-productos');
  if (!lista) return;
  try {
    const [categorias, productos, ids] = await Promise.all([
      solicitud('/catalogo/categorias'),
      solicitud('/catalogo/productos'),
      cliente ? solicitud('/favoritos').catch(() => null) : []
    ]);
    favoritos = ids === null ? null : new Set(ids);
    if (cliente && favoritos === null) mostrarAviso('No se pudieron cargar los favoritos.', 'error');
    const filtros = document.querySelector('#filtros');
    const buscador = document.querySelector('#buscar-producto');
    const opciones = [{ id: '', nombre: 'Ver todos' }, ...categorias];
    if (cliente && favoritos) opciones.push({ id: 'favoritos', nombre: 'Favoritos' });
    filtroActual = leer(claves.filtro, '');
    if (!opciones.some(item => String(item.id) === filtroActual)) filtroActual = '';

    const normalizar = texto => texto.toLowerCase().normalize('NFD').replace(/\p{Diacritic}/gu, '');
    listaActual = () => {
      const termino = normalizar(buscador?.value.trim() ?? '');
      const resultados = productos.filter(producto => {
        const coincide = !filtroActual || (filtroActual === 'favoritos'
          ? favoritos.has(producto.id)
          : String(producto.categoriaId) === filtroActual);
        return coincide && normalizar(producto.nombre + ' ' + producto.categoria).includes(termino);
      });
      if (!resultados.length) return estado(lista, 'No hay productos que coincidan con tu selección.');
      lista.replaceChildren(...resultados.map(crearProducto));
    };
    for (const opcion of opciones) {
      const boton = document.createElement('button');
      boton.type = 'button';
      boton.value = opcion.id;
      boton.textContent = opcion.nombre;
      boton.addEventListener('click', () => {
        filtroActual = boton.value;
        guardar(claves.filtro, filtroActual);
        actualizarFiltros();
        listaActual();
      });
      filtros.append(boton);
    }
    function actualizarFiltros() {
      for (const boton of filtros.querySelectorAll('button')) {
        const activo = boton.value === filtroActual;
        boton.classList.toggle('activo', activo);
        boton.setAttribute('aria-pressed', activo);
      }
    }
    buscador?.addEventListener('input', listaActual);
    actualizarFiltros();
    listaActual();
  } catch {
    estado(lista, 'No se pudo cargar el catálogo. Vuelve a cargar la página.');
  }
}

function pintarCarrito() {
  const lista = document.querySelector('#lista-carrito');
  if (!lista) return;
  const carrito = carritoActual();
  lista.innerHTML = '';

  if (!carrito.length) {
    lista.innerHTML = '<p class="estado-vacio">Tu carrito está vacío. Explora el menú y agrega lo que más te antoje.</p>';
  }

  carrito.forEach((producto, indice) => {
    const articulo = document.createElement('article');
    articulo.className = 'producto carrito-item';
    articulo.innerHTML = '<div class="producto-info"><h3></h3><strong></strong><div class="cantidad"><button type="button" aria-label="Restar">−</button><span></span><button type="button" aria-label="Sumar">+</button></div></div><button class="eliminar" type="button" aria-label="Eliminar producto">×</button>';
    articulo.prepend(fotoProducto(producto));
    articulo.querySelector('h3').textContent = producto.nombre;
    articulo.querySelector('strong').textContent = dinero(producto.precio * producto.cantidad);
    articulo.querySelector('.cantidad span').textContent = producto.cantidad;
    const [restar, sumar] = articulo.querySelectorAll('.cantidad button');
    restar.addEventListener('click', () => cambiarCantidad(indice, -1));
    sumar.addEventListener('click', () => cambiarCantidad(indice, 1));
    articulo.querySelector('.eliminar').addEventListener('click', () => cambiarCantidad(indice, -producto.cantidad));
    lista.appendChild(articulo);
  });

  const subtotal = carrito.reduce((total, producto) => total + producto.precio * producto.cantidad, 0);
  document.querySelector('#unidades').textContent = carrito.reduce((total, producto) => total + producto.cantidad, 0);
  document.querySelector('#subtotal').textContent = dinero(subtotal);
  document.querySelector('#total').textContent = dinero(subtotal);
  actualizarMesa();
}

function cambiarCantidad(indice, cambio) {
  if (enviandoPedido) return;
  const carrito = carritoActual();
  carrito[indice].cantidad += cambio;
  if (carrito[indice].cantidad < 1) carrito.splice(indice, 1);
  guardar(claveCarrito(), carrito);
  pintarCarrito();
}

async function confirmarPedido() {
  const carrito = carritoActual();
  if (!cliente) return mostrarAviso('Regístrate o inicia sesión antes de confirmar tu pedido.', 'error');
  if (!carrito.length) return mostrarAviso('Agrega al menos un producto antes de continuar.', 'error');

  if (enviandoPedido) return;
  if (!mesa) return mostrarAviso('Selecciona una mesa disponible.', 'error');
  const boton = document.querySelector('#confirmar-pedido');
  enviandoPedido = true;
  boton.disabled = true;
  try {
    const pedido = await solicitud('/pedidos', { method: 'POST', body: JSON.stringify({ idMesa: mesa.id, productos: carrito.map(producto => ({ idProducto: producto.id, cantidad: producto.cantidad })) }) });
    guardar(claveCarrito(), []);
    location.href = '/Pages/Confirmacion?id=' + pedido.id;
  } catch (error) {
    mostrarAviso(error.message, 'error');
    enviandoPedido = false;
    actualizarMesa();
  }
}

async function pintarConfirmacion() {
  const resumen = document.querySelector('.tarjeta-resumen');
  if (!resumen) return;
  const descripcion = document.querySelector('.confirmacion .descripcion-vista');
  const id = new URLSearchParams(location.search).get('id');
  if (!cliente || !id || !/^\d+$/.test(id)) {
    descripcion.textContent = 'Entra a tu perfil para ver tus pedidos.';
    return;
  }
  let pedido;
  try {
    pedido = await solicitud('/pedidos/' + id);
  } catch {
    descripcion.textContent = 'No se pudo consultar el pedido solicitado.';
    return;
  }
  descripcion.textContent = 'Estado: ' + pedido.estado;
  document.querySelector('#mesa-pedido').textContent = pedido.mesa === null ? 'Sin mesa asignada' : 'Mesa ' + pedido.mesa;
  resumen.hidden = false;
  document.querySelector('#numero-pedido').textContent = `#${String(pedido.id).padStart(4, '0')}`;
  document.querySelector('#total-pedido').textContent = dinero(pedido.total);
  const detalle = document.querySelector('#detalle-pedido');
  detalle.innerHTML = '';
  pedido.productos.forEach(producto => {
    const linea = document.createElement('div');
    linea.className = 'detalle-pedido';
    linea.textContent = `${producto.cantidad} × ${producto.producto}`;
    const valor = document.createElement('strong');
    valor.textContent = dinero(producto.total);
    linea.appendChild(valor);
    detalle.appendChild(linea);
  });
}

function pintarPerfil() {
  if (!cliente) return;
  document.querySelectorAll('[data-cliente-nombre]').forEach(elemento => { elemento.textContent = cliente.nombre; });
  document.querySelectorAll('[data-cliente-correo]').forEach(elemento => { elemento.textContent = cliente.correo; });
}


let cliente = null;
let favoritos = new Set();
let mesa = null;
let enviandoPedido = false;
const claveCarrito = () => cliente ? claves.carrito + ':' + cliente.id : claves.carrito;
const claveMesa = () => 'cafeqr_mesa:' + (cliente?.id ?? 'invitado');

function estado(elemento, texto) {
  const mensaje = document.createElement('p');
  mensaje.className = 'estado-vacio';
  mensaje.setAttribute('role', 'status');
  mensaje.textContent = texto;
  elemento.replaceChildren(mensaje);
}

function trasladarCarritoInvitado() {
  const carrito = carritoActual();
  for (const producto of leer(claves.carrito, [])) {
    const existente = carrito.find(item => item.id === producto.id);
    if (existente) existente.cantidad += producto.cantidad;
    else carrito.push(producto);
  }
  guardar(claveCarrito(), carrito);
  localStorage.removeItem(claves.carrito);
  const mesaInvitado = leer('cafeqr_mesa:invitado', null);
  if (mesaInvitado && !leer(claveMesa(), null)) guardar(claveMesa(), mesaInvitado);
  localStorage.removeItem('cafeqr_mesa:invitado');
}

async function cargarMesa() {
  const selector = document.querySelector('#mesa');
  const mesaGuardada = leer(claveMesa(), null);
  if (!selector && !mesaGuardada) return;
  const mesas = await solicitud('/catalogo/mesas');
  const disponible = item => item.estado === 'Disponible';
  mesa = mesas.find(item => item.id === mesaGuardada && disponible(item)) ?? null;
  actualizarMesa();
  if (!selector) return;

  const disponibles = mesas.some(disponible);
  const indicacion = !mesas.length ? 'No hay mesas registradas' : disponibles ? 'Elige una mesa' : 'No hay mesas disponibles';
  selector.replaceChildren(new Option(indicacion, ''));
  for (const item of mesas) {
    const libre = disponible(item);
    const opcion = new Option('Mesa ' + item.numero + (libre ? '' : ' · ' + item.estado), item.id);
    opcion.disabled = !libre;
    selector.add(opcion);
  }
  selector.value = mesa?.id ?? '';
  selector.disabled = !disponibles;
  selector.addEventListener('change', () => {
    mesa = mesas.find(item => item.id === Number(selector.value) && disponible(item)) ?? null;
    guardar(claveMesa(), mesa?.id ?? null);
    actualizarMesa();
  });
}

function actualizarMesa() {
  document.querySelectorAll('.chip-mesa').forEach(chip => {
    chip.textContent = mesa ? 'Mesa ' + mesa.numero : 'Elegir mesa';
  });
  const confirmar = document.querySelector('#confirmar-pedido');
  if (confirmar) confirmar.disabled = enviandoPedido || !mesa || !carritoActual().length;
}

async function cargarCarrito() {
  const lista = document.querySelector('#lista-carrito');
  if (!lista) return;
  try {
    const productos = await solicitud('/catalogo/productos');
    const catalogo = new Map(productos.map(producto => [producto.id, producto]));
    const carrito = carritoActual();
    const vigentes = carrito.filter(item => catalogo.has(item.id))
      .map(item => ({ ...catalogo.get(item.id), cantidad: item.cantidad }));
    guardar(claveCarrito(), vigentes);
    pintarCarrito();
    if (vigentes.length !== carrito.length) mostrarAviso('Quitamos del carrito los productos que ya no están disponibles.');
  } catch {
    estado(lista, 'No se pudo actualizar el carrito. Vuelve a cargar la página.');
    return;
  }
  try {
    await cargarMesa();
  } catch {
    document.querySelector('#mesa').options[0].text = 'No se pudieron cargar las mesas';
    mostrarAviso('No se pudieron consultar las mesas en SQL Server.', 'error');
  }
}

function mostrarPedido(pedido) {
  const tarjeta = document.createElement('details');
  tarjeta.className = 'comprobante';
  const titulo = document.createElement('summary');
  const fecha = new Date(pedido.fecha).toLocaleString('es-CO');
  const ubicacion = pedido.mesa === null ? 'Sin mesa asignada' : 'Mesa ' + pedido.mesa;
  const encabezado = document.createElement('strong');
  encabezado.textContent = '#' + pedido.id + ' · ' + dinero(pedido.total) + ' ';
  const estadoPedido = document.createElement('span');
  estadoPedido.className = 'estado-pedido';
  estadoPedido.dataset.estado = pedido.estado;
  estadoPedido.textContent = pedido.estado;
  const datos = document.createElement('span');
  datos.className = 'pedido-meta';
  datos.textContent = ubicacion + ' · ' + fecha;
  titulo.append(encabezado, estadoPedido, datos);
  tarjeta.append(titulo);
  for (const producto of pedido.productos) {
    const linea = document.createElement('p');
    linea.className = 'detalle-pedido';
    linea.textContent = producto.cantidad + ' × ' + producto.producto + ' · ' + dinero(producto.total);
    tarjeta.append(linea);
  }
  return tarjeta;
}

async function cargarHistorial() {
  const lista = document.querySelector('#historial-pedidos');
  if (!lista) return;
  if (!cliente) return estado(lista, 'Inicia sesión para consultar tus pedidos.');
  try {
    const pedidos = await solicitud('/pedidos');
    if (!pedidos.length) return estado(lista, 'Todavía no tienes pedidos. ¡Anímate a descubrir nuestro menú!');
    const hoy = new Date().toLocaleDateString('en-CA', { timeZone: 'America/Bogota' });
    const deHoy = pedidos.filter(p => p.fecha.slice(0, 10) === hoy).length;
    const resumen = document.createElement('p');
    resumen.textContent = 'Hoy: ' + deHoy + ' · Anteriores: ' + (pedidos.length - deHoy);
    lista.replaceChildren(resumen, ...pedidos.map(mostrarPedido));
  } catch (error) {
    estado(lista, error.message);
  }
}

document.addEventListener('DOMContentLoaded', async () => {
  document.querySelector('#confirmar-pedido')?.addEventListener('click', confirmarPedido);
  try {
    const sesion = await fetch('/api/clientes/actual', { cache: 'no-store' });
    if (sesion.ok) cliente = await sesion.json();
    else if (sesion.status !== 401) throw new Error('No se pudo verificar la sesión.');
  } catch (error) {
    for (const selector of ['#lista-productos', '#lista-carrito', '#historial-pedidos']) {
      const lista = document.querySelector(selector);
      if (lista) estado(lista, error.message);
    }
    mostrarAviso(error.message, 'error');
    return;
  }
  const url = new URL(location.href);
  if (url.searchParams.get('sesion') === 'iniciada') {
    if (cliente) trasladarCarritoInvitado();
    else mostrarAviso('No se pudo mantener la sesión. Comprueba que tu navegador acepte cookies e inicia sesión de nuevo.', 'error');
    url.searchParams.delete('sesion');
    history.replaceState(null, '', url);
  }
  if (cliente) {
    const saludo = document.querySelector('#saludo');
    if (saludo) saludo.textContent = 'Hola, ' + cliente.nombre;
  }
  pintarPerfil();
  cargarCatalogo();
  cargarHistorial();
  if (document.querySelector('#lista-carrito')) cargarCarrito();
  else cargarMesa().catch(() => {});
  pintarConfirmacion();
});


