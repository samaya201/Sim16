using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sim16.Context;
using sim16.Helper;
using sim16.Models;
using sim16.ViewModels.TrainerViewModels;

namespace sim16.Areas.Admin.Controllers;
[Area("Admin")]

public class TrainerController : Controller
{
    private readonly AppDbContext _context;
    private readonly string _folderPath;
    private readonly IWebHostEnvironment _environment;

    public TrainerController(AppDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
        _folderPath =Path.Combine(_environment.WebRootPath,  "images");
    }

    public async Task<IActionResult> Index()
    {
        var trainers = await _context.Trainers.Select(trainer => new TrainerGetVM() 
        { 
            Id=trainer.Id,
            FullName=trainer.FullName,
            Description=trainer.Description,
            CategoryName=trainer.category.Name,
            ImagePath=trainer.ImagePath

        }).ToListAsync();

        return View(trainers);
    }

    public async Task<IActionResult> Create()
    {
        await SendCategoriesWithViewBag();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(TrainerCreateVM vm)
    {
        await SendCategoriesWithViewBag();
        if (!ModelState.IsValid)
            return View(vm);

        //Check Category
        var isExistCategory = await _context.Categories.AnyAsync(x => x.Id == vm.CategoryId);

        if (!isExistCategory)
        {
            ModelState.AddModelError("CategoryId", "Category not found");
            return View(vm);
        }

        //Check ImageSize
         if(!vm.Image.CheckSize(3) )
         {
            ModelState.AddModelError("Image", "Image must be less than 3mb");
            return View(vm);

         }

        //Check ImageType

        if (!vm.Image.CheckType("image") )
        {
            ModelState.AddModelError("Image", "File must be image type");
            return View(vm);
        }
        //Create Image

        var uniqueFileName = await vm.Image.FileUploadToAsync(_folderPath);

        Trainer trainers = new() 
        {
            FullName=vm.FullName,
            Description=vm.Description,
            CategoryId=vm.CategoryId,
            ImagePath=uniqueFileName
        };
        await _context.Trainers.AddAsync(trainers);
        await _context.SaveChangesAsync();


        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var trainers =await _context.Trainers.FindAsync(id);
        if (trainers == null)
            return NotFound();
         _context.Trainers.Remove(trainers);
        await _context.SaveChangesAsync();
        //Sekili silmek

        string deletedFilePath=Path.Combine(_folderPath,trainers.ImagePath);

        FileHelper.FileDelete(deletedFilePath);


        return RedirectToAction("Index");

    }
    public async Task<IActionResult> Update(int id)
    {
        var trainer = await _context.Trainers.FindAsync(id);
        if (trainer == null)
            return NotFound();



        TrainerUpdateVM vm = new()
        {
            Id = trainer.Id,
            FullName = trainer.FullName,
            Description = trainer.Description,
            CategoryId = trainer.CategoryId

        };
        await SendCategoriesWithViewBag();
        return View(vm);

    }

    [HttpPost]
    public async Task<IActionResult> Update(TrainerUpdateVM vm)
    {
        await SendCategoriesWithViewBag();

        if (!ModelState.IsValid)
            return View(vm);
        //Find trainer for update
        var existTrainer = await _context.Trainers.FindAsync(vm.Id);

        if (existTrainer is null)
            return BadRequest();

        //Category check
        
        var isExistCategory = await _context.Categories.AnyAsync(x => x.Id == vm.CategoryId);

        if (!isExistCategory)
        {
            ModelState.AddModelError("CategoryId", "This category id not found!");
            return View(vm);
        }
        //Image  size check
        if (!vm.Image?.CheckSize(3) ?? false)
        {
            ModelState.AddModelError("Image", "Image size must be less than 2mb!");
            return View(vm);
        }
        //Check file is it image

        if (!vm.Image?.CheckType("image") ?? false)
        {
            ModelState.AddModelError("Image", "File  must be image type!");
            return View(vm);
        }
        //Update

        existTrainer.FullName = vm.FullName;
        existTrainer.Description = vm.Description;
        existTrainer.CategoryId = vm.CategoryId;

        if (vm.Image is { })
        {
            string newImagePath = await vm.Image.FileUploadToAsync(_folderPath);
            string deletedImagePath = Path.Combine(_folderPath, existTrainer.ImagePath);
            FileHelper.FileDelete(deletedImagePath);
            existTrainer.ImagePath = newImagePath;
        }
        _context.Trainers.Update(existTrainer);
        await _context.SaveChangesAsync();

        return RedirectToAction("Index");
    }

    private async Task SendCategoriesWithViewBag()
    {
        var categories = await _context.Categories.ToListAsync();
        ViewBag.Categories = categories;
    }
}
