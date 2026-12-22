# INES-QA-001 | Estrategia de pruebas para aplicaciones empresariales .NET

**ID:** INES-QA-001 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** baseline

> Contexto de origen (informativo):  propuesta para revisión, no publicada. **Ámbito:** todos los proyectos que adopten INES. **Propósito:** verificar comportamiento, contratos, límites arquitectónicos, seguridad y características operativas de manera proporcional al riesgo.

## 1. Principios normativos

1. Toda función o corrección con comportamiento observable DEBE contar con evidencia de verificación adecuada al impacto. No todas las categorías de pruebas ni herramientas son obligatorias. `INES-QA-001-C201`
2. Los criterios de aceptación determinan qué verificar: una métrica de cobertura de líneas no demuestra corrección por sí sola.
3. Priorizar pruebas rápidas, deterministas y repetibles; complementar con pruebas que utilizan infraestructura real donde los dobles oculten riesgos.
4. Las pruebas no deben usar secretos, datos reales personales, servicios productivos ni modificar entornos compartidos sin autorización explícita conforme a INES-ACP-001.
5. Los agentes pueden proponer e implementar pruebas, pero no declarar resultados satisfactorios sin ejecutarlas. Un check omitido se registra como `NOT_RUN`, no como `PASS`.
6. Cualquier excepción de pruebas debe constar con riesgo, responsable y mitigación. La severidad de un defecto puede exigir ampliar la batería aunque el cambio de código sea pequeño.

## 2. Catálogo de pruebas y criterios

| Tipo | Qué verifica | Disparadores de adopción | Ejemplos |
|---|---|---|---|
| Unit Testing | Invariantes, reglas y lógica aislada | Lógica con comportamiento importante | Resultados APU, descuentos, estados |
| Integration Testing | Interacción con DB, cola, API y dependencias reales tipo producción | Persistencia, mensajería, DI o infraestructura | EF Core/PostgreSQL, outbox, API + DB |
| Contract Testing | Compatibilidad de contratos entre consumidores y proveedores | API pública, eventos, integraciones externas, cambios de DTO | OpenAPI, esquema de evento, compatibilidad con consumidor |
| Architecture Testing | Restricciones de dependencias y capas/módulos | Arquitectura modular o reglas que deben prevenir regresiones | Prohibir referencias Domain -> Infrastructure y dependencias cíclicas |
| End-to-End Testing | Recorridos funcionales entre capas/sistemas | Flujos críticos del usuario o integraciones de alto valor | Identidad, alta de suscripción, emisión de presupuesto |
| Security Testing | Autenticación, autorización, aislamiento de datos y resistencia a abusos | Siempre evaluar; ejecución según superficie y riesgo | Acceso cross-tenant denegado, webhooks inválidos, secretos en repositorio |
| Performance Testing | Latencia, throughput, uso de recursos y regresiones | NFR cuantitativos, endpoints críticos o cuellos de botella | Consultas masivas, serialización, cargas concurrentes |

**Nota:** pruebas de arquitectura refuerzan reglas estructurales; no sustituyen tests funcionales. Pruebas de contrato pueden adoptar formatos distintos, incluidos consumidores-proveedores o verificación de esquemas. E2E no equivale necesariamente a UI: un flujo completo de API también puede ser E2E.

## 3. Reglas de adopción por riesgo INES

| Clasificación | Mínimos por defecto | Pruebas adicionales si hay impacto |
|---|---|---|
| T0 | Verificar el elemento modificado con check apropiado; no generar tests ceremoniales | Ninguna si no cambia comportamiento |
| T1 | Pruebas unitarias o regresión relevante + checks existentes | Integración para bug de persistencia; seguridad si afecta accesos |
| T2 | Unit/integration apropiadas + contratos y arquitectura afectados + CI | E2E de flujo alterado; seguridad enfocada; rendimiento por NFR |
| T3 | Plan aprobado con pruebas de riesgo crítico, integración y verificación de seguridad/compatibilidad, evidencias de release | E2E amplio, carga, recuperación y pruebas específicas de migración según impacto |

La tabla no impone que todo T3 necesite automáticamente todas las herramientas o tipos: el riesgo y los NFR determinan la selección. SI se omite un tipo potencialmente relevante, DEBE documentarse el razonamiento. `INES-QA-001-C202`

## 4. Estrategia de arquitectura verificable

### 4.1 Inventario de invariantes
Para cada ADR aceptado que establezca límites comprobables, registrar:
- identificador del ADR y versión;
- regla declarada y componentes afectados;
- cómo verificarla (análisis estático, test, revisión o CI);
- excepción aprobada, si existe;
- responsable de mantenimiento.

### 4.2 Reglas candidatas: preferencia por monolito modular
- Módulos no se referencian mediante implementaciones internas ajenas.
- `Domain` no depende de `Infrastructure`, controllers ni EF Core, cuando el proyecto haya aprobado esa separación.
- Evitar dependencias cíclicas entre módulos.
- Contratos entre módulos solo a través de superficies públicas explícitas.
- Validar propiedad de datos y no acceso directo a tablas de otro módulo cuando la política del proyecto lo prohíba.

**Importante:** una herramienta de análisis de ensamblados no demostrará por sí sola propiedad de tablas, ausencia de SQL dinámico indebido ni violaciones de datos en runtime. Combinar tests de arquitectura con análisis de proyecto, pruebas de integración y revisión.

### 4.3 Ejemplo orientativo de NetArchTest

```csharp
using NetArchTest.Rules;
using Xunit;

public class DependencyRules
{
    [Fact]
    public void Domain_Should_Not_Depend_On_Infrastructure()
    {
        var result = Types.InAssembly(typeof(DomainAssemblyMarker).Assembly)
            .ShouldNot()
            .HaveDependencyOn("Company.Product.Infrastructure")
            .GetResult();

        Assert.True(result.IsSuccessful);
    }
}
```

