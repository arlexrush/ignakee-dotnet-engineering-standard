# Persistence & ORM

**ID:** INES-DAT-002 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** data

> Contexto de origen (informativo): especificación INES v0.5.0-RC1, propuesta normativa. **Ámbito:** data.

## Objetivo
Establecer decisiones reproducibles y verificables sobre persistence & orm sin imponer productos específicos. El proyecto documentará aplicabilidad, versión y excepciones en `INES_ADOPTION.md`.

## Requisitos
1. **DEBE** elegir EF Core, Dapper o SQL directo según consultas y transacciones; evitar Repository genérico sin beneficio. `INES-DAT-002-C001`
2. **DEBE** inspeccionar N+1, índices, tracking, concurrencia optimista y consultas SQL generadas cuando importe. `INES-DAT-002-C002`
3. **DEBE** migraciones revisadas y ejecutadas mediante pipeline autorizado, separando preparación de aplicación. `INES-DAT-002-C003`
4. **DEBE** evaluar compatibilidad de versiones entre EF Core, proveedor y motor antes de actualizar. `INES-DAT-002-C004`

## Decisión y selección
Antes de introducir o sustituir la tecnología, el responsable compara la alternativa simple, la propuesta y sus costes. Los cambios T2/T3 documentan ADR cuando alteran contratos, seguridad, consistencia u operación.

## Evidencia mínima de conformidad
- Pruebas con proveedor real para comportamiento específico, migraciones revisadas y plan de reversión.

## Riesgos a registrar
- Diferencias de proveedores, bloqueo de tablas, consultas no eficientes.

## Desarrollo operativo: Modelo de datos y transacciones

### Escenario de referencia
Ejemplo: una operación que registra una partida y su auditoría debe definir qué datos se confirman atómicamente; una llamada a proveedor externo no participa en esa transacción local.

### Casos de verificación
Pruebas: inserción válida, constraint violado, concurrencia, rollback, aislamiento por tenant, migración desde versión anterior y restauración de backup.



## Procedimiento común
Aplicar INES-GOV-003 para Controles transversales, Criterios de aceptación, Proceso de adopción, Contrato de revisión de la política, Fallos que deben bloquear la integración, Decisiones no prescritas. Los casos y requisitos específicos de esta política permanecen vigentes.

## Registro de conformidad de esta edición

| Control | Método | Severidad |
|---|---|---|
| INES-DAT-002-C001 | manual_review | HIGH |
| INES-DAT-002-C002 | manual_review | HIGH |
| INES-DAT-002-C003 | manual_review | HIGH |
| INES-DAT-002-C004 | manual_review | HIGH |
| INES-DAT-002-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
