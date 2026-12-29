using System;
using System.Globalization;
using System.Text;

namespace HumanResourceApp
{
    public enum EmployeeStatus
    {
        Active = 1,
        OnLeave,
        Resigned,
        Blocked
    }

    public enum DepartmentStatus
    {
        Active = 1,
        Inactive
    }

    public class DepartmentNotFoundException : Exception
    {
        public DepartmentNotFoundException(string message) : base(message) { }
    }

    public class EmployeeNotFoundException : Exception
    {
        public EmployeeNotFoundException(string message) : base(message) { }
    }

    public class EmployeeLimitExceededException : Exception
    {
        public EmployeeLimitExceededException(string message) : base(message) { }
    }

    public class SalaryLimitExceededException : Exception
    {
        public SalaryLimitExceededException(string message) : base(message) { }
    }

    public class InvalidEmployeeDataException : Exception
    {
        public InvalidEmployeeDataException(string message) : base(message) { }
    }

    public class InvalidDepartmentDataException : Exception
    {
        public InvalidDepartmentDataException(string message) : base(message) { }
    }

    public class DuplicateDepartmentException : Exception
    {
        public DuplicateDepartmentException(string message) : base(message) { }
    }

    public class DuplicateEmployeeException : Exception
    {
        public DuplicateEmployeeException(string message) : base(message) { }
    }

    public class Employee
    {
        private string _fullName;
        private string _position;
        private decimal _salary;

        public Employee(string no, string fullName, string position, decimal salary, string departmentName)
        {
            No = no;
            FullName = fullName;
            Position = position;
            Salary = salary;
            DepartmentName = departmentName;
            Status = EmployeeStatus.Active;
        }

        public string No { get; }

        public string FullName
        {
            get { return _fullName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new InvalidEmployeeDataException("Full name cannot be empty.");
                }
                _fullName = value.Trim();
            }
        }

        public string Position
        {
            get { return _position; }
            set
            {
                CheckPosition(value);
                _position = value.Trim();
            }
        }

        public decimal Salary
        {
            get { return _salary; }
            set
            {
                CheckSalary(value);
                _salary = value;
            }
        }

        public string DepartmentName { get; set; }

        public EmployeeStatus Status { get; set; }

        public static void CheckPosition(string position)
        {
            if (string.IsNullOrWhiteSpace(position) || position.Trim().Length < 2)
            {
                throw new InvalidEmployeeDataException("Position must have at least 2 characters.");
            }
        }

        public static void CheckSalary(decimal salary)
        {
            if (salary < 250)
            {
                throw new InvalidEmployeeDataException("Salary cannot be less than 250.");
            }
        }

        public bool IsWorking()
        {
            return Status == EmployeeStatus.Active || Status == EmployeeStatus.OnLeave;
        }