Reemplazar `DomainAssemblyMarker` y namespace por símbolos reales del repositorio, y comprobar el API y la versión del paquete elegida. No imponer esta regla si el ADR local permite otra arquitectura.

## 5. Herramientas .NET: catálogo, no mandato

| Herramienta | Uso sugerido | Decisión necesaria |
|---|---|---|
| xUnit | Framework de pruebas | Versión y compatibilidad con target y CI |
| FluentAssertions | Expresividad de assertions | Revisar licencia antes de usar en proyectos comerciales |
| Assertions de xUnit / alternativas | Assertions sin adoptar dependencia adicional | Preferencia y coste de mantenimiento |
| Testcontainers | Infraestructura descartable para integración (PostgreSQL, RabbitMQ, etc.) | Docker/runner disponibles, coste de CI, aislamiento y limpieza |
| NetArchTest | Reglas estructurales integradas en tests | Verificar qué invariantes son comprobables y mantenimiento del paquete |
| Microsoft.AspNetCore.Mvc.Testing | Host de pruebas HTTP con WebApplicationFactory | Aplica a ASP.NET Core; integrar con servicios reales cuando corresponda |
| BenchmarkDotNet | Microbenchmarks y comparaciones reproducibles | Para puntos calientes de rendimiento; no sustituye pruebas de carga real |

**Advertencia de licencia:** FluentAssertions 8+ requiere licencia de pago en uso comercial, mientras que el uso abierto/no comercial bajo su esquema tiene términos distintos. No adoptarlo automáticamente en soluciones comerciales. Revisar la licencia oficial y el caso de uso antes de decidir paquete/versión.

## 6. Distribución de pruebas en pipelines

- **Cambio local/PR rápido:** compilación, unit tests relevantes, architecture tests deterministas, controles de seguridad rápidos y verificación de contratos modificados.
- **CI de PR con infraestructura:** integration tests con servicios aislados; E2E críticos estables cuando la infraestructura lo permita.
- **Pre-release/scheduled:** E2E más extenso, seguridad más profunda, carga/rendimiento y ensayos de migración y restauración si el riesgo lo exige.

No asignar umbrales de duración o cobertura universales. Cada repositorio debe registrar presupuesto de CI, objetivos y SLO/NFR propios; fallos críticos deben bloquear integración/release conforme a su política.

## 7. Datos, repetibilidad y falsos positivos

- Usar datos sintéticos/anonimizados y separar tenant/usuario de prueba.
- Evitar orden o reloj global implícito; inyectar tiempo cuando aporte determinismo.
- Restaurar el estado y limpiar contenedores/fixtures entre tests.
- No aceptar pruebas intermitentes como satisfactorias: registrar incidencia y causa raíz; aislar temporalmente solo con excepción visible.
- Revisar riesgos de concurrencia, idempotencia y duplicación de mensajes al testear integraciones.

## 8. Evidencia y Quality Gate

Un agente entrega un **Testing Report** por cambio no trivial:

| Campo | Requerido |
|---|---|
| Matriz de tipos seleccionados | Sí; motivos y omisiones |
| Criterio de aceptación -> test/evidencia | Sí |
| Comandos/entorno utilizados | Sí, si ejecutados |
| Resultado | `PASS` / `FAIL` / `NOT_RUN` / `BLOCKED` |
| Defectos conocidos/flake | Si aplica |
| Riesgos residuales | Si aplica |
| Enlace a CI o logs no sensibles | Si existe |

Una prueba `PASS` demuestra solo el escenario cubierto, no la ausencia de fallos generales. La cobertura es señal diagnóstica, no garantía absoluta.

## 9. Integración propuesta con INES

- `standards/04-quality-security-operations.md`: remitir a este documento como estrategia de selección y evidencias.
- `standards/02-workflow.md`: exigir testing strategy en Planning y ejecutar gates en Verification.
- `standards/06-agent-capabilities-permissions.md`: el agente no necesita privilegios sobre servicios productivos para ejecutar tests.
- `standards/07-agent-context-protocol.md`: inspeccionar tests existentes y ADR antes de seleccionar tipos de pruebas.
- `templates/implementation-plan.md`: añadir sección `Test Selection & Rationale`.
- `templates/testing-report.md`: formalizar matriz de evidencia.
- `distribution/repository/.github/skills/quality-review/SKILL.md`: comprobar la adecuación de pruebas, no solo su existencia.

## 10. Decisiones abiertas

1. ¿Recomendamos xUnit como predeterminado sin prohibir MSTest/NUnit existentes?
2. ¿Cada ADR con restricción comprobable debe tener test arquitectónico en CI?
3. ¿Pruebas de integración con Postgres real como estándar para módulos que persisten datos en PostgreSQL?
4. ¿Cuáles son los checks obligatorios en PR rápidos y cuáles corren bajo demanda/pre-release?

## Fuentes técnicas (consultadas en diciembre de 2026)

- xUnit: https://xunit.net/
- FluentAssertions (licencias): https://fluentassertions.com/
- Testcontainers: https://dotnet.testcontainers.org/
- NetArchTest: https://github.com/BenMorris/NetArchTest
- Pruebas de integración ASP.NET Core: https://learn.microsoft.com/es-es/aspnet/core/test/integration-tests
- BenchmarkDotNet: https://benchmarkdotnet.org/

Las elecciones y los controles que figuran aquí son **propuesta de INES**, no requisitos dictados por esos proveedores.

## Registro de conformidad de esta edición

| Control | Método | Severidad |
|---|---|---|
| INES-QA-001-C201 | manual_review | HIGH |
| INES-QA-001-C202 | manual_review | HIGH |
| INES-QA-001-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
