"""Modelos sobre las tablas que crea base-de-datos/esquema.sql.

Son managed = False: Django no crea ni migra estas tablas, solo las lee y edita.
Así el programa de escritorio y la web comparten exactamente la misma base.
"""
from django.db import models


class Material(models.Model):
    codigo = models.CharField("Código", max_length=70)
    nombre = models.CharField(max_length=70)
    cant = models.DecimalField("Existencias", max_digits=9, decimal_places=1)
    precio = models.DecimalField("Precio por metro", max_digits=9, decimal_places=2)
    color = models.CharField(max_length=70)
    ligue = models.TextField("Línea")
    desc = models.TextField("Descripción", blank=True, db_column="desc")
    fecha = models.DateField("Actualizado")

    class Meta:
        managed = False
        db_table = "DataBase_materiales"
        ordering = ["ligue", "codigo"]
        verbose_name = "perfil de aluminio"
        verbose_name_plural = "perfiles de aluminio"

    def __str__(self):
        return f"{self.codigo} {self.nombre}"


class Accesorio(models.Model):
    codigo = models.CharField("Código", max_length=25)
    nombre = models.CharField(max_length=70)
    cant = models.DecimalField("Existencias", max_digits=9, decimal_places=2)
    ligue = models.TextField("Línea")
    color = models.CharField(max_length=70)
    desc = models.TextField("Descripción", blank=True, db_column="desc")
    precio = models.DecimalField(max_digits=9, decimal_places=2)
    fecha = models.DateField("Actualizado")

    class Meta:
        managed = False
        db_table = "DataBase_accesorios"
        ordering = ["ligue", "codigo"]
        verbose_name = "accesorio"

    def __str__(self):
        return f"{self.codigo} {self.nombre}"


class TipoVidrio(models.Model):
    codigo = models.CharField("Código", max_length=70)
    nombre = models.CharField(max_length=70)
    color = models.CharField(max_length=70)
    ligue = models.TextField("Línea")
    lamina = models.DecimalField("Láminas", max_digits=9, decimal_places=2)
    precio = models.DecimalField("Precio por m²", max_digits=9, decimal_places=2)
    desc = models.TextField("Descripción", blank=True, db_column="desc")
    fecha = models.DateField("Actualizado")

    class Meta:
        managed = False
        db_table = "DataBase_tipovidrio"
        ordering = ["nombre"]
        verbose_name = "tipo de vidrio"
        verbose_name_plural = "tipos de vidrio"

    def __str__(self):
        return self.nombre


class Configuracion(models.Model):
    nombre = models.CharField("Lista", max_length=70)
    modificacion = models.CharField("Valor", max_length=200)

    class Meta:
        managed = False
        db_table = "DataBase_configuracion"
        ordering = ["nombre", "id"]
        verbose_name = "opción de configuración"
        verbose_name_plural = "configuración"

    def __str__(self):
        return f"{self.nombre} {self.modificacion}"


class UsuarioEscritorio(models.Model):
    ROLES = [(1, "Inventarios"), (2, "Facturador y cotizador"), (3, "Todo menos configuración"), (4, "Administrador")]
    nombre = models.CharField(max_length=30, db_column="Nombre")
    apellido = models.CharField(max_length=30, db_column="Apellido")
    usuario = models.CharField(max_length=20, unique=True, db_column="Usuario")
    clave = models.CharField(max_length=1000, db_column="Contraseña")
    rol = models.IntegerField(choices=ROLES, db_column="idTipoUser")

    class Meta:
        managed = False
        db_table = "DataBase_usuarios"
        ordering = ["usuario"]
        verbose_name = "usuario del programa"
        verbose_name_plural = "usuarios del programa"

    def __str__(self):
        return self.usuario


class Cliente(models.Model):
    nombre = models.CharField(max_length=70)
    email = models.EmailField(blank=True, max_length=70)
    tipocedula = models.CharField("Tipo de cédula", max_length=50)
    cedula = models.CharField("Cédula", max_length=20, unique=True)
    telefono1 = models.CharField("Teléfono", max_length=18, blank=True)
    telefono2 = models.CharField("Celular", max_length=18, blank=True)
    direccioncliente = models.TextField("Dirección", blank=True)

    class Meta:
        managed = False
        db_table = "db_cotizar_clientes"
        ordering = ["nombre"]

    def __str__(self):
        return self.nombre


