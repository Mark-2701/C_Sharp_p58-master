using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Types
{
    internal class Enums
    {
        public void Run()
        {
            MoveDirection md;
            md = MoveDirection.Left;
            switch (md)
            {
                case MoveDirection.Left:
                    break;
                case MoveDirection.Top:
                    break;
                case MoveDirection.Right:
                    break;
                case MoveDirection.Bottom:
                    break;
            }
            md = (MoveDirection)10;  // автоматичного контролю за прямими значеннями - немає
        }
    }

    internal enum MoveDirection
    {
        Left = 75,
        Top = 80,
        Right = 74,
        Bottom = 79
    }
}
/* Переліки (перечислення, Enums) - типи даних зі встановленим
* переліком можливих значень.
* Технічно, це цілий тип з автоматичною нумерацією.
* За потреби, нумерацію можна змінити як повністю, так і частково
*/
