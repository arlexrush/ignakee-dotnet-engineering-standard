# INES-PLN-001 | Software Solution Planning

**ID:** INES-PLN-001 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** baseline

Baseline de planificacion: Vision, Scope, Initiative opcional, Epic, Feature, User Story/PBI, Task. Cada unidad debe relacionarse con valor, criterios verificables, responsable, dependencias y riesgos. No confundir scope con desglose tecnico.

## Gates
- Discovery: problema, actores, objetivos y restricciones.
- Scope: inclusiones, exclusiones, supuestos y cambios aprobados.
- Refinement: historias con aceptacion, riesgos y dependencias.
- Planning: prioridad de negocio y capacidad real, sin fechas inventadas.
- Delivery: trazabilidad desde backlog hasta commit, PR, CI y release.

Azure Boards es referencia de organizacion, no dependencia obligatoria.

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
| INES-PLN-001-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