        public override string ToString()
        {
            return $"{No} | {FullName} | {Position} | {Salary} | {DepartmentName} | {Status}";
        }
    }

    public class Department
    {
        private string _name;
        private int _workerLimit;
        private decimal _salaryLimit;
        private Employee[] _employees = new Employee[0];

        public Department(string name, int workerLimit, decimal salaryLimit)
        {
            Name = name;
            WorkerLimit = workerLimit;
            SalaryLimit = salaryLimit;
            Status = DepartmentStatus.Active;
        }

        public string Name
        {
            get { return _name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 2)
                {
                    throw new InvalidDepartmentDataException("Department name must have at least 2 characters.");
                }
                _name = value.Trim();
            }
        }

        public int WorkerLimit
        {
            get { return _workerLimit; }
            private set
            {
                if (value < 1)
                {
                    throw new InvalidDepartmentDataException("Worker limit must be at least 1.");
                }
                _workerLimit = value;
            }
        }

        public decimal SalaryLimit
        {
            get { return _salaryLimit; }
            private set
            {
                if (value < 250)
                {
                    throw new InvalidDepartmentDataException("Salary limit must be at least 250.");
                }
                _salaryLimit = value;
            }
        }

        public Employee[] Employees
        {
            get { return _employees; }
        }

        public DepartmentStatus Status { get; set; }

        public int GetWorkerCount()
        {
            int count = 0;
            foreach (Employee employee in _employees)
            {
                if (employee.IsWorking())
                {
                    count++;
                }
            }
            return count;
        }

        public decimal GetTotalSalary()
        {
            decimal total = 0;
            foreach (Employee employee in _employees)
            {
                if (employee.IsWorking())
                {
                    total += employee.Salary;
                }
            }
            return total;
        }

        public decimal CalcSalaryAverage()
        {
            int count = GetWorkerCount();
            if (count == 0)
            {
                return 0;
            }
            return GetTotalSalary() / count;
        }

        public void CheckLimits(decimal salary)
        {
            if (GetWorkerCount() + 1 > WorkerLimit)
            {
                throw new EmployeeLimitExceededException($"{Name} department is full. Worker limit: {WorkerLimit}.");
            }
            if (GetTotalSalary() + salary > SalaryLimit)
            {
                throw new SalaryLimitExceededException($"Salary limit of {Name} department is exceeded. Limit: {SalaryLimit}.");
            }
        }

        public void AddEmployee(Employee employee)
        {
            if (Status == DepartmentStatus.Inactive)
            {
                throw new InvalidDepartmentDataException($"{Name} department is inactive. You cannot add employees to it.");
            }

            CheckLimits(employee.Salary);

            Array.Resize(ref _employees, _employees.Length + 1);
            _employees[_employees.Length - 1] = employee;
        }

        public void RemoveEmployee(Employee employee)
        {
            Employee[] newEmployees = new Employee[_employees.Length - 1];
            int index = 0;
            foreach (Employee item in _employees)
            {
                if (item != employee)
                {
                    newEmployees[index] = item;
                    index++;
                }
            }
            _employees = newEmployees;
        }

        public override string ToString()
        {
            return $"{Name} | Workers: {GetWorkerCount()}/{WorkerLimit} | " +
                   $"Salaries: {GetTotalSalary()}/{SalaryLimit} | Average: {CalcSalaryAverage():F2} | {Status}";
        }
    }

    public interface IHumanResourceManager
    {
        Department[] Departments { get; }

        void AddDepartment(string name, int workerLimit, decimal salaryLimit);
        Department[] GetDepartments();
        void EditDepartment(string oldName, string newName);
        void RemoveDepartment(string name);
        void ChangeDepartmentStatus(string name, DepartmentStatus status);
        Department[] GetDepartmentsByStatus(DepartmentStatus status);

        void AddEmployee(string fullName, string position, decimal salary, string departmentName);
        void RemoveEmployee(string no, string departmentName);
        void EditEmployee(string no, decimal newSalary, string newPosition);
        void ChangeEmployeeStatus(string no, EmployeeStatus status);
        Employee[] GetEmployeesByStatus(EmployeeStatus status);
        Employee[] Search(string text);
    }

    public class HumanResourceManager : IHumanResourceManager
    {
        private Department[] _departments = new Department[0];

        private int _lastNumber = 1000;

        public Department[] Departments
        {
            get { return _departments; }
        }

        public void AddDepartment(string name, int workerLimit, decimal salaryLimit)
        {
            Department department = new Department(name, workerLimit, salaryLimit);

            if (FindDepartment(department.Name) != null)
            {
                throw new DuplicateDepartmentException($"{department.Name} department already exists.");
            }

            Array.Resize(ref _departments, _departments.Length + 1);
            _departments[_departments.Length - 1] = department;
        }

        public Department[] GetDepartments()
        {
            return _departments;
        }

        public void EditDepartment(string oldName, string newName)
        {
            Department department = GetDepartment(oldName);
            Department sameName = FindDepartment(newName);

            if (sameName != null && sameName != department)
            {
                throw new DuplicateDepartmentException($"{newName} department already exists.");
            }

            department.Name = newName;

            foreach (Employee employee in department.Employees)
            {
                employee.DepartmentName = department.Name;
            }
        }

        public void RemoveDepartment(string name)
        {
            Department department = GetDepartment(name);

            if (department.Employees.Length > 0)
            {
                throw new InvalidDepartmentDataException($"{department.Name} department has employees. You cannot remove it.");
            }

            Department[] newDepartments = new Department[_departments.Length - 1];
            int index = 0;
            foreach (Department item in _departments)
            {
                if (item != department)
                {
                    newDepartments[index] = item;
                    index++;
                }
            }
            _departments = newDepartments;
        }

        public void ChangeDepartmentStatus(string name, DepartmentStatus status)
        {
            GetDepartment(name).Status = status;
        }

        public Department[] GetDepartmentsByStatus(DepartmentStatus status)
        {
            Department[] result = new Department[0];
            foreach (Department department in _departments)
            {
                if (department.Status == status)
                {
                    Array.Resize(ref result, result.Length + 1);
                    result[result.Length - 1] = department;
                }
            }
            return result;
        }

        public void AddEmployee(string fullName, string position, decimal salary, string departmentName)
        {
            Department department = GetDepartment(departmentName);

            int newNumber = _lastNumber + 1;
            string no = department.Name.Substring(0, 2).ToUpperInvariant() + newNumber;

            if (FindEmployee(no) != null)
            {
                throw new DuplicateEmployeeException($"Employee with number {no} already exists.");
            }

            Employee employee = new Employee(no, fullName, position, salary, department.Name);
            department.AddEmployee(employee);

            _lastNumber = newNumber;
        }

        public void RemoveEmployee(string no, string departmentName)
        {
            Department department = GetDepartment(departmentName);

            foreach (Employee employee in department.Employees)
            {
                if (IsSame(employee.No, no))
                {
                    department.RemoveEmployee(employee);
                    return;
                }
            }

            throw new EmployeeNotFoundException($"Employee {no} was not found in {department.Name} department.");
        }

        public void EditEmployee(string no, decimal newSalary, string newPosition)
        {
            Employee employee = GetEmployee(no);
            Department department = GetDepartment(employee.DepartmentName);

            Employee.CheckSalary(newSalary);
            Employee.CheckPosition(newPosition);

            if (employee.IsWorking())
            {
                decimal newTotal = department.GetTotalSalary() - employee.Salary + newSalary;
                if (newTotal > department.SalaryLimit)
                {
                    throw new SalaryLimitExceededException(
                        $"Salary limit of {department.Name} department is exceeded. Limit: {department.SalaryLimit}.");
                }
            }

            employee.Salary = newSalary;
            employee.Position = newPosition;
        }

        public void ChangeEmployeeStatus(string no, EmployeeStatus status)
        {
            Employee employee = GetEmployee(no);
            bool willWork = status == EmployeeStatus.Active || status == EmployeeStatus.OnLeave;

            if (!employee.IsWorking() && willWork)
            {
                Department department = GetDepartment(employee.DepartmentName);
                department.CheckLimits(employee.Salary);
            }

            employee.Status = status;
        }

        public Employee[] GetEmployeesByStatus(EmployeeStatus status)
        {
            Employee[] result = new Employee[0];
            foreach (Department department in _departments)
            {
                foreach (Employee employee in department.Employees)
                {
                    if (employee.Status == status)
                    {
                        Array.Resize(ref result, result.Length + 1);
                        result[result.Length - 1] = employee;
                    }
                }
            }
            return result;
        }

        public Employee[] Search(string text)
        {
            Employee[] result = new Employee[0];
            if (string.IsNullOrWhiteSpace(text))
            {
                return result;
            }

            text = text.Trim();
            foreach (Department department in _departments)
            {
                foreach (Employee employee in department.Employees)
                {
                    if (HasText(employee.FullName, text) ||
                        HasText(employee.Position, text) ||
                        HasText(employee.No, text))
                    {
                        Array.Resize(ref result, result.Length + 1);
                        result[result.Length - 1] = employee;
                    }
                }
            }
            return result;
        }

        private Department FindDepartment(string name)
        {
            foreach (Department department in _departments)
            {
                if (IsSame(department.Name, name))
                {
                    return department;
                }
            }
            return null;
        }

        private Employee FindEmployee(string no)
        {
            foreach (Department department in _departments)
            {
                foreach (Employee employee in department.Employees)
                {
                    if (IsSame(employee.No, no))
                    {
                        return employee;
                    }
                }
            }
            return null;
        }

        private Department GetDepartment(string name)
        {
            Department department = FindDepartment(name);
            if (department == null)
            {
                throw new DepartmentNotFoundException($"Department '{name}' was not found.");
            }
            return department;
        }

        private Employee GetEmployee(string no)
        {
            Employee employee = FindEmployee(no);
            if (employee == null)
            {
                throw new EmployeeNotFoundException($"Employee '{no}' was not found.");
            }
            return employee;
        }

        private bool IsSame(string first, string second)
        {
            return second != null && first.Equals(second.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        private bool HasText(string value, string text)
        {
            return value.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            if (Environment.OSVersion.Platform == PlatformID.Win32NT)
            {
                Console.OutputEncoding = Encoding.Unicode;
                Console.InputEncoding = Encoding.Unicode;
            }

            IHumanResourceManager manager = new HumanResourceManager();
            bool isRunning = true;

            while (isRunning)
            {
                ShowMenu();
                string choice = ReadText("Your choice: ");

                try
                {
                    switch (choice)
                    {
                        case "1":
                            manager.AddDepartment(
                                ReadText("Department name: "),
                                ReadInt("Worker limit: "),
                                ReadDecimal("Salary limit: "));
                            Console.WriteLine("Department was added.");
                            break;

                        case "2":
                            PrintAll(manager.GetDepartments());
                            break;

                        case "3":
                            manager.EditDepartment(
                                ReadText("Current name: "),
                                ReadText("New name: "));
                            Console.WriteLine("Department was updated.");
                            break;

                        case "4":
                            manager.RemoveDepartment(ReadText("Department name: "));
                            Console.WriteLine("Department was removed.");
                            break;

                        case "5":
                            manager.ChangeDepartmentStatus(
                                ReadText("Department name: "),
                                ReadDepartmentStatus());
                            Console.WriteLine("Department status was changed.");
                            break;

                        case "6":
                            PrintAll(manager.GetDepartmentsByStatus(ReadDepartmentStatus()));
                            break;

                        case "7":
                            manager.AddEmployee(
                                ReadText("Full name: "),
                                ReadText("Position: "),
                                ReadDecimal("Salary: "),
                                ReadText("Department name: "));
                            Console.WriteLine("Employee was added.");
                            break;

                        case "8":
                            manager.EditEmployee(
                                ReadText("Employee number: "),
                                ReadDecimal("New salary: "),
                                ReadText("New position: "));
                            Console.WriteLine("Employee was updated.");
                            break;

                        case "9":
                            manager.RemoveEmployee(
                                ReadText("Employee number: "),
                                ReadText("Department name: "));
                            Console.WriteLine("Employee was removed.");
                            break;

                        case "10":
                            manager.ChangeEmployeeStatus(
                                ReadText("Employee number: "),
                                ReadEmployeeStatus());
                            Console.WriteLine("Employee status was changed.");
                            break;

                        case "11":
                            PrintAll(manager.GetEmployeesByStatus(ReadEmployeeStatus()));
                            break;

                        case "12":
                            PrintAll(manager.Search(ReadText("Search text: ")));
                            break;

                        case "0":
                            isRunning = false;
                            Console.WriteLine("Goodbye!");
                            break;

                        default:
                            Console.WriteLine("Wrong choice. Try again.");
                            break;
                    }
                }
                catch (DepartmentNotFoundException ex)
                {
                    Console.WriteLine("Department not found: " + ex.Message);
                }
                catch (EmployeeNotFoundException ex)
                {
                    Console.WriteLine("Employee not found: " + ex.Message);
                }
                catch (EmployeeLimitExceededException ex)
                {
                    Console.WriteLine("Worker limit error: " + ex.Message);
                }
                catch (SalaryLimitExceededException ex)
                {
                    Console.WriteLine("Salary limit error: " + ex.Message);
                }
                catch (InvalidEmployeeDataException ex)
                {
                    Console.WriteLine("Wrong employee data: " + ex.Message);
                }
                catch (InvalidDepartmentDataException ex)
                {
                    Console.WriteLine("Wrong department data: " + ex.Message);
                }
                catch (DuplicateDepartmentException ex)
                {
                    Console.WriteLine("Duplicate department: " + ex.Message);
                }
                catch (DuplicateEmployeeException ex)
                {
                    Console.WriteLine("Duplicate employee: " + ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine();
            Console.WriteLine("===== HUMAN RESOURCE MANAGER =====");
            Console.WriteLine("1.  Add department");
            Console.WriteLine("2.  Show all departments");
            Console.WriteLine("3.  Rename department");
            Console.WriteLine("4.  Remove department");
            Console.WriteLine("5.  Change department status");
            Console.WriteLine("6.  Show departments by status");
            Console.WriteLine("7.  Add employee");
            Console.WriteLine("8.  Edit employee");
            Console.WriteLine("9.  Remove employee");
            Console.WriteLine("10. Change employee status");
            Console.WriteLine("11. Show employees by status");
            Console.WriteLine("12. Search employees");
            Console.WriteLine("0.  Exit");
        }

        static string ReadText(string message)
        {
            Console.Write(message);
            return Console.ReadLine();
        }

        static int ReadInt(string message)
        {
            return int.Parse(ReadText(message));
        }

        static decimal ReadDecimal(string message)
        {
            string text = ReadText(message).Replace(',', '.');
            return decimal.Parse(text, CultureInfo.InvariantCulture);
        }

        static EmployeeStatus ReadEmployeeStatus()
        {
            int number = ReadInt("Status (1-Active, 2-OnLeave, 3-Resigned, 4-Blocked): ");
            if (number < 1 || number > 4)
            {
                throw new InvalidEmployeeDataException("Status must be between 1 and 4.");
            }
            return (EmployeeStatus)number;
        }

        static DepartmentStatus ReadDepartmentStatus()
        {
            int number = ReadInt("Status (1-Active, 2-Inactive): ");
            if (number < 1 || number > 2)
            {
                throw new InvalidDepartmentDataException("Status must be 1 or 2.");
            }
            return (DepartmentStatus)number;
        }

        static void PrintAll(object[] items)
        {
            if (items.Length == 0)
            {
                Console.WriteLine("Nothing was found.");
                return;
            }

            foreach (object item in items)
            {
                Console.WriteLine(item);
            }
        }
    }
}