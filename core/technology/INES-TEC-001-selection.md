# INES-TEC-001 | Selección y gobierno de lenguajes, runtimes y frameworks

**ID:** INES-TEC-001 | **Edición:** 0.7.0-review | **Estado:** Normativo propuesto | **Perfiles:** baseline

> Contexto de origen (informativo):  borrador para revisión. **Ubicación canónica propuesta:** `core/technology/language-framework-selection.md`. **Ámbito:** aplicaciones empresariales, componentes de integración, frontend, IA, herramientas nativas y sistemas de alto rendimiento.

## 1. Separación de conceptos

- **Lenguaje:** C#, F#, C, C++, Rust, TypeScript, Python.
- **Plataforma/runtime:** .NET, CLR, Node.js, runtime de Python, entornos nativos, WebAssembly.
- **Framework:** ASP.NET Core, Blazor, Next.js, entre otros.
- **Herramientas:** compiladores, SDK, gestor de paquetes, linters y pruebas.

**Blazor y Next.js no son lenguajes.** No comparar directamente un lenguaje con un framework; evaluar decisiones por capa y por problema.

## 2. Principios normativos

1. La elección DEBE basarse en requisitos funcionales y no funcionales, capacidades del equipo, mantenibilidad, seguridad, coste total, soporte, ecosistema, integración, despliegue y reversibilidad. `INES-TEC-001-C201`
2. DEBE preferirse coherencia con el stack existente cuando la alternativa no aporte un beneficio verificable. `INES-TEC-001-C001`
3. El uso de otro lenguaje DEBE justificar una frontera de integración y sus contratos (API, mensajes, ABI, FFI o archivos). `INES-TEC-001-C202`
4. Las decisiones T2/T3 DEBEN comparar alternativas, riesgos, migración, licencias, compatibilidad, herramientas y habilidades de mantenimiento. `INES-TEC-001-C203`
5. Las versiones de lenguaje, runtime, SDK y framework DEBEN registrarse y mantenerse soportadas o contar con excepción temporal aprobada. `INES-TEC-001-C204`
6. El agente NO DEBE cambiar de lenguaje, runtime o framework por preferencia propia ni reescribir componentes sin autorización. `INES-TEC-001-C205`
7. El proyecto DEBE disponer de compilación, análisis estático, tests, seguridad de dependencias y CI adecuados a cada stack adoptado. `INES-TEC-001-C206`
8. Evitar la fragmentación tecnológica: la poliglotía se justifica por beneficios reales, no por tendencias.

## 3. Perfil de elección (recomendación INES, no ranking absoluto)

| Tecnología | Uso candidato | Preguntas y compromisos |
|---|---|---|
| C# + .NET | Backend empresarial, APIs, workers, integraciones, servicios de IA | Stack preferente cuando satisface requisitos; verificar soporte y experiencia |
| F# + .NET | Dominio con transformaciones, reglas expresivas y composición funcional | Evaluar experiencia del equipo, interoperabilidad C# y herramientas |
| C | Sistemas embebidos, ABI nativa, integración con hardware o bibliotecas existentes | Gestión manual de memoria, pruebas y aislamiento de interfaces |
| C++ | Sistemas nativos, rendimiento específico, bibliotecas existentes | Complejidad, seguridad de memoria, toolchain y mantenimiento |
| Rust | Componentes nativos con requisitos de seguridad de memoria y control de recursos | Coste de adopción, FFI, librerías y habilidades |
| TypeScript | Frontend web, BFF y herramientas del ecosistema JavaScript | Contratos, tipado estricto, validación en runtime y versiones de paquetes |
| Python | Prototipado, ciencia de datos, automatización, ecosistemas ML/IA | Aislamiento de entornos, dependencias, tipos, despliegue y rendimiento medido |
| Blazor (framework) | UI web cuando conviene reutilizar conocimientos y componentes .NET/C# | Modos de renderizado, UX, ecosistema, hosting y necesidades del cliente |
| Next.js (framework) | UI React/TypeScript con requisitos de renderizado y arquitectura web | Complejidad servidor/cliente, caching, despliegue y seguridad de límites |

## 4. Matriz de evaluación para ADR

Evaluar cada alternativa con evidencia y ponderaciones acordadas por proyecto (no asignar puntuaciones universales):
- Adecuación funcional y restricciones del dominio.
- Rendimiento, memoria, latencia y perfil de carga medido.
- Seguridad, superficie de ataque, gestión de memoria y dependencias.
- Soporte del runtime y compatibilidad con sistemas existentes.
- Productividad, experiencia del equipo y facilidad de contratación/formación.
- Testabilidad, observabilidad, herramientas y depuración.
- Coste de desarrollo, licencias, operación, hosting y migración.
- Portabilidad, interoperabilidad y dependencia del proveedor.
- Experiencia de usuario, accesibilidad y rendimiento de interfaz, si aplica.

**Regla de decisión:** registrar alternativas rechazadas y motivos. Una tecnología preferente no tiene prioridad sobre un requisito crítico que no puede cumplir.

