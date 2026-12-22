# AI Governance & Evaluation

**ID:** INES-AI-003 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** ai

> Contexto de origen (informativo): especificación INES v0.5.0-RC1, propuesta normativa. **Ámbito:** ai.

## Objetivo
Establecer decisiones reproducibles y verificables sobre ai governance & evaluation sin imponer productos específicos. El proyecto documentará aplicabilidad, versión y excepciones en `INES_ADOPTION.md`.

## Requisitos
1. **DEBE** clasificar datos antes de enviarlos a modelos externos; registrar consentimiento, retención y proveedores autorizados. `INES-AI-003-C001`
2. **DEBE** definir datasets de evaluación representativos, métricas por caso de uso y pruebas de regresión de prompts/modelos. `INES-AI-003-C002`
3. **DEBE** versionar prompts, modelos, herramientas y esquemas; no comparar proveedores con muestras no equivalentes. `INES-AI-003-C003`
4. **DEBE** limitar costes por tenant/tarea, timeouts, herramientas, llamadas y escalamiento a humano en decisiones sensibles. `INES-AI-003-C004`

## Decisión y selección
Antes de introducir o sustituir la tecnología, el responsable compara la alternativa simple, la propuesta y sus costes. Los cambios T2/T3 documentan ADR cuando alteran contratos, seguridad, consistencia u operación.

## Evidencia mínima de conformidad
- Evaluaciones repetibles, trazas depuradas, aprobación para cambio de modelo de alto impacto.

## Riesgos a registrar
- Alucinaciones, fuga de PII, deriva, coste.

## Desarrollo operativo: Inferencia gobernada

### Escenario de referencia
Ejemplo: un servicio de extracción estructurada pide capacidad JSON, presupuesto y región al router; la salida se valida antes de aplicar reglas del dominio. Si el proveedor falla, no cambiar a otro que incumpla residencia de datos.

### Casos de verificación
Pruebas: schema inválido, timeout, cuota, cambio de modelo, fallback bloqueado, fuga de datos y evaluación con casos de referencia.



## Procedimiento común
Aplicar INES-GOV-003 para Controles transversales, Criterios de aceptación, Proceso de adopción, Contrato de revisión de la política, Fallos que deben bloquear la integración, Decisiones no prescritas. Los casos y requisitos específicos de esta política permanecen vigentes.

## Registro de conformidad de esta edición

| Control | Método | Severidad |
|---|---|---|
| INES-AI-003-C001 | manual_review | HIGH |
| INES-AI-003-C002 | manual_review | HIGH |
| INES-AI-003-C003 | manual_review | HIGH |
| INES-AI-003-C004 | manual_review | HIGH |
| INES-AI-003-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
