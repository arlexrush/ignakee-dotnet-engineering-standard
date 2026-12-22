# Aplicar INES a un proyecto en curso

**Objetivo:** incorporar controles sin imponer una reescritura. Una aplicación .NET 6, 8, 9 o una tecnología distinta puede ser evaluada con la CLI .NET 10 desde una instalación separada. El evaluador no exige migrar el runtime de negocio.

## 1. Establecer línea base

- Seleccionar una revisión Git exacta de desarrollo, un entorno autorizado y el responsable.
- Inventariar módulos, versiones, dependencias, datos, servicios, CI/CD, despliegues y agentes.
- Registrar qué documentación, tests y controles efectivos existen antes de cambiar nada. Preservar evidencia original y señalar lo que no se ha verificado.
- Mapear las obligaciones a las prácticas existentes; no exigir duplicar pipelines, ADR o artefactos si satisfacen el mismo criterio.
- Identificar las políticas C900 y recorrer todas sus cláusulas aplicables con [la plantilla](../../templates/policy-review.md).

## 2. Medir sin bloquear por el diagnóstico

Ejecutar el assessment inicial en modo informativo fuera del flujo de promoción. Las restricciones legales, de plataforma, los gates obligatorios vigentes y los controles efectivos de seguridad siguen aplicando. Si existe un incumplimiento confirmado de seguridad o producción, escalar y contener según el proceso de incidentes.

| Hallazgo | Tratamiento |
|---|---|
| Falta de evidencia | NOT_ASSESSED. Investigar, no declarar éxito ni fallo inventado |
| Verificación de parte del alcance | PARTIALLY_COMPLIANT si la evidencia lo sustenta |
| Incumplimiento confirmado | NON_COMPLIANT. Remediar y probar el nuevo estado |
| Toda la condición no procede | Documentar la razón y revisión. La CLI determina NOT_APPLICABLE por perfil, no por deseo del equipo |
| Excepción elegible | Tramitar aprobación independiente y vencimiento, nunca aplicar a un control crítico |

El resultado informativo no es una autorización para integrar un cambio que falla los gates exigibles.

## 3. Plan de incorporación por iteraciones

| Prioridad orientativa | Ejecución | Criterio |
|---|---|---|
| Inmediata | Hallazgos críticos, acceso efectivo, datos sensibles, incidentes y acciones irreversibles | Contener y escalar; no aceptar excepciones críticas |
| Siguiente iteración | Build reproducible, pruebas, aceptación, trazabilidad de revisiones y revisiones independientes | Evidencias vinculadas a la línea base |
| Iteraciones siguientes | Ajustar arquitectura, contratos, observabilidad, documentación, deuda técnica | Plan por módulos y alcance, sin grandes cambios sin justificación |
| Adopción estable | Revisar los controles obligatorios y activar gates mediante decisión del propietario | Sin obligaciones pendientes para integrar según alcance, excepciones válidas si se admiten, gates y aprobación |

Para cada brecha, registra ID de control, evidencia, severidad, esfuerzo estimado, responsable, fecha objetivo, cambio previsto y prueba de cierre. Usa [el registro](../../templates/adoption/gap-register.md).

## 4. Ejemplo

API ya desarrollada con SQL y CI/CD, sin herramientas de IA. Perfiles baseline, dotnet, web-api, data y delivery. Una revisión independiente verifica el inventario de capacidades, pero el resto de obligaciones sigue pendiente. El [assessment parcial sintético](../../examples/adoption/assessment-in-progress.json) muestra cómo aportar evidencia de un control sin suponer el resto.

Cuando migres a una nueva revisión, conserva el informe anterior y evalúa de nuevo las comprobaciones afectadas. No reutilices referencias de evidencia de otra revisión o entorno como si fueran actuales.
