// <copyright file="ObcICellValueFormatExtensions.cs" company="Vuescape">
//    Copyright (c) Vuescape 2021. All rights reserved.
// </copyright>

namespace Vuescape.DotNet.Domain
{
    using System;
    using System.Globalization;
    using System.Linq;
    using System.Reflection;

    using OBeautifulCode.DataStructure;
    using OBeautifulCode.Math.Recipes;
    using OBeautifulCode.Type.Recipes;

    using static System.FormattableString;

    /// <summary>
    /// Extension methods for <see cref="ICellValueFormat"/>.
    /// </summary>
    internal static class ObcICellValueFormatExtensions
    {
        private static readonly MethodInfo GetCategoricalDisplayValueMethodInfo =
            typeof(ObcICellValueFormatExtensions).GetMethod(nameof(GetCategoricalDisplayValue), BindingFlags.NonPublic | BindingFlags.Static);

        /// <summary>
        /// Gets the text a format gives a cell's value.
        /// </summary>
        /// <param name="valueFormat">The format.</param>
        /// <param name="value">The cell's value, or null when it's missing.</param>
        /// <returns>The text to show, or null if the value is missing and the format has no text for that.</returns>
        public static string GetDisplayValue(
            this ICellValueFormat valueFormat,
            object value)
        {
            if (valueFormat is PercentCellValueFormat<decimal> percentCellValueFormat)
            {
                return GetPercentDisplayValue(percentCellValueFormat, value);
            }

            if (valueFormat is BooleanCellValueFormat booleanCellValueFormat)
            {
                return GetBooleanDisplayValue(booleanCellValueFormat, value);
            }

            var valueFormatType = valueFormat.GetType();
            if (valueFormatType.IsGenericType && (valueFormatType.GetGenericTypeDefinition() == typeof(CategoricalCellValueFormat<>)))
            {
                // The type of the format's values (e.g. an enum) is only known at run time.
                var valueType = valueFormatType.GetGenericArguments().Single();
                return (string)GetCategoricalDisplayValueMethodInfo.MakeGenericMethod(valueType).Invoke(null, new[] { valueFormat, value });
            }

            throw new NotImplementedException(Invariant(
                $"This {nameof(ICellValueFormat)} is not yet implemented: {valueFormatType.ToStringReadable()}."));
        }

        private static string GetPercentDisplayValue(
            PercentCellValueFormat<decimal> valueFormat,
            object value)
        {
            if (valueFormat.PercentDisplayKind != null ||
                valueFormat.DecimalSeparator != null ||
                valueFormat.DigitGroupKind != null ||
                valueFormat.DigitGroupSeparator != null ||
                valueFormat.MissingValueText != null ||
                valueFormat.NegativeNumberDisplayKind != null)
            {
                // TODO: Get property names dynamically
                throw new NotImplementedException(Invariant(
                    $"The only currently supported properties of {nameof(PercentCellValueFormat<decimal>)} are 'RoundingStrategy' and 'NumberOfDecimalPlaces': {valueFormat}."));
            }

            var roundingStrategy = valueFormat.RoundingStrategy ?? MidpointRounding.AwayFromZero;
            var numberOfDecimalPlaces = valueFormat.NumberOfDecimalPlaces ?? 0;

            // PercentCellValueFormat is a NumberCellFormatBase<Decimal>
            var percentValue = ((decimal)value * 100).Round(numberOfDecimalPlaces, roundingStrategy)
                .ToString(CultureInfo.InvariantCulture);

            // Hard code % suffix
            // TODO: Implement full formatting.
            return percentValue + '%';
        }

        private static string GetBooleanDisplayValue(
            BooleanCellValueFormat valueFormat,
            object value)
        {
            if (value == null)
            {
                return valueFormat.MissingValueText;
            }

            var result = (bool)value ? valueFormat.TrueText : valueFormat.FalseText;
            return result;
        }

        private static string GetCategoricalDisplayValue<TValue>(
            CategoricalCellValueFormat<TValue> valueFormat,
            object value)
        {
            if (value == null)
            {
                return valueFormat.MissingValueText;
            }

            // A value the format has no text for (e.g. one added to an enum since) shows as its own text.
            var result = valueFormat.ValueToTextMap.TryGetValue((TValue)value, out var text)
                ? text
                : value.ToString();

            return result;
        }
    }
}
