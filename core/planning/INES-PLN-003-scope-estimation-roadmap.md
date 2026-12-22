# INES-PLN-003 | Alcance, priorización, estimación y roadmap

**ID:** INES-PLN-003 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** baseline

## Alcance
Todo proyecto relevante define problema, actores, objetivos medibles, exclusiones, supuestos, restricciones, NFR, dependencias, aceptación y responsable. Scope no es una lista de tareas. Una modificación del alcance registra impacto en coste, seguridad, contratos y fecha, y requiere decisión del propietario.

## Refinamiento del backlog
- Initiative opcional para varios productos; Epic agrupa valor; Feature representa una capacidad; Story/PBI define comportamiento verificable; Task define trabajo técnico.
- Bug, incidente, deuda técnica y Spike tienen su propia razón de existencia. Un Spike termina en evidencia/decisión, no en código obligatorio.
- Definition of Ready: propósito, aceptación, restricciones, dependencias, responsable y riesgo suficientes.
- Definition of Done: aceptación probada, PR revisado, gates y documentación; integración no equivale a despliegue.

## Priorización
El responsable de producto pondera valor, urgencia, riesgo, coste de demora, dependencia y esfuerzo. El agente puede recomendar, no comprometer prioridades o fechas. Documentar por qué un ítem entra en un release y qué queda fuera.

## Estimación
Distinguir esfuerzo, duración calendario, incertidumbre y capacidad del equipo. Utilizar intervalos y supuestos; no convertir story points en horas de forma universal. Registrar dependencias externas y riesgos. Reestimar cuando cambien requisitos.

## Roadmap
Representar hitos y resultados, no solo fechas. Relacionar épicas con releases y capacidad disponible. Mantener planes de corto plazo más detallados y horizonte lejano como hipótesis. Las fechas de negocio deben estar aprobadas, no inferidas por el agente.

## Gates
- Antes de implementación T2/T3: alcance, criterios y dependencias revisados.
- Antes de release: ítems seleccionados, cambios de alcance aprobados y aceptación verificable.
- Antes de cierre: enlaces desde necesidad hasta artefacto y evidencia.

## Ejemplo Kynakee
Epic: Presupuestación. Feature: APU. Historia: desglosar materiales, mano de obra y equipos. Tareas: dominio, persistencia, API, frontend, integración de precios y pruebas. Dependencia: proveedor MCP, pero la estimación no asume disponibilidad sin verificarla.

## Registro de conformidad de esta edición

| Control | Método | Severidad |
|---|---|---|
| INES-PLN-003-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
