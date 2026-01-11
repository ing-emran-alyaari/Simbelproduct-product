using Microsoft.EntityFrameworkCore;
using Simbelproduct.Data;
using Simbelproduct.Models;
using Simbelproduct.Services.Interfaces;
using System.Threading.Tasks;
namespace Simbelproduct.Services.Implementations
{
    public class ProductService : IProductService
    {

        private readonly ApplicationDbContext _context;
        private readonly IFileService _fileService;
        #region Constractur
        public ProductService(IFileService fileService , ApplicationDbContext context)
        {

            _context= context;
            _fileService = fileService;

            //products = new List<Product>()
            //{



            // new Product(){Id=1,Name="shoger",Praice=22},

            // new Product(){Id=2,Name="bread",Praice=55},
            //};
            
        }
        #endregion
       
        #region Implement Fanctions
        public async Task<List<Product>> GetProducts()
        {
            var products = _context.Product;
            return await _context.Product.ToListAsync();

        } 
       
        ////////////////////////////////////////////////////////

        public async Task<string> AddProduct(Product product, List<IFormFile>? files)
        {
            var PathList = new List<string>();
            //transaction
            var trans =await _context.Database.BeginTransactionAsync();

            try
            {
                await _context.Product.AddAsync(product);
                await _context.SaveChangesAsync();
               

                if (files != null&& files.Count()> 0)
                {
                    
                    foreach (var file in files) {
                       
                    var path = await _fileService.Upload(file, "/Images/");
                    
                    if (!path.StartsWith("/Images/") )
                    {
                        return path;
                    }
                        PathList.Add(path);
                    }
                

                
                var productImages=new List<ProductImagescs>();
                foreach (var path in PathList)
                {
                    var productImage= new ProductImagescs();
                    {
                        productImage.Path = path;
                        productImage.ProductId = product.Id;
                        productImages.Add(productImage);
                    }
                    
                }
                   
                    _context.ProductsImagescs.AddRange(productImages);
                await _context.SaveChangesAsync();
                    //transaction
                   
                     
                }
                await trans.CommitAsync();
                return "success";
            }
            catch (Exception ex) {  
                //transaction
                await trans.RollbackAsync();
                foreach (var file  in PathList)
                {
                    _fileService.DeletePhysicalFile(file);
 
                }
                return ex.Message + "--" + ex.InnerException;
            }

        }

        ////////////////////////////////////
        public async Task<Product?> GetProductById(int id)
        {
            return  await _context.Product.FindAsync(id);

        }


        /////////////////////////////////////////////////
        public async Task<string> DeleteProduct(Product product)
        {
            try {
              _context.Product.Remove(product);
               await _context.SaveChangesAsync();

           // _fileService.DeletePhysicalFile(product.Path);
            return "success";
            }
            
            catch (Exception ex) {
                return ex.Message + "--" + ex.InnerException;
            }
           

        }


        /////////////////////////////////////////////////
        public async Task <string>UpdateProduct(Product product)
        {
         try
         {  var model =await GetProductById(product.Id);
             if (model !=null)
             {
                model.Name = product.Name;
                model.Praice = product.Praice;
               //model.Path = product.Path; 
                _context.Product.Update(model);
               await _context.SaveChangesAsync();
                    return "success";
                }
                return "Failed";
            }
         catch (Exception ex) 
         {
                return ex.Message + "--" + ex.InnerException;
         }
            
        }

        public async Task<bool> IsProductNameExistAsync(string productName , int productPraic)
        {

return await _context.Product.AnyAsync(x => x.Name == productName || x.Praice== productPraic);
           
        }

        public string GetTitel()
        {
            return "Home Title";
        }




        #endregion




    }
}
