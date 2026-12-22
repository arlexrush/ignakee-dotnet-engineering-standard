# INES-DEP-001 | Política de evolución y gobierno de dependencias

**ID:** INES-DEP-001 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** baseline

> Contexto de origen (informativo):  borrador para revisión; no adoptado ni publicado en GitHub. **Ámbito:** aplicaciones empresariales .NET, herramientas de desarrollo y componentes externos. **Objetivo:** reducir riesgos de seguridad, fin de soporte, incompatibilidad, licencias y dependencia de proveedores, sin provocar actualizaciones innecesarias.

## 1. Principios normativos

1. Toda dependencia nueva DEBE tener una necesidad técnica o de negocio justificada; evaluar primero capacidades del SDK, BCL y componentes existentes. `INES-DEP-001-C201`
2. Gestionar versiones mediante un inventario verificable de dependencias directas, transitivas, herramientas SDK, runtimes, contenedores y servicios críticos.
3. Comprobar **soporte, vulnerabilidades, licencia, procedencia, mantenimiento y compatibilidad** antes de adoptar o actualizar.
4. Las actualizaciones no se fusionan automáticamente por el mero hecho de compilar: deben superar checks relevantes y el proceso de revisión según riesgo T0-T3.
5. Los agentes pueden proponer cambios y PR en un ámbito autorizado, pero NO pueden eludir restricciones, aceptar riesgos legales o aprobar excepciones en nombre de personas.
6. El consumo de software de terceros está sujeto a INES-ACP-001 (permisos), INES-ACP-002 (contexto), INES-QA-001 (pruebas) e INES-REC-001 (bloqueo/escalamiento).

## 2. Ciclo de vida de una dependencia

**Discovery → Assessment → Approval → Adoption → Monitoring → Update/Replacement → Retirement**.

Cada fase debe producir evidencia proporcional al impacto:
- **Discovery:** identificar la necesidad y si ya existe una solución aprobada.
- **Assessment:** comprobar versión/TFM, repositorio NuGet, autor/procedencia, integridad, licencia, advisories, transitorias, mantenimiento y riesgo de lock-in.
- **Approval:** nivel de riesgo, excepciones y autorizaciones exigibles.
- **Adoption:** cambiar el mínimo posible, documentar configuraciones, verificar restore/build/tests/contratos.
- **Monitoring:** vigilar advisories, actualizaciones, fin de soporte y cambios de licencia.
- **Update/Replacement:** plan con compatibilidad, migración de API/esquema y rollback cuando sea necesario.
- **Retirement:** retirar paquetes ya innecesarios, logs/configuración y referencias transitivas sobrantes.

## 3. Reglas para paquetes NuGet

- Mantener, cuando esté justificado por el tamaño de la solución, **Central Package Management** con `Directory.Packages.props` y `ManagePackageVersionsCentrally=true`; no duplicar versiones dispersas sin motivo. La centralización de versiones no es una autorización de actualización global.
- No reemplazar indiscriminadamente una versión mayor en todos los proyectos. Evaluar la matriz de compatibilidad por TFM, bibliotecas adyacentes y herramientas (p. ej. EF Core/provider de PostgreSQL).
- Preferir versiones estables y soportadas para producción; prereleases solo con justificación y salida definida.
- Evaluar instalaciones que ejecuten scripts/build targets o introduzcan dependencias nativas; no ejecutar código no confiable con credenciales privilegiadas.
- Verificar `nuget.config`, fuentes y package source mapping cuando corresponda, evitando sustitución de paquetes en fuentes no confiables.
- Valorar lock files y restore en modo bloqueado en aplicaciones que necesitan reproducibilidad, según configuración del proyecto.
- Agrupar solo cambios compatibles y de riesgo similar para favorecer diagnósticos y rollback.

### Comandos de evaluación ilustrativos (en una copia autorizada del repositorio)

```sh
dotnet --info
dotnet restore
dotnet package list --vulnerable --include-transitive
dotnet package list --outdated
dotnet build --no-restore
dotnet test --no-restore
```

**Compatibilidad CLI:** comprobar los comandos y opciones en el SDK real del proyecto; versiones antiguas del SDK usan el orden `dotnet list package`. Estos comandos no sustituyen verificaciones de licencia, soporte ni integración del sistema.

## 4. Versiones soportadas de .NET

- Definir en cada proyecto el **Target Framework**, SDK probado (`global.json` si corresponde), runtime de despliegue, imagen base y fecha de fin de soporte contrastada con Microsoft.
- No iniciar proyectos productivos nuevos sobre un runtime sin soporte, salvo excepción aprobada acompañada de controles de mitigación y plan de migración.
- Programar transiciones antes del EOL, considerando ASP.NET Core, EF Core, proveedores, herramientas de CI y hosting.
- No hacer upgrade masivo de TFM y paquetes en un único cambio sin plan de compatibilidad y reversión.
- Revisar en cada evaluación el sitio oficial de soporte; **no fijar una lista de versiones actualmente soportadas en la política permanente**, que quedaría obsoleta.

