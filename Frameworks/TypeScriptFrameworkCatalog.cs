using System.Text;
using AioMcp.Plugins.CodeIntelligence.Sdk.Frameworks;
using AioMcp.Plugins.CodeIntelligence.TypeScript.Capabilities;

namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Frameworks
{
    /// <summary>
    /// Framework metadata, best-practice knowledge, directory conventions, testing/tooling guidance
    /// and component-creation capabilities for the major JavaScript/TypeScript frameworks.
    /// </summary>
    internal static class TypeScriptFrameworkCatalog
    {
        private static readonly string[] CommonScoping =
        [
            "Scope framework detection, code, tests and tooling to the directory/package that owns the framework (for example apps/web or packages/admin in a workspace); never assume one framework applies to the whole monorepo.",
            "Keep each component in its own folder with implementation, styles, tests and stories colocated; avoid god components, god hooks/composables and god route files.",
            "Keep feature/domain folders bounded and cohesive; import across packages only through public entry points or workspace aliases, never deep relative paths into another package's internals."
        ];

        private static readonly string[] CommonTesting =
        [
            "Test behaviour users observe rather than implementation details; cover success, empty/loading, error, boundary and accessibility states.",
            "Prefer integration tests through the real component/router; use test doubles only at network and external boundaries.",
            "Keep tests deterministic and isolated: no shared mutable fixtures, sleeps or order dependence."
        ];

        private static readonly string[] CommonToolingValidation =
        [
            "Lint and format the changed files with the repository's ESLint/Prettier configuration.",
            "Run TypeScript type checking and the framework's build command.",
            "Run the focused unit/component tests and the relevant E2E smoke test."
        ];

        private static readonly IReadOnlyList<FrameworkProfile> ProfileList = BuildAll();
        private static readonly IReadOnlyDictionary<string, FrameworkProfile> Profiles =
            ProfileList.ToDictionary(profile => profile.Descriptor.Id, StringComparer.OrdinalIgnoreCase);

        internal static IReadOnlyList<FrameworkProfile> All => ProfileList;

        internal static FrameworkProfile Get(string id)
        {
            if (!Profiles.TryGetValue(id, out var profile))
            {
                throw new KeyNotFoundException($"Unknown TypeScript framework profile '{id}'.");
            }

            return profile;
        }

        internal static bool Has(string id) => Profiles.ContainsKey(id);

        private static IReadOnlyList<FrameworkProfile> BuildAll() =>
        [
            Build(React()),
            Build(NextJs()),
            Build(Vue()),
            Build(Nuxt()),
            Build(Angular()),
            Build(SolidJs()),
            Build(Svelte()),
            Build(Astro()),
            Build(Preact()),
            Build(Ember()),
            Build(Qwik()),
            Build(Remix()),
            Build(Lit())
        ];

        private static FrameworkProfile Build(FrameworkInput input)
        {
            var tags = new[] { "javascript", "typescript", "framework", input.Id }
                .Concat(input.Tags)
                .Where(tag => !string.IsNullOrWhiteSpace(tag))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
            var descriptor = new FrameworkDescriptor
            {
                Id = input.Id,
                Name = input.Name,
                Description = input.Description,
                Ecosystem = "javascript",
                Languages = ["typescript", "javascript"],
                Tags = tags,
                Version = "1.0.0",
                CategoryId = $"software.{input.Id}-engineering",
                CategoryName = $"{input.Name} Engineering",
                Examples = input.Examples,
                RecommendedSkills = ["typescript-engineering"]
            };
            var detection = new FrameworkDetectionRules
            {
                Packages = input.Packages,
                Files = input.Files,
                FileExtensions = input.FileExtensions,
                ImportMarkers = input.ImportMarkers
            };

            var validation = input.Validation.Count > 0 ? input.Validation : CommonToolingValidation;
            var standardsContent = new StringBuilder()
                .Append("## Standards\n\n").Append(Bullets(input.Standards))
                .Append("\n\n## Architecture and boundaries\n\n").Append(Bullets(input.Architecture))
                .Append("\n\n## Validation\n\n").Append(Bullets(validation))
                .ToString();
            var layoutContent = new StringBuilder()
                .Append("## Directory layout\n\n```text\n").Append(input.Tree.Trim()).Append("\n```\n\n")
                .Append("## Scoping rules\n\n").Append(Bullets(CommonScoping.Concat(input.LayoutNotes)))
                .Append("\n\n## Validation\n\n").Append(Bullets(validation))
                .ToString();
            var testingContent = new StringBuilder()
                .Append("## Recommended test stack\n\n").Append(Bullets(input.Testing))
                .Append("\n\n## Testing practices\n\n").Append(Bullets(CommonTesting))
                .Append("\n\n## Validation\n\n").Append(Bullets(CommonToolingValidation))
                .ToString();
            var toolingContent = new StringBuilder()
                .Append("## Recommended tooling\n\n").Append(Bullets(input.Tooling))
                .Append("\n\n## Validation\n\n").Append(Bullets(CommonToolingValidation))
                .ToString();

            var knowledge = new List<FrameworkKnowledge>
            {
                new()
                {
                    Id = $"{input.Id}-standards",
                    Kind = FrameworkKnowledgeKind.Standard,
                    Title = $"{input.Name} standards and architecture",
                    Summary = $"Core {input.Name} engineering standards, architecture boundaries and validation criteria.",
                    Content = standardsContent,
                    Tags = tags.Concat(["standards", "architecture"]).Distinct(StringComparer.OrdinalIgnoreCase).ToArray(),
                    References = input.References
                },
                new()
                {
                    Id = $"{input.Id}-project-structure",
                    Kind = FrameworkKnowledgeKind.Pattern,
                    Title = $"{input.Name} project structure and directory scoping",
                    Summary = $"Recommended {input.Name} directory layout, component folder conventions and monorepo scoping rules.",
                    Content = layoutContent,
                    Tags = tags.Concat(["structure", "directories", "scoping"]).Distinct(StringComparer.OrdinalIgnoreCase).ToArray()
                },
                new()
                {
                    Id = $"{input.Id}-testing",
                    Kind = FrameworkKnowledgeKind.Checklist,
                    Title = $"{input.Name} testing strategy",
                    Summary = $"Testing frameworks, levels and practices for {input.Name} components, routes and features.",
                    Content = testingContent,
                    Tags = tags.Concat(["testing", "quality"]).Distinct(StringComparer.OrdinalIgnoreCase).ToArray()
                },
                new()
                {
                    Id = $"{input.Id}-tooling",
                    Kind = FrameworkKnowledgeKind.Guideline,
                    Title = $"{input.Name} tooling, ESLint and Storybook",
                    Summary = $"Recommended {input.Name} linting, formatting, Storybook, build and developer tooling.",
                    Content = toolingContent,
                    Tags = tags.Concat(["tooling", "eslint", "storybook"]).Distinct(StringComparer.OrdinalIgnoreCase).ToArray()
                }
            };

            var skillId = FrameworkComponentScaffolder.SkillId(input.Id);
            var capabilityDescriptor = FrameworkComponentScaffolder.DescribeCapability(descriptor, skillId);
            var capability = new FrameworkCapability(
                capabilityDescriptor,
                FrameworkComponentScaffolder.CreateHandler(input.Id));
            var baseSkill = FrameworkKnowledgeSkillBuilder.Build(descriptor, knowledge, [capability]);
            var skill = baseSkill with
            {
                Description =
                    $"Focused {input.Name} guidance covering best practices, directory-scoped project structure, component conventions, testing, ESLint, Storybook and tooling. " +
                    $"Load only when working with {input.Name} code or its framework capabilities.",
                Categories = new[] { "typescript", "javascript", "framework", input.Id, "engineering" }
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToArray(),
                FileTypes = input.SkillFileTypes.Count > 0 ? input.SkillFileTypes : [".ts", ".tsx", ".js", ".jsx"],
                Examples = input.Examples,
                WorkflowGuidance =
                [
                    $"Load this skill just-in-time when the task touches {input.Name}; do not preload it for unrelated frameworks or stages.",
                    "Scope work to the framework's workspace/package directory and its boundaries; use Code Intelligence capabilities for source inspection and edits.",
                    "Follow the framework's structure, testing and ESLint/Storybook guidance and validate with lint, type checks, tests and build."
                ]
            };

            return new FrameworkProfile(descriptor, detection, knowledge, skill, capability);
        }

        private static string Bullets(IEnumerable<string> values) =>
            string.Join("\n", values.Where(value => !string.IsNullOrWhiteSpace(value)).Select(value => "- " + value.Trim()));

        private static FrameworkInput React() => new()
        {
            Id = "react",
            Name = "React",
            Description = "Component-based JavaScript/TypeScript UI library using JSX, function components, hooks and colocated component folders.",
            Packages = ["react", "react-dom"],
            ImportMarkers = ["from \"react\"", "from 'react'"],
            Tags = ["ui", "components", "hooks", "jsx", "tsx"],
            Examples =
            [
                "Create a typed React component folder with styles, tests and Storybook story",
                "Review React hooks, state boundaries and component decomposition",
                "Add React Testing Library tests and Storybook coverage"
            ],
            References =
            [
                new FrameworkReference("React documentation", "https://react.dev/learn"),
                new FrameworkReference("React Testing Library", "https://testing-library.com/docs/react-testing-library/intro/"),
                new FrameworkReference("Storybook for React", "https://storybook.js.org/docs/get-started/frameworks/react")
            ],
            Standards =
            [
                "Use function components and hooks; do not add class components for new code.",
                "Type props and state explicitly; avoid any, non-null assertions and hidden mutable module state.",
                "Keep components pure and focused: derive state during render, lift only shared state, and use effects only to synchronise with external systems (with cleanup).",
                "Provide semantic HTML, labels, keyboard behaviour and visible focus; split large screens into feature components instead of god components.",
                "Isolate data fetching and side effects in hooks/services with cancellation/abort handling and explicit loading, empty and error states."
            ],
            Architecture =
            [
                "Organise by feature/domain first, with reusable primitives in src/components/ui and shared hooks in src/hooks.",
                "Keep App.tsx and route files as thin composition shells; never turn them into god files containing business logic.",
                "Use React Context for stable cross-cutting concerns and a dedicated store (for example Zustand or Redux Toolkit) only when global state truly requires it.",
                "Define a clear API boundary (src/lib/api or feature services) so components do not call fetch/axios directly.",
                "Use path aliases configured in tsconfig/vite instead of long relative imports."
            ],
            Tree = """
                src/
                  index.tsx
                  App.tsx
                  components/
                    ui/                         # shared primitives (Button, Dialog)
                    {ComponentName}/
                      {ComponentName}.tsx
                      {ComponentName}.module.css # or .css/.scss/.less
                      {ComponentName}.test.tsx
                      {ComponentName}.stories.tsx
                      index.ts
                  hooks/
                    use{Domain}.ts
                  features/
                    {feature}/
                      components/
                      hooks/
                      api.ts
                  pages/                        # or routes/ when using a router
                    {Page}/
                      {Page}.tsx
                      {Page}.test.tsx
                  lib/
                  styles/
                """,
            LayoutNotes =
            [
                "One component per folder with its test, story and style colocated; index.ts exposes only the public component API.",
                "Route/page components compose feature components; feature folders own their hooks and API calls.",
                "Keep global styles and theme tokens in src/styles and avoid dumping unrelated helpers into src/components."
            ],
            Testing =
            [
                "Unit/component tests: Vitest or Jest with React Testing Library and @testing-library/user-event (jsdom/happy-dom).",
                "Mock network boundaries with MSW instead of mocking React internals; test loading, empty, error and success states.",
                "Test hooks through components or renderHook; use Storybook play functions for interaction and accessibility checks.",
                "End-to-end: Playwright or Cypress for critical user journeys, routing and authentication flows.",
                "Run focused tests with coverage where configured; do not rely on snapshots for behaviour."
            ],
            Tooling =
            [
                "TypeScript strict mode + Vite (or the repository's existing build tool).",
                "ESLint with typescript-eslint, eslint-plugin-react, eslint-plugin-react-hooks and eslint-plugin-jsx-a11y; Prettier for formatting.",
                "Storybook (@storybook/react-vite) with essential addons (a11y, interactions) and stories colocated with components.",
                "React DevTools/Profiler and bundle analyzer for performance investigations; avoid premature memoisation."
            ],
            Validation =
            [
                "ESLint, Prettier check and TypeScript type check pass for changed files.",
                "React Testing Library tests cover success, error, loading and accessibility states; E2E smoke test passes where applicable.",
                "Storybook builds and changed stories render without console errors.",
                "Production build succeeds with no god components introduced."
            ]
        };

        private static FrameworkInput NextJs() => new()
        {
            Id = "nextjs",
            Name = "Next.js",
            Description = "React framework for server-rendered and static applications with the App Router, server components, route handlers and file-system routing.",
            Packages = ["next"],
            Files = ["next.config.js", "next.config.mjs", "next.config.ts", "next.config.cjs"],
            ImportMarkers = ["from \"next/", "from 'next/"],
            Tags = ["react", "ssr", "ssg", "rsc", "app-router"],
            Examples =
            [
                "Create a Next.js component with Storybook story and tests",
                "Review App Router server/client component boundaries and route structure",
                "Plan Playwright E2E tests for Next.js routes"
            ],
            References =
            [
                new FrameworkReference("Next.js documentation", "https://nextjs.org/docs"),
                new FrameworkReference("Next.js testing", "https://nextjs.org/docs/app/guides/testing"),
                new FrameworkReference("Storybook for Next.js", "https://storybook.js.org/docs/get-started/frameworks/nextjs")
            ],
            Standards =
            [
                "Default to Server Components in the App Router; add \"use client\" only at the smallest interactive leaf boundary.",
                "Do not import server-only code or secrets into client components; keep server utilities in server-only modules.",
                "Fetch data in server components, route handlers or server actions with explicit caching/revalidation choices.",
                "Provide loading.tsx, error.tsx and not-found.tsx boundaries where routes can fail or suspend.",
                "Keep client bundles small: dynamic import heavy widgets and avoid god pages or monolithic client components."
            ],
            Architecture =
            [
                "Scope routes and private folders under app/(group)/{feature}/ with _components/_lib private folders; share UI through src/components.",
                "Keep route files thin: delegate data access to src/lib or feature/server modules and UI to components.",
                "Use route handlers (app/api/.../route.ts) for webhooks/HTTP APIs and server actions for form mutations.",
                "Use metadata APIs for SEO and validate environment variables at startup."
            ],
            Tree = """
                src/
                  app/
                    layout.tsx
                    page.tsx
                    error.tsx
                    loading.tsx
                    (dashboard)/
                      dashboard/
                        page.tsx
                        _components/
                    api/
                      {resource}/
                        route.ts
                  components/
                    {ComponentName}/
                      {ComponentName}.tsx
                      {ComponentName}.module.css
                      {ComponentName}.test.tsx
                      {ComponentName}.stories.tsx
                      index.ts
                  hooks/
                  lib/                          # server data access, validation, utilities
                  styles/
                public/
                """,
            LayoutNotes =
            [
                "Next.js supports app/ at the project root or under src/app; keep the chosen layout consistent per package.",
                "Route groups scope layouts and features without changing URLs; private _folders keep route internals out of routing.",
                "Colocate route-specific components under the route segment's _components folder, shared components under src/components."
            ],
            Testing =
            [
                "Unit/component tests: Vitest (or Jest with next/jest) + React Testing Library; mock next/navigation and next/router at module boundaries.",
                "Use MSW for fetch/server boundaries and test Server Components through rendered output or route integration tests.",
                "End-to-end: Playwright for routing, server rendering, forms, redirects and auth flows.",
                "Storybook (@storybook/nextjs-vite or @storybook/nextjs) for component states, with play functions for interactions.",
                "Run next build (or the package's build command) in CI to catch RSC/client boundary errors."
            ],
            Tooling =
            [
                "TypeScript strict mode and Next.js's existing build tooling.",
                "ESLint with eslint-config-next (core-web-vitals) plus typescript-eslint; Prettier.",
                "Storybook configured with the Next.js framework preset; note which stories require client components.",
                "@next/bundle-analyzer or built-in bundle inspection for client bundle regressions."
            ],
            Validation =
            [
                "Lint, type check and next build succeed with no server/client boundary violations.",
                "Route tests cover loading, error and not-found boundaries; E2E smoke test passes.",
                "Client bundle impact reviewed for new client components."
            ]
        };

        private static FrameworkInput Vue() => new()
        {
            Id = "vue",
            Name = "Vue",
            Description = "Progressive JavaScript/TypeScript framework using single-file components, the Composition API, composables and scoped styles.",
            Packages = ["vue"],
            FileExtensions = [".vue"],
            ImportMarkers = ["from \"vue\"", "from 'vue'"],
            Tags = ["sfc", "composition-api", "components", "vite"],
            SkillFileTypes = [".ts", ".tsx", ".vue", ".js", ".jsx"],
            Examples =
            [
                "Create a typed Vue single-file component folder with test and story",
                "Review Vue composables, props/emits and Pinia state boundaries",
                "Add Vitest and Storybook coverage for Vue components"
            ],
            References =
            [
                new FrameworkReference("Vue documentation", "https://vuejs.org/guide/introduction.html"),
                new FrameworkReference("Vue Testing Library", "https://test-utils.vuejs.org/"),
                new FrameworkReference("Storybook for Vue", "https://storybook.js.org/docs/get-started/frameworks/vue3-vite")
            ],
            Standards =
            [
                "Use single-file components with <script setup lang=\"ts\"> and the Composition API for new code.",
                "Declare props and emits with types (defineProps/defineEmits); never mutate props directly.",
                "Extract reusable stateful logic into composables (useX) instead of duplicating lifecycle watchers in components.",
                "Keep components small and focused; use slots and composition instead of deep prop drilling.",
                "Use scoped styles or CSS modules; ensure accessible markup and keyboard behaviour."
            ],
            Architecture =
            [
                "Separate route views (views/ or pages/) from reusable components (components/), and keep shared state in stores/ (Pinia).",
                "Keep API calls in services/ or feature composables; views should compose components and handle routing only.",
                "Group complex features under src/features/{feature} with components/composables/stores colocated."
            ],
            Tree = """
                src/
                  main.ts
                  App.vue
                  components/
                    {ComponentName}/
                      {ComponentName}.vue
                      {ComponentName}.test.ts
                      {ComponentName}.stories.ts
                      index.ts
                  composables/
                    use{Domain}.ts
                  views/                        # or pages/
                    {Page}View.vue
                  router/
                    index.ts
                  stores/
                    {domain}.ts
                  services/
                  assets/
                  styles/
                tests/
                  unit/
                """,
            LayoutNotes =
            [
                "One SFC per component folder with its test and story colocated; index.ts exposes the component.",
                "Views own route-level composition; feature folders own their own components and composables.",
                "Pinia stores are per domain, not one global god store."
            ],
            Testing =
            [
                "Unit/component tests: Vitest + @vue/test-utils or Vue Testing Library with jsdom/happy-dom.",
                "Test composables with Vitest and Pinia with @pinia/testing or createPinia per test.",
                "End-to-end: Playwright or Cypress for routing, forms and critical user journeys.",
                "Storybook (@storybook/vue3-vite) for component states and interaction tests."
            ],
            Tooling =
            [
                "vue-tsc --noEmit for template and script type checking; Vite build.",
                "ESLint with eslint-plugin-vue, typescript-eslint and Prettier.",
                "Storybook (@storybook/vue3-vite), Vue DevTools and Vitest."
            ],
            Validation =
            [
                "vue-tsc, ESLint and Prettier checks pass.",
                "Vitest component/composable tests and changed Storybook stories pass.",
                "Vite production build succeeds."
            ]
        };

        private static FrameworkInput Nuxt() => new()
        {
            Id = "nuxt",
            Name = "Nuxt",
            Description = "Vue meta-framework with file-based routing, auto-imports, Nitro server routes, layouts and SSR/SSG support.",
            Packages = ["nuxt", "nuxt3"],
            Files = ["nuxt.config.ts", "nuxt.config.js", "nuxt.config.mjs"],
            FileExtensions = [".vue"],
            ImportMarkers = ["from \"#app\"", "from 'nuxt/app'"],
            Tags = ["vue", "ssr", "nitro", "auto-imports"],
            SkillFileTypes = [".ts", ".tsx", ".vue", ".js", ".jsx"],
            Examples =
            [
                "Create a Nuxt component folder with tests and story",
                "Review Nuxt pages, composables and server API boundaries",
                "Add Nitro route tests and Playwright E2E coverage"
            ],
            References =
            [
                new FrameworkReference("Nuxt documentation", "https://nuxt.com/docs/getting-started/introduction"),
                new FrameworkReference("Nuxt testing", "https://nuxt.com/docs/getting-started/testing"),
                new FrameworkReference("Storybook for Vue", "https://storybook.js.org/docs/get-started/frameworks/vue3-vite")
            ],
            Standards =
            [
                "Follow Nuxt conventions: pages/ for file-based routes, layouts/ for shells and components/ for auto-imported components.",
                "Use composables/ for auto-imported reusable state; use useState or Pinia for shared state and avoid module-level mutable state across SSR requests.",
                "Use useFetch/useAsyncData with explicit keys and error handling; never expose secrets—use runtimeConfig public keys only for client values.",
                "Validate server API inputs (server/api) and keep Nitro handlers small, delegating to server/utils services.",
                "Keep pages and layouts thin; avoid god pages or duplicated data-fetching logic across components."
            ],
            Architecture =
            [
                "Scope domain logic into composables and server/utils; pages compose components and handle route metadata only.",
                "Use middleware/ for cross-cutting route concerns and plugins/ only for genuinely app-wide setup.",
                "Group components by domain folder (components/{domain}/{Name}/...) so auto-import names remain clear."
            ],
            Tree = """
                app.vue
                nuxt.config.ts
                pages/
                  index.vue
                  {feature}/
                    index.vue
                layouts/
                  default.vue
                components/
                  {ComponentName}/
                    {ComponentName}.vue
                    {ComponentName}.test.ts
                    {ComponentName}.stories.ts
                    index.ts
                composables/
                  use{Domain}.ts
                stores/
                server/
                  api/
                    {resource}.ts
                  utils/
                middleware/
                plugins/
                assets/
                public/
                tests/
                """,
            LayoutNotes =
            [
                "Nuxt auto-imports components from components/; each component still lives in its own folder with test and story colocated.",
                "Server code stays under server/ and is never imported into client code.",
                "Feature directories under pages/ and components/ map to product domains, not technical layers."
            ],
            Testing =
            [
                "Unit/component tests: Vitest + @nuxt/test-utils + @vue/test-utils or Vue Testing Library.",
                "Server route/composable tests with @nuxt/test-utils; use Playwright for SSR/hydration E2E flows.",
                "Storybook (@storybook/vue3-vite) for component states and interactions."
            ],
            Tooling =
            [
                "nuxt typecheck (or nuxi typecheck) and nuxi build.",
                "ESLint with @nuxt/eslint (or eslint-plugin-vue + typescript-eslint) and Prettier.",
                "Nuxt DevTools, Storybook and Vitest."
            ],
            Validation =
            [
                "Nuxt typecheck, ESLint and Prettier checks pass.",
                "Vitest tests cover composables and components; Playwright smoke test covers SSR/hydration.",
                "nuxi build succeeds."
            ]
        };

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

        private static FrameworkInput SolidJs() => new()
        {
            Id = "solidjs",
            Name = "SolidJS",
            Description = "Fine-grained reactive JavaScript/TypeScript UI library using signals, memos, resources, control-flow components and JSX.",
            Packages = ["solid-js", "@solidjs/start"],
            Files = ["solid.config.ts", "solid.config.js"],
            ImportMarkers = ["from \"solid-js\"", "from 'solid-js'"],
            Tags = ["signals", "fine-grained-reactivity", "components", "jsx"],
            Examples =
            [
                "Create a typed SolidJS component folder with styles, test and story",
                "Review SolidJS signals, props reactivity and control-flow usage",
                "Add @solidjs/testing-library tests and Storybook coverage"
            ],
            References =
            [
                new FrameworkReference("SolidJS documentation", "https://docs.solidjs.com/"),
                new FrameworkReference("Solid Testing Library", "https://github.com/solidjs/solid-testing-library"),
                new FrameworkReference("Storybook SolidJS", "https://storybook.js.org/community/storybook-solidjs-vite/")
            ],
            Standards =
            [
                "Components run once: use signals, memos, effects and createResource for reactive values; do not expect React-style re-renders.",
                "Do not destructure props in component signatures—access props.x or use splitProps/mergeProps to preserve reactivity.",
                "Use <Show>, <For>/<Index>, <Switch>/<Match> for control flow and Suspense/ErrorBoundary for async and errors.",
                "Keep components small; extract reactive logic into primitives/custom hooks under src/hooks or src/primitives.",
                "Use createStore for nested state and Context for dependency injection; ensure accessible markup."
            ],
            Architecture =
            [
                "Separate route/page components from reusable components; keep reactive primitives and stores in dedicated folders.",
                "Keep API/data fetching in resources or service modules; components should not become god files.",
                "Use feature folders for complex domains with colocated components, primitives and tests."
            ],
            Tree = """
                src/
                  index.tsx
                  App.tsx
                  components/
                    {ComponentName}/
                      {ComponentName}.tsx
                      {ComponentName}.module.css
                      {ComponentName}.test.tsx
                      {ComponentName}.stories.tsx
                      index.ts
                  pages/                        # or routes/
                    {Page}/
                      {Page}.tsx
                      {Page}.test.tsx
                  hooks/                        # or primitives/
                    use{Domain}.ts
                  stores/
                  lib/
                  assets/
                """,
            LayoutNotes =
            [
                "One component per folder with colocated styles, tests and stories; index.ts exposes only the component API.",
                "Feature/domain folders own their reactive primitives and API calls; shared UI lives in components/ui.",
                "Route/page files compose components and handle Suspense/ErrorBoundary boundaries."
            ],
            Testing =
            [
                "Unit/component tests: Vitest + @solidjs/testing-library with jsdom/happy-dom.",
                "Test reactive primitives and stores with createRoot/effect tests; cover async resources with Suspense and error states.",
                "End-to-end: Playwright for critical user journeys.",
                "Storybook with storybook-solidjs-vite for component states and interactions."
            ],
            Tooling =
            [
                "TypeScript strict mode and Vite/SolidStart build.",
                "ESLint with typescript-eslint and eslint-plugin-solid where configured; Prettier.",
                "solid-devtools for reactivity debugging and Storybook for visual review."
            ],
            Validation =
            [
                "ESLint, Prettier and TypeScript checks pass.",
                "Vitest tests cover reactivity, conditional rendering and async states.",
                "Vite build succeeds and Solid DevTools shows no unintended effects."
            ]
        };

        private static FrameworkInput Svelte() => new()
        {
            Id = "svelte",
            Name = "Svelte",
            Description = "Compiler-based UI framework using .svelte components, runes/stores and SvelteKit for file-based routing, SSR and server routes.",
            Packages = ["svelte", "@sveltejs/kit"],
            Files = ["svelte.config.js", "svelte.config.ts", "svelte.config.mjs"],
            FileExtensions = [".svelte"],
            ImportMarkers = ["from \"svelte\"", "from 'svelte'"],
            Tags = ["components", "runes", "sveltekit", "ssr"],
            SkillFileTypes = [".ts", ".tsx", ".js", ".svelte", ".jsx"],
            Examples =
            [
                "Create a Svelte component folder with Vitest test and story",
                "Review SvelteKit routes, load functions and server boundaries",
                "Add Testing Library and Playwright coverage for SvelteKit flows"
            ],
            References =
            [
                new FrameworkReference("Svelte documentation", "https://svelte.dev/docs"),
                new FrameworkReference("SvelteKit documentation", "https://svelte.dev/docs/kit"),
                new FrameworkReference("Storybook for Svelte", "https://storybook.js.org/docs/get-started/frameworks/svelte-vite")
            ],
            Standards =
            [
                "Use Svelte 5 runes ($props, $state, $derived, $effect) for new components; keep legacy stores only where the project already uses them.",
                "Use SvelteKit file-based routes (+page.svelte, +layout.svelte, +server.ts) and load functions for data; keep +page files thin.",
                "Keep styles scoped by default; avoid :global unless integrating third-party styles deliberately.",
                "Guard browser-only APIs in onMount/browser checks; never expose server secrets to client bundles.",
                "Keep components small and accessible; avoid god +page.svelte or deeply nested component logic."
            ],
            Architecture =
            [
                "Routes own page composition; reusable components live under src/lib/components; server-only code lives under src/lib/server.",
                "Use feature folders under src/routes/{feature}/ and colocate feature components under src/lib/features/{feature} when reused.",
                "Put shared runes/stores in src/lib/stores or feature modules, not module-level mutable globals."
            ],
            Tree = """
                src/
                  routes/
                    +layout.svelte
                    +page.svelte
                    {feature}/
                      +page.svelte
                      +page.ts
                      +server.ts
                  lib/
                    components/
                      {ComponentName}/
                        {ComponentName}.svelte
                        {ComponentName}.test.ts
                        {ComponentName}.stories.ts
                        index.ts
                    features/
                    stores/
                    server/
                    utils/
                    styles/
                static/
                tests/
                  e2e/
                """,
            LayoutNotes =
            [
                "SvelteKit apps place reusable components under src/lib/components; each component has its own folder.",
                "Route files stay thin and delegate to components/load functions; server-only modules stay in src/lib/server.",
                "Tests and stories colocate with components; route E2E tests live in tests/e2e."
            ],
            Testing =
            [
                "Unit/component tests: Vitest + @testing-library/svelte with jsdom; test props, events, slots and error states.",
                "Test load functions and form actions with Vitest; use Playwright for SvelteKit routing/SSR flows.",
                "Storybook (@storybook/svelte-vite) for component states and interaction tests.",
                "Run svelte-check to catch template/script type errors."
            ],
            Tooling =
            [
                "svelte-check, Vite build (and SvelteKit's adapter/build command).",
                "ESLint with eslint-plugin-svelte + typescript-eslint; Prettier with prettier-plugin-svelte.",
                "Storybook (@storybook/svelte-vite), Svelte DevTools and Playwright."
            ],
            Validation =
            [
                "svelte-check, ESLint and Prettier checks pass.",
                "Vitest component/route tests and changed Storybook stories pass.",
                "Production build succeeds and E2E smoke test passes."
            ]
        };

        private static FrameworkInput Astro() => new()
        {
            Id = "astro",
            Name = "Astro",
            Description = "Content-focused web framework with static-first .astro components, islands architecture and optional server rendering.",
            Packages = ["astro"],
            Files = ["astro.config.mjs", "astro.config.ts", "astro.config.js"],
            FileExtensions = [".astro"],
            ImportMarkers = ["from \"astro:", "from 'astro:"],
            Tags = ["islands", "content", "ssr", "static"],
            SkillFileTypes = [".ts", ".tsx", ".js", ".jsx", ".astro"],
            Examples =
            [
                "Create an Astro component folder with scoped styles and test",
                "Review Astro islands and client hydration boundaries",
                "Add Astro Container API tests and Playwright page tests"
            ],
            References =
            [
                new FrameworkReference("Astro documentation", "https://docs.astro.build/en/getting-started/"),
                new FrameworkReference("Astro testing", "https://docs.astro.build/en/guides/testing/"),
                new FrameworkReference("Astro ESLint", "https://github.com/ota-meshi/eslint-plugin-astro")
            ],
            Standards =
            [
                "Default to static HTML; add a client:* directive only on interactive island components that truly need JavaScript.",
                "Keep frontmatter minimal and typed; move reusable data access into src/lib or content collections.",
                "Use content collections with schemas for structured content instead of ad-hoc markdown parsing.",
                "Scope styles in components; ensure accessible semantic markup and keyboard behaviour.",
                "Avoid god .astro components: split layouts, sections and islands into focused components."
            ],
            Architecture =
            [
                "Pages in src/pages compose layouts and components; layouts in src/layouts; interactive islands live under src/components.",
                "Server endpoints for SSR live under src/pages/api or src/pages/{route}.ts and stay thin, delegating to src/lib services.",
                "Client-exposed environment values must use PUBLIC_ prefix; secrets stay server-only."
            ],
            Tree = """
                astro.config.mjs
                src/
                  pages/
                    index.astro
                    {feature}/
                      index.astro
                  layouts/
                    BaseLayout.astro
                  components/
                    {ComponentName}/
                      {ComponentName}.astro
                      {ComponentName}.test.ts
                      index.ts
                  content/
                    config.ts
                    {collection}/
                  lib/
                  styles/
                public/
                tests/
                  e2e/
                """,
            LayoutNotes =
            [
                "Pages compose layouts and components; interactive islands are isolated components with explicit client directives.",
                "Content collections live in src/content with schema validation in config.ts; shared UI lives in src/components.",
                "Avoid placing business logic in .astro frontmatter—move it to src/lib."
            ],
            Testing =
            [
                "Component tests: Vitest with Astro's Container API (experimental_AstroContainer) to render and assert HTML.",
                "Content collection schema tests with Vitest.",
                "End-to-end: Playwright for pages, routing, islands and forms; visual/a11y checks where configured.",
                "Storybook support for Astro is community/limited; prefer documenting islands in Storybook via their framework and use Playwright for page-level coverage."
            ],
            Tooling =
            [
                "astro check and astro build; Vite-based dev/build pipeline.",
                "ESLint with eslint-plugin-astro + astro-eslint-parser + typescript-eslint; Prettier with prettier-plugin-astro.",
                "Astro DevTools extension and bundle analysis of client islands."
            ],
            Validation =
            [
                "astro check, ESLint and Prettier checks pass.",
                "Vitest Container API tests and Playwright smoke tests pass.",
                "astro build succeeds with intentional island hydration."
            ]
        };

        private static FrameworkInput Preact() => new()
        {
            Id = "preact",
            Name = "Preact",
            Description = "Lightweight 3kB virtual-DOM UI library with React-compatible hooks and JSX, often used for performance-sensitive or embedded UIs.",
            Packages = ["preact"],
            ImportMarkers = ["from \"preact\"", "from 'preact'"],
            Tags = ["components", "hooks", "lightweight", "jsx"],
            Examples =
            [
                "Create a typed Preact component folder with test and story",
                "Review Preact component boundaries and compat aliases",
                "Add @testing-library/preact tests and Storybook coverage"
            ],
            References =
            [
                new FrameworkReference("Preact documentation", "https://preactjs.com/guide/v10/getting-started/"),
                new FrameworkReference("Preact Testing Library", "https://testing-library.com/docs/preact-testing-library/intro/"),
                new FrameworkReference("Storybook for Preact", "https://storybook.js.org/docs/get-started/frameworks/preact-vite")
            ],
            Standards =
            [
                "Use function components and hooks from preact/hooks; keep components small and focused.",
                "Use preact/compat only deliberately when a dependency requires the React API; document the compatibility boundary.",
                "Use class for className attributes and avoid unnecessary wrapper elements.",
                "Keep props typed and state local; lift state only when shared.",
                "Prefer lazy-loaded routes/islands for performance-sensitive bundles."
            ],
            Architecture =
            [
                "Feature folders own components/hooks; shared primitives live in components/ui; API calls live in services/lib.",
                "Keep App and route files as composition shells, not god components.",
                "Configure aliases for preact/compat only in the packages/apps that need React ecosystem compatibility."
            ],
            Tree = """
                src/
                  index.tsx
                  app.tsx
                  components/
                    {ComponentName}/
                      {ComponentName}.tsx
                      {ComponentName}.module.css
                      {ComponentName}.test.tsx
                      {ComponentName}.stories.tsx
                      index.ts
                  hooks/
                  pages/                        # or routes/
                  lib/
                  assets/
                """,
            LayoutNotes =
            [
                "One component per folder with colocated styles, tests and stories.",
                "Feature folders own domain components and hooks; shared components live in components/ui.",
                "Keep compatibility aliases scoped to the app/package that requires them."
            ],
            Testing =
            [
                "Unit/component tests: Vitest + @testing-library/preact with jsdom/happy-dom.",
                "Use user-event or fireEvent for interactions; test loading/error/empty states.",
                "End-to-end: Playwright for critical flows.",
                "Storybook (@storybook/preact-vite) with interaction tests."
            ],
            Tooling =
            [
                "TypeScript strict mode and Vite with @preact/preset-vite.",
                "ESLint with typescript-eslint and React/Preact-compatible JSX rules; Prettier.",
                "Preact DevTools, Storybook and bundle size checks."
            ],
            Validation =
            [
                "ESLint, Prettier and TypeScript checks pass.",
                "Testing Library tests and Storybook stories for changed components pass.",
                "Production build succeeds and bundle size regressions are reviewed."
            ]
        };

        private static FrameworkInput Ember() => new()
        {
            Id = "ember",
            Name = "Ember",
            Description = "Batteries-included framework using Octane Glimmer components, routes/models/controllers, services and Ember CLI tooling.",
            Packages = ["ember-source", "ember-cli"],
            Files = ["ember-cli-build.js", ".ember-cli"],
            FileExtensions = [".hbs"],
            ImportMarkers = ["from \"@glimmer/component\"", "from \"@ember/component\"", "from '@ember/"],
            Tags = ["octane", "glimmer", "components", "routes", "services"],
            SkillFileTypes = [".ts", ".js", ".hbs", ".tsx", ".jsx"],
            Examples =
            [
                "Create an Ember Glimmer component folder with template, test and story",
                "Review Ember routes, services and component boundaries",
                "Add ember-qunit tests and template linting"
            ],
            References =
            [
                new FrameworkReference("Ember documentation", "https://guides.emberjs.com/release/"),
                new FrameworkReference("Ember testing", "https://guides.emberjs.com/release/testing/"),
                new FrameworkReference("Storybook for Ember", "https://storybook.js.org/docs/get-started/frameworks/ember")
            ],
            Standards =
            [
                "Use Octane Glimmer components with co-located templates and @tracked state; avoid legacy observers/computed patterns for new code.",
                "Keep routes thin: load models in route model() hooks and delegate data access to adapters/services.",
                "Use services via @service for shared state; avoid singleton god services.",
                "Use template-lint and accessible semantic markup; no heavy logic inside templates.",
                "Keep controllers minimal; derive state in getters or tracked fields."
            ],
            Architecture =
            [
                "Organise by route/feature under app/{feature}; shared components live under app/components.",
                "Keep app/styles app-wide and avoid component CSS leaking outside its scope.",
                "Scope tests to unit/integration/acceptance folders matching Ember conventions."
            ],
            Tree = """
                app/
                  components/
                    {component-name}/
                      {component-name}.hbs
                      {component-name}.ts
                      {component-name}.test.ts
                      {component-name}.stories.ts
                      index.ts
                  routes/
                    {route}.ts
                  templates/
                    {route}.hbs
                  controllers/
                  models/
                  services/
                  styles/
                tests/
                  unit/
                  integration/
                  acceptance/
                public/
                """,
            LayoutNotes =
            [
                "One Glimmer component per folder with its template, class/test and story colocated.",
                "Route modules own loading/transition logic; templates compose components.",
                "Services are domain-scoped and injected explicitly."
            ],
            Testing =
            [
                "Unit/integration tests: ember-qunit/QUnit with @ember/test-helpers (setupRenderingTest/setupTest).",
                "Test rendered output, actions and tracked state changes; use Mirage or MSW for network boundaries where configured.",
                "End-to-end/acceptance tests with ember-testing or Playwright for critical flows.",
                "Storybook (@storybook/ember) for component states where configured."
            ],
            Tooling =
            [
                "Ember CLI build/test commands from package.json; template-lint (ember-template-lint).",
                "ESLint with Ember/TypeScript plugins and Prettier.",
                "Ember Inspector and Storybook."
            ],
            Validation =
            [
                "ember-template-lint, ESLint and Prettier checks pass.",
                "ember test (focused tests where supported) passes.",
                "Production build succeeds."
            ]
        };

        private static FrameworkInput Qwik() => new()
        {
            Id = "qwik",
            Name = "Qwik",
            Description = "Resumable framework using component$ boundaries, lazy $ symbols and Qwik City file-based routing with loaders and actions.",
            Packages = ["@builder.io/qwik", "@builder.io/qwik-city"],
            ImportMarkers = ["from \"@builder.io/qwik\"", "from '@builder.io/qwik'"],
            Tags = ["resumability", "signals", "components", "qwik-city"],
            Examples =
            [
                "Create a Qwik component folder with styles, test and story setup notes",
                "Review Qwik component$ boundaries and serializable props",
                "Add Qwik City route tests and Playwright coverage"
            ],
            References =
            [
                new FrameworkReference("Qwik documentation", "https://qwik.dev/docs/"),
                new FrameworkReference("Qwik City routing", "https://qwik.dev/docs/routing/"),
                new FrameworkReference("Qwik testing", "https://qwik.dev/docs/guides/testing/")
            ],
            Standards =
            [
                "Use component$ boundaries and serializable props/captures; avoid non-serializable closures across $ boundaries.",
                "Use useSignal/useStore/useTask$ for local reactive state and routeLoader$/routeAction$ for data in Qwik City.",
                "Keep components small and lazy-load heavy widgets; do not copy React hooks/rules into Qwik.",
                "Keep route files thin and validate loader/action inputs on the server.",
                "Ensure accessible markup and avoid blocking work during render."
            ],
            Architecture =
            [
                "Routes under src/routes own layout/route composition; reusable components live in src/components.",
                "Keep server/data access in src/lib and routeLoader$/routeAction$; shared components must remain resumable and serializable.",
                "Group feature components under src/components/{feature}."
            ],
            Tree = """
                src/
                  routes/
                    layout.tsx
                    index.tsx
                    {feature}/
                      index.tsx
                  components/
                    {ComponentName}/
                      {ComponentName}.tsx
                      {ComponentName}.module.css
                      {ComponentName}.test.tsx
                      index.ts
                  lib/
                  styles/
                public/
                tests/
                """,
            LayoutNotes =
            [
                "Each component lives in its own folder with styles and tests colocated; index.ts exports the public component.",
                "Route files compose components and define loaders/actions; keep them free of large UI trees.",
                "Feature directories under src/routes and src/components align with product domains."
            ],
            Testing =
            [
                "Unit/component tests: Vitest with @builder.io/qwik/testing (createDOM/render).",
                "Test route loaders/actions with Qwik City helpers or integration tests; use Playwright for resumability/navigation flows.",
                "Storybook for Qwik is community/HTML oriented—verify setup; prefer Vitest + Playwright for reliable coverage."
            ],
            Tooling =
            [
                "Qwik CLI/Vite build and tsc --noEmit; TypeScript strict mode.",
                "ESLint with eslint-plugin-qwik and Prettier.",
                "Qwik DevTools and bundle inspection for lazy-loaded chunks."
            ],
            Validation =
            [
                "ESLint, Prettier and TypeScript checks pass.",
                "Vitest component tests and Playwright route smoke tests pass.",
                "qwik build succeeds with serializable boundaries."
            ]
        };

        private static FrameworkInput Remix() => new()
        {
            Id = "remix",
            Name = "Remix",
            Description = "React-based full-stack framework built around Web Fetch APIs, nested routes, loaders, actions and progressive enhancement.",
            Packages = ["@remix-run/react", "@remix-run/node", "@remix-run/dev"],
            Files = ["remix.config.js", "remix.config.ts"],
            ImportMarkers = ["from \"@remix-run/", "from '@remix-run/"],
            Tags = ["react", "routes", "loaders", "actions", "ssr"],
            Examples =
            [
                "Create a Remix component folder with test and story",
                "Review Remix route modules, loaders/actions and validation",
                "Add Vitest/RTL tests and Playwright E2E flows"
            ],
            References =
            [
                new FrameworkReference("Remix documentation", "https://remix.run/docs/en/main"),
                new FrameworkReference("Remix testing", "https://remix.run/docs/en/main/guides/testing"),
                new FrameworkReference("Storybook for React", "https://storybook.js.org/docs/get-started/frameworks/react-vite")
            ],
            Standards =
            [
                "Route modules own loader/action/ErrorBoundary/meta plus presentation; extract domain logic and large UI into feature modules/components.",
                "Validate all loader/action input on the server and return typed data/errors; never trust form payloads.",
                "Use Form/useFetcher for mutations so progressive enhancement works; show pending/error states.",
                "Keep client-only browser APIs behind useEffect/ClientOnly boundaries; avoid leaking server code into client bundles.",
                "Prefer semantic HTML, accessible forms/errors and small components over god route files."
            ],
            Architecture =
            [
                "app/routes holds route modules; app/components holds reusable components; app/lib holds server/domain services and validation; app/hooks holds client hooks.",
                "Feature-specific components can live under app/components/{feature} or colocated with routes when private.",
                "Use nested routes and layout routes for shared shells instead of duplicating UI."
            ],
            Tree = """
                app/
                  root.tsx
                  routes/
                    _index.tsx
                    {feature}.{route}.tsx
                  components/
                    {ComponentName}/
                      {ComponentName}.tsx
                      {ComponentName}.module.css
                      {ComponentName}.test.tsx
                      {ComponentName}.stories.tsx
                      index.ts
                  hooks/
                  lib/
                    db.server.ts
                    validation.ts
                  styles/
                public/
                tests/
                  e2e/
                """,
            LayoutNotes =
            [
                "Route modules stay thin and compose components; shared components live in app/components.",
                "Server-only modules use .server.ts naming and stay out of client imports.",
                "Feature folders group domain components, hooks and validation helpers."
            ],
            Testing =
            [
                "Unit/component tests: Vitest + React Testing Library; test loaders/actions directly with Request objects.",
                "Mock network/external services with MSW or test doubles at module boundaries.",
                "End-to-end: Playwright for nested routing, forms, redirects and auth flows.",
                "Storybook (@storybook/react-vite) for component states and interactions."
            ],
            Tooling =
            [
                "TypeScript strict mode and Remix/Vite build commands from package.json.",
                "ESLint with typescript-eslint, react-hooks and jsx-a11y; Prettier.",
                "Playwright, Storybook and React DevTools."
            ],
            Validation =
            [
                "ESLint, Prettier and TypeScript checks pass.",
                "Vitest tests cover components and loaders/actions; Playwright smoke test passes.",
                "Production build succeeds without server/client boundary leaks."
            ]
        };

        private static FrameworkInput Lit() => new()
        {
            Id = "lit",
            Name = "Lit",
            Description = "Web-components library built on LitElement, reactive properties, shadow DOM and tagged-template rendering.",
            Packages = ["lit", "lit-element", "lit-html"],
            ImportMarkers = ["from \"lit\"", "from 'lit'", "from \"lit/"],
            Tags = ["web-components", "shadow-dom", "custom-elements"],
            Examples =
            [
                "Create a Lit web component folder with test and story",
                "Review Lit reactive properties, events and shadow DOM boundaries",
                "Add @open-wc or Vitest tests and Storybook coverage"
            ],
            References =
            [
                new FrameworkReference("Lit documentation", "https://lit.dev/docs/"),
                new FrameworkReference("Open Web Components testing", "https://open-wc.org/docs/testing/testing-package/"),
                new FrameworkReference("Storybook for Web Components", "https://storybook.js.org/docs/get-started/frameworks/web-components-vite")
            ],
            Standards =
            [
                "Use LitElement + @customElement with kebab-case tag names; define properties with typed decorators/static properties.",
                "Keep styles inside static css tagged templates with :host and CSS custom properties for theming.",
                "Dispatch typed/composed/bubbling events for component outputs; do not reach outside shadow DOM.",
                "Keep components small and accessible; use ARIA roles/labels and keyboard handling where needed.",
                "Guard browser globals for SSR/tests and avoid leaking global document listeners."
            ],
            Architecture =
            [
                "One custom element per folder with its test and story colocated; shared styles/utilities live in src/styles and src/utils.",
                "Keep application-specific composition outside reusable web components; publish components via src/index.ts.",
                "Use CSS custom properties and slots for composition instead of deep DOM manipulation."
            ],
            Tree = """
                src/
                  index.ts
                  components/
                    {ComponentName}/
                      {ComponentName}.ts
                      {ComponentName}.test.ts
                      {ComponentName}.stories.ts
                      index.ts
                  styles/
                  utils/
                public/
                tests/
                  e2e/
                """,
            LayoutNotes =
            [
                "Each web component folder contains its element, tests, story and barrel export.",
                "Styles are encapsulated in shadow DOM; shared design tokens live in src/styles.",
                "Demo/docs pages belong outside src/components to keep the library surface clean."
            ],
            Testing =
            [
                "Unit/component tests: @open-wc/testing + @web/test-runner, or Vitest with jsdom + @testing-library/dom.",
                "Test properties, attributes, events, slots and shadow DOM rendering; use axe where configured.",
                "End-to-end: Playwright for integration in real pages/apps.",
                "Storybook (@storybook/web-components-vite) for states and interactions."
            ],
            Tooling =
            [
                "TypeScript (decorators enabled) and Vite/Web Dev Server build; optional custom-elements-manifest.",
                "ESLint with eslint-plugin-lit, eslint-plugin-lit-a11y and typescript-eslint; Prettier.",
                "Storybook, Open WC testing and Playwright."
            ],
            Validation =
            [
                "ESLint, Prettier and TypeScript checks pass.",
                "Web component tests cover attributes, events and shadow DOM; Storybook stories pass.",
                "Production build succeeds and generated custom elements manifest is updated if used."
            ]
        };

        private sealed record FrameworkInput
        {
            public required string Id { get; init; }
            public required string Name { get; init; }
            public required string Description { get; init; }
            public IReadOnlyList<string> Packages { get; init; } = [];
            public IReadOnlyList<string> Files { get; init; } = [];
            public IReadOnlyList<string> FileExtensions { get; init; } = [];
            public IReadOnlyList<string> ImportMarkers { get; init; } = [];
            public IReadOnlyList<string> Tags { get; init; } = [];
            public IReadOnlyList<string> Examples { get; init; } = [];
            public IReadOnlyList<FrameworkReference> References { get; init; } = [];
            public IReadOnlyList<string> Standards { get; init; } = [];
            public IReadOnlyList<string> Architecture { get; init; } = [];
            public required string Tree { get; init; }
            public IReadOnlyList<string> LayoutNotes { get; init; } = [];
            public IReadOnlyList<string> Testing { get; init; } = [];
            public IReadOnlyList<string> Tooling { get; init; } = [];
            public IReadOnlyList<string> Validation { get; init; } = [];
            public IReadOnlyList<string> SkillFileTypes { get; init; } = [];
        }
    }
}
