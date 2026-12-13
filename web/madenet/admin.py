from django import forms
from django.contrib import admin

from . import models
from .seguridad import hash_password


@admin.register(models.Material)
class MaterialAdmin(admin.ModelAdmin):
    list_display = ("codigo", "nombre", "color", "ligue", "cant", "precio", "fecha")
    list_filter = ("ligue", "color")
    search_fields = ("codigo", "nombre")


@admin.register(models.Accesorio)
class AccesorioAdmin(admin.ModelAdmin):
    list_display = ("codigo", "nombre", "ligue", "cant", "precio", "fecha")
    list_filter = ("ligue",)
    search_fields = ("codigo", "nombre")


@admin.register(models.TipoVidrio)
class TipoVidrioAdmin(admin.ModelAdmin):
    list_display = ("codigo", "nombre", "color", "lamina", "precio", "fecha")
    search_fields = ("codigo", "nombre")


@admin.register(models.Configuracion)
class ConfiguracionAdmin(admin.ModelAdmin):
    list_display = ("nombre", "modificacion")
    list_filter = ("nombre",)


class UsuarioForm(forms.ModelForm):
    nueva_clave = forms.CharField(label="Contraseña nueva", required=False, widget=forms.PasswordInput,
                                  help_text="Déjela en blanco para conservar la actual.")

    class Meta:
        model = models.UsuarioEscritorio
        fields = ("nombre", "apellido", "usuario", "rol")

    def clean(self):
        datos = super().clean()
        if not self.instance.pk and not datos.get("nueva_clave"):
            self.add_error("nueva_clave", "Un usuario nuevo necesita contraseña.")
        return datos


@admin.register(models.UsuarioEscritorio)
class UsuarioEscritorioAdmin(admin.ModelAdmin):
    form = UsuarioForm
    list_display = ("usuario", "nombre", "apellido", "rol")

    def save_model(self, request, obj, form, change):
        if form.cleaned_data.get("nueva_clave"):
            obj.clave = hash_password(form.cleaned_data["nueva_clave"])
        super().save_model(request, obj, form, change)


@admin.register(models.Cliente)
class ClienteAdmin(admin.ModelAdmin):
    list_display = ("nombre", "tipocedula", "cedula", "email", "telefono1")
    search_fields = ("nombre", "cedula", "email")


class SoloLectura(admin.ModelAdmin):
    """Cotizaciones, facturas y reportes se crean desde el programa de escritorio."""

    def has_add_permission(self, request):
        return False

    def has_change_permission(self, request, obj=None):
        return False


@admin.register(models.LineaCotizacion)
class CotizacionAdmin(SoloLectura):
    list_display = ("numerocotizacion", "fecha", "nombrecliente", "ventana", "nombre", "cantidad", "totaldatagrid", "total")
    list_filter = ("fecha",)
    search_fields = ("nombrecliente", "numerocotizacion")


@admin.register(models.LineaFactura)
class FacturaAdmin(SoloLectura):
    list_display = ("numerofac", "fecha", "nombrecliente", "productos", "cant", "precioc", "total")
    list_filter = ("fecha", "metodopago")
    search_fields = ("nombrecliente", "numerofac")


@admin.register(models.LineaReporte)
class ReporteAdmin(SoloLectura):
    list_display = ("numreporte", "fecharepor", "codigo", "nombre", "cant", "precio")