## 5. Vulnerabilidades y llamadas a la acción

Se debe inspeccionar tanto dependencia directa como transitiva, alcance realmente usado, vulnerabilidad reportada, evidencia de exploitabilidad, gravedad, exposición y disponibilidad de corrección.

| Nivel sugerido | Acción de INES | Entrega |
|---|---|---|
| Crítica y explotable o con exposición significativa | Escalar a seguridad inmediatamente, contener impacto según autorización, priorizar parche o mitigación | Bloquear release afectado hasta evaluación explícita |
| Alta | Abrir trabajo priorizado, probar versión corregida o compensación y documentar aceptación de riesgo si no se mitiga | Gate según apetito de riesgo del proyecto |
| Media/Baja | Programar mantenimiento, monitorizar cambios de riesgo | PR revisado y evidencia normal |
| Sin parche disponible | Mitigaciones verificables, aislamiento, sustitución o excepción temporal con responsable | Estado `BLOCKED` o `PARTIALLY_COMPLETED` según requisitos de seguridad |

Los plazos concretos de respuesta se establecen por proyecto según criticidad, obligaciones y capacidad real, sin atribuir un SLA universal a INES. La severidad CVSS no es por sí sola la prioridad de negocio.

**Nunca** desactivar globalmente alertas o auditoría para conseguir un CI verde. Una supresión exige advisory concreto, alcance, motivo, responsable, fecha de expiración y compensación.

## 6. Licencias y terceros

Comprobar licencia de **versión concreta**, no solo del nombre del paquete. Revisar dependencias transitivas relevantes, obligaciones de atribución/distribución, restricciones de uso comercial, patentes y contratos cuando existan.

- `ALLOWED`: licencia compatible y aprobada por política local.
- `REVIEW_REQUIRED`: condiciones complejas, cambio de licencia o incertidumbre jurídica.
- `PROHIBITED`: incompatibilidad confirmada con las políticas de la organización.

Si no se puede determinar la licencia o se detecta un cambio material, no incorporar silenciosamente el paquete: escalar a responsable legal/compliance. La valoración jurídica final no corresponde al agente.

El catálogo incluye también: servicios SaaS y SDK, APIs, agentes/MCP externos, imágenes de contenedor, runtimes nativos, herramientas de CI, extensiones de build y binarios de terceros. Evaluar almacenamiento de datos, residencia, tratamiento de información, autenticación, precios, límites y estrategia de salida según el producto.

## 7. Dependencias abandonadas

**Señales para investigar**, no pruebas automáticas de abandono: advisories sin resolver, incompatibilidad con runtimes soportados, mantenedor inactivo, publicación o procedencia poco clara, issues críticos sin respuesta, desaparición del repositorio, o documentación obsoleta.

Plan de respuesta: inventariar riesgos → buscar mantenimiento y alternativas → evaluar sustitución, fork interno aprobado o aislamiento → planificar migración con tests de contrato/regresión → retirar dependencia y medir riesgo residual. No sustituir por una alternativa desconocida únicamente por tener un release reciente.

## 8. Compatibilidad y Strategy of Change

Una propuesta de actualización debe incluir:

1. Versión origen/destino y por qué actualizar.
2. Grafo directo/transitivo afectado y proyecto(s) consumidores.
3. Compatibilidad TFM, API/ABI cuando corresponda, configuración, serialización, esquema y persistencia.
4. Cambios de licencia y del proveedor.
5. Riesgos: vulnerabilidades nuevas, breaking changes, rendimiento, disponibilidad y soporte.
6. Evidencia: restore limpio, build, unit/integration/contract/architecture/security tests relevantes y E2E si se afecta un recorrido crítico.
7. Estrategia de rollback: revertir commit y artefactos cuando sea seguro; migraciones o datos requieren plan especial.
8. Aprobación y referencia al PR/ADR cuando la sustitución de proveedor altera la arquitectura.

## 9. Automatización recomendada (no automática ni universal)

