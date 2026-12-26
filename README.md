# Ignakee .NET Engineering Standard (INES)

**Edición 0.7.0-review | Implementación C# 14 / .NET 10 | En revisión**

Propuesta de evolución de INES 0.6.0-review, preparada para revisión del mantenedor. No constituye una ratificación ni certificación.

Implementación de referencia: 0.7.0-review.net10.1, C# 14 sobre .NET 10. Se mantiene la edición normativa y se versiona la implementación de forma independiente.

INES organiza las obligaciones de ingeniería del software y el trabajo humano o asistido por agentes: requisitos, arquitectura, permisos efectivos, ejecución, pruebas, evidencias, entrega y operación. El catálogo registra 208 controles y los 15 esquemas JSON definen contratos de integración. El evaluador determina el estado de conformidad de declaraciones estructuradas, pero no inspecciona el producto automáticamente ni sustituye los gates.

## Cómo aplicar INES a tu proyecto

| Situación | Punto de entrada | Primera meta |
|---|---|---|
| Nuevo proyecto | [Guía de proyecto nuevo](docs/adoption/01-proyecto-nuevo.md) | Diseñar, seleccionar perfiles y establecer gates desde el inicio |
| Proyecto ya empezado | [Guía de proyecto en curso](docs/adoption/02-proyecto-en-curso.md) | Evaluar una línea base y planificar el cierre incremental de brechas |
| Proyecto culminado o en producción | [Guía de producto entregado](docs/adoption/03-proyecto-culminado.md) | Auditar una versión exacta y organizar el mantenimiento |

Empieza por la [guía general de adopción](docs/adoption/README.md), continúa con [integración y CI/CD](docs/adoption/04-integracion-y-ci.md), [los tres casos ejecutables](docs/adoption/05-ejemplos.md) y [operación y evidencias](docs/adoption/06-operacion-y-evidencias.md).

La aplicación de INES no exige migrar el software evaluado a .NET 10: instala el evaluador de referencia de forma aislada y selecciona los perfiles reales del producto. Antes de declarar una adopción, el propietario debe aprobar la edición y el alcance. Utiliza las [plantillas de adopción](templates/adoption/) y el catálogo, no los PASS sintéticos de los ejemplos.

## Distribución

- `INES_HANDBOOK_COMPLETO_v0.7.0.md`: lectura consolidada de las políticas.
- `core/`, `protocol/`, `adapters/`, `conformance/`: documentos fuente, uno por ruta canónica.
- `registry/`: manifiesto de edición, catálogo de controles y perfiles.
- `schemas/`: contratos JSON Schema 2020-12.
- `templates/`: plantillas de adopción, reporte y revisión.
- `examples/`: entradas e informes sintéticos, nunca evidencia de un proveedor real.
- `conformance/dotnet/src/INES.Conformance/`: biblioteca de evaluación de declaraciones estructuradas.
- `conformance/dotnet/src/INES.Conformance.Cli/`: interfaz de consola apta para integración CI.
- `conformance/dotnet/tests/INES.Conformance.Tests/`: suite xUnit de conformidad, integridad, contratos y regresión.
- `tests/verification.txt`: resultado de la verificación local.
- `docs/adoption/`: guías de adopción, integración, ejemplos y operación.
- `templates/adoption/`: lista de inicio, inventario de perfiles, brechas, decisión e instrucciones de agentes.
- `examples/adoption/`: tres assessments sintéticos de adopción.

La fuente de requisitos es [el manifiesto](registry/manifest.json) y los [documentos canónicos](architecture.md). Las guías y ejemplos son informativos. El [handbook consolidado](INES_HANDBOOK_COMPLETO_v0.7.0.md) facilita la lectura.

## Requisitos

SDK .NET 10, preferentemente con las actualizaciones de servicio vigentes, y acceso a NuGet para la primera restauración. El archivo `global.json` selecciona la familia 10.0 y admite bandas de características posteriores de esta familia. Las dependencias se fijan en los archivos `packages.lock.json`. No se requiere Python.

## Compilación y pruebas

Desde la raíz del paquete:

```sh
dotnet restore conformance/dotnet/INES.Conformance.slnx --locked-mode -m:1
dotnet test conformance/dotnet/INES.Conformance.slnx --no-restore -c Release -m:1
```

## Evaluación

Desde la misma raíz:

```sh
dotnet run --project conformance/dotnet/src/INES.Conformance.Cli -c Release --no-restore -- --root . examples/assessment-pending.json
dotnet run --project conformance/dotnet/src/INES.Conformance.Cli -c Release --no-restore -- --root . examples/assessment-compliant-synthetic.json
```

La salida estándar contiene un informe JSON. Los códigos de salida se conservan: 0 si los controles obligatorios están conformes, 1 si la evaluación es válida pero no conforme o pendiente y 2 ante datos inválidos. El ejemplo pendiente deliberadamente devuelve 1. Los errores se escriben en la salida de error sin repetir evidencias sensibles. Las excepciones aceptadas no convierten una evaluación parcial en COMPLIANT.

Importación de evidencia real de CI: el subcomando `import-ci` convierte resultados de jobs de GitHub Actions en registros de evidencia y findings conformes al esquema de assessment, con mapeo control→job declarado por el evaluador:

```sh
dotnet run --project conformance/dotnet/src/INES.Conformance.Cli -c Release --no-restore -- import-ci jobs.json mapping.json context.json
```

`jobs.json` es la respuesta de listar jobs de una ejecución de Actions; `mapping.json` asocia cada control con el nombre de su job; `context.json` declara proyecto, revisión, actores y si origen e independencia fueron realmente verificados. Éxito es PASS, fallo es FAIL, job omitido/cancelado/ausente es NOT_RUN, y el nivel E2 solo se asigna con origen e independencia verificados y actores distintos. Nunca se inventa un resultado.

El evaluador utiliza `System.Text.Json`, JsonSchema.Net para los contratos 2020-12 y validación complementaria de fechas de calendario mediante `DateTimeOffset`. Para interoperabilidad, usar fechas ISO 8601 con zona horaria explícita, preferentemente UTC con Z, dentro del rango de DateTimeOffset. El evaluador contrasta los hashes de los registros y esquemas con el manifiesto local. Esto verifica consistencia del paquete, no su autenticidad criptográfica.

## Integración

La biblioteca expone `ContractStore`, `ConformanceEvaluator` y `ConformanceReport`. Un consumidor .NET puede referenciar el proyecto y usar el mismo núcleo que la CLI. El evaluador no autentica fuentes externas, no ejecuta gates del proyecto y no concede autorizaciones. Un informe no es autorización para ejecutar acciones.

No hay adaptadores de producto homologados. La matriz de compatibilidad distingue contratos definidos, validaciones locales y pruebas de interoperabilidad pendientes. No se debe integrar automáticamente un proyecto bajo esta edición sin aprobación del mantenedor.

## Verificación y contribuciones

El flujo de GitHub Actions restaura dependencias bloqueadas, compila y ejecuta la suite de referencia. Los resultados de la automatización no prueban conformidad de aplicaciones externas. La verificación original de la migración a .NET registró 41 pruebas aprobadas; la edición del repositorio incorpora tres escenarios adicionales, para una suite de 44 casos.

Consulta [CONTRIBUTING.md](CONTRIBUTING.md), [SECURITY.md](SECURITY.md) y [CHANGELOG.md](CHANGELOG.md). La propuesta conserva el estado de revisión. Licencia propietaria exclusiva del titular: ver [LICENSE](LICENSE); la visibilidad pública no concede derechos de uso a terceros.
