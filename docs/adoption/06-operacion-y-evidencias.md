# Evidencia, seguimiento y operación de INES

## Método de evaluación

1. Leer [el catálogo](../../registry/controls.json) y la política canónica correspondiente.
2. Identificar método manual, automático o mixto, obligatoriedad y severidad.
3. Revisar cada requisito y condición, con alcance completo o parcial real. Una revisión C900 incluye todas las cláusulas de la política, incluso las no atomizadas.
4. Capturar registros reales de origen: resultados de CI, revisiones, pruebas, decisiones y aprobaciones. Si no hay fuente, E0 no acredita PASS.
5. Inspeccionar fuente, identidad, integridad cuando aplique, independencia, sujeto, revisión, entorno, periodo y limitaciones. Un hash no demuestra autenticidad por sí mismo.
6. Registrar findings y evidence en el mismo assessment conforme a [su esquema](../../schemas/assessment.schema.json). No asignar el estado final manualmente; la herramienta lo deriva.

| Nivel | Criterio mínimo |
|---|---|
| E0 | Declaración sin comprobación, insuficiente para PASS |
| E1 | Fuente original inspeccionada, identificada y vinculada al alcance |
| E2 | Fuente independiente y controlada verificada en origen |
| E3 | E2 más evidencia de integridad/autenticidad comprobada según riesgo |

T0/T1: mínimo E1. T2/T3 o control crítico: mínimo E2. E3 si una obligación o contrato lo exige. La prueba de una versión no acredita otra automáticamente.

## Significado de los resultados

- COMPLIANT: control satisfecho con evidencia suficiente y condiciones de alcance.
- NOT_ASSESSED: falta evidencia, evaluación, aplicabilidad resuelta o verificación.
- PARTIALLY_COMPLIANT: hay evidencia de parte o una excepción válida en la agregación, según la política.
- NON_COMPLIANT: incumplimiento confirmado.
- NOT_APPLICABLE: control fuera del conjunto de perfiles aplicables.
- EXCEPTION_ACCEPTED: obligación incumplida y excepción admisible, verificada y vigente; no se transforma en PASS.

La CLI no certifica el producto; evalúa declaraciones estructuradas. No lee automáticamente las pruebas externas, no ejecuta gates del proyecto y no autentica la evidencia externa. Consultar [INES-CNF-001](../../conformance/INES-CNF-001-evaluation.md) para condiciones de agregación y excepciones.

## Continuidad

| Momento | Revisión |
|---|---|
| Cada cambio de alcance | Perfiles, riesgo, requisitos, plan y autorización efectiva |
| Cada PR o entrega según riesgo | Evidencia y gates de la revisión exacta |
| Cambio de entorno | Permisos, configuración, despliegue y comprobaciones afectadas |
| Incidente o hallazgo crítico | Escalado, contención, recuperación y nueva evaluación autorizada |
| Nueva edición INES | Diff del manifiesto, políticas, catálogo y esquemas; aprobación de migración antes de activarla |
| Caducidad de excepción | Reevaluación, remediación o nueva decisión autorizada si se admite |

## Métricas que ayudan a gestionar, no a certificar

- Controles aplicables con evidencia válida / controles aplicables.
- Controles por estado y severidad, diferenciando MUST y SHOULD.
- Brechas críticas abiertas y tiempo hasta mitigación verificada.
- Evidencias obsoletas por revisión, entorno o expiración.
- Excepciones vigentes, próximas a caducar, vencidas o revocadas.
- Gates pendientes y verificaciones no ejecutadas.

Evitar una nota única que oculte fallos críticos o estados desconocidos. Registrar la decisión, las fuentes y el alcance de cada informe.

## Retención y privacidad

Aplicar la política organizativa de clasificación, acceso, retención y borrado. Los informes pueden mostrar referencias sensibles aunque no contengan el archivo original. No almacenar credenciales, datos personales o evidencias de terceros en un repositorio público. Mantener las evidencias originales en repositorios autorizados; en INES se guardan referencias estables, trazabilidad y la constatación de la revisión.
