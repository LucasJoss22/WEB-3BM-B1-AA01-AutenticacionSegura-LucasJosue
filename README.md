# Módulo Integral de Autenticación y Seguridad - Mantenimiento Automotriz

**Institución:** Instituto Superior Tecnológico Cordillera  
**Carrera:** Desarrollo de Software  
**Asignatura:** Programación Web I (Presencial)  
**Actividad:** AA01 - Actividad Autónoma 1  
**Bimestre:** Primer Bimestre (B1)  

---

## 1. Descripción del Proyecto
Este proyecto implementa un módulo real, integral y robusto de identidad, autenticación, autorización por roles y recuperación de cuenta con envío de correo electrónico real para un sistema de **Mantenimiento y Taller Mecánico Automotriz**, bajo una **arquitectura lógica de tres capas** y persistencia en **Microsoft SQL Server**.

---

## 2. Arquitectura de Tres Capas

La solución está organizada en tres proyectos desacoplados con responsabilidades estrictas:

```
AutenticacionSegura/
├── src/
│   ├── AutenticacionSegura.Data/        # CAPA DE DATOS (EF Core, Identity, Migraciones, Seeding)
│   ├── AutenticacionSegura.Business/    # CAPA DE NEGOCIO (Servicios, Interfaces, DTOs, MailKit)
│   └── AutenticacionSegura.Web/         # CAPA DE PRESENTACIÓN (ASP.NET Core MVC, Razor, ViewModels)
├── script_creacion_bd.sql               # Script SQL generado para restaurar la BD
├── AutenticacionSegura.slnx             # Solución de .NET
└── README.md                            # Guía técnica de ejecución y configuración
```

| Capa / Componente | Responsabilidad | Tecnologías |
| :--- | :--- | :--- |
| **Presentación** (`Web`) | Controladores MVC, Vistas Razor, formularios interactivos, validaciones visibles del lado del cliente y servidor, navegación dinámica según rol y protección Anti-Forgery Token. | ASP.NET Core MVC, Razor Views, Bootstrap 5, Bootstrap Icons. |
| **Negocio** (`Business`) | Reglas de validación, servicios de autenticación (`IAuthService`), gestión y autorización de usuarios (`IUserService`), reglas de protección del último administrador y despacho de correos (`IEmailService`). | C#, Identity Abstractions, MailKit, MimeKit. |
| **Datos** (`Data`) | Mapeo objeto-relacional, persistencia en SQL Server, contexto de base de datos (`ApplicationDbContext`), migraciones de EF Core y sembrado de datos inicial (`DbInitializer`). | Entity Framework Core, SQL Server, ASP.NET Core Identity. |
| **Seguridad Transversal** | Gestión de contraseñas seguras (PBKDF2 con sal e iteraciones), cookies seguras (`HttpOnly`, `SameSite=Lax`, `SecurePolicy=Always`), bloqueo temporal por fuerza bruta y autorización mediante `[Authorize(Roles = "...")]`. | ASP.NET Core Identity, Cookie Authentication. |
| **Infraestructura de Correo** | Envío de correos HTML reales con tokens dinámicos cifrados de vencimiento limitado (2 horas). | MailKit (SMTP seguro con TLS/SSL). |

---

## 3. Cuentas de Prueba Preconfiguradas (Data Seeding)

Al iniciar el sistema por primera vez, el sembrado automático inicializa la base de datos con los roles y las siguientes cuentas de prueba:

| Rol | Correo Electrónico | Contraseña Inicial | Alcance y Permisos |
| :--- | :--- | :--- | :--- |
| **Administrador** | `admin@taller.com` | `Admin123*!` | Acceso completo, gestión de usuarios, activación/desactivación de cuentas, cambio de roles y visualización de auditoría. |
| **Cliente** | `cliente@taller.com` | `Cliente123*!` | Acceso al área personal, consulta de perfil y cambio de contraseña. Al intentar ingresar a URLs administrativas (`/Admin`) el servidor devuelve **403 Acceso Denegado**. |

---

## 4. Requisitos Previos e Instalación

### Requisitos:
* **.NET SDK** (.NET 8.0, 9.0 o 10.0 instalado).
* **SQL Server** (LocalDB `(localdb)\mssqllocaldb` o SQL Server Express / Developer).

### Pasos de ejecución:
1. Clonar el repositorio:
   ```bash
   git clone <URL_DEL_REPOSITORIO>
   cd <CARPETA_DEL_REPOSITORIO>
   ```

2. Restaurar dependencias:
   ```bash
   dotnet restore
   ```

3. **Base de Datos (opción automática):**  
   Al arrancar la aplicación Web, Entity Framework Core aplica automáticamente las migraciones pendientes y ejecuta el *Seeding* de roles y usuarios iniciales.
   
   *(Opcional: Si prefiere crear la base de datos de manera manual, ejecute el script `script_creacion_bd.sql` en SQL Server Management Studio)*.

