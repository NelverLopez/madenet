from decimal import Decimal

from django.conf import settings
from django.contrib.auth.decorators import login_required
from django.http import Http404
from django.shortcuts import redirect, render

from . import models

TIPOS = {
    "aluminio": ("Perfiles de aluminio", models.Material),
    "accesorios": ("Accesorios", models.Accesorio),
    "vidrios": ("Vidrios", models.TipoVidrio),
}


def inicio(request):
    return redirect("admin:index")


def _tipo(tipo):
    if tipo not in TIPOS:
        raise Http404("Tipo de reporte desconocido")
    return TIPOS[tipo]


@login_required
def cotizacion(request, numero):
    lineas = list(models.LineaCotizacion.objects.filter(numerocotizacion=numero).order_by("id"))
    if not lineas:
        raise Http404("No existe esa cotización")
    return render(request, "madenet/documento.html", {
        "titulo": f"Cotización n.º {numero}", "cab": lineas[0], "negocio": settings.NEGOCIO,
        "filas": [(l.codigo, l.nombre, l.cantidad, l.totaldatagrid) for l in lineas],
        "columnas": ("Código", "Detalle", "Cantidad", "Importe"),
        "cliente": (lineas[0].nombrecliente, lineas[0].tipocedula, lineas[0].cedula, lineas[0].email, lineas[0].direccioncliente),
        "extra": f"{lineas[0].ventana}, línea {lineas[0].categoria}, {lineas[0].color}, {lineas[0].ancho} × {lineas[0].alto}",
    })


@login_required
def factura(request, numero):
    lineas = list(models.LineaFactura.objects.filter(numerofac=numero).order_by("id"))
    if not lineas:
        raise Http404("No existe esa factura")
    return render(request, "madenet/documento.html", {
        "titulo": f"Factura n.º {numero}", "cab": lineas[0], "negocio": settings.NEGOCIO,
        "filas": [(l.productos, "", l.cant, (l.cant or 0) * (l.precioc or 0)) for l in lineas],
        "columnas": ("Producto", "", "Cantidad", "Importe"),
        "cliente": (lineas[0].nombrecliente, lineas[0].tipocedula, lineas[0].cedulacliente, lineas[0].correocliente, lineas[0].direccion),
        "extra": f"Pago: {lineas[0].metodopago}",
    })


@login_required
def inventario(request, tipo):
    titulo, modelo = _tipo(tipo)
    filas = modelo.objects.all()
    cant = "lamina" if modelo is models.TipoVidrio else "cant"
    return render(request, "madenet/reporte.html", {
        "titulo": f"Inventario de {titulo.lower()}", "negocio": settings.NEGOCIO,
        "filas": [(f.codigo, f.nombre, f.color, getattr(f, cant), f.precio, f.fecha) for f in filas],
        "valor": sum((getattr(f, cant) * f.precio for f in filas), Decimal(0)),
    })


@login_required
def reporte(request, tipo, numero, modo):
    titulo, _ = _tipo(tipo)
    if modo not in ("seleccion", "fecha"):
        raise Http404("Modo de reporte desconocido")
    lineas = list(models.LineaReporte.objects.filter(numreporte=numero).order_by("id"))
    if not lineas:
        raise Http404("No existe ese reporte")
    return render(request, "madenet/reporte.html", {
        "titulo": f"Reporte n.º {numero} de {titulo.lower()}", "negocio": settings.NEGOCIO,
        "nota": lineas[0].nota, "fecha": lineas[0].fecharepor,
        "filas": [(l.codigo, l.nombre, l.color, l.cant, l.precio, l.fechaing) for l in lineas],
        "valor": sum(((l.cant or 0) * (l.precio or 0) for l in lineas), Decimal(0)),
    })
