# Ciclo de ingeniería
Clasificación: T0 trivial; T1 localizado reversible; T2 transversal/API/datos; T3 nuevo proyecto, riesgo crítico o cambios irreversibles.

Proyecto: discovery → requisitos/NFR → dominio → arquitectura/ADR → seguridad/datos → plan CI y operaciones → scaffolding → validación.
Feature: contexto → requisitos → impacto → plan → implementación por slices → pruebas → revisión → PR → cierre.
Operación: configuración, backup/restauración, observabilidad, incidentes, actualización y reversión.

Gates proporcionales al riesgo; T2/T3 necesitan revisión de decisiones relevantes.
