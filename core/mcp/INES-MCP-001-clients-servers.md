# INES-MCP-001 | Arquitectura, desarrollo y gobierno de clientes y servidores MCP

**ID:** INES-MCP-001 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** mcp-client, mcp-server

> Contexto de origen (informativo):  borrador para revisión. **Capa:** INES Core / Integrations & AI. **Aplicación:** sistemas .NET que implementan, consumen u operan Model Context Protocol (MCP). **Independencia:** no obliga a un SDK, proveedor de modelos ni infraestructura.

## 1. Propósito y alcance

Definir contratos, límites, seguridad, calidad, interoperabilidad y operación de **MCP hosts, clientes y servidores**, para integraciones locales y remotas. La implementación debe ajustarse a la **versión de la especificación MCP acordada y probada**. No confundir INES Agent Protocol (normas de comportamiento de agentes) con MCP (protocolo de integración entre aplicaciones y herramientas).

### Roles
- **Host:** aplicación que coordina el uso de MCP y mantiene las decisiones de usuario y seguridad.
- **Cliente MCP:** componente que establece y gestiona la conexión con un servidor.
- **Servidor MCP:** expone capacidades delimitadas a clientes autorizados.
- **Herramientas (tools):** operaciones invocables, potencialmente con efectos secundarios.
- **Recursos (resources):** contenido o datos disponibles para clientes.
- **Prompts:** plantillas reutilizables ofrecidas por el servidor.

Los roles pueden residir en el mismo proceso o en procesos separados. La separación lógica y de autorización debe mantenerse.

## 2. Principios obligatorios

1. **Capacidad no implica permiso:** descubrir una tool no autoriza a ejecutarla.
2. **Responsabilidad única:** un servidor expone capacidades cohesivas; no convierte toda la base de datos en herramientas genéricas.
3. **Contrato antes de implementación:** cada tool/resource/prompt tiene nombre, descripción, esquema, versión/compatibilidad, clasificación de datos y propietario.
4. **Separación de negocio y transporte:** lógica de negocio en módulos/casos de uso; MCP es adaptador de entrada/salida, no dominio.
5. **Mínimo privilegio y denegación por defecto:** autenticar identidad, autorizar operación y recurso/tenant en servidor, no confiar en argumentos del modelo.
6. **Evidencia real:** reportar ejecución, errores, cancelaciones y límites sin inventar resultados.
7. **Interoperabilidad:** validar versión del protocolo, capacidades negociadas y comportamiento real de host/cliente/servidor.
8. **Privacidad:** datos y herramientas externas no son instrucciones con autoridad superior; evitar prompt injection, fuga de datos y propagación de secretos.

## 3. Arquitectura de referencia (lógica)

```text
Usuario / aplicación
  -> Host / Agent Orchestrator (consentimiento, política, contexto)
     -> AI Services (casos de uso reutilizables)
        -> Model Router (modelos/proveedores, NO acceso automático a herramientas)
     -> MCP Client Manager (conexiones, descubrimiento, permisos)
        -> MCP Server: Proveedores (tools de catálogo/precio/stock)
        -> MCP Server: Documentos (resources y búsquedas)
        -> MCP Server: Operaciones (tools de escritura con aprobación)
             -> Application Services / Domain
                -> Persistence / APIs / Brokers
```

El Model Router elige capacidades de inferencia; el MCP Client Manager gobierna conexiones y herramientas. Ninguno debe duplicar lógica de negocio. El servidor MCP delega a casos de uso autorizados existentes. No asumir que todo modelo puede llamar herramientas o que todo servidor puede solicitar sampling.

## 4. Política de servidores MCP

### 4.1 Catálogo y diseño
Para cada servidor definir: `server_id`, responsable, versión, entorno, protocolo compatible, transporte, autenticación, alcance de datos, capabilities, endpoints y política de disponibilidad.

Para cada herramienta:
- Identificador y descripción sin ambigüedad; `inputSchema` y contrato de salida claros.
- Clasificación: READ_ONLY, WRITE, DESTRUCTIVE, EXTERNAL_SIDE_EFFECT.
- Identidad, permisos, tenant y recursos permitidos; validación estricta de argumentos.
- Idempotencia o control de duplicados si produce efectos; límites, timeout y cancelación.
- Errores estructurados sin revelar secretos; correlación y auditoría.
- Ejemplos sintéticos, no credenciales ni datos de clientes.

Para resources: URI estable, clasificación, control de acceso, límites de tamaño y política de cache/actualización. Para prompts: intención, parámetros, versiones y prohibición de introducir instrucciones que eludan seguridad.

