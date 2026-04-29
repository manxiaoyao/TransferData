using Dapper;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TransferData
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
        public async Task<List<TableItem>> ReadData(string conStr,List<string> tableList,string groupCode)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(conStr))
                {
                    Dictionary<string, object> paras = new Dictionary<string, object>();
                    string sql = @"
                        DECLARE @external_group_code VARCHAR(50) = @groupCode;
                        DECLARE @target_group_id BIGINT;
                        DECLARE @tableList VARCHAR(MAX) = @groupCode;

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
                                            ''Y'' AS IsSourceSuccess
                                     FROM ' + QUOTENAME(s.name) + '.' + QUOTENAME(TableName) + '
                                     WHERE groupId = ' + CAST(@target_group_id AS VARCHAR) + ' 
                                     UNION ALL '
                                ELSE 
                                    'SELECT ''' + TableName + ''' AS TableName, 
                                            0 AS Count, 
                                            ''N'' AS IsSourceSuccess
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
                    paras.Add("@tableList", tableList);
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


        public async Task InsertInto()
        {

        }
    }
}
