using System;
using System.Collections.Generic;
using System.IO;
using System.Web.Mvc;
using Lab2.Models;
using Newtonsoft.Json;

namespace Lab2.Controllers
{
    public class StudentController : Controller
    {
        // Путь к файлу с данными
        private string GetFilePath()
        {
            return Server.MapPath("~/App_Data/students.json");
        }

        // Начальные данные
        private List<StudentModel> GetDefaultStudents()
        {
            return new List<StudentModel>
            {
                new StudentModel
                {
                    StudentId = 1001,
                    LastName = "Иванов",
                    FirstName = "Иван",
                    GroupName = "А-11",
                    EnrollmentDate = new DateTime(2026, 9, 1),
                    Note = "Отличник"
                },
                new StudentModel
                {
                    StudentId = 1002,
                    LastName = "Петров",
                    FirstName = "Пётр",
                    GroupName = "А-11",
                    EnrollmentDate = new DateTime(2026, 9, 1),
                    Note = "Хорошист"
                },
                new StudentModel
                {
                    StudentId = 1003,
                    LastName = "Александров",
                    FirstName = "Александр",
                    GroupName = "А-11",
                    EnrollmentDate = new DateTime(2026, 9, 1),
                    Note = "Задолженность по математике"
                }
            };
        }

        // Получение списка студентов из файла
        private List<StudentModel> GetStudents()
        {
            string path = GetFilePath();

            if (System.IO.File.Exists(path))
            {
                string json = System.IO.File.ReadAllText(path);

                if (!string.IsNullOrWhiteSpace(json))
                {
                    try
                    {
                        List<StudentModel> students =
                            JsonConvert.DeserializeObject<List<StudentModel>>(json);

                        if (students != null)
                            return students;
                    }
                    catch
                    {
                    }
                }
            }

            // Если файла нет — создаём начальный список
            List<StudentModel> defaultStudents = GetDefaultStudents();
            SaveStudents(defaultStudents);
            return defaultStudents;
        }

        // Сохранение списка студентов в файл
        private void SaveStudents(List<StudentModel> students)
        {
            string path = GetFilePath();
            string json = JsonConvert.SerializeObject(students, Formatting.Indented);
            System.IO.File.WriteAllText(path, json);
        }

        // Номер текущего экземпляра — в Session
        private int GetCurrentIndex()
        {
            if (Session["CurrentIndex"] == null)
                Session["CurrentIndex"] = 0;

            return (int)Session["CurrentIndex"];
        }

        private void SetCurrentIndex(int index)
        {
            Session["CurrentIndex"] = index;
        }

        // Просмотр всех студентов
        public ActionResult Index()
        {
            List<StudentModel> students = GetStudents();

            // ViewData, вариант I
            ViewData["UseInlineHelper"] = true;

            return View(students);
        }

        // То же, но для внешнего вспомогательного метода
        public ActionResult IndexExternal()
        {
            List<StudentModel> students = GetStudents();

            ViewData["UseInlineHelper"] = false;

            return View("Index", students);
        }

        // Просмотр одного студента
        public ActionResult Details(int id = 0)
        {
            List<StudentModel> students = GetStudents();

            if (id < 0 || id >= students.Count)
                return RedirectToAction("Index");

            SetCurrentIndex(id);
            ViewBag.CurrentIndex = id;

            return View(students[id]);
        }

        // Добавление
        [HttpGet]
        public ActionResult Create()
        {
            return View(new StudentModel
            {
                EnrollmentDate = DateTime.Today
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(StudentModel model)
        {
            if (ModelState.IsValid)
            {
                List<StudentModel> students = GetStudents();
                students.Add(model);
                SaveStudents(students);

                return RedirectToAction("Index");
            }

            return View(model);
        }

        // Редактирование
        [HttpGet]
        public ActionResult Edit(int id = 0)
        {
            List<StudentModel> students = GetStudents();

            if (id < 0 || id >= students.Count)
                return RedirectToAction("Index");

            SetCurrentIndex(id);

            return View(students[id]);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, StudentModel model)
        {
            if (ModelState.IsValid)
            {
                List<StudentModel> students = GetStudents();

                if (id >= 0 && id < students.Count)
                {
                    students[id] = model;
                    SaveStudents(students);
                }

                return RedirectToAction("Index");
            }

            return View(model);
        }
    }
}