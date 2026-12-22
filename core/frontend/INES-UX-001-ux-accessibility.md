# UX & Accessibility

**ID:** INES-UX-001 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** frontend

> Contexto de origen (informativo): especificación INES v0.5.0-RC1, propuesta normativa. **Ámbito:** frontend.

## Objetivo
Establecer decisiones reproducibles y verificables sobre ux & accessibility sin imponer productos específicos. El proyecto documentará aplicabilidad, versión y excepciones en `INES_ADOPTION.md`.

## Requisitos
1. **DEBE** diseñar recorridos completos y estados loading, empty, error, success y offline si aplica. `INES-UX-001-C001`
2. **DEBE** definir accesibilidad con WCAG 2.2 AA como referencia de diseño, ajustada a obligaciones legales del proyecto. `INES-UX-001-C002`
3. **DEBE** diseñar teclado, foco, contraste, mensajes de error, formularios y responsive desde el inicio. `INES-UX-001-C003`
4. **DEBE** probar con usuarios representativos cuando el impacto lo justifique; no reducir UX a estética. `INES-UX-001-C004`

## Decisión y selección
Antes de introducir o sustituir la tecnología, el responsable compara la alternativa simple, la propuesta y sus costes. Los cambios T2/T3 documentan ADR cuando alteran contratos, seguridad, consistencia u operación.

## Evidencia mínima de conformidad
- Checklist WCAG aplicable, tests automatizados y manuales, recorridos de usuario.

## Riesgos a registrar
- Exclusión, errores irreversibles, fricción.

## Desarrollo operativo: Experiencia de usuario y contratos

### Escenario de referencia
Ejemplo: formulario de creación de presupuesto: estados loading, vacío, error, éxito; validación accesible; preservación de datos ante fallo y cliente API tipado.

### Casos de verificación
Pruebas: teclado, foco, lectores de pantalla donde corresponda, móvil, errores de API, expiración de sesión y recorrido completo.



## Procedimiento común
Aplicar INES-GOV-003 para Controles transversales, Criterios de aceptación, Proceso de adopción, Contrato de revisión de la política, Fallos que deben bloquear la integración, Decisiones no prescritas. Los casos y requisitos específicos de esta política permanecen vigentes.

## Registro de conformidad de esta edición

| Control | Método | Severidad |
|---|---|---|
| INES-UX-001-C001 | manual_review | HIGH |
| INES-UX-001-C002 | manual_review | HIGH |
| INES-UX-001-C003 | manual_review | HIGH |
| INES-UX-001-C004 | manual_review | HIGH |
| INES-UX-001-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
