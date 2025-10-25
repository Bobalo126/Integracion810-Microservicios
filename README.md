# Sistema de Autodeterminación TSS - Ferretería Americana

API Web desarrollada en C# con ASP.NET Core y SQL Server para manejar la información de autodeterminación de empleados a la TSS (Tesorería de la Seguridad Social).

## 📋 Requisitos

- .NET 8.0 SDK
- SQL Server (LocalDB, Express, o cualquier edición)
- Visual Studio 2022 o Visual Studio Code (opcional)

## 🗄️ Configuración de la Base de Datos

### Paso 1: Ejecutar el Script SQL

1. Abre **SQL Server Management Studio (SSMS)** o **Azure Data Studio**
2. Conéctate a tu servidor de SQL Server
3. Abre el archivo `SQL/CreateDatabase.sql`
4. Ejecuta el script completo (F5 o botón Execute)

El script creará:

- Base de datos: `FerreteriaAmericana_TSS`
- Tablas: `Encabezado`, `Detalle`, `Sumario`
- Vista: `vw_ReporteTSS`
- Stored Procedure: `sp_GetReporteTSS`
- Datos de ejemplo para pruebas

### Paso 2: Configurar la Cadena de Conexión

Edita el archivo `FerreteriaAmericana.API/appsettings.json` y actualiza la cadena de conexión según tu configuración:

```json
{
	"ConnectionStrings": {
		"DefaultConnection": "Server=localhost;Database=FerreteriaAmericana_TSS;Trusted_Connection=True;TrustServerCertificate=True;"
	}
}
```

**Ejemplos de cadenas de conexión:**

- **SQL Server con autenticación de Windows:**

  ```
  Server=localhost;Database=FerreteriaAmericana_TSS;Trusted_Connection=True;TrustServerCertificate=True;
  ```

- **SQL Server con usuario y contraseña:**

  ```
  Server=localhost;Database=FerreteriaAmericana_TSS;User Id=tu_usuario;Password=tu_contraseña;TrustServerCertificate=True;
  ```

- **SQL Server Express:**
  ```
  Server=localhost\\SQLEXPRESS;Database=FerreteriaAmericana_TSS;Trusted_Connection=True;TrustServerCertificate=True;
  ```

## 🚀 Ejecutar la Aplicación

### Opción 1: Usando la Terminal

```bash
cd FerreteriaAmericana.API
dotnet restore
dotnet run
```

### Opción 2: Usando Visual Studio

1. Abre el archivo `FerreteriaAmericana.API.csproj`
2. Presiona F5 o haz clic en el botón "Run"

La API estará disponible en:

- HTTP: http://localhost:5000
- HTTPS: https://localhost:5001
- Swagger UI: https://localhost:5001/swagger

## 📡 Endpoints de la API

### 1. Obtener Reporte TSS

**GET** `/api/TSS/reporte`

Obtiene el último reporte o un reporte específico por ID.

**Parámetros de consulta:**

- `encabezadoId` (opcional): ID del encabezado específico

**Ejemplo de respuesta:**

```json
{
	"encabezado": {
		"id": 1,
		"tipoRegistro": "E",
		"rncEmpresa": "10019876543",
		"fechaProceso": "2025-10-09T00:00:00",
		"fechaCreacion": "2025-10-25T10:30:00"
	},
	"detalles": [
		{
			"id": 1,
			"encabezadoId": 1,
			"tipoRegistro": "D",
			"cedula": "00123456789",
			"empleado": "Juan Pérez",
			"salarioCotizable": 25000.0,
			"afp": "POPULAR",
			"ars": "UNIVERSAL",
			"tipoMovimiento": "C",
			"fechaMovimiento": null,
			"fechaCreacion": "2025-10-25T10:30:00"
		}
	],
	"sumario": {
		"id": 1,
		"encabezadoId": 1,
		"tipoRegistro": "S",
		"totalEmpleados": 3,
		"totalCotizable": 88000.0,
		"fechaCreacion": "2025-10-25T10:30:00"
	}
}
```

### 2. Obtener Todos los Encabezados

**GET** `/api/TSS/encabezados`

Obtiene la lista de todos los encabezados disponibles.

### 3. Crear Nuevo Reporte

**POST** `/api/TSS/reporte`

