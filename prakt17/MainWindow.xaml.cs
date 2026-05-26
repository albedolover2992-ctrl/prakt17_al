using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;

namespace prakt17
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // поля
        string[] text;
        char[] separators = { ' ', ',', '.', ':' };


        public MainWindow()
        {
            InitializeComponent();
        }

        private void Exit_Click(object sender, RoutedEventArgs e)  //выход
        {
            this.Close();
        }

        private void Find_Click(object sender, RoutedEventArgs e) //поиск
        {
            if (!string.IsNullOrWhiteSpace(txt.Text))
            {
                if (!string.IsNullOrWhiteSpace(FindWord.Text))
                {
                    string findWord = FindWord.Text;
                    var result = from word in text where word.ToLower() == findWord.ToLower() select word; //сравнивает введенное слово со словом из массива и возвращает совпадение
                    Result.Text = $"Кол-во повторов слова в тексте: {result.Count()}";
                }
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e) // Начало
        {
            if (!string.IsNullOrWhiteSpace(txtInputWord2.Text))
            {
                string[] lineArray = txtInputWord2.Text.Split(separators, StringSplitOptions.RemoveEmptyEntries);

                var Digits = from symbol in txtInputWord2.Text where char.IsDigit(symbol) select symbol;
                var before = txtInputWord2.Text.TakeWhile(x => x != '/'); //Возвращает символы до /

                var after = txtInputWord2.Text.SkipWhile(x => x != '/').Skip(1); //Возвращает символы после /

                string lineAfter = "";

                string lineBefore = "";

                foreach (char item in after)       //Собирает строку
                {
                    if (char.IsLower(item))
                    {
                        lineAfter += char.ToUpper(item);
                    }
                    else
                    {
                        lineAfter += char.ToLower(item);
                    }
                }

                foreach (char item in before) //Собирает строку из символов до /
                {
                    lineBefore += item;
                }

                string[] afterArray = lineAfter.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                string[] beforeArray = lineBefore.Split(separators, StringSplitOptions.RemoveEmptyEntries); // разделяет слова, используя массив символов separators и ложит их в массив

                string[] fullArray = beforeArray.Concat(afterArray).ToArray(); // соединяет оба массива

                Result2.Text = $"Кол-во цифр: {Digits.Count()}";
                Result3.Text = $"До '/': {string.Join(" ", beforeArray)}";
                Result4.Text = $"После '/': {string.Join(" ", afterArray)}";

                using (StreamWriter sw = File.CreateText("Task2Results.txt"))
                {
                    foreach (var item in fullArray)
                    {
                        sw.WriteLine(item);
                    }
                }
            }
 
        }
    }
}
