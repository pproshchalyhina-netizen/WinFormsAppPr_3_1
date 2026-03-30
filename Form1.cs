using System;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            string name = textBoxName.Text.Trim();
            string surname = textBoxSurname.Text.Trim();
            string group = textBoxGroup.Text.Trim();
            string course = textBoxCourse.Text.Trim();

            string gender = radioMale.Checked ? "Чоловіча" :
                            radioFemale.Checked ? "Жіноча" :
                            "Не вказано";

            int year = (int)numYear.Value;
            int month = (int)numMonth.Value;
            int day = (int)numDay.Value;

            // Перевірка дати
            if (!DateTime.TryParse($"{year}-{month}-{day}", out DateTime dob))
            {
                MessageBox.Show("Невірна дата народження!");
                return;
            }

            // Перевірка полів
            if (string.IsNullOrEmpty(name) ||
                string.IsNullOrEmpty(surname) ||
                string.IsNullOrEmpty(group) ||
                string.IsNullOrEmpty(course))
            {
                MessageBox.Show("Заповніть усі поля!");
                return;
            }

            // Вивід
            textBoxOutput.Text =
                $"Ім’я: {name}\r\n" +
                $"Прізвище: {surname}\r\n" +
                $"Стать: {gender}\r\n" +
                $"Дата народження: {dob:dd.MM.yyyy}\r\n" +
                $"Група: {group}\r\n" +
                $"Курс: {course}";
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
