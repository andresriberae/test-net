using FarmacorpPOS.Application.Services;
using FarmacorpPOS.Console.Helpers;
using FarmacorpPOS.Application.Strategies;

namespace FarmacorpPOS.Console.Menu;

public class MainMenu
{
    private readonly ProductService _productService;
    private readonly CategoryService _categoryService;
    private readonly BarcodeService _barcodeService;
    private readonly SaleService _saleService;
    private readonly BusinessRuleContext _businessRuleContext;

    public MainMenu(
        ProductService productService,
        CategoryService categoryService,
        BarcodeService barcodeService,
        SaleService saleService,
        BusinessRuleContext businessRuleContext)
    {
        _productService = productService;
        _categoryService = categoryService;
        _barcodeService = barcodeService;
        _saleService = saleService;
        _businessRuleContext = businessRuleContext;
    }

    public async Task ShowAsync()
    {
        bool exit = false;

        while (!exit)
        {
            System.Console.Clear();

            System.Console.WriteLine("=== FARMACORP POS EXPRESS ===\n");

            System.Console.WriteLine($"Modo actual: {_businessRuleContext.CurrentMode}");

            System.Console.WriteLine("1. Listar productos");
            System.Console.WriteLine("2. Listar categorias");
            System.Console.WriteLine("3. Crear producto");
            System.Console.WriteLine("4. Crear categoría");
            System.Console.WriteLine("5. Asignar categoría");
            System.Console.WriteLine("6. Agregar código de barras");
            System.Console.WriteLine("7. Listar código de barras");
            System.Console.WriteLine("8. Registrar venta");
            System.Console.WriteLine("9. Registrar venta por código de barras");
            System.Console.WriteLine("10. Ver ventas");
            System.Console.WriteLine("11. Actualizar el stock");
            System.Console.WriteLine("12. Activar modo Base");
            System.Console.WriteLine("13. Activar modo GanaMax");
            System.Console.WriteLine("0. Salir");
            System.Console.Write("\nSeleccione una opción: ");

            var option = System.Console.ReadLine();

            try
            {
                switch (option)
                {
                    case "1":
                        await ListProducts();
                        break;

                    case "2":
                        await ListCategories();
                        break;

                    case "3":
                        await CreateProduct();
                        break;

                    case "4":
                        await CreateCategory();
                        break;

                    case "5":
                        await AssignCategory();
                        break;

                    case "6":
                        await AddBarcode();
                        break;

                    case "7":
                        await ShowBarcodes();
                        break;

                    case "8":
                        await RegisterSale();
                        break;

                    case "9":
                        await RegisterSaleByBarcode();
                        break;

                    case "10":
                        await ShowSales();
                        break;

                    case "11":
                        await UpdateStock();
                        break;
                    
                    case "12":
                        ActivateBaseMode();
                        break;
                    
                    case "13":
                        ActivateGanaMaxMode();
                        break;

                    case "0":
                        exit = true;
                        break;

                    default:
                        System.Console.WriteLine("Opción inválida.");
                        break;
                }
            }
            catch (Exception ex)
            {
                System.Console.WriteLine($"\nError: {ex.Message}");

                if (ex.InnerException != null)
                {
                    System.Console.WriteLine(
                        $"Detalle: {ex.InnerException.Message}");
                }
            }

            if (!exit)
            {
                System.Console.Write("\nPresione una tecla para continuar...");
                System.Console.ReadKey();
            }
        }
    }

    private async Task CreateProduct()
    {
        var name = InputHelper.ReadRequiredString("Nombre: ");
        var cost = InputHelper.ReadDecimal("Costo: ");
        var stock = InputHelper.ReadInt("Stock: ");

        await _productService.CreateProductAsync(
            name,
            cost,
            stock);

        System.Console.WriteLine("Producto Creado!");
    }

    private async Task CreateCategory()
    {
        var name =
            InputHelper.ReadRequiredString(
                "Nombre categoría: ");

        await _categoryService.CreateAsync(name);

        System.Console.WriteLine("Categoría creada.");
    }

    private async Task AssignCategory()
    {
        System.Console.WriteLine(
            "**** ASIGNA UNA CATEGORIA AL PRODUCTO X ****\n");
        await ListProducts();
        var productCode =
            InputHelper.ReadRequiredString(
                "\nCódigo producto: ");

        var categories =
            await _categoryService.GetAllAsync();

        System.Console.WriteLine("\nCategorías:");

        foreach (var category in categories)
        {
            System.Console.WriteLine(
                $"{category.Id} - {category.Name}");
        }

        var categoryIdText =
            InputHelper.ReadRequiredString(
                "\nId categoría: ");

        if (!Guid.TryParse(
            categoryIdText,
            out Guid categoryId))
        {
            throw new Exception("Id inválido");
        }

        await _productService.AssignCategoryAsync(
            productCode,
            categoryId);

        System.Console.WriteLine(
            "Categoría asignada correctamente!");
    }

