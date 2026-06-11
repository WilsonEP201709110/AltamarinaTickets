# Altamarina - API de Gestión de Tickets de Soporte

Altamarina es una API REST robusta desarrollada en **ASP.NET Core 10** para la gestión centralizada de tickets de soporte técnico. Permite el seguimiento completo de incidencias, desde su creación hasta su resolución, incluyendo hilos de comentarios y reportes analíticos de rendimiento (MTTR).

## 🚀 Características Principales

- **Gestión de Tickets:** CRUD completo con filtrado avanzado por estado, aplicación y prioridad.
- **Sistema de Comentarios:** Seguimiento cronológico de interacciones por ticket.
- **Reportes Analíticos:**
  - **MTTR (Mean Time To Resolve):** Tiempo promedio de resolución por aplicación.
  - **Top Incidentes:** Las 3 aplicaciones con más reportes en los últimos 30 días.
  - **Dashboard:** Resumen ejecutivo de estados.
- **Arquitectura Limpia:** Separación clara entre controladores, servicios y repositorios.
- **Robustez:** Middleware global para manejo de excepciones y logging detallado.

---

## 🛠️ Requisitos e Instalación

### Requisitos Previos
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (o LocalDB)
- [Entity Framework Core Tools](https://learn.microsoft.com/en-us/ef/core/cli/dotnet) (`dotnet ef`)

### Configuración de la Base de Datos

1. **Clonar el repositorio:**
   ```bash
   git clone <url-del-repo>
   cd Altamarina
   ```

2. **Configurar la cadena de conexión:**
   Edita `Altamarina/appsettings.json` y ajusta la sección `ConnectionStrings`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ALTAMARINA;Trusted_Connection=True;MultipleActiveResultSets=true"
   }
   ```

3. **Aplicar Migraciones e Inicializar:**
   ```bash
   cd Altamarina
   dotnet ef database update
   ```

---

## 🗄️ Scripts de Base de Datos (Manual)

# Creacion de base de datos

```sql
 CREATE DATABASE ALTAMARINA;
GO
```

Si prefieres ejecutar los scripts SQL manualmente, utiliza los siguientes:

### DDL - Creación de Tablas
```sql
CREATE TABLE [roles] (
    [id] INT IDENTITY(1,1) PRIMARY KEY,
    [rol] NVARCHAR(100) NOT NULL
);

CREATE TABLE [usuarios] (
    [id] INT IDENTITY(1,1) PRIMARY KEY,
    [nombre] NVARCHAR(100) NOT NULL,
    [rol_id] INT NOT NULL,
    [activo] BIT DEFAULT 1,
    [creado_en] DATETIME2 NOT NULL,
    CONSTRAINT [FK_usuarios_roles] FOREIGN KEY ([rol_id]) REFERENCES [roles]([id])
);

CREATE TABLE [tickets] (
    [id] INT IDENTITY(1,1) PRIMARY KEY,
    [titulo] NVARCHAR(100) NOT NULL,
    [descripcion] NVARCHAR(MAX),
    [tipo] NVARCHAR(15) NOT NULL,
    [aplicacion] NVARCHAR(100) NOT NULL,
    [prioridad] INT NOT NULL,
    [estado] NVARCHAR(15) NOT NULL,
    [creado_en] DATETIME2 NOT NULL,
    [actualizado_en] DATETIME2 NOT NULL,
    [creado_por] INT NOT NULL,
    [asignado_a] INT,
    CONSTRAINT [FK_tickets_usuarios_creador] FOREIGN KEY ([creado_por]) REFERENCES [usuarios]([id]),
    CONSTRAINT [FK_tickets_usuarios_asignado] FOREIGN KEY ([asignado_a]) REFERENCES [usuarios]([id])
);

CREATE TABLE [comentarios] (
    [id] INT IDENTITY(1,1) PRIMARY KEY,
    [ticket_id] INT NOT NULL,
    [creado_por] INT NOT NULL,
    [comentario] NVARCHAR(MAX) NOT NULL,
    [creado_en] DATETIME2 NOT NULL,
    CONSTRAINT [FK_comentarios_tickets] FOREIGN KEY ([ticket_id]) REFERENCES [tickets]([id]) ON DELETE CASCADE,
    CONSTRAINT [FK_comentarios_usuarios] FOREIGN KEY ([creado_por]) REFERENCES [usuarios]([id])
);
```

### DML - Inicialización de Datos (Seed)
```sql
INSERT INTO [roles] ([rol]) VALUES ('Admin'), ('Agent'), ('User');

INSERT INTO [usuarios] ([nombre], [rol_id], [activo], [creado_en]) 
VALUES 
('Admin Altamarina', 1, 1, GETDATE()),
('Soporte Tecnico', 2, 1, GETDATE()),
('Usuario Final', 3, 1, GETDATE());

INSERT INTO [tickets] ([titulo], [descripcion], [tipo], [aplicacion], [prioridad], [estado], [creado_en], [actualizado_en], [creado_por], [asignado_a])
VALUES 
('Error en Login', 'No permite ingresar con credenciales validas', 'incidente', 'ERP', 1, 'abierto', GETDATE(), GETDATE(), 3, 2),
('Solicitud de Accesos', 'Requiero acceso al modulo de reportes', 'solicitud', 'CRM', 3, 'en_progreso', GETDATE(), GETDATE(), 3, 1);

INSERT INTO [comentarios] ([ticket_id], [creado_por], [comentario], [creado_en])
VALUES 
(1, 2, 'Estamos revisando los logs del servidor.', GETDATE()),
(2, 1, 'Solicitud aprobada, procediendo con la configuracion.', GETDATE());
```

---

## 🛣️ Endpoints de la API

### Tickets
- `GET /api/tickets` - Listar todos los tickets (con filtros de estado, app, prioridad).
- `GET /api/tickets/{id}` - Obtener detalle de un ticket.
- `POST /api/tickets` - Crear un nuevo ticket.
- `PUT /api/tickets/{id}` - Actualizar información del ticket.
- `PATCH /api/tickets/{id}/status` - Cambiar el estado del ticket (Regla: no cerrar si no está resuelto).
- `DELETE /api/tickets/{id}` - Eliminar un ticket.

### Comentarios
- `POST /api/tickets/{id}/comments` - Agregar un comentario a un ticket.
- `GET /api/tickets/{id}/comments` - Obtener el hilo de comentarios de un ticket.

### Reportes
- `GET /api/reportes/mttr` - Tiempo promedio de resolución por aplicación.
- `GET /api/reportes/top3-aplicaciones` - Aplicaciones con más incidentes (últimos 30 días).
- `GET /api/reportes/dashboard` - Resumen de estados de tickets.

---

## 🧪 Ejecución de Pruebas

Para ejecutar las pruebas unitarias:
```bash
dotnet test
```

---

## 📄 Notas de Diseño
- **Inconsistencia de Rutas:** Se recomienda unificar las rutas de comentarios para mayor claridad (ej. usar siempre `/api/tickets/{id}/comments`).
- **Seguridad:** El sistema base está preparado para RBAC mediante la entidad Roles, listo para implementar.
