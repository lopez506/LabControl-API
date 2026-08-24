# LabControl.Api

API REST en ASP.NET Core 8 + Entity Framework Core + SQL Server LocalDB,
para el proyecto "LabControl Mobile" del CTP Alajuelita.

## Requisitos
- Visual Studio 2022 con la carga de trabajo "Desarrollo de ASP.NET y web".
- SQL Server LocalDB (viene incluido con Visual Studio).

## Pasos para dejarla corriendo

1. **Abrir el proyecto**
   - Abre Visual Studio 2022 → "Abrir un proyecto o solución" → selecciona `LabControl.Api.csproj`.
   - Visual Studio restaurará automáticamente los paquetes NuGet (EF Core, Swashbuckle).

2. **Crear la base de datos con migraciones**
   Abre la **Consola del Administrador de paquetes** (Tools → NuGet Package Manager → Package Manager Console) y ejecuta:
   ```
   Add-Migration InicialLabControl
   Update-Database
   ```
   Esto crea la base `LabControlDb` en tu LocalDB con las tablas y los datos semilla
   (3 categorías, 3 ubicaciones, 5 estados, 1 responsable y 1 equipo de ejemplo).

3. **Ejecutar la API**
   - Presiona F5 (o el botón ▶ verde) en Visual Studio.
   - Se abrirá el navegador en algo como `https://localhost:7001/swagger`.
   - Ahí puedes ver y probar todos los endpoints (esto cumple el requerimiento 5 del enunciado:
     "Swagger permite consultar los endpoints").

4. **Anotar el puerto**
   - Fíjate en la URL que usa tu API (ej. `https://localhost:7001`). La vas a necesitar
     luego en los servicios Angular del proyecto Ionic (`apiUrl`).

## Endpoints disponibles

| Recurso        | Métodos                                             |
|----------------|------------------------------------------------------|
| Categorias     | GET, GET/{id}, POST                                  |
| Ubicaciones    | GET, GET/{id}, POST                                  |
| EstadosEquipo  | GET                                                   |
| Equipos        | GET, GET/{id}, POST, PUT/{id}, DELETE/{id}            |
| Responsables   | GET, GET/{id}, POST, PUT/{id}, DELETE/{id}            |
| Prestamos      | GET, GET/{id}, POST, PUT/{id}/devolver                |

## Notas importantes
- CORS está abierto para cualquier origen (`SetIsOriginAllowed(origin => true)`),
  pensado para que Ionic (localhost:8100) pueda consumir la API sin problema durante el desarrollo.
- `EquiposController.PostEquipo` valida código duplicado y que categoría/ubicación/estado existan.
- `EquiposController.DeleteEquipo` rechaza el borrado si el equipo tiene préstamos (según el punto 8 del enunciado).
- `PrestamosController.Post` cambia automáticamente el estado del equipo a "Prestado".
- `PrestamosController.Devolver` marca el préstamo como devuelto y regresa el equipo a "Disponible"
  (cumple el punto 10: "el equipo deberá aparecer nuevamente como disponible").
- Si necesitas resetear la base de datos: `Drop-Database` y luego `Update-Database` otra vez.

## Siguiente paso
Cuando esta API esté corriendo y probada en Swagger, seguimos con el proyecto Ionic
(`LabControlMobile`) que la va a consumir.
