@echo off
rem Arranca la parte web de Madenet conectada a la misma base PostgreSQL que el programa de escritorio
rem (la del contenedor de Docker de base-de-datos/docker). Doble clic para usarlo.
cd /d "%~dp0"

set PY=python
where py >nul 2>nul && set PY=py -3

if not exist .venv (
    echo Creando el entorno de Python...
    %PY% -m venv .venv || goto error
)
call .venv\Scripts\activate.bat
echo Instalando dependencias...
pip install -q -r requirements.txt || goto error

rem Misma base que el programa de escritorio (App.config)
if "%DB_MOTOR%"=="" set DB_MOTOR=postgres
if "%DB_NAME%"=="" set DB_NAME=madenet
if "%DB_USER%"=="" set DB_USER=madenet
if "%DB_PASSWORD%"=="" set DB_PASSWORD=cambiar-esta-clave
if "%DB_HOST%"=="" set DB_HOST=localhost

python manage.py migrate --noinput || goto error

rem Usuario de prueba para entrar a la web (solo para la demo local)
set DJANGO_SUPERUSER_USERNAME=demo
set DJANGO_SUPERUSER_EMAIL=demo@ejemplo.com
set DJANGO_SUPERUSER_PASSWORD=demo1234
python manage.py createsuperuser --noinput >nul 2>nul

echo.
echo Madenet web: http://127.0.0.1:8000/   (usuario demo / demo1234)
start "" http://127.0.0.1:8000/
python manage.py runserver
goto fin

:error
echo.
echo Algo fallo. Revise el mensaje de arriba.
pause
:fin
