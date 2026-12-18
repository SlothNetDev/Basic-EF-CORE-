using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace DependencyLearning;

class Program
{
    static void Main(string[] args)
    {
        var dbcontext = new ApplicationDbContext();
        ProductService productService = new(dbcontext);
        
        Random random = new Random();
        var name = random.Next(100).ToString();
        var description = random.Next(100).ToString();
        var addProducts = new Products()
        {
            Id = Guid.NewGuid(),
            Name = "Product " + name,
            Description = "Product Description " + description,
            Price = 100
        };

        #region Methods To Test
            //productService.AddProduct(addProducts); // successfully 
            
            //productService.AddProductFailed(addProducts); //failed 
            
            productService.QueryUsesTransaction(); // Test Query
            
        #endregion


        #region printLoop
        var getAllProducts = productService.GetAllProducts();
        foreach (var p in getAllProducts)
        {
            Console.WriteLine("Products: \n\n");
            Console.WriteLine($"{p.Id} | {p.Name} | {p.Price}");
        }
        //productService.DeleteProduct();
        Console.ReadLine();
        #endregion
        
    }
}

public class Products
{
    [Key]
    public Guid Id { get; set; }
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    [Required]
    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;
    [Required]
    [Precision(18,2)]
    [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0.")]
    public decimal Price { get; set; }
    
    [Range(0, int.MaxValue, ErrorMessage = "Quantity cannot be negative.")]
    public int Quantity { get; set; }
    
}

//vs
public class ApplicationDbContext : DbContext
{
    public DbSet<Products> Products { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var projectDir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, @"..\..\.."));
        var dbPath = Path.Combine(projectDir, "products.db");
        optionsBuilder.UseSqlite($"Data Source={dbPath}");
    }

    
}

#region Interface
/*public interface  IProductService
{
    void AddProduct(Products product);
    Products? GetProduct(Guid id);
    List<Products>? GetAllProducts();
    Products? UpdateProduct(Products products,  Guid id);
    bool RemoveProduct(Guid id);
}*/


#endregion
public class ProductService(ApplicationDbContext dbcontext) //:  IProductService
{

    public Products? ProductsId(Guid id) => dbcontext.Products.FirstOrDefault(x => x.Id == id);
    public List<Products> GetAllProducts() => dbcontext.Products.ToList();
    public void AddProduct(Products product)
    {
        var transaction = dbcontext.Database.BeginTransaction();

        try
        {
            dbcontext.Products.Add(product);
            Console.WriteLine($"Before Save: {dbcontext.Entry(product).State}");
            dbcontext.SaveChanges();
            Console.WriteLine($"After Save: {dbcontext.Entry(product).State}\n\n");
            
            transaction.Commit();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            
            transaction.Rollback();
        }
        
    }

    public void AddProductFailed(Products product)
    {
        var transaction = dbcontext.Database.BeginTransaction();

        try
        {
            dbcontext.Products.Add(product);
            Console.WriteLine($"Before Save: {dbcontext.Entry(product).State}");
            
            dbcontext.SaveChanges();
            Console.WriteLine($"After Save: {dbcontext.Entry(product).State}\n\n");
            
            transaction.Rollback(); //intentional 
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            transaction.Rollback();
            
        }
        
    }
    public void QueryUsesTransaction()
    {
        var transaction = dbcontext.Database.BeginTransaction();
        try
        {
            //this is nonsense example, usually we will use this for DTO
            var currentProducts = dbcontext.Products.Where(x => x.Price >= 1000)
                .Select(x => new Products() //should be Dto 
                {
                    Id = x.Id,
                    Name = x.Name,
                    Description = x.Description,
                    Price =  x.Price,
                    Quantity = x.Quantity
                }).ToList();
            
            dbcontext.Products.AddRange(currentProducts);
            
            PrintTrackedStates("Before Save");
            
            dbcontext.SaveChanges();
            
            PrintTrackedStates("After Save");
            
            transaction.Commit();
            
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            transaction.Rollback();
        }

    }

    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    public bool DeleteProduct()
    {

        var exisitingList = GetAllProducts();
        
        dbcontext.RemoveRange(exisitingList);
        
        dbcontext.SaveChanges();
        Console.WriteLine("Deleted Successfully");
        return true;
    }
    
    private void PrintTrackedStates(string stage)
    {
        Console.WriteLine($"--- {stage} ---");
        foreach (var entry in dbcontext.ChangeTracker.Entries<Products>())
        {
            Console.WriteLine($"{entry.Entity.Name} -> {entry.State}");
        }
    }
    
}














