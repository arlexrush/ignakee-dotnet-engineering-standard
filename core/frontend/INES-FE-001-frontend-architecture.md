# Frontend Architecture

**ID:** INES-FE-001 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** frontend

> Contexto de origen (informativo): especificación INES v0.5.0-RC1, propuesta normativa. **Ámbito:** frontend.

## Objetivo
Establecer decisiones reproducibles y verificables sobre frontend architecture sin imponer productos específicos. El proyecto documentará aplicabilidad, versión y excepciones en `INES_ADOPTION.md`.

## Requisitos
1. **DEBE** separar lógica de presentación, estado, API clients, componentes y design system según escala real. `INES-FE-001-C001`
2. **DEBE** seleccionar Blazor/Next.js por requisitos de renderizado, equipo, accesibilidad y operación. `INES-FE-001-C002`
3. **DEBE** evitar lógica de autorización como única barrera; backend valida cada recurso. `INES-FE-001-C003`
4. **DEBE** contratos tipados cuando aporten valor y gestión consistente de errores y carga. `INES-FE-001-C004`

## Decisión y selección
Antes de introducir o sustituir la tecnología, el responsable compara la alternativa simple, la propuesta y sus costes. Los cambios T2/T3 documentan ADR cuando alteran contratos, seguridad, consistencia u operación.

## Evidencia mínima de conformidad
- Tests de componentes, flujos, contratos y rendimiento relevante.

## Riesgos a registrar
- Estado inconsistente, duplicación de DTO, exposición de tokens.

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
| INES-FE-001-C001 | manual_review | HIGH |
| INES-FE-001-C002 | manual_review | HIGH |
| INES-FE-001-C003 | manual_review | HIGH |
| INES-FE-001-C004 | manual_review | HIGH |
| INES-FE-001-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
