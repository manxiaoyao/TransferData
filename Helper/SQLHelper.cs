using Dapper;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransferData.Dto;

namespace TransferData.Helper
{
    public class SQLHelper
    {
        /// <summary>
        /// 读取表数据相关数据
        /// </summary>
        /// <param name="conStr"></param>
        /// <param name="tableList"></param>
        /// <param name="groupCode"></param>
        /// <returns></returns>
        public static async Task<List<TableItem>> ReadData(string conStr,List<string> tableList,string groupCode)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(conStr))
                {
                    Dictionary<string, object> paras = new Dictionary<string, object>();
                    string sql = @"
                        DECLARE @external_group_code VARCHAR(50) = @groupCode;
                        DECLARE @target_group_id BIGINT;
                        DECLARE @tableList VARCHAR(MAX) = @str;

                        -- 1. 获取目标groupId
                        SELECT @target_group_id = id 
                        FROM [group] 
                        WHERE groupCode = @external_group_code;

                        -- 2. 创建临时表存储表名及存在性
                        DECLARE @tablesToCheck TABLE (
                            TableName VARCHAR(100),
                            ExistsFlag CHAR(1) DEFAULT 'N'
                        );

                        -- 插入需要检查的表名
                        INSERT INTO @tablesToCheck (TableName)
                        SELECT value 
                        FROM STRING_SPLIT(@tableList, ',');

                        -- 更新存在性标记
                        UPDATE t
                        SET ExistsFlag = 'Y'
                        FROM @tablesToCheck t
                        JOIN sys.tables st ON t.TableName = st.name
                        JOIN sys.schemas s ON st.schema_id = s.schema_id;

                        -- 3. 动态生成统计SQL
                        DECLARE @sql NVARCHAR(MAX) = '';

                        SELECT @sql += 
                            CASE 
                                WHEN ExistsFlag = 'Y' THEN 
                                    'SELECT ''' + TableName + ''' AS TableName, 
                                            COUNT(*) AS Count, 
                                            ''Y'' AS IsSuccess
                                     FROM ' + QUOTENAME(s.name) + '.' + QUOTENAME(TableName) + '
                                     WHERE groupId = ' + CAST(@target_group_id AS VARCHAR) + ' 
                                     UNION ALL '
                                ELSE 
                                    'SELECT ''' + TableName + ''' AS TableName, 
                                            0 AS Count, 
                                            ''N'' AS IsSuccess
                                     UNION ALL '
                            END
                        FROM @tablesToCheck t
                        LEFT JOIN sys.tables st ON t.TableName = st.name
                        LEFT JOIN sys.schemas s ON st.schema_id = s.schema_id;

                        -- 移除末尾的UNION ALL
                        SET @sql = LEFT(@sql, LEN(@sql) - 11);

                        -- 4. 执行动态SQL
                        EXEC sp_executesql @sql;";
                    paras.Add("@groupCode", groupCode);
                    paras.Add("@str", string.Join(',',tableList));
                    var sqlResult = await connection.QueryAsync<TableItem>(sql, paras);
                    if (sqlResult == null)
                        return new List<TableItem>();
                    return sqlResult.ToList();
                    
                }
            }
            catch (Exception ex)
            {
                return new List<TableItem>();
            }
        }

 
       public static async Task<string> GetGroupId(string conStr,string groupCode)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(conStr))
                {
                    Dictionary<string, object> paras = new Dictionary<string, object>();
                    string sql = @"
                        select id from [Group] where GroupCode=@GroupCode";
                    paras.Add("@groupCode", groupCode);
                    var sqlResult = await connection.QueryFirstAsync<string>(sql, paras);
                    if (sqlResult == null)
                        return "";
                    return sqlResult;

                }
            }
            catch (Exception ex)
            {
                return "";
            }
        }

        private static async Task<List<(string ColumnName, string DataType)>> GetTableColumns(
        SqlConnection connection, string tableName)
        {
            var columnQuery = $@"
            SELECT COLUMN_NAME, DATA_TYPE 
            FROM INFORMATION_SCHEMA.COLUMNS 
            WHERE TABLE_NAME = '{tableName}'";

            return (await connection.QueryAsync<(string ColumnName, string DataType)>(columnQuery)).ToList();
        }
        /// <summary>
        /// 获取数据集合
        /// </summary>
        /// <param name="connection"></param>
        /// <param name="tableName"></param>
        /// <param name="groupId"></param>
        /// <returns></returns>
        public static async Task<DataTable> GetTableData(
            string conStr, string tableName, string groupId)
        {


            using (SqlConnection connection = new SqlConnection(conStr))
            { 
                var dataQuery = new StringBuilder()
                    .AppendLine($"SELECT * FROM [{tableName}]")
                    .AppendLine("WHERE groupId = @groupId")
                    .ToString();
                 
                // 使用参数化查询防止SQL注入
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = dataQuery.ToString();
                    command.Parameters.Add(new SqlParameter("@groupId", groupId));

                    using (var adapter = new SqlDataAdapter(command))
                    {
                        var dataTable = new DataTable();

                        // 异步填充数据
                        await Task.Run(() =>
                        {
                            adapter.Fill(dataTable);
                        });
                        // 修改TimeCreated和UserIdCreated列  
                        foreach (DataRow row in dataTable.Rows)
                        {
                            row["TimeCreated"] = DateTime.Now;
                            row["UserIdCreated"] = "import";
                        }
                        return dataTable;
                    }
                }

            }

        }
        /// <summary>
        /// 批量插入的列映射
        /// </summary>
        /// <param name="conn"></param>
        /// <param name="sourceTable"></param>
        /// <param name="targetTableName"></param>
        /// <returns></returns>
        public static async Task BulkCopyByColumnName(SqlConnection conn, SqlBulkCopy bulkCopy, DataTable sourceTable, string targetTableName)
        {
            var target = await GetTableColumns(conn, targetTableName);
            var targetColumns = target?.Select(o => o.ColumnName)?.ToDictionary(c => c);
 
            bulkCopy.DestinationTableName = targetTableName;
            foreach (DataColumn sourceCol in sourceTable.Columns)
            {
                if (targetColumns!=null&&targetColumns.TryGetValue(sourceCol.ColumnName, out var targetCol))
                {
                    bulkCopy.ColumnMappings.Add(sourceCol.ColumnName, targetCol);
                }
            }
            
        }

       
    }
}
