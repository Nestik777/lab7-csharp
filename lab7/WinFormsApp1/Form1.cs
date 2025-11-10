using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public enum stanMjacha 
    {
        vGriA, 
        vGriB,
        pozaGroju,
        vCentri,
        vVorotahA,
        vVorotahB 
    }
    public partial class Form1 : Form
    {
        private readonly string newline = "\r\n";

        public Form1()
        {
            InitializeComponent();
        }
        public class Person
        {
            public string Name { get; set; }
            public int Age { get; set; }

            public Person(string name, int age)
            {
                Name = name;
                Age = age;
            }

            public virtual string Work()
            {
                return $"{Name} працює в університеті.";
            }
        }

        public class Teacher : Person
        {
            public string Subject { get; set; }

            public Teacher(string name, int age, string subject)
                : base(name, age)
            {
                Subject = subject;
            }

            public override string Work()
            {
                return $"Викладач {Name}, {Age} років, читає курс з предмету «{Subject}».";
            }
        }

        public class Student : Person
        {
            public string Specialty { get; set; }

            public Student(string name, int age, string specialty)
                : base(name, age)
            {
                Specialty = specialty;
            }

            public override string Work()
            {
                return $"Студент {Name}, {Age} років, навчається за спеціальністю «{Specialty}».Пробує захистити лабу, яку він сумлінно робив і вчив";
            }
        }

        public class Dean : Person
        {
            public string Faculty { get; set; }

            public Dean(string name, int age, string faculty)
                : base(name, age)
            {
                Faculty = faculty;
            }

            public override string Work()
            {
                return $"Декан {Name}, {Age} років, керує факультетом «{Faculty}».";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string planText = "Планується зробити:" + newline;
            planText += "1. Створити об'єкти класів Teacher, Student і Dean." + newline;
            planText += "2. Викликати метод Work() для кожного об'єкта." + newline;
            planText += "3. Вивести результати ." + newline;

            string resultText = "Результат роботи:" + newline;

            Person[] people =
            {
                new Teacher("Іван Олександрович", 25, "КПП"),
                new Student("Нестор", 19, "Комп'ютерні науки"),
                new Dean("Проф. Іваненко", 55, "Електроніки і копм техлонолій")
            };

            int i = 1;
            foreach (var p in people)
            {
                resultText += i.ToString() + ". " + p.Work() + newline;
                i++;
            }

            label1.Text = planText;
            label2.Text = resultText;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }
    }

}
