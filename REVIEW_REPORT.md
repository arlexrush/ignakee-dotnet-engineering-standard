# Informe de revisión de la edición 0.7.0-review

Fecha: 2026-12-22. Revisión de implementación: 0.7.0-review.net10.1. Autoría editorial: propuesta de revisión asistida por IA, pendiente de decisión del mantenedor.

## Cambios realizados y evidencia

| Hallazgo de 0.6 | Resultado de revisión | Artefacto |
|---|---|---|
| Conformidad descrita, sin evaluación reproducible | Especificación de estados, criterios, niveles de evidencia, agregación y excepciones. Evaluador de declaraciones probado con datos sintéticos. | INES-CNF-001, conformance/dotnet/, tests/verification.txt |
| Versiones mezcladas y autoridad ambigua | Edición fijada, IDs, estados, fuentes, hash y compatibilidad declarada. Resúmenes históricamente duplicados pasan a informativos. | architecture.md, manifiesto |
| Obligaciones sin identificación granular uniforme | Catálogo de 199 controles (141 específicos y 58 revisiones integrales), con referencia, perfil, método, severidad, evidencia y criterio. | registry/controls.json |
| Procesos repetidos | 178 instancias de seis bloques iguales centralizadas en una política común, con referencias desde los documentos afectados. | INES-GOV-003 |
| Trazabilidad incompleta | Identidad, sujeto, revisión, control, evidencia e informe versionados. | schemas/, INES-CNF-001 |
| Contratos conceptuales | 15 JSON Schemas de referencia, ejemplos y reglas de estados. | schemas/ |
| Permisos ambiguos | Evaluación efectiva de autorización, denegación por defecto y revalidación; esquema de aprobación y decisión. | INES-ACP-003, INES-ACP-001 |
| Estado de tarea mezcla ejecución y verificación | Work state, verification state, delivery state y conformance status separados, con compatibilidad de lectura. | architecture.md, Delivery/Handoff |
| Telemetría sin prueba de origen | Niveles de evidencia y distinción entre observable, capturado, exportado, evidenciado. | INES-OBS-001, INES-AUD-001 |
| Interoperabilidad sin ensayos reales | Contrato de adaptador, matriz de compatibilidad y 14 escenarios de aceptación. | INES-ADP-001 |
| Conservación de fuentes | 57 documentos originales mapeados a la edición; 4 resúmenes informativos, 1 alias de ruta; original íntegro con SHA-256. | history/, manifest.json |

## Verificación local realizada

41 pruebas de la suite xUnit, todas exitosas en .NET 10 (SDK 10.0.100, runtime 10.0.0). Los ejemplos sintéticos producen NOT_ASSESSED, COMPLIANT y NON_COMPLIANT según las entradas. El evaluador no autentica evidencias de terceros ni ejecuta operaciones protegidas. La validación incluye detección de IDs duplicados, hashes de políticas, registros y esquemas, y controles sin fuente.

La biblioteca C# y la CLI reemplazan íntegramente los componentes ejecutables y las pruebas anteriores. Los 199 controles, los 15 esquemas JSON y los 62 documentos de política conservan su contenido y sus identificadores. Los tres informes sintéticos de la implementación anterior coincidieron semánticamente con los generados por .NET, antes de registrar la nueva revisión de implementación. Tras actualizar el manifiesto, se modificó únicamente manifest_digest en los informes esperados. Se añadió validación de propiedades JSON duplicadas, integridad de esquemas y fechas inválidas. Los hashes verifican consistencia local, no autenticidad. Las fechas deben usar una zona explícita y ser representables por DateTimeOffset.

No se ejecutaron pilotos sobre aplicaciones .NET de terceros, servicios de agentes comerciales, MCP externo ni CI productivo. No se verificaron de nuevo los enlaces ni casos de estudio externos del documento de origen. Se conserva explícitamente su procedencia y sus reservas. No se realizó una revisión legal ni certificación.

## Decisiones para ratificar

- Aceptar los nuevos identificadores y la política de compatibilidad 0.x.
- Ratificar que los controles críticos y las revisiones integrales no admiten una dispensa global. Toda excepción debe vincular la obligación individual y su riesgo.
- Confirmar selección de perfiles y condiciones de incorporación en repositorios.
- Ratificar el evaluador de referencia implementado en C# 14 y .NET 10 por decisión del mantenedor. El contrato normativo sigue siendo independiente de la tecnología de los proyectos.
- Nombrar propietarios, aprobadores y evaluadores, y fijar política de retención por organización.

## Pilotaje de aceptación

1. Seleccionar un proyecto .NET con web-api, data, delivery y agent cuando aplique.
2. Adoptar la edición en rama de revisión con inventario real de capacidades y política de permisos efectivos.
3. Evaluar tareas T0, T1, T2 y T3 en entornos aislados; verificar gates, recuperación, pruebas no ejecutadas y excepciones. Registrar resultados y coste operativo.
4. Implementar y probar dos adaptadores independientes mediante los escenarios INES-ADP-001. Documentar cobertura y diferencias de plataforma.
5. Revisar falsos positivos y negativos, controles no aplicables y sobrecarga documental, ajustar el catálogo y repetir la suite.
6. Ratificar la edición mediante decisión del mantenedor, sin confundir aprobación editorial con homologación técnica.

## Trayectoria posterior

0.7.0-review: esta distribución y revisión. 0.8: ampliar atomización de requisitos y conectores de evidencias sin perder revisión humana. 0.9: interoperabilidad real, pilotos y pruebas externas. 1.0: publicación aprobada, criterios de conformidad estables, implementaciones verificadas y política de mantenimiento.
