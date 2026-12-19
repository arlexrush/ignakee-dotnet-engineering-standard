# INES-QA-001 | Testing
Unit: reglas aisladas. Integration: DB/colas/DI. Contract: API/eventos. Architecture: límites y ADR. E2E: recorridos críticos. Security: autorización/tenancy/secretos. Performance: latencia, throughput, SLO.

T0 check mínimo, T1 regresión, T2 pruebas afectadas de integración/contrato/arquitectura, T3 plan de riesgo. Herramientas opcionales: xUnit, Testcontainers, NetArchTest, Microsoft.AspNetCore.Mvc.Testing, BenchmarkDotNet y FluentAssertions (verificar licencia comercial). Datos sintéticos y pruebas deterministas. Reportar comando, entorno, criterio, revisión y PASS/FAIL/NOT_RUN/INCONCLUSIVE. No equiparar NOT_RUN con PASS.
