// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LoadAction.cs" company="Vuescape">
//    Copyright (c) Vuescape 2021. All rights reserved.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

// ReSharper disable once CheckNamespace
namespace Vuescape.DotNet.Domain
{
    using OBeautifulCode.Assertion.Recipes;

    /// <summary>
    /// Represents an action that loads content to show in place, e.g. a deferred tab's table, without leaving the page.
    /// The component that shows the content carries it out (e.g. TableTabs, for a <see cref="TableTab"/>'s
    /// <see cref="TableTab.OnSelectAction"/>), getting the content from the host page, which calls its API.
    /// </summary>
    public partial class LoadAction : ActionBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LoadAction"/> class.
        /// </summary>
        /// <param name="payload">The payload naming where to get the content.</param>
        public LoadAction(LoadActionPayload payload)
            : base(DiscriminatedTypeNames.LoadAction)
        {
            new { payload }.AsArg().Must().NotBeNull();

            this.Payload = payload;
        }

        /// <summary>
        /// Gets the payload naming where to get the content.
        /// </summary>
        public LoadActionPayload Payload { get; private set; }
    }
}
