## Resumen del cambio

- **Tipo:** _Ej. `feat` / `fix` / `chore` / `docs`_
- **Alcance:** _Ej. Componentes, servicios, estilos, CI_

### Qué cambia
- _Describe de forma concisa los cambios funcionales y técnicos incluidos en este PR._

---

## Evidencia de verificación

### Compilación y pruebas
| Verificación | Resultado | Notas |
| :--- | :--- | :--- |
| `dotnet build Rafenely.UI.Foundation.sln --configuration Release -warnaserror` | _OK_ | _0 errores, 0 warnings_ |
| `dotnet test Rafenely.UI.Foundation.sln --configuration Release` (`xUnit` / `bUnit` / `NSubstitute`) | _X/X pasadas_ | _0 fallos, 0 omitidas_ |
| Cobertura (`XPlat Code Coverage` / `ReportGenerator`) | _Líneas: XX.X% / Ramas: XX.X%_ | _Excluye `Rafenely.UI.Foundation.Tests`_ |
| Pipeline CI (`build-and-test`) | _OK_ | _Verde en GitHub Actions_ |

---

## Checklist estándar de RafeStudios

### Alcance y proceso
- [ ] Cambios estrictamente acotados al objetivo del PR (sin *scope creep*).
- [ ] Rama de trabajo creada desde `main` o `dev` (sin commits directos a `main`/`dev`) y commits en formato Conventional Commits.
- [ ] Sin archivos temporales ni artefactos de compilación/pruebas (`TestResults/`, `bin/`, `obj/`, `Library/`, `.local/`, `.nuget/`).

### Calidad de compilación y pruebas
- [ ] Compilación en `Release` con `-warnaserror` (**0 errores y 0 warnings**, incluidos `CS86xx`).
- [ ] Todas las pruebas (`xUnit`, `bUnit` y `NSubstitute`) pasan al 100 %.
- [ ] Cualquier nuevo componente, servicio o contrato público incluye pruebas en `tests/Rafenely.UI.Foundation.Tests/`.
- [ ] Cobertura (`XPlat Code Coverage`) revisada y sin regresiones inesperadas.

### Fronteras de arquitectura (`.agent/rules/architecture.md` y `AGENTS.md`)
- [ ] `.NET 11` (`net11.0`) con `Nullable: enable` e `ImplicitUsings: enable`.
- [ ] **Cero dependencias de plataforma host:** sin referencias a `Microsoft.Maui.*` ni APIs específicas de sistema operativo/plataforma; toda integración con el host se expone mediante abstracciones (`IPreferencesStore`, `ISettingSection`, etc.).
- [ ] **Cero acoplamiento a apps consumidoras:** sin referencias a `RafeNote.*` ni a ninguna aplicación específica.
- [ ] Documentación XML (`/// <summary>`, `<param>`, `<returns>`) presente en todas las interfaces públicas, tipos públicos y métodos de extensión de `src/Rafenely.UI.Foundation`.
- [ ] DI limpia con `TryAddSingleton` para implementaciones por defecto (no sobrescribe registros del host).
- [ ] Tokens CSS mantenidos en `src/Rafenely.UI.Foundation/wwwroot/css/rafenely-tokens.css` (modo oscuro por defecto) y estilos aislados por componente (`*.razor.css`).

---

> **Política de fusión:** Este PR está listo para revisión humana. La aprobación final y la integración corresponden exclusivamente al desarrollador. Ningún agente ejecuta `gh pr merge`, usa `--force` ni hace push directo a `dev` o `main`.
