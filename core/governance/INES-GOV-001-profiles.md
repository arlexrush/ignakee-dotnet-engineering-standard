# Perfiles y aplicabilidad INES

**ID:** INES-GOV-001 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** baseline

## Baseline obligatorio
Ingeniería contextual, permisos, seguridad, pruebas proporcionadas, decisiones trazables, dependencias, documentación, recuperación y evidencias. Aplica a todo proyecto.

## Capability profiles activables
- `web-api`: API, endpoints, contratos, seguridad.
- `frontend`: UX, accesibilidad, contratos UI/API.
- `data`: persistencia, migraciones y restauración.
- `messaging`: eventos, idempotencia y brokers.
- `ai`: model router, servicios, evaluación, privacidad.
- `mcp-client` / `mcp-server`: políticas MCP y autorización de herramientas.
- `container`: imagen y operación de contenedores.
- `kubernetes`: workloads, RBAC, networking y observabilidad.
- `scientific`: precisión, algoritmos, MATLAB/Wolfram/GPU según uso.
- `delivery`: CI/CD, entornos y despliegue.

## Risk profiles
T0 trivial, T1 local, T2 transversal, T3 crítico. Un T0 puede afectar seguridad y elevarse. No hay excepción tácita al baseline.

## Selección
Registrar en INES_ADOPTION: perfil, versión, motivación, riesgos, controles aplicables, exclusiones y aprobaciones. No activar tecnologías inexistentes solo por cumplir catálogo.

## Desarrollo operativo: Adopción y excepciones

### Escenario de referencia
Ejemplo: un proyecto que no usa Kubernetes no activa ese perfil; una excepción de seguridad requiere responsable, alcance, mitigación y caducidad.

### Casos de verificación
Pruebas: reglas aplicables, aprobaciones, evidencias y revisión de excepciones vencidas.



## Procedimiento común
Aplicar INES-GOV-003 para Proceso de adopción, Contrato de revisión de la política, Fallos que deben bloquear la integración, Decisiones no prescritas. Los casos y requisitos específicos de esta política permanecen vigentes.

## Perfiles complementarios
El registro añade `agent`, `dotnet`, `orchestration`, `iac` y `low-level`. El perfil agent es obligatorio cuando se emplean agentes con herramientas. Los perfiles se combinan por unión; ver registry/profiles.json. Un proyecto sin determinado stack no activa ese perfil. El catálogo no prescribe herramientas.

## Registro de conformidad de esta edición

| Control | Método | Severidad |
|---|---|---|
| INES-GOV-001-C801 | manual_review | HIGH |
| INES-GOV-001-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
