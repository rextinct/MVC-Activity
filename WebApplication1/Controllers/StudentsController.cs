using WebApplication1.Models;
using WebApplication1.Services;
using WebApplication1.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers;

public class StudentsController : Controller
{
    private readonly IStudentStore _store;

    public StudentsController(IStudentStore store)
        => _store = store;

    public IActionResult Index()
        => View(_store.GetAll());

    public IActionResult Details(int id)
    {
        var student = _store.Find(id);
        if (student is null) return NotFound();
        return View(student);
    }

    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(StudentCreateVm input)
    {
        if (!ModelState.IsValid) return View(input);

        _store.Add(new Student {
            Name = input.Name.Trim(), Email = input.Email.Trim(), Section = input.Section.Trim(), Course = input.Course
        });
        return RedirectToAction(nameof(Index));
    }
}
