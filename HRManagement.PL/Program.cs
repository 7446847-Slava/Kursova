using HRManagement.BLL;
using System;
using System.Collections.Generic; 
using System.Linq;

namespace HRManagement.PL
{
    class Program
    {
        private static readonly EmployeeService _employeeService = new EmployeeService();
        private static readonly DepartmentService _departmentService = new DepartmentService();
        private static readonly PositionService _positionService = new PositionService();
        private static readonly ProjectService _projectService = new ProjectService(); 

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            bool running = true;
            while (running)
            {
                Console.Clear(); 
                Console.WriteLine("--- Система 'Відділ кадрів' ---");
                Console.WriteLine("--- РОБОТА З РОБІТНИКАМИ ---");
                Console.WriteLine("1. Додати нового працівника");
                Console.WriteLine("2. Видалити працівника");
                Console.WriteLine("3. Змінити дані працівника");
                Console.WriteLine("4. Показати список всіх робітників");
                Console.WriteLine("5. Переглянути деталі робітника"); 
                Console.WriteLine("6. Переглянути проекти робітника");
                Console.WriteLine("--- РОБОТА З ПІДРОЗДІЛАМИ ---");
                Console.WriteLine("7. Додати підрозділ");
                Console.WriteLine("8. Змінити дані підрозділу");
                Console.WriteLine("9. Переглянути деталі підрозділу");
                Console.WriteLine("10. Показати робітників підрозділу");
                Console.WriteLine("--- РОБОТА З ПОСАДАМИ ---");
                Console.WriteLine("11. Додати посаду");
                Console.WriteLine("12. Змінити дані посади");
                Console.WriteLine("13. 5 найпривабливіших посад");
                Console.WriteLine("14. Найприбутковіший робітник на посаді");
                Console.WriteLine("--- ПОШУК ---");
                Console.WriteLine("15. Пошук робітників");
                Console.WriteLine("16. Пошук проектів");
                Console.WriteLine("17. Глобальний пошук по всім даним");
                Console.WriteLine("18. Розширений пошук робітника");
                Console.WriteLine("--- УПРАВЛІННЯ ПРОЕКТАМИ ---");
                Console.WriteLine("19. Додати проект");
                Console.WriteLine("20. Призначити проект робітнику");
                Console.WriteLine("0. Зберегти і Вийти");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1": AddEmployeeUI(); break;
                        case "2": DeleteEmployeeUI(); break;
                        case "3": UpdateEmployeeUI(); break;
                        case "4": ShowSortedEmployeesUI(); break;
                        case "5": ViewEmployeeDetailsUI(); break;
                        case "6": ViewEmployeeProjectsUI(); break;
                        case "7": AddDepartmentUI(); break;
                        case "8": UpdateDepartmentUI(); break;
                        case "9": ViewDepartmentDetailsUI(); break;
                        case "10": ViewEmployeesInDepartmentUI(); break;
                        case "11": AddPositionUI(); break; 
                        case "12": UpdatePositionUI(); break; 
                        case "13": ViewMostAttractivePositionsUI(); break; 
                        case "14": ViewMostProfitableEmployeeUI(); break; 
                        case "15": SearchEmployeesUI(); break; 
                        case "16": SearchProjectsUI(); break; 
                        case "17": GlobalSearchUI(); break; 
                        case "18": AdvancedSearchEmployeesUI(); break; 
                        case "19": AddProjectUI(); break; 
                        case "20": AddProjectToEmployeeUI(); break; 
                        case "0":
                            SaveAllData();
                            running = false; 
                            break;
                        default:
                            Console.WriteLine("Невірний вибір. Спробуйте ще.");
                            break;
                    }
                }
                catch (ProjectNotFoundException ex) { Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine($"ПОМИЛКА ПРОЕКТУ: {ex.Message}"); Console.ResetColor(); }
                catch (PositionNotFoundException ex) { Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine($"ПОМИЛКА ПОСАДИ: {ex.Message}"); Console.ResetColor(); }
                catch (DepartmentNotFoundException ex) { Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine($"ПОМИЛКА ПІДРОЗДІЛУ: {ex.Message}"); Console.ResetColor(); }
                catch (EmployeeNotFoundException ex) { Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine($"ПОМИЛКА РОБІТНИКА: {ex.Message}"); Console.ResetColor(); }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Сталася неочікувана помилка: {ex.Message}");
                    Console.ResetColor();
                }

                if (running)
                {
                    Console.WriteLine("\nНатисніть Enter для продовження...");
                    Console.ReadLine();
                }
            }
        }
        
        private static void SaveAllData()
        {
            try
            {
                Console.WriteLine("\nЗбереження даних у файли...");
                _employeeService.SaveChanges();
                _departmentService.SaveChanges();
                _positionService.SaveChanges();
                _projectService.SaveChanges();
                Console.WriteLine("Дані успішно збережено!");
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"НЕ ВДАЛОСЯ ЗБЕРЕГТИ ДАНІ: {ex.Message}");
                Console.ResetColor();
            }
        }

        private static void AddEmployeeUI()
        {
            Console.WriteLine("\n--- Додавання нового працівника ---");
            Employee emp = new Employee();
            emp.FirstName = ReadString("Ім'я (англ.): ");
            emp.LastName = ReadString("Прізвище (англ.): ");
            Console.WriteLine("Доступні посади:");
            ShowAllPositionsUI();
            int posId = ReadInt("Введіть ID посади: ").Value;
            emp.Position = _positionService.GetPositionById(posId);
            Console.WriteLine("Доступні підрозділи:");
            ShowAllDepartmentsUI();
            int deptId = ReadInt("Введіть ID підрозділу: ").Value;
            emp.Department = _departmentService.GetDepartmentById(deptId);
            emp.AccountNumber = ReadString("Номер рахунку: ");
            emp.Salary = ReadDecimal("Особиста ЗП: ").Value;
            emp.WorkExperienceYears = ReadInt("Стаж (років): ").Value;
            _employeeService.AddEmployee(emp);
            Console.WriteLine("Працівника успішно додано!");
        }

        private static void DeleteEmployeeUI()
        {
            Console.WriteLine("\n--- Видалення працівника ---");
            ShowAllEmployeesUI();
            int id = ReadInt("Введіть ID працівника для видалення: ").Value; 
            _employeeService.DeleteEmployee(id);
            Console.WriteLine("Працівника успішно видалено!");
        }

        private static void UpdateEmployeeUI()
        {
            Console.WriteLine("\n--- Оновлення даних працівника ---");
            ShowAllEmployeesUI();
            int id = ReadInt("Введіть ID працівника для зміни: ").Value; 
            Employee emp = _employeeService.GetEmployeeById(id);
            Console.WriteLine($"Оновлення даних для: {emp.LastName} {emp.FirstName}");
            Console.WriteLine("(Натисніть Enter, щоб залишити поточне значення)");
            emp.FirstName = ReadString($"Ім'я ({emp.FirstName}): ", allowEmpty: true) ?? emp.FirstName;
            emp.LastName = ReadString($"Прізвище ({emp.LastName}): ", allowEmpty: true) ?? emp.LastName;
            Console.WriteLine($"\n--- Оновлення посади (поточна: {emp.Position?.Name ?? "N/A"}) ---");
            Console.WriteLine("Доступні посади:");
            ShowAllPositionsUI();
            Console.Write("Введіть новий ID посади (або Enter, щоб пропустити): ");
            string posInput = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(posInput))
            {
                if (int.TryParse(posInput, out int newPosId))
                {
                    emp.Position = _positionService.GetPositionById(newPosId);
                }
                else
                {
                    Console.WriteLine("Невірний ID. Зміна посади пропущена.");
                }
            }
            Console.WriteLine($"\n--- Оновлення підрозділу (поточний: {emp.Department?.Name ?? "N/A"}) ---");
            Console.WriteLine("Доступні підрозділи:");
            ShowAllDepartmentsUI();
            Console.Write("Введіть новий ID підрозділу (або Enter, щоб пропустити): ");
            string deptInput = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(deptInput))
            {
                if (int.TryParse(deptInput, out int newDeptId))
                {
                    emp.Department = _departmentService.GetDepartmentById(newDeptId);
                }
                else
                {
                    Console.WriteLine("Невірний ID. Зміна підрозділу пропущена.");
                }
            }
            emp.AccountNumber = ReadString($"\nНомер рахунку ({emp.AccountNumber}): ", allowEmpty: true) ?? emp.AccountNumber;
            emp.Salary = ReadDecimal($"Особиста ЗП ({emp.Salary}): ", allowEmpty: true) ?? emp.Salary;
            emp.WorkExperienceYears = ReadInt($"Стаж ({emp.WorkExperienceYears}): ", allowEmpty: true) ?? emp.WorkExperienceYears;
            _employeeService.UpdateEmployee(emp);
            Console.WriteLine("Дані працівника успішно оновлено!");
        }

        private static void ShowAllEmployeesUI()
        {
            Console.WriteLine("\n--- Поточний список робітників ---");
            var employees = _employeeService.GetAllEmployees();
            if (employees.Count == 0)
            {
                Console.WriteLine("Список працівників порожній.");
                return;
            }
            foreach (var emp in employees)
            {
                Console.WriteLine(emp.ToString());
            }
        }
        
        private static void ShowSortedEmployeesUI()
        {
            Console.WriteLine("\n--- Список всіх робітників ---");
            Console.WriteLine("Оберіть варіант сортування:");
            Console.WriteLine("1. Без сортування (за ID)");
            Console.WriteLine("2. Сортувати за іменем");
            Console.WriteLine("3. Сортувати за прізвищем");
            Console.WriteLine("4. Сортувати за заробітною платою");
            Console.Write("Ваш вибір: ");
            string choice = Console.ReadLine();
            EmployeeSortCriteria sortBy = EmployeeSortCriteria.None;
            switch (choice)
            {
                case "2": sortBy = EmployeeSortCriteria.ByFirstName; break;
                case "3": sortBy = EmployeeSortCriteria.ByLastName; break;
                case "4": sortBy = EmployeeSortCriteria.BySalary; break;
                default: sortBy = EmployeeSortCriteria.None; break;
            }
            var employees = _employeeService.GetSortedEmployees(sortBy);
            if (employees.Count == 0)
            {
                Console.WriteLine("Список працівників порожній.");
                return;
            }
            Console.WriteLine("\n--- Результат ---");
            foreach (var emp in employees)
            {
                Console.WriteLine(emp.ToString());
            }
        }

        private static void ViewEmployeeDetailsUI()
        {
            Console.WriteLine("\n--- Перегляд деталей робітника ---");
            ShowAllEmployeesUI(); 
            int id = ReadInt("Введіть ID робітника для перегляду: ").Value;
            Employee emp = _employeeService.GetEmployeeById(id);
            Console.WriteLine("\n--- Деталі ---");
            Console.WriteLine($"ID: {emp.Id}");
            Console.WriteLine($"Ім'я: {emp.FirstName}");
            Console.WriteLine($"Прізвище: {emp.LastName}");
            Console.WriteLine($"Номер рахунку: {emp.AccountNumber}");
            Console.WriteLine($"Підрозділ: {emp.Department?.Name ?? "N/A"}");
            Console.WriteLine($"Посада: {emp.Position?.Name ?? "N/A"}");
            Console.WriteLine($"Трудовий стаж: {emp.WorkExperienceYears} років");
            Console.WriteLine($"Особиста ЗП: {emp.Salary:C}");
        }
        
        private static void ViewEmployeeProjectsUI()
        {
            Console.WriteLine("\n--- Перегляд проектів робітника ---");
            ShowAllEmployeesUI(); 
            int id = ReadInt("Введіть ID робітника для перегляду: ").Value;
            Employee emp = _employeeService.GetEmployeeById(id);
            Console.WriteLine($"\n--- Проекти для {emp.FirstName} {emp.LastName} ---");
            if (emp.Projects.Count == 0)
            {
                Console.WriteLine("Цей робітник ще не брав участь у проектах.");
                return;
            }
            foreach (var project in emp.Projects)
            {
                Console.WriteLine(project.ToString());
            }
        }

        private static void ShowAllDepartmentsUI()
        {
            var departments = _departmentService.GetAllDepartments();
            if (departments.Count == 0)
            {
                Console.WriteLine("Жодного підрозділу ще не створено.");
                return;
            }
            foreach (var dept in departments)
            {
                Console.WriteLine(dept.ToString());
            }
        }

        private static void AddDepartmentUI()
        {
            Console.WriteLine("\n--- Додавання нового підрозділу ---");
            string name = ReadString("Введіть назву підрозділу (англ.): ");
            var newDept = new Department { Name = name };
            _departmentService.AddDepartment(newDept);
            Console.WriteLine($"Підрозділ '{name}' успішно додано з ID: {newDept.Id}");
        }

        private static void UpdateDepartmentUI()
        {
            Console.WriteLine("\n--- Зміна даних підрозділу ---");
            Console.WriteLine("Оберіть підрозділ для зміни:");
            ShowAllDepartmentsUI();
            if (_departmentService.GetAllDepartments().Count == 0) return;
            int id = ReadInt("Введіть ID підрозділу: ").Value;
            Department dept = _departmentService.GetDepartmentById(id);
            string newName = ReadString($"Введіть нову назву (поточна: {dept.Name}): ");
            dept.Name = newName;
            _departmentService.UpdateDepartment(dept);
            Console.WriteLine("Назву підрозділу успішно оновлено!");
        }

        private static void ViewDepartmentDetailsUI()
        {
            Console.WriteLine("\n--- Перегляд деталей підрозділу ---");
            Console.WriteLine("Оберіть підрозділ:");
            ShowAllDepartmentsUI();
            if (_departmentService.GetAllDepartments().Count == 0) return;
            int id = ReadInt("Введіть ID підрозділу: ").Value;
            Department dept = _departmentService.GetDepartmentById(id);
            Console.WriteLine("\n--- Деталі ---");
            Console.WriteLine($"ID: {dept.Id}");
            Console.WriteLine($"Назва: {dept.Name}");
        }

        private static void ViewEmployeesInDepartmentUI()
        {
            Console.WriteLine("\n--- Перегляд робітників підрозділу ---");
            Console.WriteLine("Оберіть підрозділ:");
            ShowAllDepartmentsUI();
            if (_departmentService.GetAllDepartments().Count == 0) return;
            int id = ReadInt("Введіть ID підрозділу: ").Value;
            Department dept = _departmentService.GetDepartmentById(id);
            Console.WriteLine("\nОберіть варіант сортування:");
            Console.WriteLine("1. Без сортування");
            Console.WriteLine("2. Сортувати за посадою");
            Console.WriteLine("3. Сортувати за вартістю проектів");
            Console.Write("Ваш вибір: ");
            string choice = Console.ReadLine();
            DepartmentEmployeeSortCriteria sortBy = DepartmentEmployeeSortCriteria.None;
            switch (choice)
            {
                case "2": sortBy = DepartmentEmployeeSortCriteria.ByPosition; break;
                case "3": sortBy = DepartmentEmployeeSortCriteria.ByTotalProjectValue; break;
                default: sortBy = DepartmentEmployeeSortCriteria.None; break;
            }
            List<Employee> employees = _employeeService.GetSortedEmployeesByDepartment(id, sortBy);
            Console.WriteLine($"\n--- Робітники у підрозділі '{dept.Name}' ---");
            if (employees.Count == 0)
            {
                Console.WriteLine("У цьому підрозділі немає робітників.");
                return;
            }
            foreach (var emp in employees)
            {
                var totalBudget = emp.Projects.Sum(p => p.Budget);
                Console.WriteLine($"{emp.ToString()} (Вартість проектів: {totalBudget:C})");
            }
        }

        private static void ShowAllPositionsUI()
        {
            var positions = _positionService.GetAllPositions();
            if (positions.Count == 0)
            {
                Console.WriteLine("Жодної посади ще не створено.");
                return;
            }
            foreach (var pos in positions)
            {
                Console.WriteLine(pos.ToString());
            }
        }

        private static void AddPositionUI()
        {
            Console.WriteLine("\n--- Додавання нової посади ---");
            var pos = new Position();
            pos.Name = ReadString("Введіть назву посади (англ.): ");
            pos.BaseSalary = ReadDecimal("Введіть базову ЗП: ").Value;
            pos.MonthlyWorkingHours = ReadInt("Введіть місячну норму годин: ").Value;
            _positionService.AddPosition(pos);
            Console.WriteLine($"Посаду '{pos.Name}' успішно додано.");
        }

        private static void UpdatePositionUI()
        {
            Console.WriteLine("\n--- Зміна даних посади ---");
            Console.WriteLine("Оберіть посаду для зміни:");
            ShowAllPositionsUI();
            if (_positionService.GetAllPositions().Count == 0) return;
            int id = ReadInt("Введіть ID посади: ").Value;
            Position pos = _positionService.GetPositionById(id);
            pos.Name = ReadString($"Назва ({pos.Name}): ", allowEmpty: true) ?? pos.Name;
            pos.BaseSalary = ReadDecimal($"Базова ЗП ({pos.BaseSalary}): ", allowEmpty: true) ?? pos.BaseSalary;
            pos.MonthlyWorkingHours = ReadInt($"Норма годин ({pos.MonthlyWorkingHours}): ", allowEmpty: true) ?? pos.MonthlyWorkingHours;
            _positionService.UpdatePosition(pos);
            Console.WriteLine("Дані посади успішно оновлено!");
        }

        private static void ViewMostAttractivePositionsUI()
        {
            Console.WriteLine("\n--- 5 Найпривабливіших посад ---");
            Console.WriteLine("(Сортування за ЗП/Година)");
            var positions = _positionService.GetMostAttractivePositions(5);
            if (positions.Count == 0)
            {
                Console.WriteLine("Немає даних для аналізу.");
                return;
            }
            int rank = 1;
            foreach (var pos in positions)
            {
                decimal value = (pos.MonthlyWorkingHours > 0) ? (pos.BaseSalary / pos.MonthlyWorkingHours) : 0;
                Console.WriteLine($"{rank}. {pos.Name} (ЗП/Год: {value:C})");
                rank++;
            }
        }

        private static void ViewMostProfitableEmployeeUI()
        {
            Console.WriteLine("\n--- Найприбутковіший робітник на посаді ---");
            Console.WriteLine("(Сортування за Вартість проектів / Стаж)");
            Console.WriteLine("Оберіть посаду для аналізу:");
            ShowAllPositionsUI();
            if (_positionService.GetAllPositions().Count == 0) return;
            int id = ReadInt("Введіть ID посади: ").Value;
            Position pos = _positionService.GetPositionById(id);
            Employee mostProfitable = _employeeService.GetMostProfitableEmployeeByPosition(id);
            Console.WriteLine($"\n--- Результат для посади '{pos.Name}' ---");
            if (mostProfitable == null)
            {
                Console.WriteLine("На цій посаді немає робітників, або у них немає проектів/стажу для розрахунку.");
                return;
            }
            decimal totalBudget = mostProfitable.Projects.Sum(p => p.Budget);
            decimal ratio = (mostProfitable.WorkExperienceYears > 0) ? (totalBudget / mostProfitable.WorkExperienceYears) : 0;
            Console.WriteLine($"Найприбутковіший робітник: {mostProfitable.FirstName} {mostProfitable.LastName}");
            Console.WriteLine($"Стаж: {mostProfitable.WorkExperienceYears} р.");
            Console.WriteLine($"Сума проектів: {totalBudget:C}");
            Console.WriteLine($"Коефіцієнт (Проекти/Стаж): {ratio:N2}");
        }

        private static void SearchEmployeesUI()
        {
            Console.WriteLine("\n--- Пошук робітників ---");
            string keyword = ReadString("Введіть ключове слово (для імені або прізвища): ");
            var results = _employeeService.SearchEmployees(keyword);
            Console.WriteLine($"\n--- Знайдено ({results.Count}) ---");
            if (results.Count == 0)
            {
                Console.WriteLine("Нічого не знайдено.");
                return;
            }
            foreach (var emp in results)
            {
                Console.WriteLine(emp.ToString());
            }
        }

        private static void SearchProjectsUI()
        {
            Console.WriteLine("\n--- Пошук проектів ---");
            string keyword = ReadString("Введіть ключове слово (для назви проекту): ");
            var results = _projectService.SearchProjects(keyword);
            Console.WriteLine($"\n--- Знайдено ({results.Count}) ---");
            if (results.Count == 0)
            {
                Console.WriteLine("Нічого не знайдено.");
                return;
            }
            foreach (var p in results)
            {
                Console.WriteLine(p.ToString());
            }
        }

        private static void GlobalSearchUI()
        {
            Console.WriteLine("\n--- Глобальний пошук ---");
            string keyword = ReadString("Введіть ключове слово для пошуку: ");

            bool found = false;

            var empResults = _employeeService.SearchEmployees(keyword);
            if (empResults.Count > 0)
            {
                found = true;
                Console.WriteLine($"\n--- Знайдено робітників ({empResults.Count}) ---");
                foreach (var emp in empResults) Console.WriteLine(emp.ToString());
            }

            var projResults = _projectService.SearchProjects(keyword);
            if (projResults.Count > 0)
            {
                found = true;
                Console.WriteLine($"\n--- Знайдено проектів ({projResults.Count}) ---");
                foreach (var p in projResults) Console.WriteLine(p.ToString());
            }

            var posResults = _positionService.SearchPositions(keyword);
            if (posResults.Count > 0)
            {
                found = true;
                Console.WriteLine($"\n--- Знайдено посад ({posResults.Count}) ---");
                foreach (var p in posResults) Console.WriteLine(p.ToString());
            }

            var deptResults = _departmentService.SearchDepartments(keyword);
            if (deptResults.Count > 0)
            {
                found = true;
                Console.WriteLine($"\n--- Знайдено підрозділів ({deptResults.Count}) ---");
                foreach (var d in deptResults) Console.WriteLine(d.ToString());
            }

            if (!found)
            {
                Console.WriteLine("Нічого не знайдено.");
            }
        }

        private static void AdvancedSearchEmployeesUI()
        {
            Console.WriteLine("\n--- Розширений пошук робітника ---");
            Console.WriteLine("(Натисніть Enter, щоб пропустити поле)");

            string lastName = ReadString("Прізвище: ", allowEmpty: true);
            string accountNumber = ReadString("Номер рахунку: ", allowEmpty: true);

            var results = _employeeService.AdvancedSearchEmployees(lastName, accountNumber);

            Console.WriteLine($"\n--- Знайдено ({results.Count}) ---");
            if (results.Count == 0)
            {
                Console.WriteLine("Нічого не знайдено.");
                return;
            }
            foreach (var emp in results)
            {
                Console.WriteLine(emp.ToString());
            }
        }
        
        private static void ShowAllProjectsUI()
        {
            Console.WriteLine("\n--- Список всіх проектів ---");
            var projects = _projectService.GetAllProjects();
            if (projects.Count == 0)
            {
                Console.WriteLine("Список проектів порожній.");
                return;
            }
            foreach (var p in projects)
            {
                Console.WriteLine(p.ToString());
            }
        }

        private static void AddProjectUI()
        {
            Console.WriteLine("\n--- Додавання нового проекту ---");
            var proj = new Project();
            proj.Name = ReadString("Назва проекту (англ.): ");
            proj.Budget = ReadDecimal("Бюджет проекту: ").Value;
            
            _projectService.AddProject(proj);
            Console.WriteLine("Проект успішно додано!");
        }

