# Ciclo de vida y clasificación

**ID:** INES-LFC-001 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** baseline

| Nivel | Alcance | Intensidad |
|---|---|---|
| T0 | Documento/cambio trivial sin comportamiento | Descripción y check pertinente |
| T1 | Bug localizado/reversible | Criterio de regresión, prueba relevante |
| T2 | Cambio transversal, API, integración, datos | Plan y evaluación de impacto, revisión antes de integración |
| T3 | Nuevo producto, privilegios sensibles, ruptura mayor o operación destructiva | Diseño/ADR, gestión de riesgo y aprobación explícita |

Clasificar por impacto real, no por líneas cambiadas; elevar nivel ante información nueva.

## Inicialización de aplicación
Descubrimiento y project brief → requisitos funcionales y no funcionales → dominio y responsabilidades → evaluación de arquitecturas y ADR → seguridad/datos/integraciones → plan de pruebas y operaciones → scaffolding aprobado → verificación de solución y handoff.

## Evolución de funcionalidad
Contexto → requisitos → impacto → plan → implementación incremental → verificación → revisión → PR/integración controlada → documentación y cierre.

**Quality gates:** requisitos y aceptación antes del trabajo complejo; plan revisado para T2/T3; checks pertinentes antes de integrar; aprobación antes de cambios destructivos, fusiones y producción cuando está reservado a personas.

## Operación
Gestión de configuración/secretos, migraciones, backups y restauración ensayada, observabilidad, incidentes, actualizaciones, despliegue y reversión. Cada proyecto documenta sus herramientas y exigencias reales.

## Registro de conformidad de esta edición

| Control | Método | Severidad |
|---|---|---|
| INES-LFC-001-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
