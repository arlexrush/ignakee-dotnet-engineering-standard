# Ejemplos reproducibles de adopción

Todos los proyectos, personas, revisiones y evidencias en `examples/adoption/` son sintéticos. Se incluyen únicamente para aprender la estructura y el comportamiento del evaluador. Nunca copiar un PASS o una identidad ficticia a un assessment real.

## Proyecto nuevo

[assessment-new-project.json](../../examples/adoption/assessment-new-project.json)

API .NET con datos, CI y agentes; inventario hipotético ya revisado, pero sin pruebas aportadas. La evaluación devuelve NOT_ASSESSED, con código 1. No es un fallo de la CLI: falta evaluación. El primer paso real consiste en levantar el inventario y los criterios, después recopilar evidencias.

## Proyecto en curso

[assessment-in-progress.json](../../examples/adoption/assessment-in-progress.json)

Se ha inspeccionado una revisión del inventario de capacidades para INES-GOV-001-C801. Todos los otros controles aplicables permanecen sin evaluar. La agregación devuelve PARTIALLY_COMPLIANT, código 1. Aun con ese avance, el informe no habilita automáticamente la integración.

## Proyecto entregado

[assessment-delivered.json](../../examples/adoption/assessment-delivered.json)

Una revisión hipotética en un entorno de auditoría aislado confirma un incumplimiento de autorización de recurso/tenant. La evidencia de INES-SEC-001-C801 cumple el umbral E2 declarado para un control crítico y da FAIL. El informe devuelve NON_COMPLIANT, código 1. No se realiza ninguna prueba sobre un producto real.

## Ejecuta los tres casos

Desde la raíz de INES, después de restaurar y compilar:

```sh
dotnet run --project conformance/dotnet/src/INES.Conformance.Cli -c Release --no-restore -- --root . examples/adoption/assessment-new-project.json
dotnet run --project conformance/dotnet/src/INES.Conformance.Cli -c Release --no-restore -- --root . examples/adoption/assessment-in-progress.json
dotnet run --project conformance/dotnet/src/INES.Conformance.Cli -c Release --no-restore -- --root . examples/adoption/assessment-delivered.json
```

Cada comando devuelve intencionadamente código 1 y un JSON válido. Ejecutar individualmente si la shell corta ante error. Las pruebas xUnit verifican estado esperado, elegibilidad documental y control demostrado en los tres casos. El ejemplo general `examples/assessment-compliant-synthetic.json` demuestra el código 0, únicamente con datos sintéticos.

## Cómo construir tu propio assessment

Parte del ejemplo nuevo para no heredar estados de éxito o fallo inventados. Sustituye proyecto, sujeto, revisión, entorno, actores, evaluador, riesgo, fecha y referencia de inventario por los datos reales; activa los perfiles efectivos y declara `profile_inventory_reviewed: true` únicamente si esa revisión ocurrió.

Consulta los objetos `findings`, `evidence` y `exceptions` del [esquema](../../schemas/assessment.schema.json). Una evidencia debe corresponder al mismo control, proyecto, sujeto, revisión, entorno y evaluación temporal, vincularse a una fuente inspeccionada y cumplir todos los tipos de evidencia exigidos por el catálogo. Usa las plantillas para decidir qué evidencia falta. No fabricar orígenes, hashes, independencia, inspecciones, PASS o FAIL.

Conservar informes comparables por revisión y entorno y asignar cada brecha a un responsable. Si no existen pruebas, mantener las obligaciones sin evaluar hasta obtenerlas.
