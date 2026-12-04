// --------------------------------------------------------------------------------------------------------------------
// <copyright file="InvokeMethod.cs" company="Vuescape">
//    Copyright (c) Vuescape 2021. All rights reserved.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

// ReSharper disable once CheckNamespace
namespace Vuescape.DotNet.Domain
{
    /// <summary>
    /// The HTTP method of an <see cref="InvokeAction"/>'s request.
    /// </summary>
    public enum InvokeMethod
    {
        /// <summary>
        /// Sends a POST request.
        /// </summary>
        Post,

        /// <summary>
        /// Sends a DELETE request.
        /// </summary>
        Delete,
    }
}
