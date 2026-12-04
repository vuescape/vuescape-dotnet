// --------------------------------------------------------------------------------------------------------------------
// <copyright file="InvokeAction.cs" company="Vuescape">
//    Copyright (c) Vuescape 2021. All rights reserved.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

// ReSharper disable once CheckNamespace
namespace Vuescape.DotNet.Domain
{
    using OBeautifulCode.Assertion.Recipes;

    /// <summary>
    /// Represents an action that sends a request to the server to change something, e.g. putting a file on hold,
    /// after which the page shows the result.
    /// </summary>
    public partial class InvokeAction : ActionBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="InvokeAction"/> class.
        /// </summary>
        /// <param name="payload">The payload containing the request's details.</param>
        public InvokeAction(InvokeActionPayload payload)
            : base(DiscriminatedTypeNames.InvokeAction)
        {
            new { payload }.AsArg().Must().NotBeNull();

            this.Payload = payload;
        }

        /// <summary>
        /// Gets the payload containing the request's details.
        /// </summary>
        public InvokeActionPayload Payload { get; private set; }
    }
}
