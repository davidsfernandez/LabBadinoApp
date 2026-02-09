# Definición del MVP y Guía de Estilo UI/UX

## 1. Visión del Producto (MVP)
Entregar una plataforma web funcional que permita el ciclo completo de "Solicitud de Retiro -> Procesamiento -> Entrega de Resultados", con una interfaz que transmita **confianza, limpieza y profesionalismo**.

## 2. Guía de Estilo (UI/UX)
El diseño se basará en **Bootstrap 5** pero con personalizaciones clave para evitar el aspecto "genérico".

### Paleta de Colores (Medical Theme)
- **Primary (Confianza):** `#0d6efd` (Bootstrap Blue) -> Ajustar a un azul médico más profundo: `#2C3E50` (Navy) o `#0056b3`.
- **Secondary/Accent (Sanidad):** `#17a2b8` (Teal) -> Para acciones principales o destacados.
- **Success (Estado OK):** `#198754` -> Usar verde suave.
- **Background:** `#f8f9fa` (Light Gray) para el fondo de la app, `#ffffff` (White) para las tarjetas.

### Tipografía
- Fuente principal: Sistema por defecto de Bootstrap (Segoe UI, Roboto, Helvetica Neue, sans-serif) asegurando buena legibilidad.
- **Encabezados:** Pesos ligeros o semi-bold, no negritas toscas.

### Componentes Clave
1.  **Tarjetas (Cards):**
    - Bordes: `border-0`.
    - Sombras: `shadow-sm` (suave) para elementos estáticos, `shadow` para elementos flotantes/modales.
    - Radio: `rounded-3` o `rounded-4` (bordes más suaves).
2.  **Botones:**
    - `btn-primary` para la acción principal por página.
    - `btn-outline-secondary` para acciones secundarias.
    - Evitar saturación de botones en pantalla.
3.  **Tablas:**
    - `table-hover` para interactividad.
    - Cabeceras claras con fondo ligero.
4.  **Feedback:**
    - Uso de **Badges** (píldoras) para estados: "Pendiente" (Amarillo), "En Camino" (Azul), "Finalizado" (Verde).

### Layout (Estructura)
- **Sidebar Lateral (Izquierda):**
    - Logo del laboratorio arriba.
    - Menú de navegación claro con iconos (Bootstrap Icons).
    - Colapsable en móviles (Offcanvas).
- **Navbar Superior:**
    - Bienvenida al usuario ("Hola, Dr. Juan").
    - Botón de Logout.
    - Notificaciones (opcional MVP).

## 3. Alcance Funcional del MVP (24-48h)

### Módulo A: Seguridad (Base)
- [ ] Login Unificado (email/password).
- [ ] Roles: Admin, Veterinaria, Logística.

### Módulo B: Logística (El dolor principal)
- [ ] **Veterinaria:** Formulario "Solicitar Retiro" (Simple, pocos clicks).
- [ ] **Logística/Chofer:** Lista "Mis Retiros Hoy". Botón "Retirado".
- [ ] **Admin:** Ver todos los pedidos y estados.

### Módulo C: Resultados (El valor principal)
- [ ] **Laboratorio:** Subir PDF de resultado asociado a un Paciente/Veterinaria.
- [ ] **Veterinaria:** Buscador de Pacientes -> Ver lista de estudios -> Descargar PDF.

## 4. Estrategia de Desarrollo
1.  **Setup UI:** Configurar `_Layout` con el Sidebar y estilos base.
2.  **Database:** Crear tablas `Usuarios`, `Retiros`, `Estudios`.
3.  **Feature Logística:** Implementar el flujo de solicitud y cambio de estado.
4.  **Feature Resultados:** Implementar subida y descarga de archivos simulada (o real si da tiempo).
