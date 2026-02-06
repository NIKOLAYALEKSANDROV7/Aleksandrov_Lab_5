using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Aleksandrov_Lab_5.FolderforModel;

namespace Aleksandrov_Lab_5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public static Model1 DB = new Model1();

        List<Table_Motorbike> Motorbikes = DB.Table_Motorbike.ToList();
        int AccNumber = 0;

        private void Loading()
        {
            userControl11.Fill(Motorbikes[AccNumber]);
            userControl12.Fill(Motorbikes[AccNumber + 1]);

        }
        private void Loading(bool Incr)
        {
            if (Incr == true && Motorbikes.Count > AccNumber + 2) // проверка для 2 контролов
            {
                AccNumber++;
            }
            else if (Incr == false && 0 <= AccNumber - 1) // проверка при нажатии "Листать влево"
            {
                AccNumber--;
            }
            else
                return; // Если проверка не пройдена выход из метода

            Loading(); // Вызываем основной метод заполнения
        }

        // Обработчики событий
        private void Form1_Load(object sender, EventArgs e)
        {
            Loading(); // Загрузка данных при старте формы
        }

        private void buttonRight_Click(object sender, EventArgs e)
        {
            Loading(true); // Перемотка элементов вперёд по списку
        }

        private void buttonLeft_Click(object sender, EventArgs e)
        {
            Loading(false); // Перемотка элементов в обратном порядке
        }
    }
}
    