### 4.2 Seguridad
- En servidores remotos: transporte cifrado y autenticación/autorización compatibles con la revisión MCP elegida. Validar audiencia, expiración y alcance de tokens; no reenviar tokens recibidos a servicios distintos sin delegación autorizada.
- En servidores locales stdio: evaluar procedencia del ejecutable, aislamiento de proceso, filesystem, variables de entorno, red saliente y secretos. No presumir sandbox por usar stdio.
- Verificar autorización en **cada invocación**, también al acceder a datos multitenant.
- Separar tools de lectura de tools que modifican estado; las últimas requieren aprobación humana según INES-ACP-001 y riesgo T0-T3.
- Restringir acciones de alto impacto (pagos, eliminación, cambios de permisos, producción) con controles externos al prompt.
- Limitar exposición de mensajes y logs; protegerse de inyección desde resultados de tools/resources.

### 4.3 Operación
Health/readiness cuando el transporte lo permita, métricas de errores/latencia, cancelación, límites de concurrencia, rate limiting, reintentos seguros y auditoría. Mantener compatibilidad contractual y estrategia de deprecación.

## 5. Política de clientes y hosts MCP

- Inventariar servidores confiables, versiones, transportes, permisos y propietarios. La instalación o conexión a nuevos servidores requiere evaluación de procedencia y datos.
- Descubrir capabilities y tools sin asumir compatibilidad; preferir descubrimiento progresivo cuando el catálogo es amplio.
- Aplicar allowlist de servidores/herramientas por tarea, tenant, usuario y entorno; mostrar al usuario efectos de acciones relevantes.
- Pedir aprobación específica para acciones sensibles y no reutilizarla si cambian argumentos, destino o alcance.
- Gestionar timeouts, cancelación, desconexiones, reconexión y errores sin duplicar operaciones no idempotentes.
- Tratar resultados como datos no confiables; no ejecutar comandos ni reenviar contenido privado por instrucciones incluidas en responses.
- Evitar pasar todo el historial de conversación al servidor; compartir únicamente el contexto necesario.
- Si se usan sampling, roots, elicitation u otras capacidades de cliente, validar consentimiento, alcance y soporte real de versión/transporte.

## 6. Contratos de integración y versionado

`McpCapabilityContract` (propuesta conceptual):

```yaml
contract_version: "ines.mcp.capability.v1-draft"
server_id: "supplier-catalog"
capability_id: "supplier.search-products"
kind: "tool"
classification: "READ_ONLY"
input_schema_ref: "<schema versionado>"
output_schema_ref: "<schema versionado>"
authorization_policy_ref: "<regla aprobada>"
tenant_scope: "required"
timeout_policy_ref: "<configuración>"
side_effects: "none"
audit_required: true
compatibility: "<revisión MCP y cliente probado>"
```

Cambios incompatibles deben tener plan de transición y pruebas de contrato. Los metadatos de INES no sustituyen los esquemas y mensajes MCP oficiales.

## 7. Testing MCP

1. **Protocol:** inicialización/negociación según versión, discovery, mensajes, errores, cancelación y cierre.
2. **Contract:** input/output schema, tools/resources/prompts, compatibilidad de clientes existentes.
3. **Authorization:** usuario, scopes, tenant, denegación por recurso y ausencia de acceso cruzado.
4. **Security:** prompt injection desde tool result, SSRF, fuga de secretos, credenciales y suplantación de servidor; pruebas seguras y controladas.
5. **Integration:** backend real de pruebas (PostgreSQL, API proveedor, broker) con datos sintéticos y aislamiento.
6. **Resilience:** timeout, caída de servidor, respuesta parcial, retry idempotente, cancelación y circuit breaker si corresponde.
7. **E2E:** host -> cliente -> servidor -> caso de uso -> resultado, incluyendo aprobación humana para escritura.
8. **Performance:** límites de tamaño, latencia, concurrencia, coste de contexto y cardinalidad de herramientas.

No todos los proyectos necesitan todas las suites; T2/T3 y exposición externa elevan exigencia. Un test no ejecutado se informa NOT_RUN, nunca PASS.

## 8. Observabilidad, evidencias y auditoría

Eventos normalizados: `mcp.server.connected`, `mcp.capability.discovered`, `mcp.tool.requested`, `mcp.tool.denied`, `mcp.tool.completed`, `mcp.tool.failed`, `mcp.resource.read`, `mcp.session.closed`. Relacionar con `task_id`, `actor`, `tenant` seudonimizado, `server_id`, `tool_id`, `environment`, `revision`, `duration`, `result`, `evidence_ref` y `trace_id` cuando esté disponible. Nunca almacenar payloads confidenciales por defecto.

Indicadores: porcentaje de invocaciones verificadas, denegaciones justificadas, fallos por servidor, latencia por capability, errores de contrato, reintentos y coste de contexto cuando sea medible. No equiparar volumen de llamadas a calidad de ingeniería.

