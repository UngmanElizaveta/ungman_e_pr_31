using System.Data.Common;
using vvodnaya_pr;
string name = "";
int age = 0;
Student student1 = new Student(name, age);

//student.students = new List<string[]>(); 
/*Console.WriteLine("введите имена трех студентов");

for (int i = 0; i < 3; i++)
{
    Console.WriteLine($"введите имя {i + 1} студента");
    name = Console.ReadLine();
    student1 = new Student(name, age);
    Console.WriteLine($"введите возраст {i + 1} студента");
    age = Convert.ToInt32(Console.ReadLine());
    student1 = new Student(name, age);
   
}
foreach (string stt in student1.students)
{
    Console.WriteLine($"кол-во студентов - 3, {student1.students}");
}*/



/*Console.WriteLine("введите кол-во студентов");
int count = Convert.ToInt32(Console.ReadLine());
int max_age;
int min_age;
for (int i = 0; i < count; i++)
{
    Console.WriteLine($"введите имя {i + 1} студента");
    age = Convert.ToInt32(Console.ReadLine());
    student1 = new Student(name, age);
    Console.WriteLine($"введите возраст {i + 1} студента");
    age = Convert.ToInt32(Console.ReadLine());
    student1 = new Student(name, age);
}*/
Console.WriteLine("нажмите энтер");
string st = Console.ReadLine();
string info = "";

while (!st.Contains("стоп"))
{
    Console.WriteLine($"введите имя студента");
    name = Console.ReadLine();

    Console.WriteLine($"введите возраст студента");
    age = Convert.ToInt32(Console.ReadLine());

    student1 = new Student();

    info = student1.Name(name, age);
    student1.students.Add(student1.Name(name, age));

    Console.WriteLine("стоп или другое");
    st = Console.ReadLine();
}


   /* foreach (Student sstt in student1.students)
    {
        Console.WriteLine();
    }
   */


Console.WriteLine("введите имя для поиска");
string poisk=Console.ReadLine();
foreach (string sstt in student1.students)
{ 
    if(sstt.Contains(poisk))
    {
        Console.WriteLine(age);
        break;
    }
    else { Console.WriteLine("Студент не найден"); break; }
}
