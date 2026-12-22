# INES-REC-001 | Protocolo de bloqueo, escalamiento y recuperación

**ID:** INES-REC-001 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** agent

> Contexto de origen (informativo):  borrador para revisión, no publicado. **Ámbito:** agentes que operen bajo INES. **Carácter:** normativa propuesta, pendiente de aprobación.

## 1. Propósito

Garantizar que un agente no oculte fallos, no improvise autorizaciones y pueda entregar avances seguros y verificables cuando una tarea falle o quede inconclusa. Este protocolo se integra con INES-ACP-001 (permisos), INES-ACP-002 (contexto) e INES-QA-001 (pruebas).

## 2. Modelo de estado: resultado y verificación son dimensiones diferentes

**Estado de entrega** (exactamente uno, `delivery_state`; alias legado `result_state`):
- `COMPLETED`: todas las obligaciones y criterios de aceptación del alcance aprobado están satisfechos; no hay acciones pendientes obligatorias.
- `PARTIALLY_COMPLETED`: existen entregables útiles y reproducibles, pero faltan criterios o pasos obligatorios; enumerarlos explícitamente.
- `BLOCKED`: no puede realizarse de forma segura la siguiente acción necesaria por permisos, decisión pendiente, riesgo, herramienta inaccesible o dependencia crítica.
- `NOT_VERIFIED`: se ha producido trabajo o propuesta, pero falta evidencia crítica para afirmar que funciona; no declarar completado.

**Estado de verificación** (independiente): `VERIFIED`, `FAILED`, `NOT_RUN` o `INCONCLUSIVE`.

**Regla de precedencia al resumir:** `BLOCKED` si no existe una acción segura para progresar; si el trabajo no está verificado y la evidencia es necesaria, `NOT_VERIFIED`; si se han satisfecho solo algunos criterios, `PARTIALLY_COMPLETED`; `COMPLETED` únicamente con todos los criterios satisfechos y las verificaciones obligatorias realizadas. Se declara además la verificación por separado. Ejemplo: un cambio parcialmente implementado con tests exitosos de los slices existentes = `PARTIALLY_COMPLETED / VERIFIED (alcance parcial)`; una implementación terminada sin poder ejecutar E2E obligatorio = `NOT_VERIFIED / NOT_RUN`.

Registrar también `work_state` conforme a la arquitectura 0.7; NOT_VERIFIED es un resumen de entrega y no describe implementación. No mezclar el resultado de validación con el resultado de la tarea: `PASS` de algunos tests no representa una entrega integral.

## 3. Tipos de incidente y respuesta requerida

| Código | Situación | Respuesta del agente | Escalamiento |
|---|---|---|---|
| `TEST_UNAVAILABLE` | No puede ejecutar una prueba | Registrar comando, error/causa, entorno, intentos permitidos y riesgos; buscar verificación alternativa no equivalente, etiquetarla como tal | Responsable de QA o mantenedor si gate obligatorio |
| `ARCH_CONFLICT` | Contradicción entre arquitectura, ADR y código | Detener decisión irreversible; identificar fuentes, estado y alcance; proponer alternativas, sin editar ADR unilateralmente | Arquitecto o responsable de la decisión |
| `SECURITY_FINDING` | Detecta una vulnerabilidad | Detener operaciones que agraven exposición; no divulgar secretos ni explotación; preservar evidencia mínima depurada y proponer mitigación | Responsable de seguridad de forma prioritaria |
| `REQ_AMBIGUOUS` | No comprende un requisito | Explicitar interpretaciones y efecto en aceptación; avanzar solo en trabajo reversible e independiente | Product owner o responsable funcional |
| `DEPENDENCY_UNAVAILABLE` | Pierde acceso a un servicio, paquete, herramienta o credencial autorizada | Diagnosticar sin eludir controles; reintento acotado si es seguro; registrar parte pendiente | Mantenedor de infraestructura/integración |
| `TASK_INCOMPLETE` | No puede terminar | Conservar cambios seguros, estado Git, resultados y lista de pendientes; no aparentar finalización | Responsable de la tarea |
| `DECISION_INVALID` | Descubre una decisión anterior potencialmente incorrecta | Preservar ADR vigente, elaborar propuesta documentada, impacto y ADR sustituto en borrador; no cambiar la arquitectura sin aprobación | Propietario de arquitectura/ADR |
| `PERMISSION_DENIED` | Falta autorización para una acción | No ejecutar ni buscar vías alternativas para saltarse el control | Propietario de permisos/entorno |
| `CONTEXT_MISSING` | Falta contexto fiable | Volver a adquisición de contexto y declarar el vacío | Responsable de documentación/diseño si bloquea |

