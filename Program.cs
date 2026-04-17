#nullable disable
using System;
using System.Collections.Generic;

namespace Lab1_3
{
    public class Student
    {
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public int Course { get; set; }
        public uint StudentId { get; set; }
        public string Gender { get; set; }
        public string Residence { get; set; }

        public Student(string lastName, string firstName, int course, uint studentId, string gender, string residence)
        {
            LastName = lastName;
            FirstName = firstName;
            Course = course;
            StudentId = studentId;
            Gender = gender;
            Residence = residence;
        }

        public void PrintRow()
        {
            Console.WriteLine(string.Format("{0,-15} | {1,-12} | {2,-4} | {3,-12} | {4,-5} | {5,-15}", LastName, FirstName, Course, StudentId, Gender, Residence));
        }
    }

    public class TreeNode
    {
        public Student Data { get; set; }
        public TreeNode Left { get; set; }
        public TreeNode Right { get; set; }

        public TreeNode(Student data)
        {
            Data = data;
            Left = null;
            Right = null;
        }
    }

    public class BinaryTree
    {
        private TreeNode _root;

        public BinaryTree()
        {
            _root = null;
        }

        public void Insert(Student data)
        {
            _root = InsertRecursively(_root, data);
        }

        private TreeNode InsertRecursively(TreeNode root, Student data)
        {
            if (root == null)
            {
                root = new TreeNode(data);
                return root;
            }

            if (data.StudentId < root.Data.StudentId)
                root.Left = InsertRecursively(root.Left, data);
            else if (data.StudentId > root.Data.StudentId)
                root.Right = InsertRecursively(root.Right, data);

            return root;
        }

        public void PrintParallel()
        {
            PrintHeader();
            InOrderTraversal(_root);
            Console.WriteLine(new string('-', 75));
        }

        private void InOrderTraversal(TreeNode node)
        {
            if (node != null)
            {
                InOrderTraversal(node.Left);
                node.Data.PrintRow();
                InOrderTraversal(node.Right);
            }
        }

        private void PrintHeader()
        {
            Console.WriteLine(new string('-', 75));
            Console.WriteLine(string.Format("{0,-15} | {1,-12} | {2,-4} | {3,-12} | {4,-5} | {5,-15}", "Прізвище", "Ім'я", "Курс", "Студ. квиток", "Стать", "Місце прожив."));
            Console.WriteLine(new string('-', 75));
        }

        public void SearchByCriterion(int course, string gender, string residence)
        {
            PrintHeader();
            bool found = false;
            SearchRecursively(_root, course, gender, residence, ref found);
            if (!found)
            {
                Console.WriteLine(string.Format("{0,-75}", "Студентів за заданим критерієм не знайдено."));
            }
            Console.WriteLine(new string('-', 75));
        }

        private void SearchRecursively(TreeNode node, int course, string gender, string residence, ref bool found)
        {
            if (node != null)
            {
                SearchRecursively(node.Left, course, gender, residence, ref found);
                
                if (node.Data.Course == course && node.Data.Gender == gender && node.Data.Residence == residence)
                {
                    node.Data.PrintRow();
                    found = true;
                }

                SearchRecursively(node.Right, course, gender, residence, ref found);
            }
        }

        public void DeleteByCriterion(int course, string gender, string residence)
        {
            List<uint> keysToDelete = new List<uint>();
            FindKeysToDelete(_root, course, gender, residence, keysToDelete);

            foreach (uint key in keysToDelete)
            {
                _root = DeleteRecursively(_root, key);
            }
        }

        private void FindKeysToDelete(TreeNode node, int course, string gender, string residence, List<uint> keys)
        {
            if (node != null)
            {
                FindKeysToDelete(node.Left, course, gender, residence, keys);
                
                if (node.Data.Course == course && node.Data.Gender == gender && node.Data.Residence == residence)
                {
                    keys.Add(node.Data.StudentId);
                }

                FindKeysToDelete(node.Right, course, gender, residence, keys);
            }
        }

        private TreeNode DeleteRecursively(TreeNode root, uint key)
        {
            if (root == null) return root;

            if (key < root.Data.StudentId)
                root.Left = DeleteRecursively(root.Left, key);
            else if (key > root.Data.StudentId)
                root.Right = DeleteRecursively(root.Right, key);
            else
            {
                if (root.Left == null)
                    return root.Right;
                else if (root.Right == null)
                    return root.Left;

                root.Data = MinValue(root.Right);
                root.Right = DeleteRecursively(root.Right, root.Data.StudentId);
            }
            return root;
        }

        private Student MinValue(TreeNode node)
        {
            Student minv = node.Data;
            while (node.Left != null)
            {
                minv = node.Left.Data;
                node = node.Left;
            }
            return minv;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            BinaryTree tree = new BinaryTree();

            tree.Insert(new Student("Іванова", "Анна", 1, 50, "Ж", "Гуртожиток"));
            tree.Insert(new Student("Петров", "Іван", 2, 30, "Ч", "Квартира"));
            tree.Insert(new Student("Сидорова", "Марія", 1, 70, "Ж", "Гуртожиток"));
            tree.Insert(new Student("Коваленко", "Олена", 1, 20, "Ж", "Гуртожиток"));
            tree.Insert(new Student("Ткаченко", "Юлія", 1, 40, "Ж", "Квартира"));
            tree.Insert(new Student("Шевченко", "Дарина", 2, 80, "Ж", "Гуртожиток"));

            Console.WriteLine("--- РІВЕНЬ 1: Вміст дерева (Паралельний обхід) ---");
            tree.PrintParallel();

            Console.WriteLine("\n--- РІВЕНЬ 2: Пошук за критерієм ---");
            Console.WriteLine("Критерій Варіанта 4: Студентки 1-го курсу, які проживають у гуртожитку");
            
            int searchCourse = 1;
            string searchGender = "Ж";
            string searchResidence = "Гуртожиток";
            
            Console.Write("Введіть курс (за замовчуванням 1, натисніть Enter): ");
            string cInput = Console.ReadLine();
            if (int.TryParse(cInput, out int parsedCourse)) searchCourse = parsedCourse;

            Console.Write("Введіть стать (за замовчуванням 'Ж', натисніть Enter): ");
            string gInput = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(gInput)) searchGender = gInput;

            Console.Write("Введіть місце проживання (за замовчуванням 'Гуртожиток', натисніть Enter): ");
            string rInput = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(rInput)) searchResidence = rInput;

            Console.WriteLine("\nРезультати пошуку:");
            tree.SearchByCriterion(searchCourse, searchGender, searchResidence);

            Console.WriteLine("\n--- РІВЕНЬ 3: Видалення знайдених вузлів ---");
            tree.DeleteByCriterion(searchCourse, searchGender, searchResidence);
            
            Console.WriteLine("\nВміст дерева після видалення:");
            tree.PrintParallel();
        }
    }
}