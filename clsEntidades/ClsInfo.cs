using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsEntidades
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public class ClsInfo : Attribute
    {
        public UInt32 Length { get; set; }
        public Int32 Max { get; set; }
        public Int32 Min { get; set; }
        public Boolean NoLeadingSpaces { get; set; }
        public Char CompleteWith { get; set; }
        public Int32 LongitudMantisa { get; set; }
    }
}
