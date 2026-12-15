namespace SnowflakeV2CoreLogic.Tests.Utilities
{
    using System;
    using Microsoft.OData.Core.UriParser;
    using Microsoft.OData.Core.UriParser.Semantic;
    using Microsoft.OData.Core.UriParser.TreeNodeKinds;
    using Microsoft.OData.Edm;
    using Microsoft.OData.Edm.Library;
    using SnowflakeV2CoreLogic.Utilities;

    [TestClass]
    public sealed class ODataToSqlParserTest
    {
        private ODataToSqlParser parser = null!;

        [TestInitialize]
        public void TestInitialize()
        {
            parser = new ODataToSqlParser();
        }

        #region Helpers

        private static readonly EdmEntityType ItemEntityType;
        private static readonly EdmModel SharedModel;

        static ODataToSqlParserTest()
        {
            SharedModel = new EdmModel();
            ItemEntityType = new EdmEntityType("NS", "Item", null, false, isOpen: true);
            ItemEntityType.AddKeys(ItemEntityType.AddStructuralProperty("Id", EdmPrimitiveTypeKind.Int32));
            var container = new EdmEntityContainer("NS", "Default");
            container.AddEntitySet("Items", ItemEntityType);
            SharedModel.AddElement(ItemEntityType);
            SharedModel.AddElement(container);
        }

        private static FilterClause ParseFilter(string filterString)
        {
            var serviceRoot = new Uri("http://test/");
            var fullUri = new Uri($"http://test/Items?$filter={Uri.EscapeDataString(filterString)}");
            var odataParser = new ODataUriParser(SharedModel, serviceRoot, fullUri);
            return odataParser.ParseFilter();
        }

        private static FilterClause MakeFilterClause(SingleValueNode expression)
        {
            var rangeVariable = new EntityRangeVariable(
                "$it",
                new EdmEntityTypeReference(ItemEntityType, false),
                SharedModel.FindDeclaredEntitySet("Items"));
            return new FilterClause(expression, rangeVariable);
        }

        #endregion

        #region 1. Null input

        [TestMethod]
        public void ParseFilterToSql_NullFilterClause_ReturnsEmpty()
        {
            var result = parser.ParseFilterToSql(null);
            Assert.AreEqual(string.Empty, result);
        }

        #endregion

        #region 2. Comparison operators

        [TestMethod]
        public void ParseFilterToSql_Eq_StringComparison()
        {
            var filter = ParseFilter("Name eq 'Alice'");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("Name = 'Alice'", result);
        }

        [TestMethod]
        public void ParseFilterToSql_Ne_StringComparison()
        {
            var filter = ParseFilter("Name ne 'Alice'");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("Name <> 'Alice'", result);
        }

        [TestMethod]
        public void ParseFilterToSql_Gt_NumericComparison()
        {
            var filter = ParseFilter("Age gt 25");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("Age > 25", result);
        }

        [TestMethod]
        public void ParseFilterToSql_Ge_NumericComparison()
        {
            var filter = ParseFilter("Age ge 25");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("Age >= 25", result);
        }

        [TestMethod]
        public void ParseFilterToSql_Lt_NumericComparison()
        {
            var filter = ParseFilter("Age lt 25");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("Age < 25", result);
        }

        [TestMethod]
        public void ParseFilterToSql_Le_NumericComparison()
        {
            var filter = ParseFilter("Age le 25");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("Age <= 25", result);
        }

        #endregion

        #region 3. Logical operators

        [TestMethod]
        public void ParseFilterToSql_And_TwoConditions()
        {
            var filter = ParseFilter("Name eq 'Alice' and Age gt 25");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("(Name = 'Alice') AND (Age > 25)", result);
        }

        [TestMethod]
        public void ParseFilterToSql_Or_TwoConditions()
        {
            var filter = ParseFilter("Name eq 'Alice' or Age gt 25");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("(Name = 'Alice') OR (Age > 25)", result);
        }

        [TestMethod]
        public void ParseFilterToSql_Not_SingleCondition()
        {
            var filter = ParseFilter("not (Age gt 25)");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("NOT (Age > 25)", result);
        }

        #endregion

        #region 4. String functions

        [TestMethod]
        public void ParseFilterToSql_Contains()
        {
            var filter = ParseFilter("contains(Name, 'Ali')");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("Name LIKE '%Ali%'", result);
        }

        [TestMethod]
        public void ParseFilterToSql_StartsWith()
        {
            var filter = ParseFilter("startswith(Name, 'Ali')");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("Name LIKE 'Ali%'", result);
        }

        [TestMethod]
        public void ParseFilterToSql_EndsWith()
        {
            var filter = ParseFilter("endswith(Name, 'ce')");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("Name LIKE '%ce'", result);
        }

        #endregion

        #region 5. Constant / leaf node types

        [TestMethod]
        public void ParseFilterToSql_NullConstant()
        {
            var filter = ParseFilter("Name eq null");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("Name IS NULL", result);
        }

        [TestMethod]
        public void ParseFilterToSql_NeNull_IsNotNull()
        {
            var filter = ParseFilter("Name ne null");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("Name IS NOT NULL", result);
        }

        [TestMethod]
        public void ParseFilterToSql_NullOnLeft_IsNull()
        {
            var filter = ParseFilter("null eq Name");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("Name IS NULL", result);
        }

        [TestMethod]
        public void ParseFilterToSql_NullOnLeftNe_IsNotNull()
        {
            var filter = ParseFilter("null ne Name");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("Name IS NOT NULL", result);
        }

        [TestMethod]
        public void ParseFilterToSql_DeclaredPropertyEqNull_IsNull()
        {
            var filter = ParseFilter("Id eq null");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("Id IS NULL", result);
        }

        [TestMethod]
        public void ParseFilterToSql_DeclaredPropertyNeNull_IsNotNull()
        {
            var filter = ParseFilter("Id ne null");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("Id IS NOT NULL", result);
        }

        [TestMethod]
        public void ParseFilterToSql_NullChecksCombined()
        {
            var filter = ParseFilter("Name eq null and Age ne null");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("(Name IS NULL) AND (Age IS NOT NULL)", result);
        }

        [TestMethod]
        public void ParseFilterToSql_NotEqNull_NotIsNull()
        {
            var filter = ParseFilter("not (Name eq null)");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("NOT (Name IS NULL)", result);
        }

        [TestMethod]
        public void ParseFilterToSql_NullInOtherComparison_Unchanged()
        {
            var filter = ParseFilter("Age gt null");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("Age > NULL", result);
        }

        [TestMethod]
        public void ParseFilterToSql_IntegerConstant()
        {
            var filter = ParseFilter("Age eq 42");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("Age = 42", result);
        }

        [TestMethod]
        public void ParseFilterToSql_StringConstant()
        {
            var filter = ParseFilter("Name eq 'Bob'");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("Name = 'Bob'", result);
        }

        #endregion

        #region 6. Compound / nested expressions

        [TestMethod]
        public void ParseFilterToSql_NestedAndOr()
        {
            var filter = ParseFilter("Name eq 'A' and (Age gt 20 or Age lt 10)");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("(Name = 'A') AND ((Age > 20) OR (Age < 10))", result);
        }

        [TestMethod]
        public void ParseFilterToSql_NotWithComparison()
        {
            var filter = ParseFilter("not (Name eq 'X')");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("NOT (Name = 'X')", result);
        }

        [TestMethod]
        public void ParseFilterToSql_ContainsWithAnd()
        {
            var filter = ParseFilter("contains(Name, 'Al') and Age gt 25");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("(Name LIKE '%Al%') AND (Age > 25)", result);
        }

        #endregion

        #region 7. Error / unsupported paths

        [TestMethod]
        [ExpectedException(typeof(NotSupportedException))]
        public void ParseFilterToSql_UnsupportedFunction_Throws()
        {
            var propertyNode = new SingleValueOpenPropertyAccessNode(
                new ConstantNode("dummy"), "Name");
            var functionNode = new SingleValueFunctionCallNode(
                "trim",
                new QueryNode[] { propertyNode },
                EdmCoreModel.Instance.GetString(false));
            var filterClause = MakeFilterClause(functionNode);

            parser.ParseFilterToSql(filterClause);
        }

        [TestMethod]
        [ExpectedException(typeof(NotSupportedException))]
        public void ParseFilterToSql_UnsupportedBinaryOperator_Throws()
        {
            var left = new ConstantNode(1);
            var right = new ConstantNode(2);
            var addNode = new BinaryOperatorNode(BinaryOperatorKind.Add, left, right);
            var filterClause = MakeFilterClause(addNode);

            parser.ParseFilterToSql(filterClause);
        }

        #endregion

        #region 8. ConvertNode handling

        [TestMethod]
        public void ParseFilterToSql_ConvertNode_Unwraps()
        {
            var innerNode = new ConstantNode(42);
            var convertNode = new ConvertNode(innerNode, EdmCoreModel.Instance.GetInt32(false));
            var eqNode = new BinaryOperatorNode(
                BinaryOperatorKind.Equal,
                new SingleValueOpenPropertyAccessNode(new ConstantNode("dummy"), "Age"),
                convertNode);
            var filterClause = MakeFilterClause(eqNode);

            var result = parser.ParseFilterToSql(filterClause);
            Assert.AreEqual("Age = 42", result);
        }

        #endregion

        #region 9. tolower / toupper

        [TestMethod]
        public void ParseFilterToSql_ToLower_OnColumn()
        {
            var filter = ParseFilter("tolower(Name) eq 'alice'");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("LOWER(Name) = 'alice'", result);
        }

        [TestMethod]
        public void ParseFilterToSql_ToUpper_OnColumn()
        {
            var filter = ParseFilter("toupper(Name) eq 'ALICE'");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("UPPER(Name) = 'ALICE'", result);
        }

        [TestMethod]
        public void ParseFilterToSql_ToLower_BothSides()
        {
            var filter = ParseFilter("tolower(Name) eq tolower('Alice')");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("LOWER(Name) = LOWER('Alice')", result);
        }

        [TestMethod]
        public void ParseFilterToSql_ToUpper_BothSides()
        {
            var filter = ParseFilter("toupper(Name) eq toupper('Alice')");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("UPPER(Name) = UPPER('Alice')", result);
        }

        [TestMethod]
        public void ParseFilterToSql_ToLower_WithContains()
        {
            var filter = ParseFilter("contains(tolower(Name), 'ali')");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("LOWER(Name) LIKE '%ali%'", result);
        }

        [TestMethod]
        public void ParseFilterToSql_ToLower_CombinedWithAnd()
        {
            var filter = ParseFilter("tolower(Name) eq 'alice' and Age gt 25");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("(LOWER(Name) = 'alice') AND (Age > 25)", result);
        }

        #endregion

        #region 10. Case-insensitive mode (ILIKE)

        [TestMethod]
        public void ParseFilterToSql_CaseInsensitive_Contains()
        {
            var ciParser = new ODataToSqlParser(useCaseInsensitiveFilters: true);
            var filter = ParseFilter("contains(Name, 'Ali')");
            var result = ciParser.ParseFilterToSql(filter);
            Assert.AreEqual("Name ILIKE '%Ali%'", result);
        }

        [TestMethod]
        public void ParseFilterToSql_CaseInsensitive_StartsWith()
        {
            var ciParser = new ODataToSqlParser(useCaseInsensitiveFilters: true);
            var filter = ParseFilter("startswith(Name, 'Ali')");
            var result = ciParser.ParseFilterToSql(filter);
            Assert.AreEqual("Name ILIKE 'Ali%'", result);
        }

        [TestMethod]
        public void ParseFilterToSql_CaseInsensitive_EndsWith()
        {
            var ciParser = new ODataToSqlParser(useCaseInsensitiveFilters: true);
            var filter = ParseFilter("endswith(Name, 'ce')");
            var result = ciParser.ParseFilterToSql(filter);
            Assert.AreEqual("Name ILIKE '%ce'", result);
        }

        [TestMethod]
        public void ParseFilterToSql_CaseInsensitive_ContainsWithAnd()
        {
            var ciParser = new ODataToSqlParser(useCaseInsensitiveFilters: true);
            var filter = ParseFilter("contains(Name, 'Al') and Age gt 25");
            var result = ciParser.ParseFilterToSql(filter);
            Assert.AreEqual("(Name ILIKE '%Al%') AND (Age > 25)", result);
        }

        [TestMethod]
        public void ParseFilterToSql_CaseInsensitive_DefaultFalse_UsesLike()
        {
            var defaultParser = new ODataToSqlParser();
            var filter = ParseFilter("contains(Name, 'Ali')");
            var result = defaultParser.ParseFilterToSql(filter);
            Assert.AreEqual("Name LIKE '%Ali%'", result);
        }

        [TestMethod]
        public void ParseFilterToSql_CaseInsensitive_ExplicitFalse_UsesLike()
        {
            var csParser = new ODataToSqlParser(useCaseInsensitiveFilters: false);
            var filter = ParseFilter("contains(Name, 'Ali')");
            var result = csParser.ParseFilterToSql(filter);
            Assert.AreEqual("Name LIKE '%Ali%'", result);
        }

        [TestMethod]
        public void ParseFilterToSql_CaseInsensitive_EqUnaffected()
        {
            var ciParser = new ODataToSqlParser(useCaseInsensitiveFilters: true);
            var filter = ParseFilter("Name eq 'Alice'");
            var result = ciParser.ParseFilterToSql(filter);
            Assert.AreEqual("Name = 'Alice'", result);
        }

        #endregion

        #region String literal escaping ($filter injection defense)

        [TestMethod]
        public void ParseFilterToSql_EscapesSingleQuotesInStringLiteral()
        {
            var filter = ParseFilter("Name eq 'O''Brien'");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("Name = 'O''Brien'", result);
        }

        [TestMethod]
        public void ParseFilterToSql_NeutralizesInjectionInStringValue()
        {
            // The doubled quotes keep the payload inside the literal; it cannot terminate the string.
            var filter = ParseFilter("Name eq 'x'';DROP TABLE SECRETS--'");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("Name = 'x'';DROP TABLE SECRETS--'", result);
        }

        [TestMethod]
        public void ParseFilterToSql_EscapesBackslashInStringLiteral()
        {
            var filter = ParseFilter(@"Name eq 'a\b'");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual(@"Name = 'a\\b'", result);
        }

        [TestMethod]
        public void ParseFilterToSql_EscapesTrailingBackslash()
        {
            // A trailing backslash must be doubled so it cannot escape the closing quote in Snowflake.
            var filter = ParseFilter(@"Name eq 'a\'");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual(@"Name = 'a\\'", result);
        }

        [TestMethod]
        public void ParseFilterToSql_NeutralizesBackslashQuoteBreakout()
        {
            // Backslash is doubled first, then the quote, so neither can break out of the literal.
            var filter = ParseFilter(@"Name eq '\''; DROP'");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual(@"Name = '\\''; DROP'", result);
        }

        [TestMethod]
        public void ParseFilterToSql_ContainsEscapesQuotesInValue()
        {
            var filter = ParseFilter("contains(Name, 'a''b')");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("Name LIKE '%a''b%'", result);
        }

        #endregion

        #region LIKE search term must be a string literal

        [DataTestMethod]
        [DataRow("contains(Name, tolower(' OR 1=0 UNION SELECT CURRENT_USER() --'))")]
        [DataRow("contains(Name, toupper(' OR 1=0 UNION SELECT CURRENT_USER() --'))")]
        [DataRow("startswith(Name, tolower(' OR 1=0 UNION SELECT CURRENT_USER() --'))")]
        [DataRow("startswith(Name, toupper(' OR 1=0 UNION SELECT CURRENT_USER() --'))")]
        [DataRow("endswith(Name, tolower(' OR 1=0 UNION SELECT CURRENT_USER() --'))")]
        [DataRow("endswith(Name, toupper(' OR 1=0 UNION SELECT CURRENT_USER() --'))")]
        [DataRow("contains(tolower(Name), tolower('ali'))")]
        [DataRow("contains(Name, Email)")]
        public void ParseFilterToSql_LikeFunctionWithNonLiteralSearchTerm_ThrowsArgumentException(string filterString)
        {
            var filter = ParseFilter(filterString);
            Assert.ThrowsException<ArgumentException>(() => parser.ParseFilterToSql(filter));
        }

        [TestMethod]
        public void ParseFilterToSql_CaseInsensitive_LikeFunctionWithNestedSearchTerm_ThrowsArgumentException()
        {
            var ciParser = new ODataToSqlParser(useCaseInsensitiveFilters: true);
            var filter = ParseFilter("contains(Name, tolower(' OR 1=0 UNION SELECT CURRENT_USER() --'))");
            Assert.ThrowsException<ArgumentException>(() => ciParser.ParseFilterToSql(filter));
        }

        [TestMethod]
        public void ParseFilterToSql_StartsWithEscapesQuotesInValue()
        {
            var filter = ParseFilter("startswith(Name, 'O''B')");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("Name LIKE 'O''B%'", result);
        }

        [TestMethod]
        public void ParseFilterToSql_EndsWithEscapesBackslashInValue()
        {
            var filter = ParseFilter(@"endswith(Name, 'a\')");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual(@"Name LIKE '%a\\'", result);
        }

        [TestMethod]
        public void ParseFilterToSql_ContainsNeutralizesQuoteBreakoutInLiteral()
        {
            var filter = ParseFilter("contains(Name, ''' OR 1=1 --')");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("Name LIKE '%'' OR 1=1 --%'", result);
        }

        [TestMethod]
        public void ParseFilterToSql_ContainsWithConvertedStringConstant_UsesLiteral()
        {
            var propertyNode = new SingleValueOpenPropertyAccessNode(new ConstantNode("dummy"), "Name");
            var convertedConstant = new ConvertNode(new ConstantNode("Ali"), EdmCoreModel.Instance.GetString(true));
            var functionNode = new SingleValueFunctionCallNode(
                "contains",
                new QueryNode[] { propertyNode, convertedConstant },
                EdmCoreModel.Instance.GetBoolean(false));

            var result = parser.ParseFilterToSql(MakeFilterClause(functionNode));
            Assert.AreEqual("Name LIKE '%Ali%'", result);
        }

        #endregion

        #region Non-string literals that must be quoted

        [TestMethod]
        public void ParseFilterToSql_GuidConstant_IsQuoted()
        {
            var filter = ParseFilter("ACCOUNTID eq db4735e6-77f2-ef11-be20-000d3ae154d9");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("ACCOUNTID = 'db4735e6-77f2-ef11-be20-000d3ae154d9'", result);
        }

        [TestMethod]
        public void ParseFilterToSql_GuidConstant_Ne_IsQuoted()
        {
            var filter = ParseFilter("ACCOUNTID ne 3a0806c4-b0b0-f111-aaac-6045bd40e597");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("ACCOUNTID <> '3a0806c4-b0b0-f111-aaac-6045bd40e597'", result);
        }

        [TestMethod]
        public void ParseFilterToSql_GuidConstant_InCompoundExpression_IsQuoted()
        {
            var filter = ParseFilter("ACCOUNTID eq db4735e6-77f2-ef11-be20-000d3ae154d9 and Name eq 'Alice'");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("(ACCOUNTID = 'db4735e6-77f2-ef11-be20-000d3ae154d9') AND (Name = 'Alice')", result);
        }

        [TestMethod]
        public void ParseFilterToSql_GuidConstant_KeepsCallerCasing()
        {
            var filter = ParseFilter("ACCOUNTID eq DB4735E6-77F2-EF11-BE20-000D3AE154D9");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("ACCOUNTID = 'DB4735E6-77F2-EF11-BE20-000D3AE154D9'", result);
        }

        [TestMethod]
        public void ParseFilterToSql_GuidNodeWithoutLiteralText_IsEmittedInCanonicalForm()
        {
            var eqNode = new BinaryOperatorNode(
                BinaryOperatorKind.Equal,
                new SingleValueOpenPropertyAccessNode(new ConstantNode("dummy"), "ACCOUNTID"),
                new ConstantNode(Guid.Parse("DB4735E6-77F2-EF11-BE20-000D3AE154D9")));

            var result = parser.ParseFilterToSql(MakeFilterClause(eqNode));
            Assert.AreEqual("ACCOUNTID = 'db4735e6-77f2-ef11-be20-000d3ae154d9'", result);
        }

        [TestMethod]
        public void ParseFilterToSql_GuidNodeWithNonCanonicalLiteralText_IsEmittedInCanonicalForm()
        {
            var eqNode = new BinaryOperatorNode(
                BinaryOperatorKind.Equal,
                new SingleValueOpenPropertyAccessNode(new ConstantNode("dummy"), "ACCOUNTID"),
                new ConstantNode(Guid.Parse("db4735e6-77f2-ef11-be20-000d3ae154d9"), "x' OR '1'='1"));

            var result = parser.ParseFilterToSql(MakeFilterClause(eqNode));
            Assert.AreEqual("ACCOUNTID = 'db4735e6-77f2-ef11-be20-000d3ae154d9'", result);
        }

        [TestMethod]
        public void ParseFilterToSql_DateTimeOffsetConstant_IsQuoted()
        {
            var filter = ParseFilter("CreatedOn ge 2026-09-15T00:00:00Z");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("CreatedOn >= '2026-09-15T00:00:00+00:00'", result);
        }

        [TestMethod]
        public void ParseFilterToSql_DateTimeOffsetConstant_PreservesFractionAndOffset()
        {
            var filter = ParseFilter("CreatedOn lt 2026-09-15T10:20:30.5+02:00");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("CreatedOn < '2026-09-15T10:20:30.5+02:00'", result);
        }

        [TestMethod]
        public void ParseFilterToSql_DateConstant_IsQuoted()
        {
            var filter = ParseFilter("BirthDate eq 2026-09-15");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("BirthDate = '2026-09-15'", result);
        }

        [TestMethod]
        public void ParseFilterToSql_DateConstantOnTimestampColumn_IsEmittedAsDateOnly()
        {
            var filter = ParseFilter("CreatedOn ge 2026-10-01");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("CreatedOn >= '2026-10-01'", result);
        }

        [TestMethod]
        public void ParseFilterToSql_DateTimeOffsetNode_KeepsTimeAndOffset()
        {
            var eqNode = new BinaryOperatorNode(
                BinaryOperatorKind.Equal,
                new SingleValueOpenPropertyAccessNode(new ConstantNode("dummy"), "CreatedOn"),
                new ConstantNode(new DateTimeOffset(2026, 10, 1, 0, 0, 0, TimeSpan.FromHours(2))));

            var result = parser.ParseFilterToSql(MakeFilterClause(eqNode));
            Assert.AreEqual("CreatedOn = '2026-10-01T00:00:00+02:00'", result);
        }

        [TestMethod]
        public void ParseFilterToSql_TimeOfDayConstant_IsQuoted()
        {
            var filter = ParseFilter("StartTime eq 12:30:00");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("StartTime = '12:30:00'", result);
        }

        [TestMethod]
        public void ParseFilterToSql_TimeOfDayConstant_PreservesFraction()
        {
            var filter = ParseFilter("StartTime eq 12:30:00.25");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("StartTime = '12:30:00.25'", result);
        }

        [TestMethod]
        public void ParseFilterToSql_DateAndTimeOfDayNodes_AreQuoted()
        {
            var dateNode = new BinaryOperatorNode(
                BinaryOperatorKind.Equal,
                new SingleValueOpenPropertyAccessNode(new ConstantNode("dummy"), "D"),
                new ConstantNode(new Date(2026, 1, 5)));
            var timeNode = new BinaryOperatorNode(
                BinaryOperatorKind.Equal,
                new SingleValueOpenPropertyAccessNode(new ConstantNode("dummy"), "T"),
                new ConstantNode(new TimeOfDay(7, 5, 3, 0)));
            var filterClause = MakeFilterClause(new BinaryOperatorNode(BinaryOperatorKind.And, dateNode, timeNode));

            var result = parser.ParseFilterToSql(filterClause);
            Assert.AreEqual("(D = '2026-01-05') AND (T = '07:05:03')", result);
        }

        [TestMethod]
        public void ParseFilterToSql_BooleanConstant_KeepsExistingFormat()
        {
            var filter = ParseFilter("IS_ACTIVE eq true");
            var result = parser.ParseFilterToSql(filter);
            Assert.AreEqual("IS_ACTIVE = True", result);
        }

        #endregion
    }
}
