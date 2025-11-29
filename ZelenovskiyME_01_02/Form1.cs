using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ZelenovskiyME_01_02
{
    public partial class Form1 : Form
    {
        private List<Computer> computers;
  
        public Form1()
        {
            InitializeComponent();
            computers = new List<Computer>();

        }


        public void clearTextBox()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
   
        }


        private bool ValidateInput(bool includeHardDisk)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Введите название процессора", "Ошибка ввода");
             
            
                return false;
            }

            if (!double.TryParse(textBox2.Text, out double freq) || freq <= 0)
            {
                MessageBox.Show("Введите корректную тактовую частоту (положительное число)", "Ошибка ввода");
                 
               
                return false;
            }

            if (!double.TryParse(textBox3.Text, out double mem) || mem <= 0)
            {
                MessageBox.Show("Введите корректный объем памяти (положительное число)", "Ошибка ввода");
            
             
                return false;
            }

            if (includeHardDisk && (!double.TryParse(textBox4.Text, out double hd) || hd <= 0))
            {
                MessageBox.Show("Введите корректный объем винчестера (положительное число)", "Ошибка ввода");
                
         
                return false;
            }

            return true;
        }

        private void button1_Click(object sender, EventArgs e)
        {


            try
            {
                if (!ValidateInput(includeHardDisk: false))
                    return;

                string processor = textBox1.Text;
                double frequency = double.Parse(textBox2.Text);
                double memory = double.Parse(textBox3.Text);

                Computer computer = new Computer(processor, frequency, memory);
                computers.Add(computer);
                listBox1.Items.Add($"[БАЗОВЫЙ] {computer.ToShortString()}");

              


                MessageBox.Show("Базовый компьютер успешно добавлен!", "Успех");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении базового компьютера: {ex.Message}", "Ошибка");
                 
            }




            clearTextBox();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateInput(includeHardDisk: true))
                    return;

                string processor = textBox1.Text;
                double frequency = double.Parse(textBox2.Text);
                double memory = double.Parse(textBox3.Text);
                double hardDisk = double.Parse(textBox4.Text);
                ComputerWithHardDisk computer = new ComputerWithHardDisk(processor, frequency, memory, hardDisk);
                computers.Add(computer);
                listBox1.Items.Add($"[С HD] {computer.ToShortString()}");

                MessageBox.Show("Компьютер с винчестером успешно добавлен!", "Успех");
                clearTextBox();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении компьютера с винчестером: {ex.Message}", "Ошибка");
            }
        }
    }
}
