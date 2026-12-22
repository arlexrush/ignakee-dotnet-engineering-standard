# INES-ARC-002 | Enterprise Design Patterns

**ID:** INES-ARC-002 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** baseline

> Contexto de origen (informativo):  borrador para revisión. **Ubicación propuesta:** `core/architecture/enterprise-design-patterns.md`. **Ámbito:** aplicaciones empresariales .NET; independiente de proveedores y agentes.

## 1. Propósito
Establecer cómo identificar, seleccionar, implementar, probar y evolucionar patrones de diseño empresariales. Un patrón es una solución candidata a un problema recurrente, **no una obligación arquitectónica ni una excusa para añadir capas**.

## 2. Política normativa
1. DEBE partirse del problema, restricciones y requisitos no funcionales, no del nombre del patrón. `INES-ARC-002-C001`
2. DEBE evaluarse la solución más simple que satisface los requisitos, incluida la opción de no utilizar un patrón. `INES-ARC-002-C002`
3. DEBE documentarse el coste de complejidad, acoplamiento, rendimiento, consistencia y operación. `INES-ARC-002-C003`
4. DEBE respetarse el ADR vigente, límites modulares, contratos, datos y autorización. `INES-ARC-002-C004`
5. DEBEN existir criterios observables y pruebas proporcionadas al riesgo para cualquier patrón adoptado. `INES-ARC-002-C005`
6. NO DEBE implementarse infraestructura genérica anticipando usos hipotéticos. `INES-ARC-002-C006`
7. Un patrón transversal se reutiliza mediante una implementación compartida solo si su semántica es verdaderamente común. No abstraer diferencias esenciales.
8. La adopción o sustitución de un patrón de alto impacto requiere ADR y aprobación según T0-T3.

## 3. Catálogo por problema

| Familia | Patrones candidatos | Cuándo evaluar |
|---|---|---|
| Diseño de objetos | Strategy, Factory, Adapter, Decorator, Composite | Variación real, integración y composición |
| Dominio | Aggregate, Value Object, Domain Service, Domain Event, Specification | Reglas complejas e invariantes |
| Aplicación | Use Case/Service, Pipeline, Mediator, CQRS | Coordinación y necesidades de lectura/escritura distintas |
| Persistencia | Repository específico, Unit of Work, Identity Map, Data Mapper | Acceso a datos y fronteras transaccionales |
| Integración | Anti-Corruption Layer, Adapter, Facade, BFF | Sistemas externos o modelos incompatibles |
| Mensajería | Transactional Outbox, Inbox, Idempotent Consumer, Competing Consumers | Entrega fiable y procesamiento asíncrono |
| Consistencia distribuida | Saga, compensación, Process Manager | Operaciones entre límites transaccionales |
| Resiliencia | Retry, Timeout, Circuit Breaker, Bulkhead, Fallback | Dependencias remotas y fallos parciales |
| Rendimiento | Cache-Aside, batching, pagination, read models | Cuellos de botella medidos |
| Plataforma | Sidecar, Gateway, Strangler Fig, deployment stamps | Evolución o necesidades operativas justificadas |
| IA | Provider Adapter, Model Router, AI Service Facade, tool gateway | Múltiples proveedores, capacidades o políticas |

El catálogo es orientativo, no exhaustivo. La tecnología elegida (EF Core, MassTransit, ASP.NET Core, Kubernetes, etc.) no determina por sí sola la necesidad de un patrón.

## 4. Contrato de decisión de patrón
Para un cambio T2/T3 documentar:
- `problem`: fallo o requisito concreto.
- `context`: módulos, restricciones, escala y ADR vigentes.
- `alternatives`: solución simple, patrón candidato y al menos una alternativa pertinente.
- `decision`: patrón seleccionado o no adopción.
- `tradeoffs`: coste, complejidad, rendimiento, testabilidad y operación.
- `boundaries`: propietarios, contratos, dependencia y estado.
- `failure_modes`: fallos, recuperación y consistencia.
- `verification`: pruebas de comportamiento, arquitectura, integración y resiliencia pertinentes.
- `approval_ref`: ADR o revisión si es obligatoria.
- `removal_conditions`: señales para simplificar o retirar el patrón.

## 5. Antipatrones a detectar
- Repository/Unit of Work duplicados sin valor sobre el ORM existente.
- CQRS, eventos o brokers para comunicación síncrona simple sin necesidad.
- Microservicios o Saga para operaciones que caben en una transacción local.
- Interfaces con una única implementación sin una frontera útil.
- Shared Kernel gigantesco que rompe límites modulares.
- Retry indiscriminado sobre acciones no idempotentes.
- Circuit Breaker que oculta indisponibilidad sin observabilidad.
- Abstracciones comunes para proveedores de IA que eliminan capacidades necesarias.
- Patrones introducidos únicamente para cumplir una lista de comprobación.

## 6. Pruebas de conformidad
- El ADR describe el problema y el compromiso asumido.
- Las pruebas verifican invariantes y fallos reales, no solo la presencia de clases con nombres de patrón.
- Las pruebas arquitectónicas comprueban límites y dependencias cuando son verificables.
- En mensajería, probar duplicados, reintentos y fallos parciales según el patrón.
- En integraciones, probar contratos y degradación.
- En patrones de IA, probar selección de proveedor, autorización, costes y fallback conforme a políticas.

## 7. Integración con INES (orientación; rutas históricas requieren mapeo local)
- **Core:** este documento define criterios de selección y calidad.
- **Agent Protocol:** el agente debe identificar el problema, comprobar ADR y justificar adopción o rechazo antes de introducir un patrón.
- **Adapters:** pueden aportar plantillas y herramientas .NET, pero no imponer patrones ni modificar sus condiciones.
- **Conformance:** evalúa decisiones y evidencias, no cantidad de patrones utilizados.

## 8. Ejemplos aplicados a Kynakee (hipotéticos, no diagnóstico del repositorio)
- **APU:** Aggregate/Value Objects si ayudan a proteger invariantes de precios y rendimientos.
- **Billing y Stripe:** idempotencia y Outbox cuando exista doble escritura real entre persistencia y publicación.
- **MCP de proveedores:** Anti-Corruption Layer para traducir catálogos externos a contratos internos.
- **Servicios de IA:** Model Router + Provider Adapter si se requieren múltiples proveedores o políticas de enrutamiento.

## Referencias
- Microsoft Cloud Design Patterns: https://learn.microsoft.com/en-us/azure/architecture/patterns/
- .NET architecture guidance: https://learn.microsoft.com/es-es/dotnet/architecture/
- Saga: https://learn.microsoft.com/en-us/azure/architecture/patterns/saga
- Circuit Breaker: https://learn.microsoft.com/en-us/azure/architecture/patterns/circuit-breaker

Esta política es una propuesta INES, no una norma oficial de Microsoft.

## Registro de conformidad de esta edición

| Control | Método | Severidad |
|---|---|---|
| INES-ARC-002-C001 | manual_review | HIGH |
| INES-ARC-002-C002 | manual_review | HIGH |
| INES-ARC-002-C003 | manual_review | HIGH |
| INES-ARC-002-C004 | manual_review | HIGH |
| INES-ARC-002-C005 | manual_review | HIGH |
| INES-ARC-002-C006 | manual_review | HIGH |
| INES-ARC-002-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
