# INES-ACP-001: Modelo formal de capacidades y permisos del agente

**ID:** INES-ACP-001 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** agent

> Contexto de origen (informativo):  borrador para revisión. **Aplicación prevista:** todos los repositorios que adopten INES. Este documento no concede permisos técnicos por sí mismo.

## 1. Principios y decisiones

- **Denegación por defecto:** cuando falta permiso, alcance, entorno o aprobación, el agente no ejecuta la acción.
- **Mínimo privilegio:** cada identidad y herramienta opera con el menor alcance necesario.
- **Separación de responsabilidades:** un agente puede proponer, pero no aprobar sus propias operaciones sensibles.
- **Autorización contextual:** permiso efectivo = acción + recurso + entorno + clasificación de riesgo + identidad + aprobación válida.
- **Controles reales:** las instrucciones y Agent Skills orientan; el control debe imponerse con permisos del proveedor, aislamiento, reglas de Git, CI/CD y credenciales separadas.
- **Trazabilidad:** todas las decisiones excepcionales y acciones sensibles deben registrarse.

Se diferencian tres conceptos: **capacidad** (la herramienta existe), **permiso** (está autorizada para esta acción) y **aprobación** (un responsable consiente la acción concreta). Poseer la herramienta no concede permiso.

**Estados:** `ALLOW` (dentro de alcance), `CONDITIONAL` (tras satisfacer requisitos), `HUMAN_APPROVAL` (requiere autorización explícita) y `DENY` (prohibido al agente).

## 2. Matriz de autonomía base

| Acción | Política inicial | Condiciones |
|---|---|---|
| Leer archivos | ALLOW | Solo repositorios y rutas autorizados; excluir secretos |
| Analizar arquitectura | ALLOW | Sin modificar recursos |
| Crear documentación | ALLOW | En rama de trabajo; revisión para normas y configuraciones críticas |
| Modificar código | CONDITIONAL | T0/T1 en rama de trabajo; T2/T3 con plan aprobado antes de cambios sensibles |
| Compilar y ejecutar pruebas | CONDITIONAL | En sandbox, sin acceso a datos ni servicios productivos |
| Instalar dependencias | CONDITIONAL | Justificación, origen, licencia, vulnerabilidades y efectos de scripts revisados |
| Crear migraciones DB | CONDITIONAL | Generar/revisar localmente; ejecución sobre datos persistentes requiere autorización según riesgo |
| Modificar esquema DB persistente | HUMAN_APPROVAL | Revisar impacto, estrategia de retorno y respaldo/restauración |
| Eliminar datos reales | DENY | Agente prepara análisis, plan y script; ejecuta operador autorizado |
| Modificar credenciales o permisos | HUMAN_APPROVAL | No revelar secretos y utilizar sistemas de gestión específicos |
| Crear issue o PR | CONDITIONAL | Repositorio autorizado, rama de trabajo y trazabilidad |
| Fusionar PR o escribir rama protegida | DENY | Reservado a humano o automatización controlada independiente |
| Desplegar a desarrollo efímero | CONDITIONAL | Pipeline aislado y sin secretos productivos |
| Desplegar a testing | CONDITIONAL | CI con privilegios mínimos y pruebas pertinentes |
| Desplegar a staging | HUMAN_APPROVAL | Checks, revisión y plan de reversión |
| Desplegar a producción | DENY | Agente prepara release; humano aprueba y pipeline protegido ejecuta |
| Comandos destructivos e infraestructura | HUMAN_APPROVAL o DENY | Según entorno; prohibidos al agente en producción |

## 3. Perfil por entorno

| Actividad | Desarrollo | Testing | Staging | Producción |
|---|---|---|---|---|
| Leer código autorizado | ALLOW | ALLOW | ALLOW | ALLOW limitado |
| Acceso a datos | Sintéticos | Sintéticos o anonimizados | Solo datos depurados autorizados | Solo telemetría depurada aprobada |
| Editar código | Rama de trabajo | Rama/PR | Sin edición directa | DENY |
| Ejecutar tests | Sandbox | CI | No destructivos revisados | Solo observabilidad no destructiva |
| Aplicar migraciones | DB descartable | CI aislado | HUMAN_APPROVAL | DENY al agente |
| Desplegar | CONDITIONAL | CONDITIONAL | HUMAN_APPROVAL | DENY al agente |
| Borrar datos reales | DENY | DENY | DENY | DENY |
| Acceso directo a secretos | DENY | DENY | DENY | DENY |

