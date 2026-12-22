# INES-PLN-002 | Backlog & Traceability

**ID:** INES-PLN-002 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** baseline

El backlog debe registrar ID, tipo, estado, valor, criterios, prioridad, responsable, dependencias, riesgo y evidencia de cierre. Definir DoR/DoD por equipo.

Tipos: Epic, Feature, Story/PBI, Task, Bug, Incident, Risk, Technical Debt, Spike. Evitar niveles ceremoniales innecesarios.

Mantener enlaces Work Item -> ADR/Requirement -> Branch/PR -> Commit -> Test/CI -> Release/Deployment. Las prioridades y compromisos los aprueba el responsable humano.

## Desarrollo operativo: Trazabilidad del trabajo

### Escenario de referencia
Ejemplo: Epic de presupuestos → Feature APU → historia de desglose → tareas de dominio/API/UI/tests → PR → release; cada cierre enlaza evidencia.

### Casos de verificación
Pruebas: criterios de aceptación verificables, enlace de PR, estado del backlog, no cerrar sin tests requeridos.



## Procedimiento común
Aplicar INES-GOV-003 para Proceso de adopción, Contrato de revisión de la política, Fallos que deben bloquear la integración, Decisiones no prescritas. Los casos y requisitos específicos de esta política permanecen vigentes.

## Registro de conformidad de esta edición

| Control | Método | Severidad |
|---|---|---|
| INES-PLN-002-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
