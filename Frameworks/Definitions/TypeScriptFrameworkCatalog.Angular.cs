using AioMcp.Plugins.CodeIntelligence.Sdk.Frameworks;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Frameworks
{
    internal static partial class TypeScriptFrameworkCatalog
    {
        private static FrameworkInput Angular() => new()
        {
            Id = "angular",
            Name = "Angular",
            Description = "TypeScript application framework with standalone components, templates, dependency injection, signals/RxJS and Angular CLI tooling.",
            Packages = ["@angular/core", "@angular/common", "@angular/router"],
            Files = ["angular.json"],
            Tags = ["components", "rxjs", "signals", "standalone", "di"],
            SkillFileTypes = [".ts", ".html", ".css", ".scss", ".less"],
            Examples =
            [
                "Create a standalone Angular component folder with template, styles, spec and story",
                "Review Angular component boundaries, signals/RxJS and services",
                "Add TestBed specs and Playwright E2E coverage"
            ],
            References =
            [
                new FrameworkReference("Angular documentation", "https://angular.dev/overview"),
                new FrameworkReference("Angular testing", "https://angular.dev/guide/testing"),
                new FrameworkReference("Storybook for Angular", "https://storybook.js.org/docs/get-started/frameworks/angular")
            ],
            Standards =
            [
                "Prefer standalone components with explicit imports; keep components small and focused on one responsibility.",
                "Use signals for local/synchronous reactive state and RxJS for async streams; use OnPush change detection with immutable updates.",
                "Inject dependencies with the inject() function; keep constructors free of business logic.",
                "Type forms (Reactive Forms) and HTTP interactions; validate API data at boundaries.",
                "Use OnDestroy/takeUntilDestroyed for subscriptions and avoid manual DOM manipulation."
            ],
            Architecture =
            [
                "Organise by feature under app/features/{feature} and keep shared UI in app/shared; core services/guards/interceptors live in app/core.",
                "Use lazy-loaded route configurations for feature areas and keep AppComponent/route files thin.",
                "Never create a god service or god component; split by domain responsibility and expose focused APIs."
            ],
            Tree = """
                src/
                  main.ts
                  app/
                    app.component.ts
                    app.config.ts
                    app.routes.ts
                    components/
                      {component-name}/
                        {component-name}.component.ts
                        {component-name}.component.html
                        {component-name}.component.scss
                        {component-name}.component.spec.ts
                        {component-name}.stories.ts
                        index.ts
                    features/
                      {feature}/
                        {feature}.routes.ts
                        components/
                        services/
                    shared/
                    core/
                      services/
                      guards/
                      interceptors/
                  environments/
                  styles.scss
                public/
                tests/
                  e2e/
                """,
            LayoutNotes =
            [
                "Each component gets its own folder with .ts/.html/.style/.spec files colocated; index.ts is the public barrel.",
                "Feature folders own their routes, state and services; shared holds reusable presentational components/pipes/directives.",
                "Keep environment and global styles configuration scoped at the app root."
            ],
            Testing =
            [
                "Unit/component tests: Jasmine/Karma or Jest with Angular TestBed; use ComponentHarness or Angular Testing Library for DOM interactions.",
                "Use HttpTestingController for HTTP and provideHttpClientTesting; test signals and RxJS streams deterministically.",
                "End-to-end: Playwright or Cypress for critical workflows.",
                "Storybook (@storybook/angular) for component states and visual review."
            ],
            Tooling =
            [
                "Angular CLI (ng build/test/lint depending on workspace scripts) with strict TypeScript and strict templates.",
                "ESLint with angular-eslint + typescript-eslint and Prettier.",
                "Storybook (@storybook/angular), Angular DevTools and source maps for profiling."
            ],
            Validation =
            [
                "Angular build, strict template type check and ESLint/Prettier checks pass.",
                "TestBed specs and Storybook stories for changed components pass.",
                "Bundle budgets and lazy route boundaries remain within configured limits."
            ]
        };
    }
}
