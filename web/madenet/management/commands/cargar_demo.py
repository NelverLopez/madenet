"""Crea las tablas de Madenet y carga los datos de prueba.

    python manage.py cargar_demo           # crea tablas y datos si la base está vacía
    python manage.py cargar_demo --borrar  # empieza de cero (solo SQLite)
"""
from pathlib import Path

from django.core.management.base import BaseCommand, CommandError
from django.db import connection

CARPETA = Path(__file__).resolve().parents[4] / "base-de-datos"


class Command(BaseCommand):
    help = "Crea las tablas de Madenet y carga los datos de prueba."

    def add_arguments(self, parser):
        parser.add_argument("--borrar", action="store_true", help="Borra el archivo SQLite y empieza de cero.")

    def handle(self, *args, **opciones):
        sqlite = connection.vendor == "sqlite"
        sufijo = "-sqlite" if sqlite else ""
        esquema = CARPETA / f"esquema{sufijo}.sql"
        datos = CARPETA / f"datos-demo{sufijo}.sql"
        if not esquema.exists():
            raise CommandError(f"No encuentro {esquema}")

        if opciones["borrar"]:
            if not sqlite:
                raise CommandError("--borrar solo se usa con SQLite.")
            with connection.cursor() as c:
                for tabla in connection.introspection.table_names():
                    if not tabla.startswith(("auth_", "django_")):
                        c.execute(f'DROP TABLE IF EXISTS "{tabla}"')

        existentes = set(connection.introspection.table_names())
        self._ejecutar(esquema.read_text(encoding="utf-8"), sqlite)
        if "DataBase_usuarios" in existentes:
            self.stdout.write("Las tablas ya existían: no se cargaron datos de prueba otra vez.")
            return
        self._ejecutar(datos.read_text(encoding="utf-8"), sqlite)
        self.stdout.write(self.style.SUCCESS(
            "Listo. Datos de prueba cargados. Usuarios del programa: demo / demo1234 y ventas / ventas12."))

    def _ejecutar(self, sql, sqlite):
        if sqlite:
            connection.ensure_connection()
            connection.connection.executescript(sql)
        else:
            with connection.cursor() as c:
                c.execute(sql)
