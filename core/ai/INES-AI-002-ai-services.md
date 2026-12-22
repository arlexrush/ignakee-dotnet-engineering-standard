# Reusable AI Services

**ID:** INES-AI-002 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** ai

> Contexto de origen (informativo): especificación INES v0.5.0-RC1, propuesta normativa. **Ámbito:** ai.

## Objetivo
Establecer decisiones reproducibles y verificables sobre reusable ai services sin imponer productos específicos. El proyecto documentará aplicabilidad, versión y excepciones en `INES_ADOPTION.md`.

## Requisitos
1. **DEBE** ofrecer extracción estructurada, clasificación, embeddings, recuperación, generación y evaluación mediante contratos de capacidad. `INES-AI-002-C001`
2. **DEBE** los módulos de negocio conservan sus prompts/reglas de negocio; la capa AI Services comparte solo mecanismos transversales reales. `INES-AI-002-C002`
3. **DEBE** validar esquemas y salidas del modelo antes de persistir o ejecutar efectos. `INES-AI-002-C003`
4. **DEBE** separar ejecución de herramientas MCP del servicio de inferencia y requerir autorización independiente. `INES-AI-002-C004`

## Decisión y selección
Antes de introducir o sustituir la tecnología, el responsable compara la alternativa simple, la propuesta y sus costes. Los cambios T2/T3 documentan ADR cuando alteran contratos, seguridad, consistencia u operación.

## Evidencia mínima de conformidad
- Contratos versionados, tests con fixtures, límites de coste y evidencia de calidad por tarea.

## Riesgos a registrar
- Abstracción gigante, respuestas inválidas, duplicación de prompts.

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
| INES-AI-002-C001 | manual_review | HIGH |
| INES-AI-002-C002 | manual_review | HIGH |
| INES-AI-002-C003 | manual_review | HIGH |
| INES-AI-002-C004 | manual_review | HIGH |
| INES-AI-002-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
