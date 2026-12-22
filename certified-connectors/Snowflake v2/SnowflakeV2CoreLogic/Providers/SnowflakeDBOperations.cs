// Copyright (c) Microsoft Corporation.
// Licensed under the MIT license.

#nullable enable
namespace SnowflakeV2CoreLogic.Providers
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Text;
    using System.Threading.Tasks;
    using System.Web.Http;
    using System.Web.OData.Query;
    using Microsoft.Azure.Connectors.SnowflakeV2Contracts.Models;
    using Microsoft.Azure.Connectors.SnowflakeV2Contracts.QueryOptions;
    using Microsoft.Extensions.Logging;
    using SnowflakeV2CoreLogic;
    using SnowflakeV2CoreLogic.Exceptions;
    using SnowflakeV2CoreLogic.Models;
    using SnowflakeV2CoreLogic.Models.ConnectorModels;
    using SnowflakeV2CoreLogic.Models.SnowflakeAPIModels;
    using SnowflakeV2CoreLogic.Utilities;

    public class SnowflakeDBOperations
    {
        private readonly ISnowflakeClient snowflakeClient;
        private readonly HttpClient httpClient;
        private readonly ILogger logger;

        public SnowflakeDBOperations(
            ISnowflakeClient snowflakeClient,
            HttpClient httpClient,
            ILogger logger)
        {
            this.snowflakeClient = snowflakeClient.EnsureNotNull("Snowflake Client");
            this.httpClient = httpClient.EnsureNotNull("HTTPClient");
            this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<SnowflakeTableData?> GetTableMetadataAsync(
            string tableName,
            string endpoint,
            SnowflakeConnectionParameters? connectionParameters = null)
        {
            SnowflakeTableData? metadataResponse = null;

            using (var latencyLogger = new LatencyLogger(Constants.GetObjectAsync, logger))
            {
                var metadataStatement = $"SELECT * FROM information_schema.columns WHERE TABLE_NAME=? AND TABLE_SCHEMA=CURRENT_SCHEMA()";

                // Add request bindings
                SnowflakeRequestBindings metaDataBindings = new SnowflakeRequestBindings();
                metaDataBindings.AddTextBinding(1, tableName);

                // Fetch the metadata
                metadataResponse = await snowflakeClient.CallAPIAsync(httpClient, metadataStatement, $"{endpoint} - GetTableMetadata", metaDataBindings, connectionParameters, null, false).ConfigureAwait(true);
            }

            return metadataResponse;
        }

        public async Task<SnowflakeTableData?> GetPrimaryKeyAsync(
            string tableName,
            string endpoint,
            SnowflakeConnectionParameters? connectionParameters = null)
        {
            SnowflakeTableData? primaryKeyResponse = null;
            using (var latencyLogger = new LatencyLogger(Constants.GetObjectAsync, logger))
            {
                var primaryKeyStatement = $"SHOW PRIMARY KEYS IN IDENTIFIER(?);";
                var primaryKeyBindings = new SnowflakeRequestBindings();
                primaryKeyBindings.AddTextBinding(1, tableName);

                primaryKeyResponse = await snowflakeClient.CallAPIAsync(httpClient, primaryKeyStatement, $"{endpoint} - GetPrimaryKey", primaryKeyBindings, connectionParameters, null, false).ConfigureAwait(true);
            }

            return primaryKeyResponse;
        }

        public async Task<SnowflakeTableData?> GetTablesForSchemaAsync(
            SnowflakeConnectionParameters connectionParameters,
            string endpoint)
        {
            SnowflakeTableData? snowflakeTableData = null;

            using (var latencyLogger = new LatencyLogger(Constants.GetTablesForSchemaAsync, logger))
            {
                string sqlCommand = $"SELECT table_name FROM information_schema.tables WHERE TABLE_SCHEMA = ?";

                // Add request bindings
                SnowflakeRequestBindings stmtBindings = new SnowflakeRequestBindings();
                stmtBindings.AddTextBinding(1, connectionParameters.Schema);

                // Fetch the metadata
                snowflakeTableData = await snowflakeClient.CallAPIAsync(httpClient, sqlCommand, $"{endpoint} - GetTablesForSchema", stmtBindings, connectionParameters, null, false).ConfigureAwait(true);
            }

            return snowflakeTableData;
        }

        public async Task<SnowflakeTableData?> FetchPartitionAsync(
            string statementHandle,
            int partition,
            SnowflakeConnectionParameters connectionParameters)
        {
            SnowflakeTableData? snowflakeTableData = null;

            using (var latencyLogger = new LatencyLogger("FetchPartitionAsync", logger))
            {
                string validatedServer = connectionParameters.Server.EnsureValidSnowflakeUrl("Server");
                var headerParameters = new HeaderParameters { Instance = validatedServer };

                // Snowflake only returns resultSetMetaData with partition 0.
                // Fetch partition 0 (for metadata) and the target partition (for data) in parallel.
                var metadataTask = snowflakeClient.GetResultsAsync(
                    httpClient, statementHandle, headerParameters, new QueryParameters { Partition = 0 });
                var dataTask = snowflakeClient.GetResultsAsync(
                    httpClient, statementHandle, headerParameters, new QueryParameters { Partition = partition });

                await Task.WhenAll(metadataTask, dataTask).ConfigureAwait(true);

                snowflakeTableData = SnowflakeTableData.FromPartitionResponse(
                    metadataTask.Result.ResultSetMetaData, dataTask.Result);
            }

            return snowflakeTableData;
        }

        public async Task<SnowflakeTableData?> ListAllItemsAsync(
            string table,
            string endpoint,
            ODataQueryOptions? options = null,
            SnowflakeConnectionParameters? connectionParameters = null)
        {
            SnowflakeTableData? snowflakeTableData = null;

            table.EnsureValidQualifiedSnowflakeIdentifier("Table Name");

            var fieldsToSelect = "*";
            string? orderBy = null;

            // The statement reads one row past the page, which tells the caller whether another page follows.
            var top = (Constants.DefaultNumberOfRowsToReturn + 1).ToString();
            var skip = "0";
            var filter = string.Empty;

            if (options != null)
            {
                QueryOptions? queryOptions;

                try
                {
                    queryOptions = QueryOptions.Parse(options);
                    fieldsToSelect = queryOptions.Select != null ? queryOptions.Select.EnsureValidSelectClause("Select") : "*";
                    orderBy = options.OrderBy != null ? options.OrderBy.RawValue.EnsureValidOrderByClause("Order By") : null;
                    long pageSize = SnowflakeToODataHelper.GetPageSize(options);
                    top = (pageSize > 0 ? pageSize + 1 : 0).ToString(CultureInfo.InvariantCulture);
                    skip = queryOptions.Skip.ToString();
                    filter = ConvertODataFilterToSql(options, connectionParameters?.UseCaseInsensitiveFilters ?? false);
                }
                catch (ArgumentException ex)
                {
                    logger.LogError(ex, "Error parsing query options");
                    throw new HttpResponseException(
                    SnowflakeHttpException.CreateHttpResponseMessage(
                        HttpStatusCode.BadRequest,
                        ex.Message));
                }
            }

            using (var latencyLogger = new LatencyLogger(Constants.ListAllItemsAsync, logger))
            {
                // This select statement needs to be transformed using the options
                var stmt = string.Empty;

                if (!string.IsNullOrEmpty(filter))
                {
                    if (orderBy != null)
                    {
                        stmt = string.Format(
                            CultureInfo.InvariantCulture,
                            QueryConstants.SelectItemsQueryWithFilterAndOrderBy,
                            fieldsToSelect,
                            table,
                            filter,
                            orderBy,
                            top,
                            skip);
                    }
                    else
                    {
                        stmt = string.Format(
                            CultureInfo.InvariantCulture,
                            QueryConstants.SelectItemsQueryWithFilter,
                            fieldsToSelect,
                            table,
                            filter,
                            top,
                            skip);
                    }
                }
                else
                {
                    if (orderBy != null)
                    {
                        stmt = string.Format(
                            CultureInfo.InvariantCulture,
                            QueryConstants.SelectItemsQueryWithoutFilter,
                            fieldsToSelect,
                            table,
                            orderBy,
                            top,
                            skip);
                    }
                    else
                    {
                        stmt = string.Format(
                            CultureInfo.InvariantCulture,
                            QueryConstants.SelectItemsQueryWithoutFilterAndOrderBy,
                            fieldsToSelect,
                            table,
                            top,
                            skip);
                    }
                }

                // Fetch the metadata
                snowflakeTableData = await snowflakeClient.CallAPIAsync(httpClient, stmt, $"{endpoint} - ListAllItems", null, connectionParameters, null, false).ConfigureAwait(true);
            }

            return snowflakeTableData;
        }

        public string ConvertODataFilterToSql(ODataQueryOptions options, bool useCaseInsensitiveFilters = false)
        {
            if (options?.Filter != null)
            {
                var filterClause = options.Filter.FilterClause;
                var sqlConverter = new ODataToSqlParser(useCaseInsensitiveFilters);
                return sqlConverter.ParseFilterToSql(filterClause);
            }

            // If no filter is provided, return an empty string
            return string.Empty;
        }

        public async Task<SnowflakeTableData?> GetItemFromTableAsync(
            string tableName,
            IReadOnlyList<(string Column, string Value)> itemKey,
            string endpoint,
            SnowflakeConnectionParameters? connectionParameters = null)
        {
            SnowflakeTableData? data = null;

            // Check the table name and field name adhere to the Snowflake schema
            tableName.EnsureValidQualifiedSnowflakeIdentifier("Table Name");

            using (var latencyLogger = new LatencyLogger(Constants.GetObjectAsync, logger))
            {
                // Add request bindings
                SnowflakeRequestBindings queryBindings = new SnowflakeRequestBindings();
                string keyCondition = BuildItemKeyCondition(itemKey, queryBindings, 1);

                var query = $"SELECT * FROM {tableName} WHERE {keyCondition}";

                // Fetch the metadata
                data = await snowflakeClient.CallAPIAsync(httpClient, query, $"{endpoint} - GetItemFromTable", queryBindings, connectionParameters, null, false).ConfigureAwait(true);
            }

            return data;
        }

        public async Task<SnowflakeTableData?> InsertRecordAsync(
            string table,
            Item dataToInsert,
            string endpoint,
            SnowflakeConnectionParameters? connectionParameters = null)
        {
            SnowflakeTableData? data = null;

            using (var latencyLogger = new LatencyLogger(Constants.GetObjectAsync, logger))
            {
                // Create an insert statement
                var columns = dataToInsert.DynamicProperties.Keys;
                var values = dataToInsert.DynamicProperties.Values;

                table.EnsureValidQualifiedSnowflakeIdentifier("Table Name");
                EnsureValidColumnNames(columns);

                var valuesPlaceholders = new StringBuilder();

                for (int i = 0; i < values.Count; i++)
                {
                    valuesPlaceholders.Append("?");

                    if (i != values.Count - 1)
                    {
                        valuesPlaceholders.Append(",");
                    }
                }

                var columnsString = $"{string.Join(",", columns)} ";
                var query = $"INSERT INTO {table} ({columnsString}) VALUES ({valuesPlaceholders})";

                // Create the request bindings
                SnowflakeRequestBindings queryBindings = new SnowflakeRequestBindings();
                int bindingsCounter = 1;
                foreach (var value in values)
                {
                    queryBindings.AddBinding(bindingsCounter, value);
                    bindingsCounter++;
                }

                // Fetch the metadata
                data = await snowflakeClient.CallAPIAsync(httpClient, query, $"{endpoint} - InsertRecord", queryBindings, connectionParameters, null, false).ConfigureAwait(true);
            }

            return data;
        }

        internal async Task<SnowflakeTableData> UpdateItemAsync(
            string table,
            IReadOnlyList<(string Column, string Value)> itemKey,
            Item item,
            SnowflakeConnectionParameters connectionParameters,
            string endpoint)
        {
            SnowflakeTableData? data = null;
            var sqlUpdateString = new StringBuilder();
            SnowflakeRequestBindings queryBindings = new SnowflakeRequestBindings();

            using (var latencyLogger = new LatencyLogger(Constants.UpdateItemAsync, logger))
            {
                // Create an insert statement
                var columns = item.DynamicProperties.Keys.ToArray();
                var values = item.DynamicProperties.Values.ToArray();

                if (columns.Length != values.Length)
                {
                    throw new InvalidOperationException("The number of columns and values do not match");
                }

                table.EnsureValidQualifiedSnowflakeIdentifier("Table Name");
                EnsureValidColumnNames(columns);

                // Loop through all the columns to create the update string
                var bindingCounter = 1;
                for (int i = 0; i < columns.Length; i++)
                {
                    sqlUpdateString.Append($"{columns[i]} = ?");

                    // Add a comma if we still have more columns to add
                    if (i != columns.Length - 1)
                    {
                        sqlUpdateString.Append(", ");
                    }

                    // Add the value to the query bindings
                    queryBindings.AddBinding(bindingCounter++, values[i]);
                }

                // Add the primary key bindings
                string keyCondition = BuildItemKeyCondition(itemKey, queryBindings, bindingCounter);

                var query = $"UPDATE {table} SET {sqlUpdateString} WHERE {keyCondition}";

                // Fetch the metadata
                data = await snowflakeClient.CallAPIAsync(httpClient, query, $"{endpoint} - UpdateItem", queryBindings, connectionParameters, null, false).ConfigureAwait(true);
            }

            return data;
        }

        internal async Task<SnowflakeTableData> DeleteItemAsync(
            string table,
            IReadOnlyList<(string Column, string Value)> itemKey,
            SnowflakeConnectionParameters connectionParameters,
            string endpoint)
        {
            SnowflakeTableData? data = null;

            using (var latencyLogger = new LatencyLogger(Constants.DeleteItemAsync, logger))
            {
                table.EnsureValidQualifiedSnowflakeIdentifier("Table Name");

                // Add request bindings
                SnowflakeRequestBindings queryBindings = new SnowflakeRequestBindings();
                string keyCondition = BuildItemKeyCondition(itemKey, queryBindings, 1);

                var query = $"DELETE FROM {table} WHERE {keyCondition}";

                // Fetch the metadata
                data = await snowflakeClient.CallAPIAsync(httpClient, query, $"{endpoint} - DeleteItem", queryBindings, connectionParameters, null, false).ConfigureAwait(true);
            }

            return data;
        }

        internal async Task<SnowflakeTableData> GetNumberOfRecordsAvailableInTableAsync(
            string table,
            ODataQueryOptions options,
            SnowflakeConnectionParameters connectionParameters,
            string endpoint)
        {
            table.EnsureValidQualifiedSnowflakeIdentifier("Table Name");

            var query = "SELECT COUNT(*) FROM " + table;

            if (options != null)
            {
                QueryOptions? queryOptions;

                try
                {
                    queryOptions = QueryOptions.Parse(options);

                    if (options.Filter != null)
                    {
                        var filterText = ConvertODataFilterToSql(options, connectionParameters?.UseCaseInsensitiveFilters ?? false);
                        query = $"SELECT COUNT(*) FROM {table} WHERE {filterText}";
                    }
                }
                catch (ArgumentException ex)
                {
                    throw new HttpResponseException(
                    SnowflakeHttpException.CreateHttpResponseMessage(
                        HttpStatusCode.BadRequest,
                        ex.Message));
                }
            }

            SnowflakeRequestBindings queryBindings = new SnowflakeRequestBindings();
            var data = await snowflakeClient.CallAPIAsync(httpClient, query, $"{endpoint} - GetRecordCount", queryBindings, connectionParameters, null, false).ConfigureAwait(true);
            return data;
        }

        internal Task<SnowflakeTableData> TestConnectionProbeAsync(SnowflakeConnectionParameters connectionParameters, string endpoint)
        {
            // Validate authentication independently of optional database/warehouse/role/schema context.
            var probeParameters = new SnowflakeConnectionParameters { Server = connectionParameters.Server };
            return this.snowflakeClient.CallAPIAsync(this.httpClient, "SELECT CURRENT_VERSION()", endpoint, null, probeParameters, null, false);
        }

        internal async Task<SnowflakeTableData> GetInformationSchemaAsync(SnowflakeConnectionParameters connectionParameters, string endpoint)
        {
            string role = connectionParameters.Role;
            string warehouse = connectionParameters.Warehouse;
            string database = connectionParameters.Database;
            string schema = connectionParameters.Schema;

            if (string.IsNullOrEmpty(role.Trim()) || string.IsNullOrEmpty(warehouse.Trim()) || string.IsNullOrEmpty(schema.Trim()))
            {
                var queryWithoutValidation = $"SELECT * FROM information_schema.columns";
                SnowflakeRequestBindings queryBindings = new SnowflakeRequestBindings();
                var dataWithoutValidation = await snowflakeClient.CallAPIAsync(httpClient, queryWithoutValidation, $"{endpoint} - GetInformationSchemaNoValidation", queryBindings, null, null, false).ConfigureAwait(true);
                return dataWithoutValidation;
            }

            var queryWithSnowflakeConfigValidation = $"USE ROLE \"{role.EscapeSnowflakeQuotedIdentifier()}\";USE WAREHOUSE \"{warehouse.EscapeSnowflakeQuotedIdentifier()}\";USE DATABASE \"{database.EscapeSnowflakeQuotedIdentifier()}\";USE SCHEMA \"{schema.EscapeSnowflakeQuotedIdentifier()}\";SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = ?;";

            SnowflakeRequestBindings schemaBindings = new SnowflakeRequestBindings();
            schemaBindings.AddTextBinding(1, schema);

            RequestParameters requestParameters = new RequestParameters
            {
                MULTI_STATEMENT_COUNT = 5,
            };
            var dataWithValidation = await snowflakeClient.CallAPIAsync(httpClient, queryWithSnowflakeConfigValidation, $"{endpoint} - GetInformationSchemaValidation", schemaBindings, null, requestParameters, true).ConfigureAwait(true);
            return dataWithValidation;
        }

        /// <summary>
        /// Rejects the request with 400 Bad Request when an item property is not a valid Snowflake identifier.
        /// </summary>
        /// <param name="columns">The column names taken from the item properties.</param>
        private void EnsureValidColumnNames(IEnumerable<string> columns)
        {
            foreach (var column in columns)
            {
                try
                {
                    column.EnsureValidSnowflakeIdentifier("Column Name");
                }
                catch (ArgumentException ex)
                {
                    logger.LogError(ex, $"Invalid column name in item: '{column}'");
                    throw new HttpResponseException(
                        SnowflakeHttpException.CreateHttpResponseMessage(
                            HttpStatusCode.BadRequest,
                            ex.Message));
                }
            }
        }

        /// <summary>
        /// Builds a condition matching every primary key column of an item and binds the key values.
        /// </summary>
        /// <param name="itemKey">The primary key columns paired with their values.</param>
        /// <param name="bindings">The bindings the key values are added to.</param>
        /// <param name="firstBindingIndex">The binding index of the first key value.</param>
        /// <returns>The condition, for example <c>ORDER_ID = ? AND LINE_NO = ?</c>.</returns>
        private static string BuildItemKeyCondition(
            IReadOnlyList<(string Column, string Value)> itemKey,
            SnowflakeRequestBindings bindings,
            int firstBindingIndex)
        {
            if (itemKey == null || itemKey.Count == 0)
            {
                throw new ArgumentException("At least one primary key column is required", nameof(itemKey));
            }

            var conditions = new List<string>(itemKey.Count);
            int bindingIndex = firstBindingIndex;
            foreach (var (column, value) in itemKey)
            {
                column.EnsureValidSnowflakeIdentifier("Primary Key Column");
                conditions.Add($"{column} = ?");
                bindings.AddTextBinding(bindingIndex++, value);
            }

            return string.Join(" AND ", conditions);
        }
    }
}
