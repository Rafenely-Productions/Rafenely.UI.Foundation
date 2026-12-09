# Rafenely.UI.Foundation — Reglas del Repositorio

## Stack y Entorno
- **Runtime:** .NET 11 (`Nullable: enable`, `ImplicitUsings: enable`).
- **Tipo de proyecto:** Razor Class Library (`Microsoft.NET.Sdk.Razor`) orientada exclusivamente a `net11.0`.
- **Pruebas:** `xUnit`, `bUnit` y `NSubstitute` en `tests/Rafenely.UI.Foundation.Tests/`.

## Fronteras Estrictas de Arquitectura
1. **Cero dependencias de plataforma host:** **prohibido** referenciar `Microsoft.Maui.*` o APIs específicas de sistema operativo/plataforma. Toda integración con el host (como persistencia de preferencias) debe exponerse mediante abstracciones (`IPreferencesStore`, `ISettingSection`, etc.).
2. **Cero acoplamiento a apps específicas:** **prohibido** referenciar `RafeNote.*` o cualquier otra aplicación consumidora. Los contratos, componentes y estilos deben ser 100 % genéricos y reutilizables.
3. **Contratos clave:** `NavItem`, `IAppFeedbackService`, `IPreferencesStore`, `ISettingSection`, `RafenelyUIOptions`, `AddRafenelyUI()`, `NavigationRegistry`, `RafenelyMainLayout`, `SettingsPage`.
4. **Estilos:** mantener los tokens CSS en `src/Rafenely.UI.Foundation/wwwroot/css/rafenely-tokens.css` (modo oscuro por defecto) y CSS aislado por componente (`*.razor.css`).

## Estándares de Código
- **Documentación XML obligatoria:** comentarios XML (`/// <summary>`, `<param>`, `<returns>`) obligatorios en todas las interfaces públicas, registros/tipos públicos y métodos de extensión de `Rafenely.UI.Foundation`.
- **Nulabilidad y calidad:** compilar y ejecutar pruebas con **0 errores y 0 warnings** (cero warnings `CS86xx`).
- **DI limpia:** usar `TryAddSingleton` para implementaciones por defecto (como `InMemoryPreferencesStore`) para no sobrescribir registros del host.
- **Pruebas:** cualquier nuevo componente, servicio o contrato público debe incluir pruebas unitarias o de bUnit en `tests/Rafenely.UI.Foundation.Tests/`.

## Flujo del Agente
- Ignorar siempre carpetas `bin/`, `obj/`, `.vs/` y `.git/`.
- Ejecutar `dotnet test Rafenely.UI.Foundation.sln` desde la raíz del repositorio al concluir cada cambio estructural o fase.
- **Regla de parada:** si un error de compilación o NuGet se repite 2 veces seguidas, detenerse, reportar el error exacto y esperar instrucciones en lugar de iterar a ciegas.
