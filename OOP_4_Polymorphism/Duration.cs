using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace OOP_4_Polymorphism
{
    internal class Duration
    {

        public int Hours { get; set; }
        public int Minutes { get; set; }
        public int Seconds { get; set; }

        public Duration(int hours, int minutes, int seconds)
        {
            Hours = hours;
            Minutes = minutes;
            Seconds = seconds;
        }

        public Duration(int TimeInSeconds)
        {
            Hours = TimeInSeconds/ 3600;
            Minutes = (TimeInSeconds % 3600) / 60;
            Seconds = TimeInSeconds % 60;
        }

        public override bool Equals(object? d)
        {   
            Duration? du=d as Duration;
            if(du!=null) 
            return Hours== du.Hours && Minutes == du.Minutes && Seconds == du.Seconds;
            return false;
        }
        public override int GetHashCode()
        {
            int hash = 17;
            hash = hash * 23 + Hours;
            hash =hash* 23 + Minutes;
            hash = hash* 23 + Seconds;
            return hash;
        }
        public static Duration operator +(Duration d1, Duration d2) => new Duration(d1.Hours + d1.Hours, d1.Minutes + d2.Minutes, d1.Seconds + d2.Seconds);
        public static Duration operator +(int time, Duration d)
        {
            Duration d1 = new Duration(time);
            return new(d.Hours + d1.Hours, d.Minutes + d1.Minutes, d.Seconds + d1.Seconds);
        }
        public static Duration operator +(Duration d, int time)
        {
            Duration d1 = new Duration(time);
            return new(d.Hours + d1.Hours, d.Minutes + d1.Minutes, d.Seconds + d1.Seconds);
        }
        /// <summary>
        /// to increase the minutes by 1 and returns the Duration After increment
        /// </summary>
        /// <param name="d">Witch is an instance of Duration type</param>
        /// <returns></returns>
        public static Duration operator ++(Duration d)
        {
            if (d.Minutes < 59)
            {
                d.Minutes += 1;
            }
            else if (d.Minutes == 59)
            {
                d.Hours += 1;
                d.Minutes = 0;
            }
            return d;
        }
        /// <summary>
        /// to decrease the minutes by 1 and returns the Duration After that
        /// </summary>
        /// <param name="d">Witch is an instance of Duration type</param>
        /// <returns></returns>
        public static Duration operator --(Duration d)
        {
            if (d.Minutes == 0 && d.Hours>0)
            {   
                d.Hours -= 1;
                d.Minutes =59;
            }
            else
            {
                d.Minutes -= 1;
            }
                return d;
        }
        public static Duration operator -(Duration d1, Duration d2) => new Duration(d1.Hours - d1.Hours, d1.Minutes - d2.Minutes, d1.Seconds - d2.Seconds);

        public static bool operator >(Duration d1,Duration d2 )
        {
            if (d1.Hours > d2.Hours && d1.Minutes > d2.Minutes && d1.Seconds > d2.Seconds) return true;
            else return false;  
        }
        public static bool operator <(Duration d1, Duration d2)
        {
            if (d1.Hours < d2.Hours && d1.Minutes < d2.Minutes && d1.Seconds < d2.Seconds) return true;
            else return false;
        }
        public static bool operator <=(Duration d1, Duration d2)
        {
            if (d1.Hours <= d2.Hours && d1.Minutes <= d2.Minutes && d1.Seconds <= d2.Seconds) return true;
            else return false;
        }
        public static bool operator >=(Duration d1, Duration d2)
        {
            if (d1.Hours >= d2.Hours && d1.Minutes >= d2.Minutes && d1.Seconds >= d2.Seconds) return true;
            else return false;
        }
        public static bool operator true(Duration d1)
        {
            if (d1.Hours >0 || d1.Minutes >0 || d1.Seconds >0) return true;
            else return false;
        }
        public static bool operator false(Duration d1)
        {
            if (d1.Hours == 0 && d1.Minutes == 0 && d1.Seconds == 0) return true;
            else return false;
        }
        public static explicit operator DateTime(Duration d)
        {
            return new DateTime(1,1,1,d.Hours,d.Minutes,d.Seconds);
        }




        public override string ToString()
        {
            return $"{(Hours>0?"Hours: "+Hours:"")}{(Seconds>0?", Seconds: "+Seconds:"")}{(Minutes>0? ", Minutes: " + Minutes:"")}";
        }
    }
}
