# INES-STD-001 | Arquitectura de edición y alcance

**ID:** INES-STD-001 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** baseline

INES regula ingeniería de software humana y asistida por agentes. Sus componentes son Core (obligaciones del proyecto), Agent Protocol (conducta y contratos del agente), Adapters (mapeo a controles efectivos de la plataforma) y Conformance (criterios, verificación y reporte). Los perfiles seleccionan controles aplicables y no constituyen una quinta capa ejecutora.

Un proyecto puede ejecutar los controles mediante CI, revisión humana u otros mecanismos equivalentes. No es obligatorio un servidor central de conformidad, una base de datos de evidencias ni un proveedor de IA. Los componentes lógicos pueden implementarse en archivos y scripts. El agente no debe evaluar sus propias autorizaciones sensibles ni emitir una aprobación en nombre del responsable.

## Autoridad

Preceden la ley y las restricciones efectivas del entorno y de la plataforma; siguen los controles organizacionales obligatorios y las políticas INES adoptadas. Una decisión humana/ADR concreta se aplica dentro de ese marco, no lo elimina. Una excepción formal aplica únicamente al control delegable identificado. Un adapter ni un prompt amplían autorización técnica. Ante conflicto no resuelto, aplicar la restricción más conservadora y escalar sin ejecutar la operación dependiente.

Un documento canónico por ID; los resúmenes son informativos. El manifiesto de edición fija los documentos por digest y versión. Esta edición no modifica automáticamente ninguna adopción. Los requisitos nuevos (v0.7.0) se someten a aprobación antes de activar la edición.

## Vocabulario

DEBE / NO DEBE: obligación y prohibición. DEBERÍA: preferencia cuya desviación requiere justificación. PUEDE: opción. Las frases imperativas de las políticas heredadas son obligaciones cuando pertenecen a una sección normativa, no cuando ilustran un escenario o catálogo. Las referencias externas, ejemplos y casos de estudio son informativos. Un control de verificación no modifica el requisito que verifica. Una revisión de política integral sigue siendo obligatoria cuando un criterio aún no está atomizado en el registro.

## Riesgo y perfiles

T0 a T3 clasifican impacto de la acción, no nivel de confianza del agente. Una tarea cambia de clasificación cuando cambia el impacto real. Aplicar el máximo de los riesgos relevantes (seguridad, datos, alcance, reversibilidad, producción). Si faltan datos críticos, no asumir T0. Los perfiles especializados complementan baseline y se combinan por unión. La exclusión de un perfil realmente aplicable es un hallazgo, no una dispensa.

La conformidad consta de identidad del sujeto y revisión, versión de edición, perfiles y alcance, criterio, verificaciones y evidencias asociadas, evaluador, fecha y excepción (si existe). Un informe histórico no prueba una revisión posterior.

## Estados canónicos de 0.7

- `work_state`: NOT_STARTED, IN_PROGRESS, IMPLEMENTED, PARTIAL, BLOCKED, CANCELLED. Describe el trabajo.
- `verification_state`: VERIFIED, FAILED, NOT_RUN, INCONCLUSIVE. Describe el alcance probado. VERIFIED requiere evidencias suficientes de todas las verificaciones obligatorias del alcance indicado.
- `conformance_status`: COMPLIANT, NON_COMPLIANT, PARTIALLY_COMPLIANT, NOT_ASSESSED, NOT_APPLICABLE, EXCEPTION_ACCEPTED. Describe un control.
- `delivery_state`: COMPLETED, PARTIALLY_COMPLETED, BLOCKED, NOT_VERIFIED. Representación de entrega compatible con 0.6. COMPLETED requiere aceptación aprobada, trabajo completo, verificación suficiente y conformidad para integrar, con excepciones válidas explícitas cuando se admitan. No convierte una excepción en COMPLIANT.
- `check_result`: PASS, FAIL, NOT_RUN, INCONCLUSIVE. Resultado de una comprobación individual.

En mensajes heredados, `task_state` o `result_state` corresponde a `delivery_state`. No derivar work_state de NOT_VERIFIED sin inspeccionar el trabajo. Para un alcance parcial, registrar criterios verificados y pendientes separadamente. No propagar un VERIFIED parcial a la tarea completa.

## Seguridad transversal y gates

Toda lectura requiere autorización previa, incluso durante Context Gate. Context Gate no concede permisos. Permission Gate se repite al ejecutar una acción significativa y si cambia cualquier dato de autorización. Un plan revisado no sustituye aprobación de la acción. La autorización se evalúa fuera de instrucciones del modelo. Cuando falta un mecanismo obligatorio de autorización, verificación o segregación, se bloquea la acción dependiente.

Las gates son de contexto, permiso, planificación, ejecución, verificación, entrega y recuperación. Las decisiones de la gate se registran como PASS, FAIL, NOT_RUN, INCONCLUSIVE, junto con evidencia y alcance. Una gate obligatoria omitida no da PASS. El evaluador de conformidad usa evidencias inspeccionadas, no texto libre del agente.

## Cambios de edición y compatibilidad

Un cambio incompatible de requisitos, esquema o semántica exige versión incompatible y nota de migración. Cambios aditivos requieren compatibilidad probada con consumidores existentes. Patch corrige sin cambiar obligación. En series 0.x toda actualización exige evaluar cambios. Registrar por separado versión de Core, Protocol, Conformance y cada Adapter. Un manifiesto compatible por declaración no sustituye una prueba.

## Distribución y evaluación

El catálogo JSON incluye un conjunto inicial atomizado de obligaciones y revisiones integrales para cada política normativa. El evaluador de referencia valida estructura y coherencia de las declaraciones. No pretende verificar por sí mismo la verdad del contenido de repositorios ni de servicios. El responsable verifica las fuentes de evidencia, su autenticidad y alcance antes de emitir una declaración real de conformidad.

Las menciones a rutas `standards/`, `distribution/`, ejemplos de repositorios y templates antiguos de 0.6 son referencias históricas informativas a una distribución anterior. Esta edición utiliza los documentos del manifiesto como fuente canónica. No asumir que dichos archivos existen en el proyecto; mapearlos durante la adopción. Los ejemplos y estudios de caso mantienen sus limitaciones originales. No se verificaron de nuevo los enlaces externos ni los repositorios citados.

## Registro de conformidad

- INES-STD-001-C900: revisión integral de todas las cláusulas de esta arquitectura.
