using System;
using System.Collections.Generic;


public record JobTitle(int Id, string Name);
public record Person(int Id, string FirstName, string LastName);
public enum Reason { Performance, Layoff, ContractEnd }

public class Employee
{
    public int Id { get; set; }
    public Person Person { get; set; } = default!;
    public JobTitle Title { get; set; } = default!;
    public DateTime HiredAt { get; set; } = DateTime.UtcNow;
}

public class JobVacancy
{
    public int Id { get; set; }
    public JobTitle Title { get; set; } = default!;
    public bool IsOpen { get; set; } = true;
    public string? Description { get; set; }
}

public interface IStaff
{
    List<JobVacancy> getJobVacancies();
    List<Employee> getEmployees();
    List<JobTitle> GetJobTitles();

    string printJobVacancies();
    int addJobTitle(JobTitle jobTitle);
    bool delJobTitle(int id);
    int openJobVacancy(JobVacancy jobVacancy);
    bool closeJobVacancy(int id);
    Employee recruit(JobVacancy jobVacancy, Person person);
    bool dismiss(int id, Reason reason);
}

public class Organization : IStaff 
{
    public int Id { get; private set; }
    public string Name { get; protected set; }
    public string ShortName { get; protected set; }
    public string Adress { get; protected set; }
    public DateTime timeStamp { get; protected set; }

    protected readonly List<JobTitle> _titles = new List<JobTitle>();
    protected readonly List<JobVacancy> _vacancies = new List<JobVacancy>();
    protected readonly List<Employee> _employees = new List<Employee>();

    protected int _nextTitleId = 1;
    protected int _nextVacancyId = 1;
    protected int _nextEmployeeId = 1;

    public Organization()
    {
        Id = 0;
        Name = "Default";
        ShortName = "Default";
        Adress = "Default";
        timeStamp = DateTime.UtcNow; 
    }

    public Organization(string name, string shortName, string adress)
    {
        Id = 0;
        Name = name;
        ShortName = shortName;
        Adress = adress;
        timeStamp = DateTime.UtcNow; 
    }

    public Organization(Organization organization)
    {
        Id = organization.Id;
        Name = organization.Name;
        ShortName = organization.ShortName;
        Adress = organization.Adress;
        timeStamp = organization.timeStamp;

        for (int i = 0; i < organization._titles.Count; i++) _titles.Add(organization._titles[i]);
        for (int i = 0; i < organization._vacancies.Count; i++) _vacancies.Add(organization._vacancies[i]);
        for (int i = 0; i < organization._employees.Count; i++) _employees.Add(organization._employees[i]);

        _nextTitleId = organization._nextTitleId;
        _nextVacancyId = organization._nextVacancyId;
        _nextEmployeeId = organization._nextEmployeeId;
    }

    public virtual string PrintInfo()
    {
        return $"{Id}, {Name}, {ShortName}, {Adress}";
    }


    public List<JobVacancy> getJobVacancies()
    {
        return new List<JobVacancy>(_vacancies); 
    }

    public List<Employee> getEmployees()
    {
        return new List<Employee>(_employees); 
    }

    public List<JobTitle> GetJobTitles()
    {
        return new List<JobTitle>(_titles); 
    }

    public string printJobVacancies()
    {
        if (_vacancies.Count == 0) return "Вакансий нет.";

        string result = "";
        for (int i = 0; i < _vacancies.Count; i++)
        {
            var v = _vacancies[i];
            string status = v.IsOpen ? "ОТКРЫТА" : "ЗАКРЫТА";
            string title = v.Title.Name;
            string desc = v.Description ?? "";
            result += "[" + v.Id + "] " + status + " — " + title + " — " + desc;
            if (i < _vacancies.Count - 1) result += Environment.NewLine;
        }
        return result;
    }

    public int addJobTitle(JobTitle jobTitle)
    {
        int id = jobTitle.Id > 0 ? jobTitle.Id : _nextTitleId++;
        for (int i = 0; i < _titles.Count; i++)
            if (_titles[i].Id == id) return id;

        _titles.Add(new JobTitle(id, jobTitle.Name));
        if (id >= _nextTitleId) _nextTitleId = id + 1;
        return id;
    }

