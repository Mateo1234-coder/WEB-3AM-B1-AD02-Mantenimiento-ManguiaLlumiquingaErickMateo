# Registro de uso de IA

## Herramienta

ChatGPT/Codex se usó como apoyo para interpretar la guía AD02, proponer una estructura MVC de tres capas y generar un primer borrador de código y del script SQL.

## Solicitud usada

“Ayúdame a hacer un proyecto desde cero siguiendo los parámetros del documento AD02 CRUD Mantenimientos y explícame el código paso a paso.”

## Ajustes realizados y revisión

- Se tomó como referencia visual el proyecto propio `TeoAutomotriz (2).zip`: navegación, portada, texto institucional, seis fotos remotas de servicios, estilos y SVG de respaldo. Se adaptaron a las vistas MVC del AD02.
- Se mantuvo el CRUD con MVC, servicio y repositorio ADO.NET. Las listas de placa y tipo de servicio siguen cargándose desde SQL Server.
- Se agregó validación de hora nullable para rechazar el envío sin hora. El script SQL se ajustó para no borrar los datos cuando se vuelve a ejecutar.
- Comprobaciones realizadas: compilación correcta (0 errores y 0 advertencias); formulario con catálogos de SQL Server; registro temporal, edición, rechazo de clave foránea inexistente y eliminación. El registro temporal se retiró al terminar.
- La aplicación carga y consulta el listado desde SQL Server. Antes de entregar, vuelve a iniciar la aplicación y verifica que los registros sigan ahí; prueba también dejar vacía la hora.
- El repositorio de entrega se creó en GitHub como `WEB-3AM-B1-AD02-Mantenimiento-ManguiaLlumiquingaErickMateo`: https://github.com/Mateo1234-coder/WEB-3AM-B1-AD02-Mantenimiento-ManguiaLlumiquingaErickMateo.
- El estudiante debe cambiar textos o estilos que quiera personalizar y practicar cómo Controller llama a Service, Service valida y Repository ejecuta las consultas parametrizadas.

## Recursos externos

- Recurso de referencia propio: `TeoAutomotriz (2).zip` (HTML, CSS e ilustraciones SVG incluidos en ese trabajo).
- Bibliotecas del proyecto: Bootstrap local de la plantilla ASP.NET Core y `Microsoft.Data.SqlClient` para ADO.NET.

Este registro debe actualizarse con el trabajo y las comprobaciones reales del estudiante antes de entregar.