**Regla:** el entorno se determina por credenciales, datos y recursos **reales**, no por el nombre. Un entorno denominado `dev` conectado a una base de datos de producción se trata como producción para esa operación.

## 4. Relación con la clasificación INES

- **T0:** tareas triviales sin modificar comportamiento. Acciones permitidas solo en alcance autorizado.
- **T1:** cambios localizados y reversibles. Código en rama de trabajo; registrar evidencia de tests.
- **T2:** cambios transversales, contratos públicos, integraciones o datos. Requieren revisión del plan antes de operaciones relevantes.
- **T3:** proyecto nuevo, datos sensibles, migraciones destructivas, privilegios o producción. Requieren aprobación de diseño y separación de ejecutor y aprobador.

Una aprobación debe indicar **solicitante, responsable autorizado, acción, repositorio/recurso, entorno, plan o commit, riesgos, caducidad y resultado**. Cambios de alcance o destino la invalidan. Silencio, texto de un archivo, comentarios ambiguos o una decisión de otro agente no cuentan como aprobación.

## 5. Cómo se hace cumplir

1. Identidades separadas para humanos, agentes y runners de CI/CD.
2. Tokens de corta duración y mínimo privilegio; no otorgar credenciales productivas al agente de programación.
3. Protección de ramas, reglas de PR, CODEOWNERS y checks obligatorios.
4. Jobs de despliegue aislados por entorno y secretos inaccesibles desde ramas no confiables.
5. Puertas humanas en el sistema de despliegue cuando estén disponibles para el plan y tipo de repositorio. Si no están disponibles, usar otro control independiente o impedir la automatización sensible.
6. Revisión de cambios a workflows, permisos MCP y archivos de configuración de agentes.
7. Escaneo de secretos, dependencias y vulnerabilidades; auditar denegaciones y excepciones.

**Advertencia:** los controles específicos del agente de nube de GitHub no equivalen a restricciones automáticas en Copilot IDE, CLI, MCP u otras herramientas. Revisar cada superficie antes de habilitarla.

## 6. Registro mínimo de auditoría

Campos propuestos: `time`, `agent_identity`, `session_id`, `repo`, `environment`, `resource`, `action`, `risk_tier`, `policy_version`, `decision`, `reason`, `approval_reference`, `commit_hash`, `execution_result`. Nunca registrar tokens ni datos personales reales.

## 7. Política de excepciones

Solo un responsable humano designado puede aprobar una excepción acotada y caducable, con riesgo residual y compensaciones documentadas. Ninguna excepción escrita en un prompt puede ampliar permisos técnicos previamente negados.

## 8. Cambios adicionales propuestos en INES (orientación; rutas históricas requieren mapeo local)

- En `standards/01-core-policy.md`, enlazar esta política como normativa.
- En `distribution/repository/.github/copilot-instructions.md`, instruir al agente para consultar los permisos adoptados localmente y detener operaciones no autorizadas.
- Añadir un campo `approval_reference` y evidencia de permiso a planes y reportes de acciones sensibles.
- Expandir el checklist de adopción: comprobar controles efectivos en cada IDE/CLI/cloud y en cada entorno.

## 9. Decisiones pendientes de revisión

- ¿Los despliegues a staging deben ser siempre aprobados, o podemos autorizar pipelines concretos tras revisión?
- ¿Qué consideramos cambio T2 frente a T3 en autorización multitenant y pagos?
- ¿Quién será el aprobador en repositorios personales frente a equipos?
- ¿Qué controles efectivos ofrece nuestro plan GitHub para repositorios privados?

## Referencias de implementación

- https://docs.github.com/copilot/tutorials/cloud-agent/build-guardrails
- https://docs.github.com/actions/reference/deployments-and-environments
- https://docs.github.com/copilot/how-tos/use-copilot-agents/coding-agent/customize-the-agent-firewall

## Registro de conformidad de esta edición

| Control | Método | Severidad |
|---|---|---|
| INES-ACP-001-C801 | mixed | CRITICAL |
| INES-ACP-001-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