    private async Task ListProducts()
    {
        var products = await _productService.GetAllAsync();

        System.Console.WriteLine("\n=== PRODUCTOS ===\n");

        foreach (var p in products)
        {
            var categories =
                p.ProductCategories.Any()
                    ? string.Join(
                        ", ",
                        p.ProductCategories
                            .Select(pc => pc.Category.Name))
                    : "Sin categorías";

            System.Console.WriteLine(
                $"{p.UniqueCodigo} | " +
                $"{p.Name} | " +
                $"{p.Price:C} | " +
                $"Stock:{p.Stock} | " +
                $"Categorías: {categories}");
        }
    }

    private async Task ListCategories()
    {
        var categories = await _categoryService.GetAllAsync();

        System.Console.WriteLine("\n=== CATEGORÍAS ===\n");

        foreach (var category in categories)
        {
            System.Console.WriteLine(
                $"ID: {category.Id} | Nombre: {category.Name}");
        }

        System.Console.WriteLine();
    }

    private async Task AddBarcode()
    {
        System.Console.WriteLine(
            "**** AGREGA CÓDIGO DE BARRA AL PRODUCTO X ****\n");
        await ListProducts();

        var productCode =
            InputHelper.ReadRequiredString(
                "\nCódigo producto: ");

        var product =
            await _productService
                .GetByCodeAsync(productCode);

        if (product == null)
            throw new Exception(
                "Producto no encontrado");

        await _barcodeService.CreateAsync(product.Id);

        System.Console.WriteLine(
            "Código de barras agregado.");
    }

    private async Task ShowBarcodes()
    {
        var barcodes =
            await _barcodeService.GetAllAsync();

        System.Console.WriteLine("\n=== CÓDIGOS DE BARRAS ===");

        foreach (var barcode in barcodes)
        {
            System.Console.WriteLine(
                $"{barcode.UniqueCodigo} | Producto: {barcode.Product.UniqueCodigo}");
        }
    }

    private async Task RegisterSale()
    {
        System.Console.WriteLine(
            "**** \n REALIZAR VENTA POR CÓDIGO DE PRODUCTO ****");
        
        await ListProducts();

        var code =
            InputHelper.ReadRequiredString(
                "\nCódigo producto: ");

        var sale =
            await _saleService.SellAsync(code);

        System.Console.WriteLine(
            $"Venta registrada.\n" +
            $"Producto: {sale.ProductUniqueCodigo}\n" +
            $"Precio final: {sale.FinalPrice:C}");
    }

    private async Task RegisterSaleByBarcode()
    {
        System.Console.WriteLine(
            "**** REALIZAR VENTA POR CÓDIGO DE BARRAS ****\n");
        
        await ShowBarcodes();

        var barcode =
            InputHelper.ReadRequiredString(
                "\nCódigo de barras: ");

        var sale =
            await _saleService.SellByBarcodeAsync(barcode);

        System.Console.WriteLine(
            $"Venta registrada.\n" +
            $"Producto: {sale.ProductUniqueCodigo}\n" +
            $"Precio final: {sale.FinalPrice:C}");
    }

    private async Task ShowSales()
    {
        var sales = await _saleService.GetAllAsync();

        System.Console.WriteLine("\n=== VENTAS REALIZADAS ===");

        foreach (var sale in sales)
        {
            System.Console.WriteLine(
                $"{sale.ProductUniqueCodigo} | " +
                $"{sale.FinalPrice:C} | " +
                $"{sale.SaleDate:g}");
        }
    }

    private async Task UpdateStock()
    {
        System.Console.WriteLine(
            "**** ACTUALIZA EL STOCK DEL PRODUCTO X ****\n");
        var code =
            InputHelper.ReadRequiredString(
                "Código producto: ");

        var stock =
            InputHelper.ReadInt(
                "Nuevo stock: ");

        await _productService.UpdateStockAsync(
            code,
            stock);

        System.Console.WriteLine(
            "Stock actualizado correctamente.");
    }

    private void ActivateBaseMode()
    {
        _businessRuleContext.UseBaseRules();

        System.Console.WriteLine(
            "Modo Base activado.");
    }

    private void ActivateGanaMaxMode()
    {
        _businessRuleContext.UseGanaMaxRules();

        System.Console.WriteLine(
            "Modo GanaMax activado.");
    }
}