using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.Extensions.Logging;
using MyMvcApp.Data;
using MyMvcApp.Migrations;
using MyMvcApp.Models;

namespace MyMvcApp.Controllers
{
    public class CategoriesController : Controller
    {
        ApplicationDbContext context = new ApplicationDbContext();

        public ViewResult Index()
        {
        var categories = context.categories;
         return View("index",categories);
        }



             public ViewResult Create()
        {
           
            return View("Create");
        }
        public ViewResult Store(Category request)
        {
            context.categories.Add(request);
            context.SaveChanges();
            return View("Create");
        }



        public ViewResult Details(int id )
        {
            var category =context.categories.Find(id);
            return View("Details",category);
        }
        public ViewResult Delete(int id)
        {
            Category category = new Category();
            category =context.categories.Find(id);
            context.categories.Remove(category);
            context.SaveChanges();
            var categories =context.categories;
            return View("index",categories);
        }

    }
}