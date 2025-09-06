using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace vvodnaya_pr
{
    public class Student()
    {
        public List<string> students = new List<string>();
        public string Name(string name,int age)
        {
            string name1=name;
            int age1=age;
            return $"{name1} {age1}";
        }
        
       /* public string name { get; set; }
        public int age { get; set; }*/
    }
}
