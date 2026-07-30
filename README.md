# 🛒 Aplicación de Catálogo de Artículos

Esta es una aplicación de escritorio desarrollada en **C#** con **Windows Forms** y conexión a **Base de Datos** mediante **SQL**, 
orientada a la gestión y navegación de un catálogo de productos.

---

## 📌 Funcionalidades Principales

- **Listado de Productos:** Muestra en tiempo real los artículos cargados en la base de datos.
- **Detalle de Artículos:** Permite visualizar características, marcas y categorías.
- **Búsqueda y Filtros:** Filtro rápido y dinámico de productos por categoría, marca o texto.
- **Gestión de Datos (CRUD):** Lógica para la administración de artículos.

---

## 🚀 Estado del Proyecto y Próximas Mejoras (En Construcción)

El proyecto se encuentra actualmente **en proceso de desarrollo activo**. Se está trabajando en ampliar tanto el volumen de datos como 
las capacidades operativas de la aplicación para convertirla en un sistema de gestión completo.

### 🛠️ Funcionalidades e innovaciones planificadas:
- [ ] **Ampliación de la Base de Datos:** Incorporación de un catálogo más extenso y variado de productos para pruebas de rendimiento a
      mayor escala.
- [ ] **Gestión completa de productos (CRUD):**
  - Permiso para **Agregar** nuevos artículos a la BBDD desde la interfaz.
  - Funcionalidad para **Modificar** datos de productos existentes (precio, descripción, categoría, marca).
  - Opción para **Eliminar / Dar de baja** artículos del catálogo.
- [ ] **Mejoras de UX/UI:** Optimización de la interfaz de usuario en Windows Forms y validaciones adicionales en formularios.

---

## 🛠️ Tecnologías y Herramientas

- **Lenguaje:** C# (.NET)
- **Interfaz Gráfica:** Windows Forms (WinForms)
- **Base de Datos:** Microsoft SQL Server
- **Acceso a Datos:** ADO.NET (Capa de datos y clases de negocio)
- **IDE:** Visual Studio Community

---

## 🏗️ Arquitectura del Proyecto

El proyecto está estructurado aplicando buenas prácticas de programación en capas:
- **Capa de Presentación:** Formularios (`Form1.cs`, etc.) para la interacción con el usuario.
- **Capa de Negocio:** Clases de lógica (`ArticuloNegocio.cs`, etc.).
- **Capa de Datos:** Clase de conexión e interacción con SQL Server (`AccesoDatos.cs`).
- **Dominio / Entidades:** Modelos del sistema (`Articulo.cs`, `Categoria.cs`).

---

## ✍️ Autora

**Selva López Olivera**  
* Estudiante de la Tecnicatura Universitaria en Programación (UTN FRGP)  
* LinkedIn: [m-lopezolivera](https://www.linkedin.com/in/selva-macarena-lopez-814b69297)  
* GitHub: [@S-LopezOlivera](https://github.com/S-LopezOlivera)