4. Compilar y ejecutar el proyecto Web:
   ```bash
   dotnet run --project src/AutenticacionSegura.Web
   ```
   Abrir en el navegador la URL indicada en la consola (por ejemplo: `https://localhost:5001` o `http://localhost:5211`).

---

## 5. Configuración del Servicio de Correo Real (User Secrets)

Por estrictas normas de seguridad (requisito de la rúbrica), **las contraseñas y credenciales SMTP NO están en el repositorio ni en appsettings**.

Para configurar el envío de correos reales (por ejemplo, con **Gmail** o cualquier servidor SMTP):

1. Posicionarse en la carpeta del proyecto Web:
   ```bash
   cd src/AutenticacionSegura.Web
   ```

2. Inicializar y configurar los secretos de usuario:
   ```bash
   dotnet user-secrets init
   dotnet user-secrets set "EmailSettings:SenderEmail" "tu_correo@gmail.com"
   dotnet user-secrets set "EmailSettings:Username" "tu_correo@gmail.com"
   dotnet user-secrets set "EmailSettings:Password" "tu_contraseña_de_aplicacion_16_caracteres"
   dotnet user-secrets set "EmailSettings:SmtpServer" "smtp.gmail.com"
   dotnet user-secrets set "EmailSettings:SmtpPort" "587"
   dotnet user-secrets set "EmailSettings:EnableSsl" "true"
   ```

> **Nota para Gmail:** Debe generar una *Contraseña de Aplicación* desde [Google Account Security](https://myaccount.google.com/security) (con verificación en 2 pasos activada) y usar ese código de 16 letras como valor en `EmailSettings:Password`.

---

## 6. Matriz de Cumplimiento de Casos de Prueba (Rúbrica AA01)

| N.º | Caso de Prueba | Procedimiento | Resultado Verificable |
| :---: | :--- | :--- | :--- |
| **1** | **Registrar Cliente válido** | Ir a `/Account/Register`, llenar nombre, correo nuevo y contraseña que cumpla políticas. | Usuario creado en SQL Server con rol `Cliente` de forma exclusiva. |
| **2** | **Correo duplicado / clave inválida** | Intentar registrar un correo existente (`cliente@taller.com`) o una clave de 4 caracteres. | Registro rechazado; se muestran los mensajes de validación correspondientes en el formulario. |
| **3** | **Login válido y Logout** | Iniciar sesión con `cliente@taller.com`; luego pulsar *Cerrar Sesión*. | Entra a vistas autorizadas; tras el logout, la cookie se invalida y no se puede volver a entrar sin credenciales. |
| **4** | **Contraseñas erróneas repetidas** | Ingresar 5 veces consecutivas contraseñas incorrectas en `/Account/Login`. | Se activa el bloqueo temporal (*Lockout* por 10 minutos) y muestra mensaje informativo. |
| **5** | **Recuperación por correo real** | Ir a `/Account/ForgotPassword` e ingresar un correo registrado. | Llega un correo con formato HTML al buzón real con un enlace y token de seguridad con vencimiento. |
| **6** | **Restablecer con token válido** | Hacer clic en el enlace recibido en el correo y definir nueva contraseña. | Contraseña actualizada exitosamente en BD y permite iniciar sesión con ella. |
| **7** | **Token inválido o reutilizado** | Volver a abrir o reutilizar el mismo enlace de restablecimiento. | Operación rechazada: el token queda invalidado de inmediato tras el primer uso. |
| **8** | **Cliente entra a URL Admin** | Estando autenticado como `Cliente`, escribir manualmente en la barra `/Admin`. | El servidor intercepta la petición y presenta la vista `403 - Acceso Denegado`. |
| **9** | **Admin modifica rol o estado** | Iniciar sesión como `admin@taller.com`, entrar a `/Admin` y deshabilitar un usuario o cambiarle el rol. | El estado o rol se actualiza inmediatamente en SQL Server y se aplica al usuario. |
| **10** | **Cliente intenta autoasignarse Admin** | Manipular peticiones POST o intentar llamadas no autorizadas al registro. | Rechazado en el backend; el registro público solo instancia y persiste el rol `Cliente`. |
| **11** | **Cambio de clave con contraseña errónea** | En `/Account/ChangePassword`, ingresar una contraseña actual que no coincide. | Rechazado con validación; la contraseña no se modifica. |
| **12** | **Actualizar página y abrir otra pestaña** | Con sesión iniciada, abrir otra pestaña del navegador en la misma URL. | La sesión se conserva activamente sin pedir credenciales. |
| **13** | **Abrir ventana de incógnito** | Abrir una pestaña en modo incógnito e intentar entrar a `/Account/Profile`. | No hereda la cookie de sesión normal; redirige al login exigiendo autenticación. |
| **14** | **Probar «Recordarme» y cerrar navegador** | Marcar la casilla *Recordarme* al loguearse, cerrar el navegador y volver a abrir. | La cookie persistente respeta la vigencia definida (14 días); el botón *Cerrar Sesión* destruye la cookie. |
