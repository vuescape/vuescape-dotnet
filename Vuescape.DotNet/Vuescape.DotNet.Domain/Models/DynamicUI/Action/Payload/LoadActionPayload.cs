// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LoadActionPayload.cs" company="Vuescape">
//    Copyright (c) Vuescape 2021. All rights reserved.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

// ReSharper disable once CheckNamespace
namespace Vuescape.DotNet.Domain
{
    using System.Diagnostics.CodeAnalysis;
    using OBeautifulCode.Assertion.Recipes;
    using OBeautifulCode.Type;

    /// <summary>
    /// Represents the payload for a load action: where to get the content to show in place of what has none yet.
    /// </summary>
    public partial class LoadActionPayload : IModelViaCodeGen
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LoadActionPayload"/> class.
        /// </summary>
        /// <param name="url">The URL that returns the content, e.g. a deferred tab with its table (<see cref="TableTab"/>).</param>
        [SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#", Justification = "Prefer using string URL for serialization.")]
        public LoadActionPayload(
            string url)
        {
            new { url }.AsArg().Must().NotBeNullNorWhiteSpace();

            this.Url = url;
        }

        /// <summary>
        /// Gets the URL that returns the content, e.g. a deferred tab with its table (<see cref="TableTab"/>).
        /// </summary>
        [SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings", Justification = "Prefer using string URL for serialization.")]
        public string Url { get; private set; }
    }
}
