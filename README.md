# Madenet

Cotizador de ventanas de aluminio y vidrio, con inventario y facturación.

> **Versión de muestra.** Madenet se desarrolló durante una práctica profesional para un taller
> de ventanas. El proyecto original es cerrado; este repositorio es una versión pública,
> sin datos de la empresa, con logotipo, precios, clientes y usuarios inventados.

## El problema

En el taller, cada cotización se armaba a mano: se medía la ventana, se buscaba en listas de
precios cada perfil de aluminio, cada accesorio y el vidrio, y se sumaba con calculadora.
El inventario se llevaba por aparte, así que no había forma rápida de saber qué quedaba en bodega.

## La solución

Madenet tiene dos partes que comparten una misma base de datos PostgreSQL:

| Parte | Carpeta | Para qué sirve |
| --- | --- | --- |
| Programa de escritorio | [`escritorio/`](escritorio) | Cotizar, facturar, llevar inventario y administrar usuarios. VB.NET con WinForms (.NET Framework 4.8). |
| Web | [`web/`](web) | Panel para administrar los datos desde el navegador y páginas imprimibles de cotizaciones, facturas y reportes. Python con Django. |
| Base de datos | [`base-de-datos/`](base-de-datos) | Esquema y datos de prueba, para PostgreSQL y para SQLite. |

```mermaid
flowchart LR
    E[Programa de escritorio<br/>VB.NET] -- consultas --> B[(PostgreSQL)]
    W[Web<br/>Django] -- lee y edita --> B
    E -- abre en el navegador --> W
    W --> P[Cotización, factura o<br/>reporte listo para imprimir]
```

### Cómo se cotiza una ventana

1. Se elige el cliente, el tipo de ventana (por ejemplo, *ventana en 2 paños* o *puerta P-80*),
   la línea de perfiles y el color.
2. Se escriben el ancho y el alto.
3. Madenet carga los perfiles de esa línea y color y calcula cuántas piezas y metros lleva de cada uno
   según el tipo de ventana.
4. Calcula los accesorios a partir de las mismas medidas: por ejemplo, la felpa es cuatro veces el alto y
   el empaque, cuatro veces el alto más dos veces el ancho.
5. Se elige el vidrio y se cobra por metro cuadrado (ancho × alto).
6. Suma aluminio, accesorios y vidrio, aplica margen de utilidad, descuento e IVA, y guarda la cotización.
   Desde ahí se abre la versión imprimible en el navegador.

### Módulos del programa

- **Cotizador**: el cálculo anterior, con clientes y vidrios.
- **Facturador**: facturas con productos del inventario; al facturar se descuentan las existencias.
- **Inventarios**: perfiles de aluminio, accesorios y vidrios, con reportes por selección o por fechas.
- **Configuración**: tipos de ventana, líneas, colores, márgenes de utilidad y usuarios.
- **Usuarios con roles**: inventarios; facturador y cotizador; todo menos configuración; administrador.

## Probarlo

Hace falta Windows con **Visual Studio 2022 o 2026** (carga de trabajo *.NET desktop development*),
**Docker Desktop** (o PostgreSQL 12+ instalado) y **Python 3.10+** para la parte web.

### 1. Base de datos (Docker)

```bash
docker run -d --name madenet-db -p 5432:5432 ^
  -e POSTGRES_USER=madenet -e POSTGRES_PASSWORD=cambiar-esta-clave ^
  -v "%cd%\base-de-datos\docker:/docker-entrypoint-initdb.d" postgres:15-alpine
```

Al arrancar por primera vez, el contenedor crea las tablas y carga los datos de prueba de `base-de-datos/docker/`.
La clave es la misma que trae `escritorio/App.config`, así que el programa se conecta sin tocar nada.
(Si Docker no puede ver el disco donde está el repositorio, copie esa carpeta a `C:` y use esa ruta).

Sin Docker: cree el usuario y la base `madenet` en su PostgreSQL y corra `base-de-datos/esquema.sql`
y luego `base-de-datos/datos-demo.sql`.

