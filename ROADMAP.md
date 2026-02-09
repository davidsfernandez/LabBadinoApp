# Roadmap de Desarrollo - Laboratorio Veterinario Badino

## 0. Análisis y Arquitectura
- [x] **Tecnología:** ASP.NET Core 8 (Razor Pages)
- [x] **Base de Datos:** MySQL 8.4 (Docker)
- [x] **ORM:** Entity Framework Core
- [x] **Estilo:** Bootstrap 5 (Medical Dashboard Look)
- [x] **Autenticación:** Cookie Auth simple (Tabla Usuario propia)
- [x] **Definición de MVP:** Ver `MVP_DEFINITION.md`

## 1. Fase de Infraestructura y Datos (EN PROGRESO)
- [ ] **Configuración de Base de Datos**
    - [x] Crear `docker-compose.yml` para MySQL.
    - [ ] Configurar `appsettings.json` con Connection String (Actualizar credenciales).
- [ ] **Definición del Dominio (Entidades)**
    - [ ] Crear Modelos: `Usuario`, `Rol`, `Clinica`, `Paciente`, `SolicitudRetiro`, `Estudio`.
    - [ ] Configurar `AppDbContext`.
    - [ ] Ejecutar Migraciones.

## 2. Fase de Autenticación y Seguridad
- [ ] **Sistema de Login**
    - [ ] Servicio de Usuarios (Seed Data).
    - [ ] Página de Login (Diseño limpio).
    - [ ] Lógica de Auth (Cookies).

## 3. Fase UI Base (Look & Feel)
- [ ] **Layout Principal**
    - [ ] Sidebar Navigation (Responsive).
    - [ ] Navbar Superior.
    - [ ] Integración de Bootstrap Icons.
    - [ ] Archivo `site.css` con variables CSS personalizadas.

## 4. Módulo de Logística (MVP Core)
- [ ] **Solicitud (Vet):** Formulario de alta de retiro.
- [ ] **Listado (Chofer/Admin):** Grilla de pendientes con acciones.

## 5. Módulo de Resultados (MVP Core)
- [ ] **Gestión Pacientes/Estudios:** Tablas básicas.
- [ ] **Subida/Descarga:** Simulación de manejo de archivos.