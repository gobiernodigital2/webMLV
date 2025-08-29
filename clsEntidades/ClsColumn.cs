//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

namespace clsEntidades
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
    public class ClsColumn : Attribute
    {
        public string? Name { get; set; }
    }
}