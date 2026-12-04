// --------------------------------------------------------------------------------------------------------------------
// <copyright file="InvokeActionPayload.cs" company="Vuescape">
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
    /// Represents the payload for an invoke action: a request to the server that changes something. The URL identifies
    /// both the operation and what it acts on, so there is no request body.
    /// </summary>
    public partial class InvokeActionPayload : IModelViaCodeGen
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="InvokeActionPayload"/> class.
        /// </summary>
        /// <param name="url">The URL to send the request to.</param>
        /// <param name="method">OPTIONAL HTTP method of the request; <see cref="InvokeMethod.Post"/> when null.</param>
        /// <param name="confirmMessage">OPTIONAL question the user must confirm before the request is sent, e.g. "Put this file on hold?".</param>
        [SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#", Justification = "Prefer using string URL for serialization.")]
        public InvokeActionPayload(
            string url,
            InvokeMethod? method = null,
            string confirmMessage = null)
        {
            new { url }.AsArg().Must().NotBeNullNorWhiteSpace();

            this.Url = url;
            this.Method = method;
            this.ConfirmMessage = confirmMessage;
        }

        /// <summary>
        /// Gets the URL to send the request to.
        /// </summary>
        [SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings", Justification = "Prefer using string URL for serialization.")]
        public string Url { get; private set; }

        /// <summary>
        /// Gets the HTTP method of the request; <see cref="InvokeMethod.Post"/> when null.
        /// </summary>
        public InvokeMethod? Method { get; private set; }

        /// <summary>
        /// Gets the question the user must confirm before the request is sent, or null to send it without asking.
        /// </summary>
        public string ConfirmMessage { get; private set; }
    }
}
