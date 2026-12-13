from django.contrib import admin
from django.urls import path
from madenet import views

admin.site.site_header = "Madenet"
admin.site.site_title = "Madenet"
admin.site.index_title = "Inventario, clientes y ventas"

urlpatterns = [
    path("", views.inicio, name="inicio"),
    path("admin/", admin.site.urls),
    # Enlaces que abre el programa de escritorio
    path("cotizacion/ver/<int:numero>/", views.cotizacion, name="cotizacion"),
    path("factura/ver/<int:numero>/", views.factura, name="factura"),
    path("reporte/<str:tipo>/todo/", views.inventario, name="inventario"),
    path("reporte/<str:tipo>/<int:numero>/<str:modo>/", views.reporte, name="reporte"),
]
