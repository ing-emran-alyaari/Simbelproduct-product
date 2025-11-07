using AutoMapper;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Simbelproduct.Models;
using Simbelproduct.Services.Implementations;
using Simbelproduct.Services.Interfaces;
using Simbelproduct.ViewModels;

namespace Simbelproduct.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly IFileService _fileService;
        private readonly ICategoryService _categoryService;
        private readonly IMapper _mapper;
        public ProductController(IProductService productService, IFileService fileService, ICategoryService categoryService, IMapper mapper)
        {

            _productService = productService;
            _fileService = fileService;
            _categoryService = categoryService;
            _mapper = mapper;
        }

        //Attrebut Routting
        public async Task<IActionResult> Index()
        {

            //var userName= Request.Cookies["UserName"];
            //ViewBag.UserNames = userName;

            var Products = await _productService.GetProducts();
            return View(Products);
        }

        [HttpGet]
        public async Task<IActionResult> Detals(int id)
        {
            var product = await _productService.GetProductById(id);
            return View(product);
        }


        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewData["Categores"] = new SelectList(await _categoryService.GetCategoriesAsync(), "Id", "Name");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(AddProductViewModl model)
        {
            try
            {

                if (ModelState.IsValid)
                {
                    var product = _mapper.Map<Product>(model);

                    var result = await _productService.AddProduct(product, model.Files);
                    if (result != "success")
                    {
                        ModelState.AddModelError(string.Empty, result);
                        TempData["Failed"] = result;
                        return View(model);
                    }

                    TempData["success"] = "Create successfully";


                    return RedirectToAction(nameof(Index));

                }

                ViewData["Categores"] = new SelectList(await _categoryService.GetCategoriesAsync(), "Id", "Name");
                return View(model);

            }
            catch (Exception ex)
            {
                ViewData["Categores"] = new SelectList(await _categoryService.GetCategoriesAsync(), "Id", "Name");
                TempData["Failed"] = ex.Message + "--" + ex.InnerException;
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {

            var product = await _productService.GetProductById(id);
            // if (product == null) return NotFound();
            return View(product);

        }
        [HttpPost, ActionName("Update")]
        public async Task<IActionResult> UpdateAsync(Product model)
        {

            try
            {

                if (ModelState.IsValid)
                {

                    var product = await _productService.GetProductById(model.Id);
                    if (product == null) return NotFound();

                    //var path =model.Path;
                    //if (model.File?.Length > 0)
                    //{
                    //    //Delete old file image
                    //    _fileService.DeletePhysicalFile(path);

                    //    //upload new file Image
                    //    path = await _fileService.Upload(model.File, "/Images/");
                    //    if (path == "proplem")
                    //    {
                    //        return BadRequest();
                    //    }
                    //}

                    //model.Path = path;
                    await _productService.UpdateProduct(model);

                    return RedirectToAction(nameof(Index));

                }
                return View(model);

            }
            catch (Exception)
            {

                return View(model);
            }

        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _productService.GetProductById(id);
            if (product == null) return NotFound();
            return View(product);
        }
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeletePost(int id, Product model)
        {
            string? path = "";
            try
            {

                var product = await _productService.GetProductById(id);
                if (product == null) return NotFound();

                await _productService.DeleteProduct(product);
                _fileService.DeletePhysicalFile(path);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                return View();
            }
        }
        [HttpPost]
        public async Task<IActionResult> IsProductNameExist(string name, int praice)
        {
            var result = await _productService.IsProductNameExistAsync(name, praice);
            if (result)
                return Json(false);
            return Json(true);


        }

    }
}
