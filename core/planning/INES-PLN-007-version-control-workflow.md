# INES-PLN-007 | Versionado, ramas, backlog y Pull Requests

**ID:** INES-PLN-007 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** baseline

> Contexto de origen (informativo):  propuesta normativa para revisión. **Ubicación:** `core/planning/INES-PLN-007-version-control-workflow.md`. **Ámbito:** repositorios de software que adopten INES. **Dependencias:** planificación, arquitectura, testing, permisos, CI/CD, auditoría y releases.

## 1. Principios

1. Todo cambio debe vincularse a una necesidad verificable: historia, bug, tarea técnica, incidente, ADR o mantenimiento aprobado. Excepción: cambios triviales justificados.
2. Una rama representa una línea de cambios, no necesariamente un entorno de despliegue.
3. El flujo de ramas debe ser proporcional al tamaño del equipo y al riesgo: trunk-based, GitHub Flow o ramas de integración son opciones válidas.
4. Las ramas protegidas no se modifican mediante pushes directos de agentes; los controles reales se configuran en el servidor Git.
5. Cada PR tiene alcance delimitado, contexto, riesgos, pruebas y decisión de revisión verificable.
6. Las versiones publicadas se relacionan con commits, artefactos y despliegues concretos.
7. No introducir cambios de alcance o decisiones arquitectónicas silenciosamente durante una implementación.

## 2. Backlog y trazabilidad

Jerarquía de referencia: Vision → Scope → Initiative (opcional) → Epic → Feature → User Story/PBI → Task/Subtask. Bugs, incidentes, deuda técnica y riesgos pueden ser elementos relacionados, no necesariamente hijos de una historia. No imponer todos los niveles a equipos pequeños.

**Campos mínimos de work item:** ID, tipo, título, objetivo/valor, descripción, criterios de aceptación, prioridad, estado, responsable, dependencias, riesgo, enlaces a decisiones/contratos, y evidencia de cierre. Las estimaciones y fechas solo se registran si hay información suficiente; no son promesas automáticas.

**Estados propuestos:** `PROPOSED → REFINED → READY → IN_PROGRESS → IN_REVIEW → VERIFIED → DONE`, con `BLOCKED` y `CANCELLED` como estados o marcadores especiales. El sistema de backlog puede utilizar nombres distintos, siempre que exista mapeo explícito. Un trabajo `NOT_VERIFIED` no pasa a `DONE` cuando requiere pruebas obligatorias.

**Definition of Ready:** objetivo, alcance/exclusiones, aceptación verificable, dependencias, restricciones, riesgo y responsable conocidos; si faltan datos críticos, el agente escala.

**Definition of Done:** aceptación verificada, PR aprobado, checks requeridos ejecutados y satisfactorios, documentación/contratos actualizados, riesgos y despliegue según alcance. La fusión de PR no implica automáticamente despliegue.

## 3. Política de ramas y nombres

**Convención recomendada, configurable por repositorio:**

```text
feature/<work-item-id>-<descripcion-corta>
fix/<work-item-id>-<descripcion-corta>
hotfix/<work-item-id>-<descripcion-corta>
refactor/<work-item-id>-<descripcion-corta>
chore/<work-item-id>-<descripcion-corta>
docs/<work-item-id>-<descripcion-corta>
release/<version>
```

Ejemplos: `feature/142-apu-calculation`, `fix/217-tenant-filter`, `release/1.4.0`.

**Reglas de nombres:** minúsculas ASCII, guiones, identificador estable cuando exista, sin espacios ni secretos, descripción breve, evitar nombres personales y ramas permanentes innecesarias. No reutilizar nombres de ramas eliminadas para trabajos distintos si perjudica trazabilidad.

**Ramas de larga duración opcionales:**
- `main` o `master`: línea estable de releases, según el repositorio existente.
- `develop`: integración si el equipo adopta este flujo.
- `staged`: rama de promoción opcional, **no sinónimo** del entorno staging.

Para tu flujo `feature → develop → staged → master`, INES debe exigir reglas de promoción y control de divergencias, no asumir que cherry-picks o merges repetidos son inocuos. Se prefiere mantener una historia de cambios trazable y evitar diferencias ocultas entre ramas.

## 4. Estrategias permitidas

- **Trunk-based / GitHub Flow:** ramas cortas y PR hacia una rama principal; apropiado cuando CI y feature flags permiten integración frecuente.
- **Integration branches:** `develop`, rama de preparación y rama estable si la gobernanza de releases lo necesita.
- **Release branches:** para estabilización y correcciones acotadas; evitar mantener múltiples líneas indefinidamente sin plan.
- **Hotfix:** partir de la referencia productiva y reintegrar la corrección en todas las líneas activas afectadas, verificando que no se pierda.

La estrategia se documenta en `INES_ADOPTION.md`; el agente no la cambia por preferencia personal.

## 5. Commits