    public bool delJobTitle(int id)
    {
        for (int i = 0; i < _vacancies.Count; i++)
            if (_vacancies[i].Title.Id == id) return false;
        for (int i = 0; i < _employees.Count; i++)
            if (_employees[i].Title.Id == id) return false;

        for (int i = 0; i < _titles.Count; i++)
        {
            if (_titles[i].Id == id)
            {
                _titles.RemoveAt(i);
                return true;
            }
        }
        return false;
    }

    public int openJobVacancy(JobVacancy jobVacancy)
    {
        if (jobVacancy == null) throw new ArgumentNullException(nameof(jobVacancy));

        JobTitle? title = null;
        for (int i = 0; i < _titles.Count; i++)
        {
            if (_titles[i].Id == jobVacancy.Title.Id)
            {
                title = _titles[i];
                break;
            }
        }
        if (title == null) throw new ArgumentException("Должность не существует.");

        var v = new JobVacancy
        {
            Id = _nextVacancyId++,
            Title = title,
            IsOpen = true,
            Description = jobVacancy.Description
        };
        _vacancies.Add(v);
        return v.Id;
    }

    public bool closeJobVacancy(int id)
    {
        for (int i = 0; i < _vacancies.Count; i++)
        {
            if (_vacancies[i].Id == id)
            {
                _vacancies[i].IsOpen = false;
                return true;
            }
        }
        return false;
    }

    public Employee recruit(JobVacancy jobVacancy, Person person)
    {
        if (jobVacancy == null) throw new ArgumentNullException(nameof(jobVacancy));

        JobVacancy? v = null;
        for (int i = 0; i < _vacancies.Count; i++)
        {
            if (_vacancies[i].Id == jobVacancy.Id)
            {
                v = _vacancies[i];
                break;
            }
        }
        if (v == null || !v.IsOpen) throw new InvalidOperationException("Вакансия не найдена или закрыта.");

        var emp = new Employee
        {
            Id = _nextEmployeeId++,
            Person = person,
            Title = v.Title,
            HiredAt = DateTime.UtcNow
        };
        _employees.Add(emp);
        v.IsOpen = false;
        return emp;
    }

    public bool dismiss(int id, Reason reason)
    {
        for (int i = 0; i < _employees.Count; i++)
        {
            if (_employees[i].Id == id)
            {
                _employees.RemoveAt(i);
                return true;
            }
        }
        return false;
    }
}

public class Department
{
    public int Id { get; set; }
    public string Name { get; set; } = "Department";
}

public class Faculty : Organization, IStaff 
{
    protected List<Department> departments;

    public Faculty()
    {
        departments = new List<Department>();
    }

    public Faculty(Faculty faculty)
        : base(faculty)
    {
        if (faculty != null && faculty.departments != null)
            departments = new List<Department>(faculty.departments);
        else
            departments = new List<Department>();
    }

    public Faculty(string name, string shortName, string adress)
        : base(name, shortName, adress) 
    {
        departments = new List<Department>();
    }

    public int addDepartment(Department department)
    {
        if (department == null) return -1;
        for (int i = 0; i < departments.Count; i++)
            if (departments[i].Id == department.Id) return department.Id;

        departments.Add(department);
        return department.Id;
    }

    public bool delDepartment(int Id)
    {
        for (int i = 0; i < departments.Count; i++)
        {
            if (departments[i].Id == Id)
            {
                departments.RemoveAt(i);
                return true;
            }
        }
        return false;
    }

    public bool updDepartment(Department department)
    {
        if (department == null) return false;
        for (int i = 0; i < departments.Count; i++)
        {
            if (departments[i].Id == department.Id)
            {
                departments[i].Name = department.Name;
                return true;
            }
        }
        return false;
    }

    private bool verDepartment(int Id)
    {
        for (int i = 0; i < departments.Count; i++)
            if (departments[i].Id == Id) return true;
        return false;
    }

