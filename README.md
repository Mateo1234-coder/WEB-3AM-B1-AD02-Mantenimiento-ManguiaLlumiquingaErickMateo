# AD02 - Mantenimientos de vehículos

Proyecto de práctica para Programación Web 1. Permite registrar, consultar, actualizar y eliminar solicitudes de mantenimiento. Está separado en presentación (MVC), negocio (servicio) y datos (repositorio ADO.NET).

La interfaz toma como referencia el diseño y los recursos visuales del proyecto académico TeoAutomotriz: colores, estructura de navegación e ilustraciones SVG. El frontend fue adaptado a las vistas MVC de esta actividad; el login simulado y el almacenamiento local del proyecto anterior no se usan.

## Requisitos

- Visual Studio 2022 o .NET 8 SDK.
- SQL Server Express y SQL Server Management Studio (o Azure Data Studio).

## Preparar la base de datos

1. Abre `SQL/CrearBaseDatos.sql` en SQL Server Management Studio.
2. Ejecuta el script. Crea `TallerMecanicoAD02`, las tres tablas relacionadas y cinco vehículos y tipos de mantenimiento de ejemplo.
3. Si tu instancia de SQL Server tiene otro nombre, cambia `Server` en `appsettings.json`. El valor inicial usa `.SQLEXPRESS` y autenticación de Windows.

## Ejecutar

1. Abre `AD02Mantenimientos.csproj` en Visual Studio.
2. Espera a que NuGet restaure `Microsoft.Data.SqlClient`.
3. Comprueba que la cadena de conexión en `appsettings.json` corresponda a tu SQL Server.
4. Ejecuta el proyecto con F5. La página inicial abre el listado de mantenimientos.

## Estructura

- `Controllers`: recibe las solicitudes de la página y llama al servicio.
- `Views`: páginas Razor (`.cshtml`) para el listado y formulario.
- `Models`: datos del mantenimiento y validaciones.
- `Services`: reglas de negocio y validación de las claves foráneas.
- `Data`: repositorio ADO.NET; usa parámetros SQL para insertar, editar, buscar y borrar.
- `SQL/CrearBaseDatos.sql`: esquema y catálogos de ejemplo.
- `wwwroot/images`: ilustraciones SVG locales para cuando no cargue una foto remota.
- `wwwroot/css/teoautomotriz.css`: estilos del proyecto anterior adaptados al listado y al formulario MVC.

## Imágenes del sitio automotriz

Se conservaron las fotografías que ya usaba TeoAutomotriz. Requieren conexión a internet; si una URL no carga, la vista usa el SVG local del servicio.

- Portada: [Unsplash](https://images.unsplash.com/photo-1486262715619-67b85e0b08d3?auto=format&fit=crop&w=1800&q=85).
- Cambio de aceite: [Squarespace](https://images.squarespace-cdn.com/content/v1/66cf56b09e9f0b067cd80a96/19802a7c-9c86-4372-ada0-7a989149ba55/Untitled-1%2Bcopy.jpg?format=1500w).
- Frenos y diagnóstico: [Wix](https://static.wixstatic.com/media/11062b_57ba832f5a76408791eebce94221efbd~mv2.jpg/v1/fill/w_900%2Ch_600%2Cal_c%2Cq_85%2Cusm_0.66_1.00_0.01%2Cenc_avif%2Cquality_auto/11062b_57ba832f5a76408791eebce94221efbd~mv2.jpg) y [Wix](https://static.wixstatic.com/media/11062b_a9c4f4f1e3c64af083c01811a62930e7~mv2.jpg/v1/fill/w_640%2Ch_462%2Cal_c%2Cq_80%2Cusm_0.66_1.00_0.01%2Cenc_avif%2Cquality_auto/11062b_a9c4f4f1e3c64af083c01811a62930e7~mv2.jpg).
- Alineación: [Wix](https://static.wixstatic.com/media/c86304_08b82cbb1c344165b48b1f7dda77c9d1~mv2.jpg/v1/fill/w_1920%2Ch_1281%2Cal_c%2Cq_90%2Cusm_0.66_1.00_0.01%2Cenc_avif%2Cquality_auto/c86304_08b82cbb1c344165b48b1f7dda77c9d1~mv2.jpg).
- Electricidad: [Lirp](https://lirp.cdn-website.com/4d7e77fb/dms3rep/multi/opt/auto%2Brepair%2Bmartinsville%2Bva-1920w.jpg).
- Aire acondicionado: [ArabWheels](https://static.arabwheels.ae/2026/06/02141511/ChatGPTImageJun2202602_11_37P-2.jpeg).

## Verificación

- Compilación del proyecto: correcta, sin errores ni advertencias.
- En el formulario se comprobaron placas y servicios cargados desde SQL Server.
- Se registró, editó y eliminó un mantenimiento temporal; el registro temporal se retiró al terminar.
- Se envió una clave foránea inexistente y el servidor mostró el mensaje de validación, sin guardar el registro.
- La confirmación de borrado está implementada en el formulario del listado.
- La hora ahora es nullable en el modelo para que el servidor pueda detectar cuando se envía vacía.

Antes de la sustentación, repite en tu equipo la prueba de reiniciar la aplicación y revisar que los registros continúan en SQL Server. Prueba también dejar la hora vacía y confirma que el formulario la rechaza.

## Antes de entregar

Repositorio GitHub de AD02: [WEB-3AM-B1-AD02-Mantenimiento-ManguiaLlumiquingaErickMateo](https://github.com/Mateo1234-coder/WEB-3AM-B1-AD02-Mantenimiento-ManguiaLlumiquingaErickMateo). Revisa `REGISTRO_IA.md` y agrega qué aprendiste y cómo explicarías las capas del proyecto durante la sustentación.
