using Microsoft.EntityFrameworkCore;

namespace DependencyLearning;

class Program
{
    static void Main(string[] args)
    {
        var dbcontext = new ApplicationDbContext();
        ProductService productService = new(dbcontext);

        #region AddProduct
        var addProducts = new Products()
        {
            Id = Guid.NewGuid(),
            Name = "Product 1",
            Description = "Product 1",
            Price = 100
        };

        productService.AddProduct(addProducts);
        #endregion
        
        #region UpdateProduct

        /*var updateProduct = new Products()
        {
            Id = Guid.NewGuid(),
            Name = "Product 2",
            Description = "Product 2",
            Price = 100
        };
        
        productService.UpdateProduct(updateProduct, addProducts.Id);*/
        #endregion
        
        
        #region RemoveProduct
        /*productService.RemoveProduct(addProducts.Id);*/
        #endregion
        
        #region ShowDetached
        productService.ShowDetached(new Products(){ Id = addProducts.Id  = addProducts.Id});
        #endregion
        
        
        #region detach
        var all = productService.GetAllProductsNoTracking();
        foreach (var p in all)
            Console.WriteLine($"{p.Id} | {p.Name} | {p.Price}");

        #endregion

        
        var getAllProducts = productService.GetAllProducts();
        foreach (var p in getAllProducts)
        {
            Console.WriteLine("Products: \n\n");
            Console.WriteLine($"{p.Id} | {p.Name} | {p.Price}");
        }
        Console.ReadLine();
    }
}

public class Products
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    
}

//vs
public class ApplicationDbContext : DbContext
{
    public DbSet<Products> Products { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseInMemoryDatabase("Products");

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
    public void AddProduct(Products product)
    {
        dbcontext.Products.Add(product);
        Console.WriteLine($"Before Save: {dbcontext.Entry(product).State}");
        dbcontext.SaveChanges();
        Console.WriteLine($"After Save: {dbcontext.Entry(product).State}\n\n");
        
    }

    public Products? GetProductId(Guid id) => dbcontext.Products.FirstOrDefault(p => p.Id == id);

    public List<Products>? GetAllProducts() => dbcontext.Products.ToList(); // Tracking

    public Products? UpdateProduct(Products products, Guid id)
    {
        var existingProduct = GetProductId(id);
        if (existingProduct == null) return null;
        
        existingProduct.Name = products.Name;
        existingProduct.Description = products.Description;
        existingProduct.Price = products.Price;

        Console.WriteLine($"Before Save: {dbcontext.Entry(existingProduct).State}");
        dbcontext.SaveChanges();
        Console.WriteLine($"After Save: {dbcontext.Entry(existingProduct).State}");
        
        return existingProduct;
    }

    public bool RemoveProduct(Guid id)
    {
        var existing = GetProductId(id);
        if (existing == null) return false;
        
        dbcontext.Remove(existing);
        Console.WriteLine($"Before Save: {dbcontext.Entry(existing).State}");
        dbcontext.SaveChanges();
        Console.WriteLine($"After Save: {dbcontext.Entry(existing).State}");
        
        return true;
    }
    
    
    // argument never attached
    public void ShowDetached(Products product)
    {
        Console.WriteLine($"Detached arg: {dbcontext.Entry(product).State}"); 
    }
    
    // AsNoTracking
    public List<Products> GetAllProductsNoTracking() =>
        dbcontext.Products.AsNoTracking().ToList();
}