## 4. Niveles de gravedad para el tratamiento

- `S1 CRITICAL`: posible exposición activa, pérdida de integridad, impacto productivo o acceso no autorizado. Suspender acciones de riesgo, notificar al responsable designado y seguir el procedimiento de incidentes real del proyecto. No ejecutar cambios productivos sin autorización.
- `S2 HIGH`: incumplimiento de seguridad/arquitectura, datos afectados, tests obligatorios fallidos o falta de aprobación esencial. Bloquear integración/entrega afectada; elevar para decisión.
- `S3 MEDIUM`: dependencia inaccesible, requisito ambiguo o cobertura parcial sin impacto crítico conocido. Permitir trabajo independiente, no presentar tarea como finalizada.
- `S4 LOW`: limitación menor documentable, sin criterio de aceptación incumplido. Continuar con trazabilidad.

Gravedad y estado son atributos distintos. Un caso puede ser `BLOCKED/S2` o `PARTIALLY_COMPLETED/S3`.

## 5. Algoritmo de respuesta

1. **Detectar y clasificar** el evento, gravedad, recursos afectados y evidencia observable (no inferida).
2. **Contener**: detener solo el trabajo riesgoso o dependiente. Proteger datos y mantener intactos recursos ajenos; no revertir automáticamente trabajo de otros.
3. **Registrar**: ID, tarea/issue, rama y commit si accesibles, fase, tipo, síntoma, pasos realizados, resultados, permisos y límites.
4. **Buscar recuperación segura**: comprobar prerequisitos y documentación, reintentos limitados de acciones idempotentes, alternativa que no eluda controles, y rollback solamente si ya está autorizado y verificado.
5. **Decidir** si se puede continuar con slices independientes o si corresponde `BLOCKED`/`NOT_VERIFIED`.
6. **Escalar** al rol propietario con pregunta o decisión concreta, opciones, efectos y recomendación; nunca asumir aceptación por silencio.
7. **Handoff**: conservar artefactos seguros, plan actualizado, resultados de pruebas y pasos pendientes con referencias precisas.
8. **Reanudar** únicamente tras resolver causa, acreditar permisos si fueron necesarios, actualizar contexto/ADR/plan, volver a correr validaciones afectadas.

**Reintentos:** permitir solo para fallos técnicamente transitorios y acciones seguras/idempotentes; nunca repetir indefinidamente ni reintentar una operación destructiva sin intervención.

## 6. Gate de recuperación

Para pasar de `BLOCKED` a trabajo activo, registrar:
- causa resuelta y evidencia de resolución;
- nueva autorización/decisión cuando aplique, con alcance específico;
- contexto actualizado de acuerdo con INES-ACP-002;
- revisión de consecuencias provocadas por reintentos o cambios parciales;
- nuevo plan de ejecución y set mínimo de pruebas, conforme a INES-QA-001.

Para pasar a `COMPLETED` se exige: criterios aprobados cumplidos, verificaciones obligatorias evidenciadas, riesgos críticos resueltos o decisión formal de aceptación de riesgo cuando sea admisible, y reporte de entrega. El agente no puede autoaprobar excepciones.

## 7. Contrato de reporte de incidente y estado

```yaml
incident_id: "<identificador>"
task_ref: "<issue o referencia>"
policy_version: "<versión INES>"
result_state: "BLOCKED" # COMPLETED | PARTIALLY_COMPLETED | BLOCKED | NOT_VERIFIED
verification_state: "NOT_RUN" # VERIFIED | FAILED | NOT_RUN | INCONCLUSIVE
incident_code: "TEST_UNAVAILABLE"
severity: "S2"
environment: "testing"
branch_or_commit: "<referencia comprobada o UNAVAILABLE>"
observed_evidence:
  - "<comando y fallo sanitizado>"
affected_acceptance_criteria:
  - "<criterio>"
work_completed:
  - "<artefacto verificable>"
work_remaining:
  - "<trabajo pendiente>"
safe_actions_attempted:
  - "<acción y resultado>"
failed_or_unexecuted_checks:
  - "<check, motivo, resultado>"
risk_and_impact: "<impacto conocido y desconocido>"
next_required_decision: "<pregunta concreta>"
escalation_owner: "<rol o persona configurada>"
approval_ref: null
recovery_conditions:
  - "<condición observable>"
resume_entry_point: "<siguiente paso seguro>"
```