class LineaCotizacion(models.Model):
    numerocotizacion = models.IntegerField("Cotización")
    fecha = models.DateField()
    nombrecliente = models.CharField("Cliente", max_length=70, null=True)
    email = models.CharField(max_length=70, null=True)
    tipocedula = models.CharField(max_length=50, null=True)
    cedula = models.BigIntegerField(null=True)
    telefono1 = models.BigIntegerField(null=True)
    telefono2 = models.BigIntegerField(null=True)
    direccioncliente = models.TextField(null=True)
    ventana = models.CharField(max_length=100, null=True)
    categoria = models.CharField("Línea", max_length=70, null=True)
    color = models.CharField(max_length=70, null=True)
    alto = models.CharField(max_length=20, null=True)
    ancho = models.CharField(max_length=20, null=True)
    codigo = models.CharField(max_length=70, null=True)
    nombre = models.CharField("Pieza", max_length=100, null=True)
    cantidad = models.DecimalField(max_digits=12, decimal_places=2, null=True)
    totaldatagrid = models.DecimalField("Importe", max_digits=12, decimal_places=2, null=True)
    subtotalaccesorios = models.DecimalField(max_digits=12, decimal_places=2, null=True)
    subtotalalumino = models.DecimalField(max_digits=12, decimal_places=2, null=True)
    subtotalvidrio = models.DecimalField(max_digits=12, decimal_places=2, null=True)
    descuentodigi = models.DecimalField(max_digits=5, decimal_places=2, null=True)
    descuento = models.DecimalField(max_digits=12, decimal_places=2, null=True)
    ivadigi = models.DecimalField(max_digits=5, decimal_places=2, null=True)
    iva = models.DecimalField(max_digits=12, decimal_places=2, null=True)
    subtotal = models.DecimalField(max_digits=12, decimal_places=2, null=True)
    total = models.DecimalField(max_digits=12, decimal_places=2, null=True)

    class Meta:
        managed = False
        db_table = "db_cotizar_cotizacion"
        ordering = ["-numerocotizacion", "id"]
        verbose_name = "línea de cotización"
        verbose_name_plural = "cotizaciones"


class LineaFactura(models.Model):
    numerofac = models.IntegerField("Factura")
    fecha = models.DateField()
    nombrecliente = models.CharField("Cliente", max_length=70, null=True)
    cedulacliente = models.BigIntegerField(null=True)
    tipocedula = models.CharField(max_length=50, null=True)
    correocliente = models.CharField(max_length=70, null=True)
    telefono1 = models.BigIntegerField(null=True)
    telefono2 = models.BigIntegerField(null=True)
    direccion = models.TextField(null=True)
    productos = models.CharField("Producto", max_length=150, null=True)
    cant = models.DecimalField(max_digits=12, decimal_places=2, null=True)
    precioc = models.DecimalField("Precio", max_digits=12, decimal_places=2, null=True)
    subtotal = models.DecimalField(max_digits=12, decimal_places=2, null=True)
    descuentodigi = models.DecimalField(max_digits=5, decimal_places=2, null=True)
    ivadigi = models.DecimalField(max_digits=5, decimal_places=2, null=True)
    descuento = models.DecimalField(max_digits=12, decimal_places=2, null=True)
    metodopago = models.CharField("Pago", max_length=50, null=True)
    iva = models.DecimalField(max_digits=12, decimal_places=2, null=True)
    total = models.DecimalField(max_digits=12, decimal_places=2, null=True)

    class Meta:
        managed = False
        db_table = "facturacion_facturador"
        ordering = ["-numerofac", "id"]
        verbose_name = "línea de factura"
        verbose_name_plural = "facturas"


class LineaReporte(models.Model):
    numreporte = models.IntegerField("Reporte")
    codigo = models.CharField(max_length=70, null=True)
    nombre = models.CharField(max_length=70, null=True)
    color = models.CharField(max_length=70, null=True)
    cant = models.DecimalField(max_digits=9, decimal_places=2, null=True)
    precio = models.DecimalField(max_digits=9, decimal_places=2, null=True)
    ligue = models.TextField(null=True)
    fechaing = models.DateField(null=True)
    fecharepor = models.DateField(null=True)
    nota = models.TextField(null=True)

    class Meta:
        managed = False
        db_table = "reportes_solicitud_reporte"
        ordering = ["-numreporte", "id"]
        verbose_name = "línea de reporte"
        verbose_name_plural = "reportes de inventario"
