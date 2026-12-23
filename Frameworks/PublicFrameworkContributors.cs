namespace AioMcp.Plugins.CodeIntelligence.TypeScript.Frameworks
{
    /// <summary>Framework contributor for React.</summary>
    public sealed class ReactFrameworkContributor : TypeScriptFrameworkContributorBase
    {
        /// <inheritdoc />
        protected override string FrameworkId => "react";
    }

    /// <summary>Framework contributor for Next.js.</summary>
    public sealed class NextJsFrameworkContributor : TypeScriptFrameworkContributorBase
    {
        /// <inheritdoc />
        protected override string FrameworkId => "nextjs";
    }

    /// <summary>Framework contributor for Vue.</summary>
    public sealed class VueFrameworkContributor : TypeScriptFrameworkContributorBase
    {
        /// <inheritdoc />
        protected override string FrameworkId => "vue";
    }

    /// <summary>Framework contributor for Nuxt.</summary>
    public sealed class NuxtFrameworkContributor : TypeScriptFrameworkContributorBase
    {
        /// <inheritdoc />
        protected override string FrameworkId => "nuxt";
    }

    /// <summary>Framework contributor for Angular.</summary>
    public sealed class AngularFrameworkContributor : TypeScriptFrameworkContributorBase
    {
        /// <inheritdoc />
        protected override string FrameworkId => "angular";
    }

    /// <summary>Framework contributor for SolidJS.</summary>
    public sealed class SolidJsFrameworkContributor : TypeScriptFrameworkContributorBase
    {
        /// <inheritdoc />
        protected override string FrameworkId => "solidjs";
    }

    /// <summary>Framework contributor for Svelte and SvelteKit.</summary>
    public sealed class SvelteFrameworkContributor : TypeScriptFrameworkContributorBase
    {
        /// <inheritdoc />
        protected override string FrameworkId => "svelte";
    }

    /// <summary>Framework contributor for Astro.</summary>
    public sealed class AstroFrameworkContributor : TypeScriptFrameworkContributorBase
    {
        /// <inheritdoc />
        protected override string FrameworkId => "astro";
    }

    /// <summary>Framework contributor for Preact.</summary>
    public sealed class PreactFrameworkContributor : TypeScriptFrameworkContributorBase
    {
        /// <inheritdoc />
        protected override string FrameworkId => "preact";
    }

    /// <summary>Framework contributor for Ember.</summary>
    public sealed class EmberFrameworkContributor : TypeScriptFrameworkContributorBase
    {
        /// <inheritdoc />
        protected override string FrameworkId => "ember";
    }

    /// <summary>Framework contributor for Qwik and Qwik City.</summary>
    public sealed class QwikFrameworkContributor : TypeScriptFrameworkContributorBase
    {
        /// <inheritdoc />
        protected override string FrameworkId => "qwik";
    }

    /// <summary>Framework contributor for Remix.</summary>
    public sealed class RemixFrameworkContributor : TypeScriptFrameworkContributorBase
    {
        /// <inheritdoc />
        protected override string FrameworkId => "remix";
    }

    /// <summary>Framework contributor for Lit web components.</summary>
    public sealed class LitFrameworkContributor : TypeScriptFrameworkContributorBase
    {
        /// <inheritdoc />
        protected override string FrameworkId => "lit";
    }
}