### 2. Programa de escritorio

1. Abra `escritorio/Madenet_v00.sln` en Visual Studio. Los paquetes NuGet se descargan solos al compilar.
2. Ejecute con **Start** (<kbd>F5</kbd>) y entre con:

| Usuario | Contraseña | Rol |
| --- | --- | --- |
| `demo` | `demo1234` | Administrador |
| `ventas` | `ventas12` | Facturador y cotizador |

Para usar otra base, cambie la cadena `madenet` de `App.config` o defina la variable de entorno `MADENET_DB`.

### 3. Web

En Windows, doble clic en **`web/iniciar-web.bat`**: crea el entorno de Python, instala lo necesario, se conecta a la
misma base del programa y abre <http://127.0.0.1:8000/> (usuario `demo` / `demo1234`). Las cotizaciones, facturas y
reportes que guarda el programa se abren desde él en `/cotizacion/ver/<n>/`, `/factura/ver/<n>/` y `/reporte/<tipo>/…`.

A mano, o para probar solo la web con **SQLite** sin instalar PostgreSQL:

```bash
cd web
python -m venv .venv
.venv\Scripts\activate          # en Linux o macOS: source .venv/bin/activate
pip install -r requirements.txt
python manage.py migrate
python manage.py cargar_demo    # crea las tablas de Madenet y los datos de prueba en madenet.sqlite3
python manage.py createsuperuser
python manage.py runserver
```

Para que la web use PostgreSQL, copie `env.ejemplo` como `.env` y ponga `DB_MOTOR=postgres` con sus datos.

## Qué cambió respecto al proyecto original

- Sin datos de la empresa: nombre, logotipo, fotos, listas de precios, clientes y direcciones se quitaron o se
  reemplazaron por datos inventados.
- Ninguna contraseña ni dirección de servidor queda en el código: la conexión sale de `App.config` o de
  variables de entorno, y en la web todo sale de `.env`.
- Las contraseñas de usuario se guardan con **PBKDF2-SHA256 con sal** en lugar de cifrado reversible.
  El programa y la web usan el mismo formato, así que un usuario creado en uno sirve en el otro.
- El inicio de sesión, la administración de usuarios y los reportes por fecha usan consultas con parámetros.
- El total de la cotización resta el descuento calculado y no el porcentaje.
- Los consecutivos de cotizaciones, facturas y reportes se calculan con el último número usado y no con el
  número de fila, y ya no muestran un error falso cuando todavía no hay registros.
- Npgsql y System.Text.Json se actualizaron a versiones sin vulnerabilidades conocidas (6.0.11 y 6.0.10).
- La parte web se rehízo: ahora genera las páginas imprimibles que el programa abre y tiene un panel de
  administración completo sobre las mismas tablas.
- Interfaz renovada: un módulo de tema (`escritorio/Moduls/Tema.vb`) da a todas las pantallas la misma
  tipografía, paleta, botones planos y tablas, sin tocar los diseñadores; menú lateral con la opción activa
  marcada, el rol del usuario y botón para cerrar sesión; la pantalla de cotización ordenada por bloques.
- Se quitaron carpetas duplicadas y formularios sin uso.

**Pendiente:** varias búsquedas del programa todavía arman la consulta pegando el texto escrito por el usuario.
Funcionan, pero lo correcto es pasarlas a parámetros como las anteriores.

## Estructura

```
escritorio/        Programa VB.NET (solución de Visual Studio)
  Moduls/
    cotizador/     Cálculo de ventanas, clientes y vidrios
    facturador/    Facturas y clientes
    inventarios/   Aluminio, accesorios, vidrios y sus reportes
    configuracion/ Listas configurables y usuarios
    iniciosesion/  Inicio de sesión
    cadenasdeconexion/  Conexión a la base y manejo de contraseñas
web/               Django: panel de administración y páginas imprimibles
base-de-datos/     esquema y datos de prueba, para PostgreSQL y para SQLite
```
