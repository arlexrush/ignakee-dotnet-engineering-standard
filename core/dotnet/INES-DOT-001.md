# INES-DOT-001 | Ingeniería .NET ejecutable

**ID:** INES-DOT-001 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** dotnet

Controles .NET comprobables en CI, no declaraciones de intenciones. La plantilla
`templates/dotnet/Directory.Build.props` es la referencia de arranque.

## Controles

| Control | Requisito | Obligación | Severidad | Método |
|---|---|---|---|---|
| INES-DOT-001-C001 | Analizadores .NET activos y warnings como errores en Release; ninguna supresión global sin justificación registrada. | MUST | MEDIUM | mixed |
| INES-DOT-001-C002 | Nullable reference types habilitado en todo proyecto nuevo; en proyectos iniciados, plan de activación por proyecto sin desactivar avisos. | MUST | MEDIUM | mixed |
| INES-DOT-001-C003 | Límites de arquitectura verificables (capas/módulos) con tests de arquitectura o reglas de analizador; dependencias entre módulos solo por contratos. | SHOULD | MEDIUM | mixed |
| INES-DOT-001-C004 | Migraciones EF Core revisadas, reversibles o con estrategia expand-contract; nunca migración destructiva sin copia y plan de reversión probado. | MUST | HIGH | mixed |
| INES-DOT-001-C005 | Secretos y configuración sensible fuera del repositorio: user-secrets en local, gestor de secretos en entornos, escaneo de secretos en CI. | MUST | HIGH | mixed |
| INES-DOT-001-C006 | Tests deterministas: sin dependencia de reloj, red ni orden de ejecución; datos sintéticos; la suite corre en CI en cada PR. | SHOULD | MEDIUM | mixed |
| INES-DOT-001-C007 | SDK fijado en global.json y dependencias bloqueadas (packages.lock.json) con restauración en modo bloqueado en CI. | SHOULD | LOW | mixed |
| INES-DOT-001-C008 | Async correcto: CancellationToken propagado en operaciones de E/S, sin sync-over-async en rutas de petición. | SHOULD | LOW | manual_review |
| INES-DOT-001-C900 | Revisión integral de esta política. | SHOULD | MEDIUM | manual_review |

## Evidencia

C001, C002, C005 y C007 se evidencian con el job de CI que compila en Release,
ejecuta el escaneo de secretos y restaura en modo bloqueado. C004 exige además
el registro de revisión de la migración. Un job omitido es NOT_RUN, nunca PASS.