static void AddProjectToEmployeeUI()
{
    Console.WriteLine("\n--- Призначення проекту робітнику ---");
    
    Console.WriteLine("Оберіть робітника:");
    ShowAllEmployeesUI();
    if (_employeeService.GetAllEmployees().Count == 0) return;
    int empId = ReadInt("Введіть ID робітника: ").Value;
    Employee emp = _employeeService.GetEmployeeById(empId);

    Console.WriteLine("\nОберіть проект для додавання:");
    ShowAllProjectsUI();
    if (_projectService.GetAllProjects().Count == 0) return;
    int projId = ReadInt("Введіть ID проекту: ").Value;
    Project proj = _projectService.GetProjectById(projId);

    // Перевіряємо, чи такий проект вже є у робітника
    if (emp.Projects.Any(p => p.Id == proj.Id))
    {
        Console.WriteLine($"У робітника {emp.FirstName} вже є проект '{proj.Name}'.");
    }
    else
    {
        emp.Projects.Add(proj);
        Console.WriteLine($"Проект '{proj.Name}' успішно додано робітнику {emp.FirstName}.");
    }
    
    Console.WriteLine("Зміни будуть збережені при виході з програми.");
}

        private static string ReadString(string prompt, bool allowEmpty = false)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input;
                }
                if (allowEmpty && input == "")
                {
                    return null; 
                }
                Console.WriteLine("Введення не може бути порожнім.");
            }
        }
        
        private static int? ReadInt(string prompt, bool allowEmpty = false)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (allowEmpty && input == "")
                {
                    return null; 
                }
                if (int.TryParse(input, out int value) && value >= 0)
                {
                    return value;
                }
                Console.WriteLine("Будь ласка, введіть коректне додатнє число.");
            }
        }
        
        private static decimal? ReadDecimal(string prompt, bool allowEmpty = false)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (allowEmpty && input == "")
                {
                    return null; 
                }
                if (decimal.TryParse(input, out decimal value) && value >= 0)
                {
                    return value;
                }
                Console.WriteLine("Будь ласка, введіть коректне додатнє число (напр. 50000.50).");
            }
        }
    }
}