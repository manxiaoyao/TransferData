using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Data;
using TransferData.Dto;
using TransferData.Helper;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TransferData
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 全局加载
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Form1_Load(object sender, EventArgs e)
        {
            AppConfigData.Initialize("TabeList.json");

            comboBox1.DataSource = AppConfigData.GlobalModules;
            comboBox1.DisplayMember = nameof(TableItem.Module);
            textBox1.Text = "PW";
            textBox2.Text = "initial catalog=SMEQA_ERP;data source=47.107.30.2,1588;password=QeehZUDEXPQw;User id=queryaccount;MultipleActiveResultSets=True;application name=whweb;TrustServerCertificate=True";
            textBox3.Text = "initial catalog=19_ERP;data source=10.9.0.19;password=abc123!!@;User id=sa;MultipleActiveResultSets=True;application name=whweb;TrustServerCertificate=True;Encrypt=False;";
        }
        /// <summary>
        /// 校验按钮
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void button2_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 0;
            tbMsg.Text = "";
            // 创建并显示遮罩层
            QueryOverlayManager _overlay = new QueryOverlayManager(this);
            _overlay.ShowMask();



            try
            {
                //校验
                var isSucess = Validation();
                if (!isSucess)
                    return;
                List<string> tableNameList = AppConfigData.GlobalTableItems.Where(o => o.Module == comboBox1.Text).Select(o => o.TableName).ToList();

                List<TableItem> SourceTableItems = await SQLHelper.ReadData(textBox2.Text, tableNameList, textBox1.Text);
                List<TableItem> TargetTableItems = await SQLHelper.ReadData(textBox3.Text, tableNameList, textBox1.Text);
                string json = JsonConvert.SerializeObject(AppConfigData.GlobalTableItems.Where(o => o.Module == comboBox1.Text));
                List<TableItem> List = JsonConvert.DeserializeObject<List<TableItem>>(json);
                foreach (var item in List)
                {
                    var Source = SourceTableItems.Where(o => o.TableName == item.TableName).FirstOrDefault();
                    if (Source == null)
                        continue;
                    item.SourceCount = Source.Count;
                    item.IsSourceSucess = Source.IsSuccess;

                    var Target = TargetTableItems.Where(o => o.TableName == item.TableName).FirstOrDefault();
                    if (Target == null)
                        continue;
                    item.TargetCount = Target.Count;
                    item.IsTargetSucess = Target.IsSuccess;
                }
                dataGridView1.AutoGenerateColumns = false;
                dataGridView1.DataSource = List;

                // 3. 手动定义列（可选但推荐）
                if (dataGridView1.Columns.Count == 0)
                {
                    AddCol();
                }
                dataGridView1.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"校验失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _overlay.Dispose();
            }




        }
        private void DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // 仅处理复选框列点击
            if (e.ColumnIndex == dataGridView1.Columns["Select"].Index&& e.RowIndex != -1)
            {
                // 获取当前行数据
                var item = ((List<TableItem>)dataGridView1.DataSource)[e.RowIndex];

                // 切换选中状态
                item.Selected = !item.Selected;

                // 强制刷新当前行（避免显示延迟）
                dataGridView1.InvalidateCell(e.ColumnIndex, e.RowIndex);
            }
        }




        private void DataGridView1_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            // 1. 判断点击的是否是CheckBox列（索引0）
            if (e.ColumnIndex == 0)
            {
                // 2. 获取当前表头状态（若为null则默认全不选）
                bool? currentState = dataGridView1.Columns[0].HeaderCell.Value as bool?;
                if (currentState == null)
                {
                    currentState = false; // 默认全不选
                }

                // 3. 取反状态（全选 ↔ 全不选）
                bool newState = !currentState.Value;

                // 4. 遍历所有行，设置复选框值（跳过新行）
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (!row.IsNewRow) // 避免影响数据输入行
                    {
                        row.Cells[0].Value = newState;
                    }
                }

                // 5. 手动更新表头复选框状态（关键：确保表头与数据行同步）
                dataGridView1.Columns[0].HeaderCell.Value = newState;



                // 6. 刷新视图
                dataGridView1.Refresh();
            }
        }



        private void AddCol()
        {
            // 关键设置：允许用户编辑单元格
            dataGridView1.EditMode = DataGridViewEditMode.EditOnEnter;
            dataGridView1.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "Select",
                HeaderText = "选择",
                DataPropertyName = nameof(TableItem.Selected)
            });
            // 注册点击事件
            dataGridView1.CellContentClick += DataGridView1_CellContentClick;
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Module",
                HeaderText = "Module",
                DataPropertyName = nameof(TableItem.Module)
            });
            // 初始化表头复选框状态（关键：显式设置表头Value）
            dataGridView1.Columns[0].HeaderCell.Value = false; // 默认全不选


            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TableName",
                HeaderText = "TableName",
                DataPropertyName = nameof(TableItem.TableName)
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TableDesc",
                HeaderText = "TableDesc",
                DataPropertyName = nameof(TableItem.TableDesc)
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "IsSourceSucess",
                HeaderText = "IsSourceSucess",
                DataPropertyName = nameof(TableItem.IsSourceSucess)
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "SourceCount",
                HeaderText = "SourceCount",
                DataPropertyName = nameof(TableItem.SourceCount)
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "IsTargetSucess",
                HeaderText = "IsTargetSucess",
                DataPropertyName = nameof(TableItem.IsTargetSucess)
            });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TargetCount",
                HeaderText = "TargetCount",
                DataPropertyName = nameof(TableItem.TargetCount)
            });
             
            dataGridView1.ColumnHeaderMouseClick += DataGridView1_ColumnHeaderMouseClick;
        }


        private bool Validation()
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show($"Please enter the group code", "Input verification failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show($"Please enter the data connection string", "Input verification failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show($"Please enter the target connection string", "Input verification failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (comboBox1.SelectedIndex < 0 || string.IsNullOrWhiteSpace(comboBox1.SelectedItem?.ToString()))
            {
                MessageBox.Show($"Please select a module", "Input verification failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }



        private async void button3_Click(object sender, EventArgs e)
        {
            var list = ((List<TableItem>)dataGridView1.DataSource);
            if (list == null)
            {
                MessageBox.Show($"Please select the table to export", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (list.Where(o => o.IsSourceSucess == "Y" && o.IsTargetSucess == "Y") == null)
            {
                MessageBox.Show($"Please select the table to export", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            tabControl1.SelectedIndex = 1;
            tbMsg.Text = "";
            // 创建并显示遮罩层
            QueryOverlayManager _overlay = new QueryOverlayManager(this);
            _overlay.ShowMask();
            try
            {
                if (!list.Any(o => o.Selected))
                {
                    MessageBox.Show($"Please select the table to export", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                list = list.Where(o => o.Selected).ToList();

                string groupId = await SQLHelper.GetGroupId(textBox2.Text, textBox1.Text);
                foreach (var item in list)
                {
                    // 追加带时间戳的文本（自动换行）
                    tbMsg.AppendText($"[{DateTime.Now:HH:mm:ss}] 开始导入表:{item.TableName}\r\n");
                    var dataTable = await SQLHelper.GetTableData(textBox2.Text, item.TableName, groupId);
                    var dataTable2 = await SQLHelper.GetTableData(textBox3.Text, item.TableName, groupId);
                    // 执行删除操作
                    RemoveMatchingRows(dataTable, dataTable2);
                    tbMsg.AppendText($"[{DateTime.Now:HH:mm:ss}] 表:{item.TableName} Source查询到记录:{dataTable.Rows.Count}条\r\n");
                    if (dataTable.Rows.Count == 0)
                    {
                        tbMsg.AppendText($"[{DateTime.Now:HH:mm:ss}] 表:{item.TableName} Source未查询到记录,导出结束\r\n");
                        continue;
                    }

                    using (var connection = new SqlConnection(textBox3.Text))
                    {
                        connection.Open();
                        // 3. 配置批量复制选项
                        var bulkOptions = SqlBulkCopyOptions.KeepIdentity | SqlBulkCopyOptions.TableLock;

                        using (var bulkCopy = new SqlBulkCopy(connection, bulkOptions, null)) // 外部事务（null表示内部事务）
                        {
                            // 4. 性能优化参数
                            bulkCopy.BatchSize = 10000;      // 每批2万行
                            bulkCopy.BulkCopyTimeout = 120;  // 超时120秒

                            // 5. 目标表配置
                            bulkCopy.DestinationTableName = item.TableName;
                            await SQLHelper.BulkCopyByColumnName(connection, bulkCopy, dataTable, item.TableName);
                            try
                            {
                                // 7. 执行批量插入
                                bulkCopy.WriteToServer(dataTable);
                                tbMsg.AppendText($"[{DateTime.Now:HH:mm:ss}] 表:{item.TableName} 成功导入 {dataTable.Rows.Count} 条记录\r\n");
                            }
                            catch (SqlException ex)
                            {
                                tbMsg.AppendText($"[{DateTime.Now:HH:mm:ss}] 表:{item.TableName} 数据库错误{ex.Number} - {ex.Message}\r\n");
                            }
                            catch (InvalidOperationException ex)
                            {
                                tbMsg.AppendText($"[{DateTime.Now:HH:mm:ss}] 表:{item.TableName} 插入失败: {ex.Message}\r\n");
                            }
                        }
                    }



                    // 滚动到最新内容
                    tbMsg.ScrollToCaret();

                }
            }
            catch (Exception ex)
            {
            }
            finally
            {
                _overlay.Dispose();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void tbMsg_TextChanged(object sender, EventArgs e)
        {

        }
        public static void RemoveMatchingRows(DataTable sourceTable, DataTable referenceTable)
        {
            // 验证输入有效性
            if (sourceTable == null || referenceTable == null)
                throw new ArgumentNullException("数据表不能为空");

            if (!sourceTable.Columns.Contains("Id") ||
                !referenceTable.Columns.Contains("Id"))
                throw new ArgumentException("数据表必须包含ID列");

            // 创建ID集合（使用HashSet提高查询效率）
            var idsToRemove = new HashSet<object>(
                referenceTable.AsEnumerable()
                    .Select(row => row["Id"])
                    .Where(id => id != DBNull.Value)
                    .Distinct()
            );

            // 从后往前遍历避免索引问题
            for (int i = sourceTable.Rows.Count - 1; i >= 0; i--)
            {
                var row = sourceTable.Rows[i];
                var idValue = row["Id"];

                // 处理DBNull值
                if (idValue == DBNull.Value) continue;

                // 如果ID存在于第二个表中，删除该行
                if (idsToRemove.Contains(idValue))
                {
                    sourceTable.Rows.RemoveAt(i);
                }
            }
        }
    }
}