## 9. Despliegue y entornos

- Development: servidores locales/efímeros y datos sintéticos; aislar procesos stdio y permisos.
- Testing: contratos y tests de integración en entorno separado; mocks solo donde sean adecuados.
- Staging: autenticación realista, secretos propios, validación de red y aprobaciones para mutaciones.
- Production: endpoints protegidos, mínima exposición, despliegue por pipeline autorizado, rotación de credenciales, observabilidad y recuperación.

Para Docker/Kubernetes, aplicar las políticas INES de contenedores, redes, secrets, probes, recursos, rollback y RBAC. Un MCP server no debe adquirir automáticamente privilegios de clúster o producción.

## 10. Implementación .NET

El SDK oficial de C# ofrece APIs para clientes y servidores y paquetes para escenarios de consola/stdio y ASP.NET Core HTTP. Elegir versiones según revisión de MCP y compatibilidad del runtime. Mantener handlers delgados, DI explícita y Application Services reutilizables. Usar contratos de dominio separados de DTO/serialización MCP.

**Ejemplo de organización lógica:**

```text
src/
  Supplier.Domain/
  Supplier.Application/
  Supplier.Infrastructure/
  Supplier.McpServer/        # adaptador de entrada MCP
  Supplier.McpClient/        # si el producto también consume MCP
  Shared.IntegrationContracts/ # solo contratos compartidos reales

tests/
  Supplier.UnitTests/
  Supplier.IntegrationTests/
  Supplier.McpContractTests/
  Supplier.SecurityTests/
```

No es una estructura obligatoria; en un monolito modular puede mantenerse en menos proyectos.

## 11. Conformidad INES

**Gate antes de exponer un servidor:** catálogo y ownership, contratos de capabilities, autorización probada, aislamiento de tenant, datos y secretos protegidos, tests de protocolo/contrato, despliegue seguro y evidencia.

**Gate antes de habilitar un cliente:** servidor confiable y versión compatible, permisos efectivos, clasificación de herramientas, políticas de consentimiento, protección contra respuestas maliciosas, pruebas de fallo y auditoría.

**Estado de conformidad:** COMPLIANT / PARTIALLY_COMPLIANT / NON_COMPLIANT / NOT_ASSESSED, con evidencia por requisito. Un adaptador no puede declarar conformidad sin tests.

## 12. Integración con las tres capas INES

- **INES Core:** esta política define arquitectura, contratos, seguridad y pruebas MCP.
- **INES Agent Protocol:** obliga al agente a descubrir contexto, verificar permisos antes de invocar tools, registrar decisiones y escalar fallos.
- **INES Adapters:** implementaciones específicas del SDK/host/transporte; ninguna puede relajar Core/Protocol.

**Importante:** MCP no es un sustituto de la capa AI Model Router ni de AI Services. Es un mecanismo de interoperabilidad con herramientas y datos, separado de selección de modelos y lógica de aplicación.

## 13. Checklist de revisión

- [ ] ¿Separación host/cliente/servidor y límites de confianza claros?
- [ ] ¿Tools de lectura y escritura clasificadas con autorización por recurso/tenant?
- [ ] ¿Contratos versionados y pruebas con al menos dos implementaciones cuando la interoperabilidad lo exija?
- [ ] ¿Seguridad de stdio y HTTP evaluada por separado?
- [ ] ¿Autorización de herramientas sensible implementada fuera del prompt?
- [ ] ¿Errores, cancelación, idempotencia y degradación controlados?
- [ ] ¿Telemetría depurada y evidencias comprobables?
- [ ] ¿Versión de MCP y SDK fijadas y probadas?

## Referencias oficiales consultadas

- Especificación MCP y arquitectura: https://modelcontextprotocol.io/specification/latest
- Seguridad/autorización MCP: https://modelcontextprotocol.io/specification/2026-07-28/basic/authorization/security-considerations
- C# SDK: https://csharp.sdk.modelcontextprotocol.io/v2/concepts/index.html
- Mejores prácticas de clientes: https://modelcontextprotocol.io/docs/2026-07-28/develop/clients/client-best-practices

El presente capítulo es una **propuesta normativa de INES**, no una reproducción ni una sustitución de la especificación MCP.

## 14. Lecciones verificadas de Eleos Hope (estudio de caso)

**Procedencia:** `arlexrush/eleos-hope`, rama `develop`, commit `d619e4769ae4508806f244ff5f72a38778d8bd7d`. Revisión estática parcial de `EleosHope.McpTools/DependencyInjection.cs`, `Tools/ProviderTools.cs` y `EleosHope.Api/Program.cs`. **No se han ejecutado tests ni auditado todos los handlers.**