Crea un nuevo reporte completo.

**Ejemplo de cuerpo de la petición:**

```json
{
	"encabezado": {
		"tipoRegistro": "E",
		"rncEmpresa": "10019876543",
		"fechaProceso": "2025-10-25"
	},
	"detalles": [
		{
			"tipoRegistro": "D",
			"cedula": "00123456789",
			"empleado": "Juan Pérez",
			"salarioCotizable": 30000.0,
			"afp": "POPULAR",
			"ars": "UNIVERSAL",
			"tipoMovimiento": "C",
			"fechaMovimiento": null
		}
	],
	"sumario": {
		"tipoRegistro": "S",
		"totalEmpleados": 1,
		"totalCotizable": 30000.0
	}
}
```

## 📊 Estructura de la Base de Datos

### Tabla Encabezado

| Campo         | Tipo        | Descripción                    |
| ------------- | ----------- | ------------------------------ |
| Id            | INT         | Identificador único (PK)       |
| TipoRegistro  | CHAR(1)     | Valor fijo 'E'                 |
| RNCEmpresa    | VARCHAR(11) | RNC de Ferretería Americana    |
| FechaProceso  | DATE        | Fecha de actualización         |
| FechaCreacion | DATETIME    | Fecha de creación del registro |

### Tabla Detalle

| Campo            | Tipo          | Descripción                        |
| ---------------- | ------------- | ---------------------------------- |
| Id               | INT           | Identificador único (PK)           |
| EncabezadoId     | INT           | Referencia al encabezado (FK)      |
| TipoRegistro     | CHAR(1)       | Valor fijo 'D'                     |
| Cedula           | VARCHAR(11)   | Cédula del empleado                |
| Empleado         | VARCHAR(10)   | Código del empleado                |
| SalarioCotizable | DECIMAL(10,2) | Salario base sujeto a cotización   |
| AFP              | VARCHAR(10)   | Código de la AFP                   |
| ARS              | VARCHAR(10)   | Código de la ARS                   |
| TipoMovimiento   | CHAR(1)       | C=Continuidad, V=Variación, B=Baja |
| FechaMovimiento  | DATE          | Fecha del movimiento (si aplica)   |
| FechaCreacion    | DATETIME      | Fecha de creación del registro     |

### Tabla Sumario

| Campo          | Tipo          | Descripción                           |
| -------------- | ------------- | ------------------------------------- |
| Id             | INT           | Identificador único (PK)              |
| EncabezadoId   | INT           | Referencia al encabezado (FK)         |
| TipoRegistro   | CHAR(1)       | Valor fijo 'S'                        |
| TotalEmpleados | INT           | Cantidad total de empleados           |
| TotalCotizable | DECIMAL(18,2) | Suma de todos los salarios cotizables |
| FechaCreacion  | DATETIME      | Fecha de creación del registro        |

## 🧪 Probar la API

### Usando Swagger UI

1. Navega a https://localhost:5001/swagger
2. Explora los endpoints disponibles
3. Haz clic en "Try it out" para probar cada endpoint

### Usando cURL

```bash
# Obtener el último reporte
curl -X GET "https://localhost:5001/api/TSS/reporte" -H "accept: application/json"

# Obtener todos los encabezados
curl -X GET "https://localhost:5001/api/TSS/encabezados" -H "accept: application/json"
```

### Usando Postman

1. Importa la colección desde Swagger (https://localhost:5001/swagger/v1/swagger.json)
2. Configura las variables de entorno si es necesario
3. Ejecuta las peticiones

## 🛠️ Tecnologías Utilizadas

- **ASP.NET Core 8.0** - Framework web
- **Dapper** - Micro ORM para acceso a datos
- **SQL Server** - Base de datos
- **Swagger/OpenAPI** - Documentación de la API

## 📝 Notas Importantes

- Los tipos de movimiento son: **C** (Continuidad), **V** (Variación salarial), **B** (Baja)
- El campo `FechaMovimiento` solo se usa cuando el tipo de movimiento es **V** o **B**
- El RNC de la empresa es fijo: **10019876543**
- La base de datos incluye datos de ejemplo para facilitar las pruebas

## 👨‍💻 Autor

Lewis Matos - Asignación 5A - ISO810