- Habilitar auditoría NuGet en restore y supervisión de alertas; validar que el análisis de transitivas y el nivel de alertas están bien configurados según SDK.
- Utilizar Dependabot para proponer PR de versiones/seguridad en repositorios adecuados; **automación de propuesta ≠ auto-merge**.
- CI: restore reproducible cuando esté configurado, build, tests seleccionados por impacto, escaneo de dependencias, alertas licencias y checks de arquitectura.
- Actualizaciones de parche de bajo riesgo pueden agruparse; mayores y de seguridad críticas se revisan por separado cuando ayude a mitigación y trazabilidad.
- Si una herramienta no puede detectar licencias o vulnerabilidades transitivas según ecosistema/plan, registrar ese vacío como `NOT_VERIFIED` y aplicar revisión complementaria.

## 10. Matriz de clasificación INES para cambios de dependencia

| Cambio | Riesgo sugerido | Gate |
|---|---|---|
| Patch compatible de una biblioteca aislada | T1, revisable | Tests pertinentes + revisión del diff |
| Minor que modifica comportamiento de API o múltiples proyectos | T2 | Plan de impacto y contratos, CI |
| Major, TFM, proveedor de persistencia, runtime, integración sensible | T2/T3 | Diseño/migración/compatibilidad, aprobación según entorno y riesgo |
| Nueva dependencia con licencia incierta o servicio externo que procesa datos sensibles | T3 | Revisión de seguridad y legal antes de incorporación |
| Parche urgente de vulnerabilidad crítica | Gravedad S1/S2; riesgo técnico variable | Contención inmediata según permisos, verificaciones proporcionadas y aprobación de publicación |

La clasificación **depende del impacto**, no se infiere solo del cambio semver.

## 11. Contrato del Dependency Change Report

```yaml
change_ref: "<issue o PR>"
dependency: "<nombre y procedencia>"
current_version: "<versión inspeccionada>"
proposed_version: "<versión verificada>"
project_targets: ["<TFM/SDK/runtime>"]
change_reason: "<seguridad, compatibilidad, mantenimiento, funcionalidad>"
direct_or_transitive: "<direct|transitive>"
license_review: "<approved|review_required|unknown>"
security_advisories: ["<referencias verificadas>"]
compatibility_impact: "<contratos, datos, API, otras dependencias>"
risk_classification: "<T0-T3 / S1-S4 si incidente>"
approval_reference: "<referencia o pendiente>"
verification:
  - check: "<comando o prueba>"
    result: "<PASS|FAIL|NOT_RUN|INCONCLUSIVE>"
rollback_plan: "<acción válida y límites>"
remaining_risks: ["<riesgo no resuelto>"]
work_state: "<COMPLETED|PARTIALLY_COMPLETED|BLOCKED|NOT_VERIFIED>"
```

No inventar resultados ni licencias: marcar `unknown` / `NOT_RUN` y escalar cuando bloquea.

## 12. Integración con el estándar INES

- `standards/01-core-policy.md`: principio de procedencia y mantenimiento de dependencias.
- `standards/02-workflow.md`: evaluación antes de adopción y pruebas antes de integración.
- INES-ACP-001: límites de instalación, fuentes, secretos, CI y producción.
- INES-ACP-002: leer CPM, csproj, lock files, NuGet.Config, ADR y contratos antes de actualizar.
- INES-QA-001: testing guiado por riesgos de actualización.
- INES-REC-001: vulnerabilidades, conflictos y cambios no verificados deben escalarse.
- `templates/dependency-change-report.md`: plantilla derivada del contrato.
- `skills/dependency-governance/SKILL.md`: procedimiento reutilizable futuro.

## 13. Decisiones pendientes de aprobación

1. ¿CPM recomendado por defecto para soluciones con varios proyectos, manteniendo excepciones documentadas?
2. ¿Dependabot abre PR semanales, quincenales o bajo otras reglas por repositorio?
3. ¿Qué severidad/exposición bloquea el merge en cada categoría de aplicación?
4. ¿Quién aprueba nuevas licencias, proveedores e integraciones de datos?
5. ¿Qué cadencia de inventario y revisión de EOL adopta cada proyecto?

## Fuentes oficiales consultadas (diciembre de 2026)

- Microsoft .NET releases/support: https://learn.microsoft.com/en-us/dotnet/core/releases-and-support
- NuGet audit: https://learn.microsoft.com/en-us/nuget/concepts/auditing-packages
- Central Package Management: https://learn.microsoft.com/en-us/nuget/consume-packages/central-package-management
- Dependabot version updates: https://docs.github.com/code-security/dependabot/dependabot-version-updates
- Dependabot security updates: https://docs.github.com/enterprise-cloud@latest/code-security/dependabot/dependabot-security-updates/about-dependabot-security-updates

Las recomendaciones anteriores son propuestas INES; no representan obligaciones oficiales de Microsoft o GitHub.

## Registro de conformidad de esta edición

| Control | Método | Severidad |
|---|---|---|
| INES-DEP-001-C201 | manual_review | HIGH |
| INES-DEP-001-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