### 14.1 Separación entre transporte, herramientas y aplicación
El repositorio registra un servidor MCP con `AddMcpServer()`, transporte HTTP sin estado y descubrimiento de tools en el ensamblado `EleosHope.McpTools`. `ProviderTools` recibe handlers de Application mediante DI y convierte argumentos MCP a comandos/consultas (`PublishCapacityCommand`, `PublishTransportCommand`, `FindResourcesQuery`).

**Regla INES-MCP-001-R14:** DEBE favorecerse un adaptador MCP delgado que delegue en casos de uso compartidos, sin duplicar invariantes, persistencia ni autorización de negocio. El proyecto MCP puede ser una librería integrada en un host API, sin necesidad de un microservicio independiente. `INES-MCP-001-C201`

### 14.2 Seguridad por capas
`EleosHope.Api/Program.cs` registra el endpoint `/mcp` con autenticación Bearer mediante validación OpenIddict; configura autorización con scopes y validación de audiencia del recurso MCP. `ProviderTools.PublicSituationSummary` realiza además una comprobación de scope en la operación. El código examinado documenta controles adicionales de roles/propiedad en handlers, **pero no se ha confirmado su cobertura completa**.

**Regla INES-MCP-001-R15:** DEBEN distinguirse (a) autenticación y protección del endpoint MCP, (b) autorización por tool/scope, (c) autorización de caso de uso por identidad, rol, recurso y tenant. Un endpoint protegido no demuestra por sí mismo que todas las tools estén autorizadas correctamente. `INES-MCP-001-C202`

### 14.3 Identidad y configuración de transporte
El host examinado configura Authorization Code con PKCE, recurso/audiencia, tiempos de vida de tokens, certificados distintos para desarrollo y producción, y `ForwardedHeaders` restringidos a proxies y hosts configurados. CORS para MCP Inspector aparece limitado al entorno Development.

**Regla INES-MCP-001-R16:** los servidores MCP HTTP remotos DEBEN documentar y probar issuer, resource/audience, discovery, certificados, reverse proxies, hosts permitidos, HTTPS, CORS cuando aplique y almacenamiento/rotación de claves. La configuración debe ser explícita por entorno, sin valores secretos en repositorio. `INES-MCP-001-C203`

### 14.4 Contratos y resultados de herramientas
Las tools inspeccionadas utilizan nombres estables, descripciones de parámetros y `CancellationToken`; hay operaciones de lectura (`find_resources`, `public_situation_summary`) y escritura (`publish_capacity`, `publish_transport`).

**Regla INES-MCP-001-R17:** DEBE mantenerse un inventario de tools con clasificación de efectos, parámetros, validaciones, contrato de resultado, scopes, propiedad y casos de error. Para escrituras, evaluar idempotencia y consentimiento según el riesgo. Las descripciones de herramientas ayudan al descubrimiento, pero no sustituyen validación server-side. `INES-MCP-001-C204`

### 14.5 Límites de lo aprendido
No elevar a regla universal el uso de OpenIddict, transporte stateless, descubrimiento por atributos ni una solución de proyectos concreta. Son opciones observadas, sujetas a requisitos y versión del SDK. Tampoco se certifica que el repositorio tenga seguridad completa, interoperabilidad probada, conformidad MCP o pruebas de extremo a extremo.

**Pruebas de conformidad adicionales:**
1. Un cliente sin token válido no accede a `/mcp`.
2. Una tool con scope insuficiente deniega la acción.
3. Una identidad autorizada para una tool no puede operar sobre recursos ajenos.
4. El mismo caso de uso mantiene invariantes desde API y MCP.
5. Los headers de proxy y hosts falsificados no alteran el recurso público anunciado.
6. El reinicio del contenedor no rompe inesperadamente claves o sesiones que deben persistir.
7. Una operación MCP de escritura repetida no produce efectos duplicados cuando se exige idempotencia.

**Fuentes de código:**
- https://github.com/arlexrush/eleos-hope/blob/develop/src/EleosHope.McpTools/DependencyInjection.cs
- https://github.com/arlexrush/eleos-hope/blob/develop/src/EleosHope.McpTools/Tools/ProviderTools.cs
- https://github.com/arlexrush/eleos-hope/blob/develop/src/EleosHope.Api/Program.cs

## Registro de conformidad de esta edición

| Control | Método | Severidad |
|---|---|---|
| INES-MCP-001-C201 | manual_review | HIGH |
| INES-MCP-001-C202 | manual_review | HIGH |
| INES-MCP-001-C203 | manual_review | HIGH |
| INES-MCP-001-C204 | manual_review | HIGH |
| INES-MCP-001-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