- Cambios coherentes y revisables; mensajes descriptivos, preferentemente `type(scope): summary` cuando el proyecto adopte Conventional Commits.
- Referenciar work item/ADR en commit o PR, sin obligar a repetir identificadores en cada commit si el PR ya garantiza trazabilidad.
- No introducir secretos ni datos personales; corregir exposición con revocación/rotación, no solo borrado del último commit.
- Reescritura de historia compartida, force push y cherry-pick requieren política explícita; nunca forzar ramas protegidas.
- No afirmar que un commit está publicado sin comprobar hash remoto.

## 6. Pull Request Contract

**Campos mínimos:**
- ID y título; work item relacionado.
- Rama origen/destino, alcance y exclusiones.
- Resumen de cambios, decisiones/ADR y compatibilidad.
- Impacto en API, datos, eventos, seguridad, frontend e infraestructura.
- Plan de pruebas y resultados `PASS/FAIL/NOT_RUN/INCONCLUSIVE` con evidencias.
- Migraciones, feature flags, rollout/rollback si aplica.
- Riesgos residuales, permisos y aprobaciones necesarias.
- Checklist de aceptación y enlaces a CI.

**Estados:** Draft → Ready for Review → Changes Requested/Approved → Mergeable → Merged/Closed. Estos son estados lógicos de INES, no afirmaciones sobre estados exactos de todas las plataformas.

**Gates antes de merge:** sin conflictos no resueltos, revisión humana cuando el riesgo lo exige, checks requeridos ejecutados, análisis de seguridad/arquitectura según impacto, aceptación documentada. No permitir que un job omitido cuente como evidencia positiva.

**Merge policy:** squash, merge commit o rebase deben elegirse por repositorio; no cambiar la estrategia entre PR sin justificación. El cierre de un PR sin merge no equivale a entrega.

## 7. Versionado y releases

**SemVer recomendado para productos y librerías con API pública declarada:** `MAJOR.MINOR.PATCH` (incompatible / funcionalidad compatible / corrección compatible). SemVer no debe aplicarse ciegamente a esquemas internos, bases de datos o modelos de IA: registrar versión propia y compatibilidad. Los proyectos pueden elegir otro esquema documentado.

**Identidades distintas:**
- `product_version`: versión visible del producto.
- `api_version`: contrato de API y periodo de compatibilidad.
- `package_version`: NuGet/npm/artefacto.
- `schema_version`: migración de DB/evento.
- `model_version`: modelo/prompt/evaluación.
- `deployment_id`: entorno, digest de artefacto, commit y fecha.

Una release exige notas, artefacto identificable, pruebas, compatibilidad y plan de rollback. Crear tags anotados o firmados según riesgo y política del repositorio. Promover preferentemente el mismo artefacto inmutable entre entornos.

## 8. Controles de agentes y herramientas

- El agente puede proponer issues, ramas, commits y PR **solo si la herramienta y el repositorio lo autorizan**.
- No autoaprobar PR, no fusionar ramas protegidas, no cambiar reglas de protección, no alterar backlog prioritario o alcance sin aprobación.
- Verificar `git status`, rama y commit antes de editar; evitar sobrescribir cambios ajenos.
- Al finalizar: work item, rama/commit comprobados, PR si existe, tests, estado y siguiente paso. Si GitHub/Azure DevOps no responde, informar `NOT_VERIFIED`, no `COMPLETED`.

## 9. Conformance

1. Work item → rama → PR → commit → checks → release → deployment rastreable.
2. Rama `feature/*` no tiene credenciales productivas por defecto.
3. PR sin tests obligatorios ejecutados no supera gate.
4. Hotfix se reintegra a líneas activas sin perder la corrección.
5. Release identifica artefacto y commit realmente desplegados.
6. Agente sin permiso no puede autoaprobar ni forzar merge.
7. Cambios de API/DB llevan contrato y estrategia de compatibilidad.
8. `DONE` no se asigna a una tarea con aceptación sin verificar.

## 10. Integración INES

- **Core:** esta política define trazabilidad, Git, backlog, versionado y PR.
- **Agent Protocol:** exige contexto, permisos, evidencia, escalamiento y handoff.
- **Adapters:** GitHub Issues/Projects/Actions, Azure Boards/Pipelines y otros implementan mapeos sin cambiar obligaciones.
- **Conformance:** verifica controles efectivos, no solo convenciones escritas.

## Referencias oficiales
- Azure Boards backlog: https://learn.microsoft.com/en-us/azure/devops/boards/backlogs/define-features-epics
- GitHub branch protection: https://docs.github.com/en/repositories/configuring-branches-and-merges-in-your-repository/managing-protected-branches/about-protected-branches
- GitHub repository rules: https://docs.github.com/en/repositories/configuring-branches-and-merges-in-your-repository/managing-rulesets/about-rulesets
- Semantic Versioning: https://semver.org/spec/v2.0.0.html

Las convenciones de nombres, estados y gates anteriores son propuestas normativas de INES, no requisitos universales de Azure DevOps o GitHub.

## Registro de conformidad de esta edición

| Control | Método | Severidad |
|---|---|---|
| INES-PLN-007-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
