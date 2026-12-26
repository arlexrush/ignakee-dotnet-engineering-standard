# Kit INES: repositorio nuevo

1. Crear el repo con ramas `master` (estable) y `develop` (integración). PR siempre a `develop`. Protección de ramas: sin push directo, checks obligatorios, revisión del propietario.
2. Copiar `templates/harness/AGENTS.minimal.md` a `AGENTS.md` y completar edición, perfiles y nivel H.
3. Crear `INES_ADOPTION.md` desde la plantilla: perfiles reales, nivel H por modelo, excepciones con caducidad, propietario.
4. Copiar `templates/ci/ines-ci.yml` a `.github/workflows/ci.yml` y ajustar comandos de build/test.
5. .NET: copiar `templates/dotnet/Directory.Build.props` (analizadores, warnings como errores, nullable) y fijar SDK en `global.json`.
6. Dependabot para dependencias y Actions; acciones fijadas por SHA; permisos del workflow en solo lectura.
7. CODEOWNERS con el propietario; plantilla de PR con alcance, riesgos y pruebas PASS/FAIL/NOT_RUN.
8. Medidor: registrar por tarea modelo, tokens, coste, tiempo y retrabajo desde la primera tarea.
