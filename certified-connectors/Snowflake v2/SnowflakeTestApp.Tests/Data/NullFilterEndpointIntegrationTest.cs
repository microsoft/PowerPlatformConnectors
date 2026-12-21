using System;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json.Linq;

namespace SnowflakeTestApp.Tests.Data
{
    /// <summary>
    /// Integration tests for $filter comparisons with null. In SQL "= NULL" and "&lt;&gt; NULL" never match,
    /// so "eq null" and "ne null" must reach Snowflake as IS NULL and IS NOT NULL.
    /// This test class seeds and drops its own table so the shared CUSTOMERS table is left untouched.
    /// </summary>
    [TestClass]
    public class NullFilterEndpointIntegrationTest : BaseIntegrationTest
    {
        private const string TestTable = "NULL_FILTER_TEST";
        private const string TestDataset = "default";

        [ClassInitialize]
        public static void ClassInitialize(TestContext context)
        {
            DataSeeder.ExecuteSqlStatement($@"
                CREATE OR REPLACE TABLE {TestTable} (
                    ID NUMBER PRIMARY KEY,
                    NAME VARCHAR(20),
                    AMOUNT NUMBER(10,2),
                    DUE_DATE DATE
                )").GetAwaiter().GetResult();

            DataSeeder.ExecuteSqlStatement($@"
                INSERT INTO {TestTable} VALUES
                    (1, 'a', 1.5, '2026-01-25'),
                    (2, NULL, NULL, NULL),
                    (3, '', 0, '2026-02-01'),
                    (4, NULL, -3, NULL),
                    (5, 'z', NULL, '2026-03-01')
                ").GetAwaiter().GetResult();
        }

        [ClassCleanup]
        public static void ClassCleanup()
        {
            try
            {
                DataSeeder?.ExecuteSqlStatement($"DROP TABLE IF EXISTS {TestTable}").GetAwaiter().GetResult();
            }
            catch (Exception)
            {
                // Ignore cleanup errors to prevent masking test failures
            }
        }

        [TestInitialize]
        public override void TestInitialize()
        {
            base.TestInitialize();
            EnsureApplicationIsRunning();

            HttpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {GetTestToken()}");
            HttpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        [DataTestMethod]
        [DataRow("NAME eq null", new[] { 2, 4 })]
        [DataRow("NAME ne null", new[] { 1, 3, 5 })]
        [DataRow("AMOUNT eq null", new[] { 2, 5 })]
        [DataRow("AMOUNT ne null", new[] { 1, 3, 4 })]
        [DataRow("DUE_DATE eq null", new[] { 2, 4 })]
        [DataRow("DUE_DATE ne null", new[] { 1, 3, 5 })]
        [DataRow("null eq NAME", new[] { 2, 4 })]
        public async Task ListItems_FilterByNull_ReturnsMatchingRows(string filter, int[] expectedIds)
        {
            await AssertFilterReturns(filter, expectedIds);
        }

        [DataTestMethod]
        [DataRow("NAME eq null and AMOUNT ne null", new[] { 4 })]
        [DataRow("NAME eq null or AMOUNT eq null", new[] { 2, 4, 5 })]
        [DataRow("not (NAME eq null)", new[] { 1, 3, 5 })]
        [DataRow("NAME ne null and DUE_DATE ge 2026-02-01", new[] { 3, 5 })]
        public async Task ListItems_FilterByNullCombined_ReturnsMatchingRows(string filter, int[] expectedIds)
        {
            await AssertFilterReturns(filter, expectedIds);
        }

        private async Task AssertFilterReturns(string filter, int[] expectedIds)
        {
            var response = await HttpClient.GetAsync(
                $"{BaseUrl}/datasets('{TestDataset}')/tables('{TestTable}')/items?$filter={Uri.EscapeDataString(filter)}");
            var content = await response.Content.ReadAsStringAsync();

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, $"$filter={filter} failed: {content}");

            var ids = ((JArray)JObject.Parse(content)["value"])
                .Select(item => item.Value<int>("ID"))
                .OrderBy(id => id)
                .ToArray();
            CollectionAssert.AreEqual(expectedIds, ids, $"$filter={filter} returned IDs [{string.Join(", ", ids)}]");
        }
    }
}
