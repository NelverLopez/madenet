"""Mismo formato de contraseña que usa el programa de escritorio (Moduls/cadenasdeconexion/Seguridad.vb)."""
import base64
import hashlib
import hmac
import os

ITERACIONES = 120_000


def hash_password(clave: str) -> str:
    sal = os.urandom(16)
    derivada = hashlib.pbkdf2_hmac("sha256", clave.encode("utf-8"), sal, ITERACIONES, 32)
    return f"pbkdf2_sha256${ITERACIONES}${base64.b64encode(sal).decode()}${base64.b64encode(derivada).decode()}"


def verificar_password(clave: str, guardado: str) -> bool:
    try:
        algoritmo, vueltas, sal, esperado = guardado.split("$")
    except (AttributeError, ValueError):
        return False
    if algoritmo != "pbkdf2_sha256":
        return False
    esperado = base64.b64decode(esperado)
    calculado = hashlib.pbkdf2_hmac("sha256", clave.encode("utf-8"), base64.b64decode(sal), int(vueltas), len(esperado))
    return hmac.compare_digest(calculado, esperado)
