using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Layouts;
using System;

namespace MauiDigitalClock
{
    public class DigitBox : AbsoluteLayout
    {
        readonly Color colOff = Color.FromArgb("#005C53");
        readonly Color colOn = Color.FromArgb("#DBF227");

        readonly int segThick = 8;
        readonly int segLen = 32;

        readonly BoxView[] segments = new BoxView[7];

        readonly bool[,] digitPatterns = new bool[10, 7]
        {
            {true, true, true, true, true, true, false},        // 0
            {false, true, true, false, false, false, false},    // 1
            {true, true, false, true, true, false, true},       // 2
            {true, true, true, true, false, false, true},       // 3
            {false, true, true, false, false, true, true},      // 4
            {true, false, true, true, false, true, true},       // 5
            {true, false, true, true, true, true, true},        // 6
            {true, true, true, false, false, false, false},     // 7
            {true, true, true, true, true, true, true},         // 8
            {true, true, true, true, false, true, true},        // 9
        };

        public DigitBox() //Цикл создаёт 7 прямоугольников
        {
            for (int i = 0; i < 7; i++)
            {
                segments[i] = new BoxView
                {
                    BackgroundColor = colOff,//Каждый изначально тёмный (colOff — выключен)
                    CornerRadius = 4 //скругляем углы
                };
            }

            // Теперь задаём позицию каждого сегмента через SetLayoutBounds()
            AddSegment(segments[0], new Rect(segThick, 0, segLen, segThick));                    // Верхний
            AddSegment(segments[1], new Rect(segThick + segLen, segThick, segThick, segLen));    // Правый верхний
            AddSegment(segments[2], new Rect(segThick + segLen, segThick * 2 + segLen, segThick, segLen)); // Правый нижний
            AddSegment(segments[3], new Rect(segThick, segThick * 2 + segLen * 2, segLen, segThick)); // Нижний
            AddSegment(segments[4], new Rect(0, segThick * 2 + segLen, segThick, segLen));        // Левый нижний
            AddSegment(segments[5], new Rect(0, segThick, segThick, segLen));                     // Левый верхний
            AddSegment(segments[6], new Rect(segThick, segThick + segLen, segLen, segThick));     // Центральный
        }

        private void AddSegment(BoxView segment, Rect bounds)
        //Этот метод добавляет один сегмент (палочку — BoxView) в нашу цифру и точно говорит, где он должен лежать
        {
            AbsoluteLayout.SetLayoutBounds(segment, bounds);
            AbsoluteLayout.SetLayoutFlags(segment, AbsoluteLayoutFlags.None);
            Children.Add(segment);
        }

        public void Set(int digit)//Вызывается извне, чтобы показать нужную цифру
        {
            if (digit < 0 || digit > 9)
                throw new ArgumentOutOfRangeException(nameof(digit));
                //Проверка: если передали не цифру от 0 до 9 — бросаем исключение

            for (int i = 0; i < 7; i++)
            {
                segments[i].BackgroundColor = digitPatterns[digit, i] ? colOn : colOff;

                //Проходим по всем 7 сегментам
                //Смотрим в таблицу digitPatterns: для текущей цифры (digit) должен ли i-й сегмент гореть
                //Если true — делаем сегмент ярким (colOn)
                //Если false — делаем тёмным (colOff)
            }
        }
    }
}
