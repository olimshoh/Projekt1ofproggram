using System;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace Projekt1ofproggram
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void BtnProcess_Click(object sender, EventArgs e)
        {
            // Проверка на пустую строку
            if (txtInput.Text == "")
            {
                txtOutput.Text = "Ответ не найден";
                return;
            }
            // Проверка что строка не состоит только из пробелов
            string trimmedText = txtInput.Text.Trim();
            if (trimmedText == "")
            {
                txtOutput.Text = "Ответ не найден";
                return;
            }
            // Подсчет количества слов
            int wordCount = 0;
            string[] words = new string[100]; // Максимум 100 слов
            // Разбиваем строку на слова вручную
            string temp = "";
            int wordIndex = 0;
            for (int i = 0; i < trimmedText.Length; i++)
            {
                if (trimmedText[i] != ' ')
                {
                    temp = temp + trimmedText[i];
                }
                else
                {
                    if (temp != "")
                    {
                        words[wordIndex] = temp;
                        wordIndex++;
                        wordCount++;
                        temp = "";
                    }
                }
            }
            // Добавляем последнее слово
            if (temp != "")
            {
                words[wordIndex] = temp;
                wordCount++;
            }
            // Если слов нет
            if (wordCount == 0)
            {
                txtOutput.Text = "Ответ не найден";
                return;
            }
            // Создаем массив для выделенных слов
            string[] selectedWords = new string[wordCount];
            int selectedCount = 0;
            // Выделяем слова по порядковому номеру
            for (int i = 0; i < wordCount; i++)
            {
                int number = i + 1; // Порядковый номер (1, 2, 3...)

                // Проверка четности
                if (rbEven.Checked == true)
                {
                    // Четные номера
                    if (number % 2 == 0)
                    {
                        selectedWords[selectedCount] = words[i];
                        selectedCount++;
                    }
                }
                else if (rbOdd.Checked == true)
                {
                    // Нечетные номера
                    if (number % 2 != 0)
                    {
                        selectedWords[selectedCount] = words[i];
                        selectedCount++;
                    }
                }
                else if (rbBoth.Checked == true)
                {
                    // Все слова
                    selectedWords[selectedCount] = words[i];
                    selectedCount++;
                }
            }
            // Если нет выделенных слов
            if (selectedCount == 0)
            {
                txtOutput.Text = "Ответ не найден";
                return;
            }
            // Проверка выбора типа длины
            if (cbMinLength.Checked == false && cbMaxLength.Checked == false)
            {
                txtOutput.Text = "Ответ не найден";
                return;
            }
            // Находим длины выделенных слов
            int[] lengths = new int[selectedCount];
            for (int i = 0; i < selectedCount; i++)
            {
                lengths[i] = selectedWords[i].Length;
            }
            // Переменные для результатов
            int minLength = lengths[0];
            int maxLength = lengths[0];
            // Находим минимальную и максимальную длину
            for (int i = 1; i < selectedCount; i++)
            {
                if (lengths[i] < minLength)
                {
                    minLength = lengths[i];
                }
                if (lengths[i] > maxLength)
                {
                    maxLength = lengths[i];
                }
            }
            // Формируем результат
            string result = "";

            if (cbMinLength.Checked == true && cbMaxLength.Checked == true)
            {
                result = "Минимальная длина: " + minLength + ", Максимальная длина: " + maxLength;
            }
            else if (cbMinLength.Checked == true)
            {
                result = "Минимальная длина: " + minLength;
            }
            else if (cbMaxLength.Checked == true)
            {
                result = "Максимальная длина: " + maxLength;
            }

            // Выводим результат
            txtOutput.Text = result;
        }
    }
}