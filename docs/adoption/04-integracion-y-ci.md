# Integración práctica con proyectos de software

El evaluador se ejecuta con el SDK .NET 10 y no requiere Python. El proyecto evaluado conserva su stack. El SDK de INES y las dependencias de negocio no deben entrar en conflicto.

## Instalación aislada y reproducible

1. Clona el repositorio de INES en un directorio diferente del producto.
2. Selecciona un commit revisado de la edición 0.7.0-review y verifica su identidad mediante el canal de confianza de tu organización.
3. Desde el directorio INES, ejecuta:

```sh
dotnet --version
dotnet restore conformance/dotnet/INES.Conformance.slnx --locked-mode -m:1
dotnet test conformance/dotnet/INES.Conformance.slnx --no-restore -c Release -m:1
dotnet publish conformance/dotnet/src/INES.Conformance.Cli -c Release --no-restore -o artifacts/ines-cli
```

Conserva el directorio completo del estándar junto con el binario: la CLI lee registro y esquemas desde `--root`. La distribución framework-dependent publicada requiere runtime .NET 10.

El pin de SDK de `global.json` admite bandas posteriores de la misma familia. Los hashes se calculan sobre bytes (no normalizar finales de línea de políticas, registros ni esquemas). En Windows, usa PowerShell o tu shell habitual. Para comprobar el manifiesto con PowerShell:

```powershell
(Get-FileHash registry/manifest.json -Algorithm SHA256).Hash.ToLowerInvariant()
```

La comprobación de hashes internos no autentica por sí misma el origen del paquete. Fija el commit revisado y verifica también el manifiesto esperado por un canal de confianza.

## Estructura sugerida del proyecto consumidor

```text
mi-producto/
  src/
  tests/
  docs/adr/
  .ines/
    adoption.md
    profile-inventory.md
    gap-register.md
    decision.md
    assessment.json
    private/            # fuera de Git; referencias y evidencia de acceso restringido
    reports/            # retención y acceso controlados; fuera de Git por defecto
  .github/workflows/
```

Las rutas son una recomendación informativa, no nuevos requisitos. Los artefactos pueden residir en el sistema de trabajo existente si preservan identidad y acceso. Un assessment real puede contener metadatos sensibles: mantenerlo fuera de repositorios públicos, limitar su acceso y no incluir URLs con tokens. Usar referencias estables sin credenciales.

## Ejecución desde el repositorio del producto

En una shell POSIX, suponiendo que INES está instalado junto al producto, y que assessment.json está en el producto:

```sh
INES_ROOT="$(cd ../ignakee-dotnet-engineering-standard && pwd)"
PRODUCT_ROOT="$(pwd)"
mkdir -p "$PRODUCT_ROOT/.ines/reports"
dotnet "$INES_ROOT/artifacts/ines-cli/INES.Conformance.Cli.dll" \
  --root "$INES_ROOT" "$PRODUCT_ROOT/.ines/assessment.json" \
  > "$PRODUCT_ROOT/.ines/reports/conformance.json"
```

El comando retorna 0 si COMPLIANT, 1 si evaluación válida no completamente conforme, y 2 ante invocación o datos inválidos. Si devuelve 1, el informe sigue siendo válido. Si devuelve 2, no tratar un archivo vacío como informe ni aprobar el cambio. Exit 0 no garantiza gates, autorización, aceptación ni entrega.

## Integración en CI/CD

La [automatización de este repositorio](../../.github/workflows/conformance.yml) compila y prueba el evaluador. No evalúa automáticamente aplicaciones externas.

En el pipeline consumidor, escala por etapas:

1. Construir y probar el producto con sus propias herramientas. Capturar resultados y logs originales, incluidos NOT_RUN, FAIL e INCONCLUSIVE. No convertir un éxito del proceso en todas las obligaciones PASS.
2. Generar o recopilar declaraciones a partir de fuentes inspeccionadas; registrar revisiones manuales cuando el método lo exige. Validar inventario, independencia y alcance.
3. Utilizar la CLI publicada desde una revisión fijada. No ejecutar código de PR no confiable con permisos de despliegue ni con secretos privilegiados.
4. En una etapa informativa aprobada, guardar informe con acceso controlado y registrar el hallazgo en el sistema de trabajo; preservar los gates vigentes. Ante exit 2, fallar la etapa por entrada inválida.
5. Cuando la adopción y la política de promoción estén aprobadas, exigir evidencia y gates efectivos. Exit 1 mantiene bloqueada la promoción por defecto. Un proceso separado y autorizado puede gestionar excepciones admitidas, verificando elegibilidad documental, alcance, aprobación, vigencia y gates. No cambiar el código del evaluador para olvidar incumplimientos.
6. Archivar el informe con revisión, manifiesto, evidencia, periodo y decisión. Revalidar cuando cambie la revisión o el entorno.

Ejemplo de lógica de una etapa POSIX, para un evaluador ya compilado e instalado y un assessment real inspeccionado:

```sh
set -eu
: "${INES_ROOT:?directorio absoluto de una edición fijada}"
: "${ASSESSMENT:?assessment real inspeccionado}"
mkdir -p .ines/reports

rc=0
dotnet "$INES_ROOT/artifacts/ines-cli/INES.Conformance.Cli.dll" \
  --root "$INES_ROOT" "$ASSESSMENT" \
  > .ines/reports/conformance.json || rc=$?

case "$rc" in
  0) echo "Evaluación estructurada conforme; verificar gates restantes." ;;
  1) echo "Evaluación válida con obligaciones sin conformidad completa." >&2; exit 1 ;;
  *) echo "No hay informe válido; revisar entrada o ejecución." >&2; exit 2 ;;
esac
```

Ejecutar el almacenamiento de evidencia en una etapa posterior autorizada que también se ejecute ante fallo, sin transmitir datos sensibles a repositorios o logs públicos. No sustituir validaciones del producto por esta etapa.

## Integración como biblioteca C#

El código fuente en `conformance/dotnet/src/INES.Conformance/` expone un API .NET 10. Un programa consumidor compatible puede referenciar el proyecto mediante ProjectReference, sin depender de un paquete NuGet publicado de INES:

```csharp
using INES.Conformance;

var store = new ContractStore(inesRoot);
var assessment = store.Load(assessmentPath);
ConformanceReport report = new ConformanceEvaluator(store).Evaluate(assessment);
Console.WriteLine(report.Status);
```

El método lanza errores ante entradas inválidas. El integrador debe manejar errores, autorización de lectura, segregación y persistencia de informe. No se debe registrar todo el contenido de los datos inválidos.

Para evaluar un producto legado desde .NET 10, prefiere la CLI separada en lugar de insertar una referencia incompatible en la solución de negocio.
