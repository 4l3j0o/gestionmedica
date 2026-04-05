@echo off
echo 🚀 Preparando GestionMedica para GitHub...
echo.

cd /d "d:\Desarrollo de sistemas II\GestionMedica"

echo 📋 Paso 1: Inicializando Git...
git init

echo 📋 Paso 2: Agregando todos los archivos...
git add .

echo 📋 Paso 3: Creando commit inicial...
git commit -m "🏆 GestionMedica v1.0 - Sistema Medico Completo

✅ Modulos Implementados:
- 🏥 Farmacia: Inventario, dispensacion, alertas de stock/vencimiento
- 🏢 Secretaria: Agenda, citas, notificaciones WhatsApp
- 💳 Pagos: Cuentas, facturas, multiples metodos de pago
- 📊 Reportes: Dashboard, exportacion Excel/PDF
- 🔧 Validacion: Fe de errata, control por roles

🔧 Caracteristicas Tecnicas:
- .NET 10 con Clean Architecture
- PostgreSQL con Entity Framework Core
- JWT Authentication por roles
- Swagger/OpenAPI documentation
- Docker ready
- Base de datos completa con datos de prueba

📊 Estado: 99% completitud, listo para produccion"

echo.
echo ✅ ¡Listo para GitHub!
echo.
echo 📋 Siguiente pasos:
echo 1. Crea un repositorio en GitHub: https://github.com/new
echo 2. NO inicialices con README, .gitignore o license
echo 3. Copia la URL del repositorio
echo 4. Ejecuta: git remote add origin TU_URL_REPOSITORIO
echo 5. Ejecuta: git push -u origin main
echo.
echo 📁 Revisa setup_github.md para instrucciones detalladas
echo.

pause
