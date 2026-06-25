using RPG_Inventory;

namespace _33
{
    public partial class Form1 : Form
    {
        private readonly Inventory _inventory;
        private readonly Hero _hero;
        public Form1()
        {
            InitializeComponent();
            _hero = new Hero("Герой");
            _inventory = _hero.Inventory;

            RefreshInventoryView();
        }
        private void RefreshInventoryView()
        {
            listBox1.Items.Clear();
            var items = _inventory.GetAllItems();

            foreach (var item in items)
            {
                listBox1.Items.Add(item);
            }
        }
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите предмет для удаления.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int index = listBox1.SelectedIndex;
            bool removed = _inventory.RemoveItemAt(index);

            if (removed)
            {
                RefreshInventoryView();
            }
            else
            {
                MessageBox.Show("Ошибка при удалении предмета.", "Ошибка");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text?.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите название предмета.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int quantity = 1;
            if (!int.TryParse(textBox2.Text?.Trim(), out quantity) || quantity <= 0)
            {
                quantity = 1;
            }

            bool success = _inventory.AddItem(name, quantity);
            if (success)
            {
                RefreshInventoryView();
                textBox1.Clear();
                textBox2.Clear();
                textBox1.Focus();
            }
            else
            {
                MessageBox.Show("Не удалось добавить предмет.", "Ошибка");
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