    public List<Department> GetDepartments()
    {
        return new List<Department>(departments);
    }

    public override string PrintInfo()
    {
        string info = base.PrintInfo();

        if (departments.Count == 0)
        {
            info += Environment.NewLine + "Кафедр нет.";
            return info;
        }

        info += Environment.NewLine + "Кафедры:";
        for (int i = 0; i < departments.Count; i++)
        {
            var d = departments[i];
            info += Environment.NewLine + " - [" + d.Id + "] " + d.Name;
        }

        return info;
    }
}

public class University : Organization, IStaff 
{
    List<Faculty> faculties;

    public University()
        : base() 
    {
        faculties = new List<Faculty>();
    }

    public University(University university)
        : base(university) 
    {
        if (university != null && university.faculties != null)
            faculties = new List<Faculty>(university.faculties);
        else
            faculties = new List<Faculty>();
    }

    public University(string name, string shortName, string adress)
        : base(name, shortName, adress) 
    {
        faculties = new List<Faculty>();
    }

    public int addFaculty(int Id)
    {
        int index = Id - 1;
        if (index >= 0 && index < faculties.Count) return Id;

        faculties.Add(new Faculty());
        return Id;
    }

    public bool delFaculty(int Id)
    {
        int index = Id - 1;
        if (index >= 0 && index < faculties.Count)
        {
            faculties.RemoveAt(index);
            return true;
        }
        return false;
    }

    public bool updFaculty(Faculty faculty)
    {
        if (faculty == null) return false;
        if (faculties.Count == 0) return false;

        faculties[0] = faculty;
        return true;
    }

    private bool verFaculty(int Id)
    {
        int index = Id - 1;
        return index >= 0 && index < faculties.Count;
    }

    public List<Faculty> GetFaculties()
    {
        return new List<Faculty>(faculties);
    }

    public override string PrintInfo()
    {
        string info = base.PrintInfo();

        if (faculties.Count == 0)
        {
            info += Environment.NewLine + "Факультетов нет.";
            return info;
        }

        info += Environment.NewLine + "Факультеты (кол-во: " + faculties.Count + ")";
        for (int i = 0; i < faculties.Count; i++)
        {
            info += Environment.NewLine + " - Факультет #" + (i + 1);
        }

        return info;
    }
}

public class Program
{
    public static void Main()
    {
        Organization org = new Organization("Университеты", "УНИВЕРЫ", "Минск");
        Console.WriteLine(org.PrintInfo());

        University u = new University();
        u.PrintInfo();

        Organization xxx = (Organization)u;
        xxx.PrintInfo();


        Console.WriteLine(org.printJobVacancies()); 

        int titleId = org.addJobTitle(new JobTitle(0, "Разработчик"));
        int vacancyId = org.openJobVacancy(new JobVacancy
        {
            Title = new JobTitle(titleId, "Разработчик"),
            Description = "Backend .NET разработчик"
        });

        Console.WriteLine("Открытые вакансии:\n" + org.printJobVacancies());
        Console.WriteLine();

        Faculty faculty = new Faculty("Информационные технологии", "ИТ", "БГТУ");
        Console.WriteLine(faculty.PrintInfo()); 

        faculty.addDepartment(new Department { Id = 1, Name = "Разработка ПО" });
        faculty.addDepartment(new Department { Id = 2, Name = "Информационные системы" });

        Console.WriteLine(faculty.PrintInfo());
         Console.WriteLine();

        University uni = new University("Белорусский государственный технологический университет", "БГТУ", "Минск");
        Console.WriteLine(uni.PrintInfo()); 

        uni.addFaculty(1);
        uni.addFaculty(2);
        Console.WriteLine(uni.PrintInfo());


        Console.WriteLine();
        int profTitle = uni.addJobTitle(new JobTitle(0, "Профессор"));
        uni.openJobVacancy(new JobVacancy
        {
            Title = new JobTitle(profTitle, "Профессор"),
            Description = "Преподавание C#"
        });

        Console.WriteLine("Вакансии университета:");
        Console.WriteLine(uni.printJobVacancies());

        
    }
}
