# MARCO ANTONIO DÍAZ LUNA

# Proyecto para prueba tecnica NuxibaAPI - Guía de Evaluación

Este proyecto contiene una **API para manejo de usuarios, logins y reportes en CSV**.  
configuración lista para **Docker** y pruebas unitarias.

---

## 1️⃣ Levantar el contenedor de SQL Server

Se incluye un contenedor de **SQL Server** con base de datos inicializada automáticamente.

1. Asegúrate de tener **Docker y Docker Compose** instalados.
2. En la raíz del proyecto (`NuxibaAPI/`), ejecuta:

```bash
docker-compose up --build
Esto levantará:

SQL Server con la base de datos inicializada (init.sql dentro de la carpeta scripts/).

La API conectada automáticamente a SQL Server.

La API quedará disponible en:

http://localhost:5118

https://localhost:5118

Con esto, no es necesario configurar SQL Server manualmente.

2️⃣ Conectar la base de datos
La conexión se realiza automáticamente usando la cadena de conexión definida en docker-compose.yml:

Server=sqlserver,1433;Database=NuxibaDB;User Id=sa;Password=YourStrong!Passw0rd;
La base de datos incluye:

Usuario administrador: admin

Usuarios de prueba: user1, user2, user3

Áreas: Default, Recursos Humanos

Logins de prueba para generación de reportes CSV

El archivo scripts/init.sql inicializa automáticamente todas estas entidades.

3️⃣ Ejecutar la API y sus endpoints
Una vez levantado Docker Compose, la API estará corriendo y lista para recibir requests.

Endpoint principal de reportes:

GET /api/reports/workhours
Ejemplo para filtrar por fechas:

bash
Copiar código
https://localhost:5118/api/reports/workhours?startDate=2025-08-01&endDate=2025-08-31
4️⃣ Descargar el CSV generado
La API devuelve un archivo CSV con los campos:

Username, FullName, Area, TotalHours, TotalTime
Puedes descargarlo directamente desde el navegador o usando herramientas como curl o Postman.

5️⃣ Ejecutar pruebas unitarias
Si quieres verificar que la lógica de la API funciona correctamente:

Abre otra terminal en la raíz del proyecto.

Ejecuta:

dotnet test
Todas las pruebas usan base de datos en memoria, por lo que no afectan el SQL Server real.

Esto incluye pruebas de:

LoginController

ReportsController (CSV y filtrado por fecha)

6️⃣ Notas importantes
La configuración con Docker Compose asegura que todo se levante correctamente con un solo comando.

Se incluyen scripts de inicialización y usuarios de prueba para que los reportes CSV coincidan con los datos de evaluación.

Los endpoints de la API están listos para probar sin necesidad de ajustes adicionales.

7️⃣ Estructura de carpetas

NuxibaAPI/
│
├─ NuxibaAPI/                # Proyecto API
│   ├─ Controllers/
│   ├─ Data/
│   ├─ Models/
│   ├─ Program.cs
│   └─ appsettings.json
│
├─ NuxibaAPI.Tests/          # Proyecto de pruebas unitarias
│
├─ scripts/
│   └─ init.sql              # Script de inicialización de la base de datos
│
├─ Dockerfile
└─ docker-compose.yml
NOTA: Los scripts de inicialización y datos de prueba se encuentran dentro de la carpeta scripts/.