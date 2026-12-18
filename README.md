# Autolavado

Sistema de escritorio para gestionar un autolavado: clientes, vehículos, servicios, empleados y trabajos realizados, con el total recaudado en el día.

Proyecto Final – E.E.S.T. Nº 1 · Proyecto, diseño e implementación de sistemas computacionales · 7.º 6.ª Programación · Ciclo lectivo 2026.

## Tecnologías

- C# con Windows Forms (.NET 10), programación orientada a objetos
- MySQL Community o MariaDB (administrable con DBeaver Community)
- Patrón **MVC**: cada funcionalidad tiene su modelo, su vista y su controlador
- Paquete NuGet: `MySqlConnector`

## Estructura

| Carpeta | Contenido |
|---|---|
| `Models/` | Clases de dominio: `Cliente`, `Vehiculo`, `Servicio`, `Empleado`, `Trabajo`, `Usuario`, `EstadoTrabajo` |
| `Views/` | Formularios: `FrmClientes`, `FrmVehiculos`, `FrmServicios`, `FrmEmpleados`, `FrmTrabajos`, `FrmLogin` |
| `Controllers/` | Lógica y acceso a datos de cada entidad |
| `Data/` | `Conexion`: conexión a la base de datos |
| `Utils/` | `Validador` (validaciones), `Mensajes` (cuadros de diálogo) y `Sesion` (usuario actual) |
| `Database/` | Scripts SQL |

## Cómo ejecutarlo

1. Instalá el SDK de **.NET 10** y un servidor **MySQL o MariaDB** (por ejemplo desde Laragon o XAMPP).
2. Creá la base ejecutando `Database/autolavado.sql` como script (desde DBeaver: Ctrl+A y Alt+X). Crea las tablas y carga datos de ejemplo; **si ya existe una base `autolavado`, la borra y la vuelve a crear**.
3. Si tu base tiene usuario o contraseña distintos, editá `appsettings.json`:
   ```json
   { "ConnectionStrings": { "Autolavado": "Server=localhost;Port=3306;Database=autolavado;Uid=root;Pwd=;" } }
   ```
   También se puede usar la variable de entorno `AUTOLAVADO_CONNECTION`, que tiene prioridad.
4. Abrí `Autolavado.slnx` en Visual Studio y ejecutá, o desde la carpeta del proyecto: `dotnet run`.

## Inicio de sesión

La primera vez que se abre el programa (cuando todavía no hay usuarios) pide crear el **usuario administrador**: usuario de 3 a 30 caracteres y contraseña de al menos 8 con letras y números. Desde ahí, cada vez que se abre pide usuario y contraseña. Las contraseñas se guardan con hash PBKDF2-SHA256 y sal aleatoria, nunca en texto plano. Después de 5 intentos fallidos el programa se cierra. El menú principal tiene un botón para cerrar sesión.

Si olvidaste la contraseña, borrá el usuario desde la base (`DELETE FROM usuario;`) y la próxima vez se vuelve a pedir crear uno.

## Funcionalidades

- ABM de clientes, vehículos, servicios, empleados y trabajos.
- Al elegir un servicio en un trabajo se completa su precio (se puede ajustar); el precio queda guardado en el trabajo, así que cambiar el precio del servicio no modifica el historial.
- Cada trabajo está **Pendiente** o **Terminado**. Al terminarlo se guarda la fecha de finalización.
- **Recaudado hoy**: suma de los trabajos terminados en el día.

## Validaciones

- Nombre y apellido: solo letras, al menos dos palabras. Teléfono: 10 dígitos, único por cliente y por empleado.
- Patente: formato argentino `AB123CD` o `ABC123`, única.
- Precio: mayor a 0, hasta 2 decimales; acepta `1500`, `1500,50`, `1500.50` y `1.500,50`.
- Nombre de servicio: único.
- No se puede eliminar un registro que esté en uso (por ejemplo, un cliente con vehículos).
- Los errores de la base se muestran con mensajes claros.

## Documentación

Estudio de factibilidad, requerimientos de software y hardware, MER con pasaje a tablas, modelo relacional, diagrama de clases y manual de usuario: ver el PDF único de este repositorio.