## 5. Política de stack preferente y excepciones

Para proyectos empresariales .NET, recomendar por defecto **C#/.NET** para backend cuando sea adecuado; **F#** es una alternativa válida en el mismo ecosistema. Microsoft documenta el soporte estratégico e interoperabilidad de ambos. El stack frontend debe seleccionarse independientemente según UX, equipo y necesidades de renderizado.

La adopción de C/C++/Rust o Python como servicio auxiliar debe justificar la frontera, el contrato y el coste operativo. Un modelo de IA escrito o empaquetado en Python no obliga a reescribir el backend .NET.

## 6. Política de integración entre lenguajes

- Preferir contratos explícitos y versionados (OpenAPI, eventos, Protobuf, ABI/FFI cuando proceda).
- Definir ownership de datos, errores, cancelación, timeouts, serialización, compatibilidad y autenticación.
- Para FFI/native interop: especificar propiedad de memoria, lifetimes, ABI, plataforma/arquitectura, errores y pruebas de integración.
- Para TypeScript/.NET: verificar contratos de API y evitar modelos duplicados que diverjan; generación de clientes es opcional.
- Para Python/ML: reproducibilidad de entorno, formatos de artefacto, evaluación de modelos, límites de recursos y controles de datos.

## 7. Política de frontend: Blazor frente a Next.js

No se debe decidir únicamente por el lenguaje usado en backend. Comparar:
- Experiencia de desarrollo y competencias del equipo.
- Renderizado e interactividad requeridos.
- Requisitos de SEO y entrega de contenido, si son relevantes.
- Integración con identidad, APIs, estado y design system.
- Accesibilidad, rendimiento medido y experiencia móvil.
- Coste de despliegue, operación y mantenimiento.

Blazor y Next.js pueden ser opciones válidas para aplicaciones diferentes dentro de una organización. Una elección ya aprobada no se sustituye por moda.

## 8. Contrato de decisión tecnológica

```yaml
id: "ADR-<numero>"
component: "<modulo o sistema>"
problem: "<necesidad>"
requirements: ["<criterios verificables>"]
alternatives: ["<opcion A>", "<opcion B>"]
selected_stack:
  language: "<lenguaje>"
  runtime: "<runtime y version>"
  framework: "<framework y version, si aplica>"
  toolchain: "<SDK/compilador>"
tradeoffs: ["<compromisos>"]
interop_contracts: ["<interfaces> "]
security_and_support: "<evidencias>"
testing_and_ci: "<verificaciones>"
migration_and_exit: "<estrategia>"
approval_ref: "<referencia o pendiente>"
```

## 9. Conformance y obligaciones del agente

- El agente consulta stack/ADR existente antes de proponer lenguaje o framework.
- La elección de un stack nuevo T2/T3 incluye comparación, compatibilidad y autorización.
- La solución compila y ejecuta pruebas en entornos soportados; resultados `NOT_RUN` no equivalen a `PASS`.
- Los adaptadores específicos de herramientas pueden proporcionar plantillas, pero no alterar la decisión aprobada.
- Versiones obsoletas, dependencias inseguras o ausencia de habilidades de mantenimiento se registran como riesgos y se escalan.

## 10. Integración en INES

- **Core:** este documento pertenece a `core/technology/` y referencia arquitectura, dependencias, frontend, testing, seguridad y delivery.
- **Agent Protocol:** obliga a contextualizar y justificar elecciones, respetar permisos y documentar decisiones.
- **Adapters:** pueden implementar compilación, pruebas, generación y despliegue por stack, sin imponer tecnologías.
- **Conformance:** evalúa adecuación, evidencia y respeto de ADR, no popularidad del lenguaje.

## Referencias consultadas
- Microsoft .NET managed language strategy: https://learn.microsoft.com/en-us/dotnet/fundamentals/languages
- Microsoft Blazor: https://learn.microsoft.com/en-us/aspnet/core/blazor/
- Next.js docs: https://nextjs.org/docs
- TypeScript handbook: https://www.typescriptlang.org/docs/handbook/
- Rust ownership: https://doc.rust-lang.org/book/ch04-01-what-is-ownership.html

**Esta política es una propuesta de INES y no una clasificación oficial de los lenguajes.**

## Registro de conformidad de esta edición

| Control | Método | Severidad |
|---|---|---|
| INES-TEC-001-C001 | manual_review | HIGH |
| INES-TEC-001-C201 | manual_review | HIGH |
| INES-TEC-001-C202 | manual_review | HIGH |
| INES-TEC-001-C203 | manual_review | HIGH |
| INES-TEC-001-C204 | manual_review | HIGH |
| INES-TEC-001-C205 | manual_review | HIGH |
| INES-TEC-001-C206 | manual_review | HIGH |
| INES-TEC-001-C900 | manual_review | HIGH |

El criterio de aceptación y evidencia mínima de cada control se encuentra en registry/controls.json.
