using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Layouts;
using System;

namespace MauiDigitalClock
{
    public partial class MainPage : ContentPage
    {
        private readonly DigitBox[] digitBoxes = new DigitBox[6];

        public MainPage()
        {
            InitializeComponent();

            // Функция для создания "точек" между часами/минутами
            AbsoluteLayout CreateDots()
            {
                var layout = new AbsoluteLayout();
                for (int i = 0; i < 2; i++) //Цикл для создания двух точек (верхняя и нижняя).
                {
                    var boxView = new BoxView //Создание BoxView (прямоугольник)
                                              //зелёного цвета (#9FC131), с закруглёнными углами (радиус 4)
                                              //размером 8x8 пикселей — это одна точка
                    {
                        BackgroundColor = Color.FromArgb("#9FC131"),
                        CornerRadius = 4,
                        WidthRequest = 8,
                        HeightRequest = 8
                    };
                    //Установка позиции: x=0, y=0 или 24 (расстояние между точками 24 пикселя), ширина/высота 8
                    AbsoluteLayout.SetLayoutBounds(boxView, new Rect(0, i * 24, 8, 8));
                    AbsoluteLayout.SetLayoutFlags(boxView, AbsoluteLayoutFlags.None);
                    layout.Children.Add(boxView); //Добавление точки в layout
                }
                return layout;
            }

            double xOffset = 0; //Переменная для горизонтального смещения при размещении элементов
                                //(начинаем с левого края)

            // Создаём 6 цифр hhmmss
            for (var i = 0; i < 6; i++)
            {
                //Создание нового экземпляра кастомного контроля DigitBox (отображает одну цифру)
                var digitBox = new DigitBox();
                //Сохранение ссылки в массиве
                digitBoxes[i] = digitBox;

                AbsoluteLayout.SetLayoutBounds(digitBox, new Rect(xOffset, 0, 60, 120));
                //Позиционирование: x = xOffset, y=0, ширина 60, высота 120 (размер одного дисплея цифры)
                AbsoluteLayout.SetLayoutFlags(digitBox, AbsoluteLayoutFlags.None);
                //Фиксированные размеры
                clockLayout.Children.Add(digitBox);
                //Добавление в основной layout

                xOffset += 70;
                //Смещение вправо на 70 пикселей для следующей цифры (60 ширина + 10 отступ)

                // Добавляем точки после каждой пары цифр
                if (i % 2 == 1 && i < 5) //после 2-й и 4-й цифры (i=1 и i=3), но не после 6-й (i=5)
                {
                    var dots = CreateDots();//Вызов локальной функции для создания двоеточия
                    //
                    AbsoluteLayout.SetLayoutBounds(dots, new Rect(xOffset, 30, 10, 60));
                    //Позиционирование двоеточия: y=30 (центрировано по вертикали относительно цифр высотой 120), высота 60
                    AbsoluteLayout.SetLayoutFlags(dots, AbsoluteLayoutFlags.None);
                    clockLayout.Children.Add(dots);
                    xOffset += 30; //Смещение вправо на 30 пикселей (ширина двоеточия + отступ)
                }
            }

            // Таймер для обновления времени
            Dispatcher.StartTimer(TimeSpan.FromSeconds(1), () => //вызывается каждую секунду
            {
                OnTimer();
                return true; //таймер работает бесконечно
            });

            OnTimer();
        }

        private void OnTimer() //для обновления часов
        {
            var dateTime = DateTime.Now.ToString("HHmmss");

            for (var i = 0; i < dateTime.Length; i++)
            {
                var value = int.Parse(dateTime[i].ToString());
                digitBoxes[i].Set(value);
            }
        }
    }
}
