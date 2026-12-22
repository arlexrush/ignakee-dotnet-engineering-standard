# Frontend–Backend Contract

**ID:** INES-CON-001 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** frontend

> Contexto de origen (informativo): especificación INES v0.5.0-RC1, propuesta normativa. **Ámbito:** frontend.

## Objetivo
Establecer decisiones reproducibles y verificables sobre frontend–backend contract sin imponer productos específicos. El proyecto documentará aplicabilidad, versión y excepciones en `INES_ADOPTION.md`.

## Requisitos
1. **DEBE** mantener OpenAPI/esquemas como referencia verificable y actualizar consumidores en cambios contractuales. `INES-CON-001-C001`
2. **DEBE** versionar formatos de error, identidad, expiración de sesión, paginación y tipos compartidos. `INES-CON-001-C002`
3. **DEBE** no duplicar validación de negocio como única autoridad en cliente; frontend mejora UX y backend protege reglas. `INES-CON-001-C003`
4. **DEBE** probar flujos completos y casos de error/autorización. `INES-CON-001-C004`

## Decisión y selección
Antes de introducir o sustituir la tecnología, el responsable compara la alternativa simple, la propuesta y sus costes. Los cambios T2/T3 documentan ADR cuando alteran contratos, seguridad, consistencia u operación.

## Evidencia mínima de conformidad
- Contract tests, integración UI/API, control de compatibilidad.

## Riesgos a registrar
- Divergencia de esquemas, errores silenciosos.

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
| INES-CON-001-C001 | manual_review | HIGH |
| INES-CON-001-C002 | manual_review | HIGH |
| INES-CON-001-C003 | manual_review | HIGH |
| INES-CON-001-C004 | manual_review | HIGH |
| INES-CON-001-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
