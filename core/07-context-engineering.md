# INES-CORE-CTX-001 | Gestión de contexto de ingeniería

**ID:** INES-CORE-CTX-001 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** baseline

> Contexto de origen (informativo):  borrador. **Independencia:** se aplica a equipos humanos y a agentes; los pasos que debe seguir específicamente un agente están en `protocol/01-context.md`.

## Requisitos
- El proyecto DEBE disponer de fuentes de verdad identificables y versionadas: objetivos, requisitos, decisiones basadas en ADR, límites modulares, contratos y procedimientos de operación relevantes. `INES-CORE-CTX-001-C201`
- Cada elemento debe identificar responsable, estado, fecha o revisión y forma de sustitución. Los ADR aceptados no se eliminan: se marcan como sustituidos con referencia al nuevo ADR.
- El equipo DEBE distinguir hechos inspeccionados, suposiciones, contradicciones e información desconocida al diseñar cambios con impacto relevante. `INES-CORE-CTX-001-C202`
- El contexto efectivo debe ser suficiente y pertinente: no recopilar por defecto repositorios enteros ni datos sensibles.
- El conocimiento duradero se conserva en artefactos del proyecto, no exclusivamente en chats.
- Cambios importantes en requisitos, decisiones o contratos deben reflejarse en las fuentes de verdad y en las pruebas pertinentes.

## Contrato mínimo de contexto del proyecto
`project_id`, `revision`, `requirements_refs`, `accepted_adr_refs`, `module_contract_refs`, `test_strategy_ref`, `risk_tier`, `open_questions`, `owner`. Los identificadores deben ser resolubles dentro del contexto autorizado. No exige un producto ni formato de archivo determinado.

## Quality gate
No aprobar una decisión incompatible con un ADR vigente sin registrar nueva decisión. Si falta contexto crítico, escalar según el proceso de gobierno del proyecto. Para un proyecto nuevo, la ausencia inicial de contexto se registra como parte de la inicialización y no se presenta como si existiera.

## Registro de conformidad de esta edición

| Control | Método | Severidad |
|---|---|---|
| INES-CORE-CTX-001-C201 | manual_review | HIGH |
| INES-CORE-CTX-001-C202 | manual_review | HIGH |
| INES-CORE-CTX-001-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
