# Cambios 0.6.0 a 0.7.0-review

## Decisiones propuestas

- Retener el enfoque basado en perfiles, riesgo, mínima complejidad y plataformas independientes.
- Fijar identificación canónica, estado editorial y versiones de componentes. Los índices pasan a generarse y las rutas antiguas a mantenerse como alias.
- Llevar los bloques repetidos exactamente a INES-GOV-003. Las políticas especializadas conservan requisitos, evidencias, riesgos y casos.
- Definir aplicabilidad evaluable, excepciones con caducidad y precedencia no ambigua.
- Separar resultados de trabajo, verificación y conformidad. Mantener adaptaciones de lectura del estado anterior.
- Especificar controles críticos y pruebas negativas, contratos validables, un manifiesto de adaptador, un evaluador de referencia y un método de evaluación de evidencias.
- No confundir evidencia declarada con evidencia autenticada ni aceptar un resultado de CI omitido.
- Distinguir conformidad de un proyecto, de una tarea, de una versión de adaptador y de una implementación de evaluador.

## Migración

1. Registrar el hash y versión de la edición 0.6.0 adoptada. No actualizar automáticamente.
2. Revisar el manifiesto y conservar los IDs de las políticas anteriores.
3. Activar perfiles según tecnología real y riesgo. Revisar exclusiones con propietario.
4. Actualizar contratos y mappings de estado mediante una transformación explícita y registrar pérdidas de información. Conservar evidencia histórica; no reetiquetarla como nueva.
5. Crear informes nuevos sobre una revisión inmutable. Los ejemplos no constituyen conformidad real.
6. Ejecutar el piloto, revisar las excepciones y aprobar el cambio de versión con ADR.

## Pendientes de aceptación externa

Revisión de los cambios normativos por mantenedor, pilotos en proyectos reales, pruebas de al menos dos adaptadores independientes, revisión de referencias externas y validación de requisitos legales específicos. Las decisiones propuestas no se presentan como ya aprobadas.

## Revisión de implementación 0.7.0-review.net10.1 (2026-12-22)

- Sustituir el evaluador y su suite por una solución C# 14 / .NET 10, con biblioteca reutilizable, CLI y pruebas xUnit.
- Conservar los 199 controles, 15 esquemas, 62 documentos, estados, reglas de agregación y códigos de salida; no se modifica la edición normativa.
- Fijar dependencias con archivos de bloqueo y verificar los hashes de registros y esquemas antes de la evaluación.
- Rechazar propiedades JSON duplicadas y fechas inválidas; integrar comprobación de calendario con zona horaria explícita.
- Verificar equivalencia de los tres informes sintéticos previos y actualizar la referencia al manifiesto de implementación.
- Retirar el ejecutable anterior, la suite anterior y sus requisitos de instalación del paquete técnico.

## Corrección 0.8 (2026-12-26)

- Calibración del catálogo: MUST 199→56, HIGH 193→28, manual_review 191→85, baseline obligatorio 56→15. Reglas en docs/CALIBRACION-CATALOGO.md; digest del registro actualizado.
- Kits de adopción para repo nuevo e iniciado, plantilla de CI de evidencia y Directory.Build.props .NET con analizadores.

## Corrección 0.8 — evidencia CI, perfil dotnet y licencia (2026-12-26)

- Importador de evidencia real de GitHub Actions (`import-ci`): jobs a registros de evidencia E0-E2 según origen/independencia verificados; skipped/cancelled/ausente = NOT_RUN, fallo = FAIL, sin resultados inventados. Tests xUnit nuevos.
- Perfil dotnet con controles reales INES-DOT-001-C001..C008 y C900 (208 controles, 63 documentos); manifiesto y ejemplos sintéticos actualizados y coherentes.
- Plantilla ejecutable de verificación de adaptadores ADP-T01..T14; adaptadores verificados: 0, sin homologación declarada.
- Licencia propietaria exclusiva del titular (LICENSE). Ratificación y piloto medido quedan como decisiones del mantenedor en docs/DECISIONES-PENDIENTES.md, sin simular.
