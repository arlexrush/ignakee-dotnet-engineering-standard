# Database Architecture

**ID:** INES-DAT-001 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** data

> Contexto de origen (informativo): especificación INES v0.5.0-RC1, propuesta normativa. **Ámbito:** data.

## Objetivo
Establecer decisiones reproducibles y verificables sobre database architecture sin imponer productos específicos. El proyecto documentará aplicabilidad, versión y excepciones en `INES_ADOPTION.md`.

## Requisitos
1. **DEBE** seleccionar relacional, documental, clave-valor o vectorial por consistencia, consulta, escala, retención y experiencia operativa. `INES-DAT-001-C001`
2. **DEBE** definir ownership de esquemas/tablas y política multitenant; autorización por recurso/tenant en servidor. `INES-DAT-001-C002`
3. **DEBE** versionar esquema, constraints, índices, backups, retención y estrategia de restauración. `INES-DAT-001-C003`
4. **DEBE** distinguir OLTP, búsqueda, analítica y vectores; no introducir múltiples motores sin necesidad medible. `INES-DAT-001-C004`

## Decisión y selección
Antes de introducir o sustituir la tecnología, el responsable compara la alternativa simple, la propuesta y sus costes. Los cambios T2/T3 documentan ADR cuando alteran contratos, seguridad, consistencia u operación.

## Evidencia mínima de conformidad
- Modelo de datos, clasificación, RPO/RTO propuestos, plan de migración, restauración ensayada y pruebas cross-tenant.

## Riesgos a registrar
- Pérdida de datos, fuga entre tenants, migraciones irreversibles.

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
| INES-DAT-001-C001 | manual_review | HIGH |
| INES-DAT-001-C002 | manual_review | HIGH |
| INES-DAT-001-C003 | manual_review | HIGH |
| INES-DAT-001-C004 | manual_review | HIGH |
| INES-DAT-001-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
