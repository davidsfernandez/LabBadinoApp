# Roadmap de Desarrollo - Laboratorio Veterinario Badino

## 0. Análisis y Arquitectura
- **Tecnología:** ASP.NET Core 8 (Razor Pages)
- **Base de Datos:** MySQL 8.4 (Docker)
- **ORM:** Entity Framework Core
- **Estilo:** Bootstrap 5 (Medical Dashboard Look)
- **Autenticación:** Cookie Auth simple (Tabla Usuario propia)

## 1. Fase de Infraestructura y Datos
- [ ] **Configuración de Base de Datos**
    - Crear `docker-compose.yml` para MySQL.
    - Configurar `appsettings.json` con Connection String.
- [ ] **Definición del Dominio (Entidades)**
    - Creación de modelos: `Usuario`, `Rol` (Enum), `Clinica`, `Paciente`, `SolicitudRetiro`, `Muestra`.
    - Configuración de `AppDbContext` y relaciones (EF Core).
    - Ejecutar Migraciones iniciales.

## 2. Fase de Autenticación y Seguridad
- [ ] **Sistema de Login**
    - Crear página de Login.
    - Implementar lógica de autenticación con `HttpContext.SignInAsync`.
    - Configurar políticas de autorización (Roles: Admin, Clinica, Logistica).
    - **Seed Data:** Crear usuarios iniciales para pruebas (Admin, Vet, Chofer).

## 3. Módulo de Logística (Prioridad Alta)
- [ ] **Solicitud de Retiros (Portal Clínica)**
    - Formulario para solicitar retiro (Urgencia, Franja Horaria, Tipo Muestra).
- [ ] **Gestión de Retiros (Admin/Chofer)**
    - Listado de solicitudes pendientes.
    - Acción para marcar como "Recolectado".
    - Visualización de historial de logística.

## 4. Módulo de Pacientes y Muestras (Core Lab)
- [ ] **Gestión de Clínicas (Admin)**
    - CRUD de Clínicas Veterinarias.
- [ ] **Gestión de Pacientes**
    - Alta de pacientes (desde Clínica o Lab).
    - Historial de pacientes.
- [ ] **Gestión de Muestras**
    - Ingreso de muestras (Recepción).
    - Seguimiento de estados (Ingresada -> En Proceso -> Finalizada).

## 5. Módulo de Resultados e Informes
- [ ] **Carga de Resultados (Lab)**
    - Formulario para ingresar resultados o adjuntar archivos.
    - Generación de PDF (o simulación para MVP).
- [ ] **Consulta de Resultados (Portal Clínica)**
    - Visualización de estudios finalizados.
    - Descarga de informes.

## 6. UI/UX y Refinamiento Visual
- [ ] **Diseño General**
    - Implementar Layout con Sidebar/Navbar profesional.
    - Aplicar estilos Bootstrap 5 (Cards, Shadows, Badges).
- [ ] **Dashboards por Rol**
    - **Admin:** Resumen global.
    - **Clínica:** Mis solicitudes y resultados recientes.
    - **Logística:** Ruta del día.
