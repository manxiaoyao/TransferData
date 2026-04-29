using Newtonsoft.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TransferData
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string jsonPath = "TabeList.json";
            // 1. 检查文件是否存在
            if (!File.Exists(jsonPath))
            {
                MessageBox.Show($"配置文件丢失: {jsonPath}\n请检查文件是否被删除或移动",
                    "文件读取错误",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }
            // 2. 读取文件内容并检查空值
            string jsonContent = File.ReadAllText(jsonPath);
            if (string.IsNullOrWhiteSpace(jsonContent))
            {
                MessageBox.Show("配置文件内容为空\n请检查文件是否被清空或损坏",
                    "文件内容错误",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // 2. 反序列化JSON数据
            List<TableItem> items = JsonConvert.DeserializeObject<List<TableItem>>(jsonContent);


            // 验证反序列化结果
            if (items == null || !items.Any())
            {
                MessageBox.Show("配置文件解析失败\nJSON格式错误或数据为空",
                    "数据解析错误",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            // 4. 提取不重复的Module值
            var modules = items
                .Where(item => !string.IsNullOrEmpty(item.Module))
                .Select(item => item.Module)
                .Distinct()
                .ToList();

            // 5. 绑定到ComboBox
            comboBox1.DataSource = modules;
            comboBox1.DisplayMember = nameof(TableItem.Module);


        }

        private void button2_Click(object sender, EventArgs e)
        {
            //校验
            Validation();


        }
        private void Validation()
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show($"请输入集团Code", "输入校验失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show($"请输入源数据连接字符串", "输入校验失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show($"请输入目标连接字符串", "输入校验失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (comboBox1.SelectedIndex < 0 || string.IsNullOrWhiteSpace(comboBox1.SelectedItem?.ToString()))
            {
                MessageBox.Show($"请选择模块", "输入校验失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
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
    }
}
