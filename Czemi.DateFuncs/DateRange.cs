using System;
using System.Collections.Generic;
using System.Text;

namespace Czemi.DateFuncs
{
    public class DateRange
    {
        private DateTime _start, _end;

        public DateRange()
        {
            _start = DateTime.Now;
            _end = DateTime.Now;
        }

        public DateTime Start
        {
            get { return _start; }
            set
            {
                if (value > _end)
                {
                    _start = _end;
                    _end = value;
                }
                else
                {
                    _start = value;
                }
            }
        }

        public DateTime End
        {
            get { return _end; }
            set
            {
                if (value < _start)
                {
                    _end = _start;
                    _start = value;
                }
                else
                {
                    _end = value;
                }
            }
        }

        public override string ToString()
        {
            return $"{Start.ToShortDateString()} to {End.ToShortDateString()}";
        }
    }
}