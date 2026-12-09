# Rafenely.UI.Foundation

Librería reutilizable de UI (**Razor Class Library**) sobre **.NET 11** para aplicaciones Blazor y .NET MAUI Blazor Hybrid del ecosistema RafeStudios.

## Capacidades principales

- **Layout responsivo (`RafenelyMainLayout` + `NavMenu`):** shell de aplicación con barra lateral/navegación impulsada por DI y soporte de temas claro/oscuro (`data-theme`, modo oscuro por defecto).
- **Navegación por DI (`NavItem`, `NavigationRegistry`, `RafenelyUIOptions`):** registro fluido de rutas ordenadas mediante `services.AddRafenelyUI(...)`.
- **Feedback visual (`IAppFeedbackService`, `AppFeedbackService`):** notificaciones toast tipadas (`Info`, `Success`, `Warning`, `Error`) con auto-descarte opcional y semántica ARIA.
- **Preferencias agnósticas (`IPreferencesStore`, `InMemoryPreferencesStore`):** abstracción de almacenamiento clave-valor para que cada host inyecte su propia implementación (por ejemplo, `Preferences.Default` en MAUI) con respaldo en memoria por defecto.
- **Página de configuración modular (`SettingsPage` en `/settings`, `ISettingSection`):** selector de tema integrado y renderizado dinámico de secciones registradas por la aplicación host.
- **Tokens CSS (`wwwroot/css/rafenely-tokens.css`):** sistema de variables CSS con tema oscuro por defecto y variante clara.

## Estructura del repositorio

```text
Rafenely.UI.Foundation/
├── src/
│   └── Rafenely.UI.Foundation/          # Razor Class Library (net11.0)
├── tests/
│   └── Rafenely.UI.Foundation.Tests/    # Suite xUnit + bUnit + NSubstitute (net11.0)
├── .agent/rules/architecture.md         # Reglas estrictas de arquitectura
├── AGENTS.md                            # Guía y estándares para agentes
└── Rafenely.UI.Foundation.sln
```

## Reglas estrictas de diseño

1. **Runtime:** `.NET 11` (`Nullable: enable`, `ImplicitUsings: enable`).
2. **Aislamiento total:** cero referencias a `Microsoft.Maui.*` ni a aplicaciones específicas (como `RafeNote.*`).
3. **Documentación XML obligatoria:** toda interfaz pública, tipo público y método de extensión debe incluir comentarios XML (`/// <summary>`).
4. **Calidad:** compilación y pruebas con **0 errores y 0 warnings** (incluidos warnings de nulabilidad `CS86xx`).

## Compilación y pruebas

```bash
dotnet test Rafenely.UI.Foundation.sln
```
