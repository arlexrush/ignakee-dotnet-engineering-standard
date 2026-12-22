# Contribuir a INES

Este repositorio contiene una propuesta de estándar y su implementación de referencia. Los cambios se revisan mediante ramas y pull requests.

1. Identifica si el cambio es de documentación informativa, política, contrato JSON, catálogo, implementación o adaptador.
2. Para cambios informativos, mantén los identificadores y hashes de la edición normativa. Para cambios normativos, analiza impacto y compatibilidad, actualiza el manifiesto y revisa pruebas y migración; no modificar automáticamente una adopción existente.
3. Ejecuta las instrucciones de compilación y pruebas de [README](README.md) desde una copia limpia. No incluir binarios, cachés ni evidencias privadas.
4. Vincula los cambios con requisitos y resultados verificables. No describir pruebas no ejecutadas como exitosas.
5. Presenta PR con alcance, riesgos, limitaciones, compatibilidad y responsable de revisión.

El registro de obligaciones, los esquemas JSON y las políticas se mantienen como contratos independientes de cualquier implementación. La referencia C# debe conservar su semántica y códigos de salida si el cambio no modifica la versión de contrato.

No hay declaración de licencia de redistribución general en esta propuesta. La visibilidad pública del repositorio no implica una licencia abierta. El propietario debe aprobar una licencia explícita antes de declarar permisos de reutilización más allá de los autorizados.
