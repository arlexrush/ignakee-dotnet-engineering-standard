# INES-ACP-001: capacidades, permisos y entornos

**ID:** ALIAS-INES-ACP-001 | **Edición:** 0.7.0-review | **Estado:** Informativo (resumen legado) | **Perfiles:** agent

Este documento es una guía informativa de lectura. La fuente normativa es `protocol/policies/INES-ACP-001-agent-permissions.md`. La edición 0.6.0 permanece conservada en el historial; aplicar los estados y reglas de la edición 0.7 cuando difieran.


Distinguir capacidad de herramienta, permiso efectivo y aprobación contextual. **Default deny** para acciones ambiguas o sin autorización. Estados: ALLOW, CONDITIONAL, HUMAN_APPROVAL, DENY.

| Acción | Política inicial |
|---|---|
| Leer código/analizar arquitectura en alcance autorizado | ALLOW (sin secretos) |
| Documentar en rama de trabajo | ALLOW (normas requieren review) |
| Modificar código | CONDITIONAL según T0-T3, rama y plan |
| Ejecutar tests/build | CONDITIONAL: sandbox sin producción |
| Instalar dependencias | CONDITIONAL, justificación/procedencia/licencia/revisión |
| Generar migración DB | CONDITIONAL, inspección y plan |
| Aplicar migración a DB persistente | HUMAN_APPROVAL |
| Destruir datos reales | DENY al agente |
| Alterar permisos o credenciales | HUMAN_APPROVAL con acceso gestionado |
| Abrir PR/issue | CONDITIONAL en repositorio autorizado |
| Fusionar PR o escribir rama protegida | DENY al agente directo |
| Desplegar development/testing | CONDITIONAL con aislamiento/CI |
| Desplegar staging | HUMAN_APPROVAL vía pipeline controlado |
| Desplegar producción | DENY al agente; humano autoriza pipeline protegido |

| Entorno | Acceso base del agente |
|---|---|
| Development | Cambios en rama y sandbox/DB desechable |
| Testing | Tests CI con datos sintéticos y secretos aislados del agente |
| Staging | Observabilidad depurada; mutaciones mediante pipeline aprobado |
| Production | No acceso directo a DB, secretos, borrado ni despliegues; solo evidencias depuradas y preparación release |

Clasificar entorno por datos y credenciales reales, no nombre. AI cloud, IDE, CLI, MCP y otros agentes pueden tener límites técnicos diferentes.

**Enforcement:** permisos/token limitados, branch protection, CODEOWNERS, CI, entornos protegidos y segregación de credenciales. Las instrucciones no garantizan seguridad. Una aprobación se vincula a acción, recurso, entorno, identidad y commit/configuración; caduca al variar alcance. Auditar decisiones sin registrar secretos.
