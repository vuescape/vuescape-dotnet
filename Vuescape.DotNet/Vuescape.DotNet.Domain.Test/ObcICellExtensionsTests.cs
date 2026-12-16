// <copyright file="ObcICellExtensionsTests.cs" company="Vuescape">
//    Copyright (c) Vuescape 2026. All rights reserved.
// </copyright>

namespace Vuescape.DotNet.Domain.Test
{
    using System;
    using System.Collections.Generic;

    using OBeautifulCode.DataStructure;

    using Xunit;

    public static class ObcICellExtensionsTests
    {
        [Fact]
        public static void GetCellFormat___Should_return_null___When_no_format_gives_anything()
        {
            // Arrange
            var systemUnderTest = new NullCell();

            // Act
            var actual = systemUnderTest.GetCellFormat(null, null, null, null, null, null, null);

            // Assert
            Assert.Null(actual);
        }

        [Fact]
        public static void GetCellFormat___Should_return_the_font_options___When_only_the_font_options_are_given()
        {
            // Arrange
            var systemUnderTest = new NullCell(format: ToCellFormat(FontFormatOptions.Bold | FontFormatOptions.Italics | FontFormatOptions.Underline));

            // Act
            var actual = systemUnderTest.GetCellFormat(null, null, null, null, null, null, null);

            // Assert
            Assert.True(actual.IsBold);
            Assert.True(actual.IsItalic);
            Assert.True(actual.IsUnderlined);
        }

        [Fact]
        public static void GetCellFormat___Should_return_the_most_specific_formats_font_options___When_several_formats_give_them()
        {
            // Arrange
            var systemUnderTest = new NullCell(format: ToCellFormat(FontFormatOptions.Italics));
            var rowFormat = new RowFormat(cellsFormat: ToCellFormat(FontFormatOptions.Bold));

            // Act
            var actual = systemUnderTest.GetCellFormat(rowFormat, null, null, null, null, null, null);

            // Assert
            Assert.False(actual.IsBold);
            Assert.True(actual.IsItalic);
            Assert.False(actual.IsUnderlined);
        }

        [Fact]
        public static void GetCellFormat___Should_return_the_tables_font_options___When_only_the_table_gives_them()
        {
            // Arrange
            var systemUnderTest = new NullCell();
            var tableFormat = new TableFormat(cellsFormat: ToCellFormat(FontFormatOptions.Bold));

            // Act
            var actual = systemUnderTest.GetCellFormat(null, null, null, null, null, tableFormat, null);

            // Assert
            Assert.True(actual.IsBold);
            Assert.False(actual.IsItalic);
            Assert.False(actual.IsUnderlined);
        }

        [Fact]
        public static void GetFontFormatOptionsCssClasses___Should_return_the_original_tree_tables_classes___When_the_cell_is_bold()
        {
            // Arrange
            var systemUnderTest = new NullCell(format: ToCellFormat(FontFormatOptions.Bold));

            // Act
            var actual = systemUnderTest.GetFontFormatOptionsCssClasses(null, null, null, null, null, null, "tree-table-cell__td", null);

            // Assert
            Assert.Contains("font-weight__bold", actual.Split(' '));
            Assert.DoesNotContain("font-style__italic", actual.Split(' '));
        }

        [Fact]
        public static void GetDisplayValue___Should_return_the_values_own_text___When_the_cell_has_no_value_format()
        {
            // Act, Assert
            Assert.Equal("True", new ConstCell<bool>(true).GetDisplayValue());
            Assert.Equal("Sunday", new ConstCell<DayOfWeek>(DayOfWeek.Sunday).GetDisplayValue());
            Assert.Null(new ConstCell<bool?>(null).GetDisplayValue());
        }

        [Fact]
        public static void GetDisplayValue___Should_return_a_rounded_percent___When_the_cell_has_a_percent_format()
        {
            // Arrange
            var systemUnderTest = new ConstCell<decimal>(0.4567m, valueFormat: new PercentCellValueFormat<decimal>(numberOfDecimalPlaces: 1));

            // Act
            var actual = systemUnderTest.GetDisplayValue();

            // Assert
            Assert.Equal("45.7%", actual);
        }

        [Theory]
        [InlineData(true, "Locked")]
        [InlineData(false, "Unlocked")]
        public static void GetDisplayValue___Should_return_the_formats_text_for_the_value___When_the_cell_has_a_boolean_format(
            bool value,
            string expected)
        {
            // Arrange
            var systemUnderTest = new ConstCell<bool>(value, valueFormat: new BooleanCellValueFormat("Locked", "Unlocked"));

            // Act
            var actual = systemUnderTest.GetDisplayValue();

            // Assert
            Assert.Equal(expected, actual);
        }

        [Fact]
        public static void GetDisplayValue___Should_return_the_formats_text_or_the_values_own_when_it_has_none___When_the_cell_has_a_categorical_format()
        {
            // Arrange
            var valueFormat = new CategoricalCellValueFormat<DayOfWeek>(new Dictionary<DayOfWeek, string> { { DayOfWeek.Sunday, "Day of rest" } });

            // Act, Assert
            Assert.Equal("Day of rest", new ConstCell<DayOfWeek>(DayOfWeek.Sunday, valueFormat: valueFormat).GetDisplayValue());
            Assert.Equal("Monday", new ConstCell<DayOfWeek>(DayOfWeek.Monday, valueFormat: valueFormat).GetDisplayValue());
        }

        [Theory]
        [InlineData(true, "Yes")]
        [InlineData(false, "No")]
        [InlineData(null, "Unknown")]
        public static void GetDisplayValue___Should_return_the_formats_text_for_a_missing_value_too___When_a_nullable_bool_has_a_categorical_format(
            bool? value,
            string expected)
        {
            // Arrange
            var valueFormat = new CategoricalCellValueFormat<bool?>(new Dictionary<bool?, string> { { true, "Yes" }, { false, "No" } }, "Unknown");

            // Act
            var actual = new ConstCell<bool?>(value, valueFormat: valueFormat).GetDisplayValue();

            // Assert
            Assert.Equal(expected, actual);
        }

        private static OBeautifulCode.DataStructure.CellFormat ToCellFormat(
            FontFormatOptions options)
        {
            var result = new OBeautifulCode.DataStructure.CellFormat(fontFormat: new FontFormat(options: options));
            return result;
        }
    }
}