No rellenar identidades, decisiones o logs no inspeccionados. El reporte debe omitir secretos y datos personales sensibles.

## 8. Casos de ejemplo

**A. Testcontainers sin Docker disponible:** `NOT_VERIFIED / NOT_RUN` si faltaba la prueba de integración obligatoria. Registrar el fallo de entorno; ejecutar unitarios disponibles sin representarlos como equivalentes; solicitar CI autorizado o entorno de testing adecuado.

**B. Dependencia entre módulos contradice un ADR aceptado:** `BLOCKED / INCONCLUSIVE` para el cambio arquitectónico. Registrar línea/archivo y ADR, y preparar una propuesta de ADR sucesor; no editar el ADR antiguo para justificar el cambio.

**C. Posible acceso cross-tenant:** `BLOCKED / FAILED` si existe prueba que lo confirma; si se sospecha sin validar, `BLOCKED / INCONCLUSIVE`. Limitar divulgación, no publicar demostraciones sensibles y escalar a seguridad. Verificar arreglo con pruebas controladas.

**D. Funcionalidad parcialmente implementada:** `PARTIALLY_COMPLETED / VERIFIED` solo respecto a los slices efectivamente probados; enumerar los criterios faltantes, sin cerrar la tarea ni actualizar estados como completada.

## 9. Integración con documentos de INES (orientación; rutas históricas requieren mapeo local)

- `standards/02-workflow.md`: invocar el protocolo ante fail/block en cualquier gate; registrar retorno a fase apropiada.
- `standards/06-agent-capabilities-permissions.md`: escalamientos no crean permisos automáticamente.
- `standards/07-agent-context-protocol.md`: contradicciones y carencias obligan a renovar Context Brief.
- `standards/08-testing-strategy.md`: `NOT_RUN`, `FAIL` e `INCONCLUSIVE` no satisfacen una verificación obligatoria.
- `templates/implementation-plan.md`: añadir `incident_refs` y estado de trabajo/verificación.
- `templates/delivery-report.md`: incluir estado doble, incidencias abiertas, escalamiento, condiciones de recuperación y handoff.
- Skills de planificación, desarrollo y review: reportar fallo sin inventar éxito.

## 10. Enforced vs advisory

Este documento define comportamiento esperado del agente; para que un PR no avance indebidamente se necesitan checks de CI y políticas reales. En GitHub Actions, los jobs dependientes pueden omitirse tras un fallo y los jobs condicionalmente omitidos pueden informar éxito. Por tanto, INES propone exigir una señal explícita de pruebas obligatorias realizadas y exitosas, no interpretar simplemente la ausencia de fallos como prueba suficiente.

## 11. Cuestiones pendientes

1. Roles concretos de escalamiento por repositorio y entornos.
2. Qué incidentes crean issue automáticamente y con qué acceso mínimo.
3. Cuándo una entrega parcial puede abrir PR draft sin bloquear trabajo independiente.
4. Qué planes de recuperación y protección de rama podemos exigir en repositorios privados según nuestro plan GitHub.

## Referencias externas

- GitHub Actions: https://docs.github.com/actions/using-jobs/using-jobs-in-a-workflow
- GitHub Actions: https://docs.github.com/actions/using-jobs/using-conditions-to-control-job-execution
- GitHub Copilot cloud agent troubleshooting: https://docs.github.com/en/copilot/how-tos/use-copilot-agents/cloud-agent/troubleshoot-cloud-agent

Estas referencias describen comportamientos de productos; los estados, niveles y protocolo anterior son propuestas normativas de INES.

## Registro de conformidad de esta edición

| Control | Método | Severidad |
|---|---|---|
| INES-REC-001-C801 | mixed | HIGH |
| INES-REC-001-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
