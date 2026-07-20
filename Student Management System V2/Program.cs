namespace Student_Management_System_V2
{
    public class Program
    {
        static void Main(string[] args)
        {
            List<Student> students = new List<Student>();
            bool check = true;

            while (check)
            {
                Console.WriteLine("=================================");
                Console.WriteLine("   Student Management System");
                Console.WriteLine("=================================");
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. Remove Student");
                Console.WriteLine("3. Update Student");
                Console.WriteLine("4. Search Student");
                Console.WriteLine("5. Display All Students");
                Console.WriteLine("6. Exit");
                Console.WriteLine();
                Console.WriteLine("Choose:");

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Invalid Choice");
                    Console.ReadKey();
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        AddStudent(students);
                        break;

                    case 2:
                        RemoveStudent(students);
                        break;

                    case 3:
                        UpdateStudent(students);
                        break;

                    case 4:
                        SearchStudent(students);
                        break;

                    case 5:
                        DisplayStudents(students);
                        break;

                    case 6:
                        check = false;
                        Console.WriteLine("Good Bye...");
                        break;

                    default:
                        Console.WriteLine("Invalid Choice");
                        break;
                }
            }



        }

        public static void DisplayStudents(List<Student>students)
        {
            foreach (Student s in students )
            {
                Console.WriteLine(s.Id);
                Console.WriteLine(s.Name);
                Console.WriteLine(s.Age);
                Console.WriteLine(s.Department);
                Console.WriteLine(s.GPA);
            }
        }

        //===================AddStudent============================
        public static void AddStudent(List<Student>students)
        {
            Console.WriteLine("Id :");
            if(!int.TryParse(Console.ReadLine(),out int Id))
            {
                Console.WriteLine("Invalid ID");
                return;
            }


            foreach (Student s in students)
            {
                if (s.Id == Id)
                {
                    Console.WriteLine("Student Id Already Exists");
                    return;
                }
            }

            Console.WriteLine("Name :");
            String Name = Console.ReadLine();

            Console.WriteLine("Age :");
            if (!int.TryParse(Console.ReadLine(), out int Age))
            {
                Console.WriteLine("Invalid Age");
                return;
            }

            Console.WriteLine("Department :");
            String Department = Console.ReadLine();

            Console.WriteLine("GPA :");
            if (!double.TryParse(Console.ReadLine(), out double GPA))
            {
                Console.WriteLine("Invalid GPA");
                return;
            }

            Student student = new Student()
            {
                Id = Id,
                Name = Name,
                Age = Age,
                Department = Department,
                GPA = GPA
            };

            students.Add(student);

        }

        //===================SearchStudentl============================
        public static void SearchStudent (List<Student> students)
        {
            Console.WriteLine("Enter Id of Student to search");

            if (!int.TryParse(Console.ReadLine() ,out int id))
            {
                Console.WriteLine("Invalid Id");
                return;
            }
            foreach(Student s in students)
            {
                if(s.Id ==id)
                {
                    Console.WriteLine($"Id: {s.Id}\nName: {s.Name}\nAge: {s.Age}\nDepartment: {s.Department}\nGPA: {s.GPA}");
                    return;
                }
            }
                Console.WriteLine("Not Found!!!");
            
        }
        //===================RemoveStudent============================

        public static void RemoveStudent(List<Student> students)
        {
            

            Console.WriteLine("Enter Id of Student to Remove");
            if(!int.TryParse(Console.ReadLine() , out int id))
            {
                Console.WriteLine("Invalid Id");
                return;
            }
            Student studentToRemove = null;
            foreach(Student s in students)
            {
                if(s.Id==id)
                {
                    studentToRemove = s;
                    break;
                }
            }
            if(studentToRemove!=null)
            {
                students.Remove(studentToRemove);
            }
            else {
                Console.WriteLine("Not Found!!!");
            }

        }


        //===================UpdateStudent============================
        public static void UpdateStudent (List<Student> students )
        {

            Console.WriteLine("Enter Id of Student to Update");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid Id");
                return;
            }
            foreach (Student s in students)
            {
                if (s.Id == id)
                {
                    

                    Console.WriteLine("Name :");
                    String Name = Console.ReadLine();

                    Console.WriteLine("Age :");
                    if (!int.TryParse(Console.ReadLine(), out int Age))
                    {
                        Console.WriteLine("Invalid Age");
                        return;
                    }

                    Console.WriteLine("Department :");
                    String Department = Console.ReadLine();

                    Console.WriteLine("GPA :");
                    if (!double.TryParse(Console.ReadLine(), out double GPA))
                    {
                        Console.WriteLine("Invalid GPA");
                        return;
                    }
                    s.Name = Name;
                    s.Age = Age;
                    s.Department = Department;
                    s.GPA = GPA;
                    return;
                }
            }
            Console.WriteLine("Not Found!!!");

        }


    }
}
