-- Madenet: esquema para SQLite (para probar sin instalar PostgreSQL).
-- Es el mismo de esquema.sql, adaptado a SQLite.
-- Los nombres de tablas y columnas son los que usa el programa de escritorio;
-- la parte web (carpeta web/) lee las mismas tablas.

CREATE TABLE IF NOT EXISTS "DataBase_materiales" (       -- perfiles de aluminio
    id      INTEGER PRIMARY KEY AUTOINCREMENT,
    codigo  varchar(70)  NOT NULL,                       -- código del perfil + "-" + dos letras del color
    nombre  varchar(70)  NOT NULL,
    cant    numeric(9,1) NOT NULL DEFAULT 0,             -- existencias
    precio  numeric(9,2) NOT NULL DEFAULT 0,             -- precio por metro
    color   varchar(70)  NOT NULL,
    ligue   text         NOT NULL,                       -- línea o categoría (L50, L80…)
    "desc"  text         NOT NULL DEFAULT '',
    fecha   date         NOT NULL DEFAULT (date('now'))   -- última actualización
);

CREATE TABLE IF NOT EXISTS "DataBase_accesorios" (
    id      INTEGER PRIMARY KEY AUTOINCREMENT,
    codigo  varchar(25)  NOT NULL,
    nombre  varchar(70)  NOT NULL,
    cant    numeric(9,2) NOT NULL DEFAULT 0,
    ligue   text         NOT NULL,
    color   varchar(70)  NOT NULL,
    "desc"  text         NOT NULL DEFAULT '',
    precio  numeric(9,2) NOT NULL DEFAULT 0,             -- precio por unidad o por metro
    fecha   date         NOT NULL DEFAULT (date('now'))
);

CREATE TABLE IF NOT EXISTS "DataBase_tipovidrio" (
    id      INTEGER PRIMARY KEY AUTOINCREMENT,
    codigo  varchar(70)  NOT NULL,
    nombre  varchar(70)  NOT NULL,
    color   varchar(70)  NOT NULL,
    ligue   text         NOT NULL,
    lamina  numeric(9,2) NOT NULL DEFAULT 0,             -- láminas en bodega
    precio  numeric(9,2) NOT NULL DEFAULT 0,             -- precio por metro cuadrado
    "desc"  text         NOT NULL DEFAULT '',
    fecha   date         NOT NULL DEFAULT (date('now'))
);

-- Listas configurables desde el programa: tipos de ventana, categorías, colores y márgenes de utilidad.
-- "nombre" es la clave de la lista (el texto de la etiqueta en pantalla) y "modificacion" el valor.
CREATE TABLE IF NOT EXISTS "DataBase_configuracion" (
    id           INTEGER PRIMARY KEY AUTOINCREMENT,
    nombre       varchar(70)  NOT NULL,
    modificacion varchar(200) NOT NULL
);

-- Roles: 1 inventarios, 2 facturador y cotizador, 3 todo menos configuración, 4 administrador.
CREATE TABLE IF NOT EXISTS "DataBase_usuarios" (
    id            INTEGER PRIMARY KEY AUTOINCREMENT,
    "Nombre"      varchar(30)   NOT NULL,
    "Apellido"    varchar(30)   NOT NULL,
    "Usuario"     varchar(20)   NOT NULL UNIQUE,
    "Contraseña"  varchar(1000) NOT NULL,                -- pbkdf2_sha256$iteraciones$sal$hash
    "idTipoUser"  integer       NOT NULL CHECK ("idTipoUser" BETWEEN 1 AND 4)
);

CREATE TABLE IF NOT EXISTS db_cotizar_clientes (
    id               INTEGER PRIMARY KEY AUTOINCREMENT,
    nombre           varchar(70)  NOT NULL,
    email            varchar(70)  NOT NULL DEFAULT '',
    tipocedula       varchar(50)  NOT NULL,
    cedula           varchar(20)  NOT NULL UNIQUE,
    telefono1        varchar(18)  NOT NULL DEFAULT '',
    telefono2        varchar(18)  NOT NULL DEFAULT '',
    direccioncliente text         NOT NULL DEFAULT ''
);

-- Una fila por cada línea (perfil, accesorio o vidrio) de una cotización.
CREATE TABLE IF NOT EXISTS db_cotizar_cotizacion (
    id                 INTEGER PRIMARY KEY AUTOINCREMENT,
    ids                integer,
    numerocotizacion   integer      NOT NULL,
    fecha              date         NOT NULL,
    nombrecliente      varchar(70),
    email              varchar(70),
    tipocedula         varchar(50),
    cedula             bigint,
    telefono1          bigint,
    telefono2          bigint,
    direccioncliente   text,
    ventana            varchar(100),
    categoria          varchar(70),
    color              varchar(70),
    alto               varchar(20),
    ancho              varchar(20),
    cedazo             varchar(20),
    cierres            varchar(20),
    curva              varchar(20),
    codigo             varchar(70),
    nombre             varchar(100),
    cantidad           numeric(12,2),
    totaldatagrid      numeric(12,2),
    subtotalaccesorios numeric(12,2),
    subtotalalumino    numeric(12,2),
    subtotalvidrio     numeric(12,2),
    descuentodigi      numeric(5,2),
    descuento          numeric(12,2),
    ivadigi            numeric(5,2),
    iva                numeric(12,2),
    subtotal           numeric(12,2),
    total              numeric(12,2)
);
CREATE INDEX IF NOT EXISTS cotizacion_numero ON db_cotizar_cotizacion (numerocotizacion);

-- Una fila por cada producto de una factura.
CREATE TABLE IF NOT EXISTS facturacion_facturador (
    id            INTEGER PRIMARY KEY AUTOINCREMENT,
    numerofac     integer      NOT NULL,
    fecha         date         NOT NULL,
    nombrecliente varchar(70),
    cedulacliente bigint,
    tipocedula    varchar(50),
    correocliente varchar(70),
    telefono1     bigint,
    telefono2     bigint,
    direccion     text,
    productos     varchar(150),
    cant          numeric(12,2),
    precioc       numeric(12,2),
    subtotal      numeric(12,2),
    descuentodigi numeric(5,2),
    ivadigi       numeric(5,2),
    descuento     numeric(12,2),
    metodopago    varchar(50),
    iva           numeric(12,2),
    total         numeric(12,2)
);
CREATE INDEX IF NOT EXISTS factura_numero ON facturacion_facturador (numerofac);

-- Reportes de inventario que se guardan desde el programa y se imprimen desde la web.
CREATE TABLE IF NOT EXISTS reportes_solicitud_reporte (
    id         INTEGER PRIMARY KEY AUTOINCREMENT,
    numreporte integer      NOT NULL,
    codigo     varchar(70),
    nombre     varchar(70),
    color      varchar(70),
    cant       numeric(9,2),
    precio     numeric(9,2),
    ligue      text,
    fechaing   date,
    fecharepor date,
    nota       text
);
CREATE INDEX IF NOT EXISTS reporte_numero ON reportes_solicitud_reporte (numreporte);
