using Microsoft.Playwright;

namespace AmazonE2ETests.Paginas;

public class SearchResultsPage
{
    private readonly IPage Page;

    public SearchResultsPage(IPage page)
    {
        Page = page;
    }


    public async Task AbrirPrimerProducto()
    {
        Console.WriteLine("Buscando primer producto...");


        // Espera corta para que termine de dibujar resultados
        await Page.WaitForTimeoutAsync(3000);


        // Selector de resultados Amazon
        var producto = Page.Locator(
            "a.a-link-normal.s-no-outline"
        ).First;


        var encontrado = await producto.IsVisibleAsync();


        if (!encontrado)
        {
            Console.WriteLine("No encontró selector principal");

            // Mostrar información para saber qué tiene Amazon
            var enlaces = await Page.Locator("a").CountAsync();

            Console.WriteLine($"Cantidad de enlaces encontrados: {enlaces}");

            throw new Exception("No se encontró primer producto");
        }


        Console.WriteLine("Producto encontrado");


        await producto.ScrollIntoViewIfNeededAsync();

        await producto.ClickAsync();


        Console.WriteLine("Producto abierto");


        await Page.WaitForTimeoutAsync(3000);


        Console.WriteLine("URL PRODUCTO:");
        Console.WriteLine(Page.Url);
    }



    public async Task AgregarAlCarrito()
    {
        Console.WriteLine("Buscando botón carrito");


        var boton = Page.Locator("#add-to-cart-button");


        if (!await boton.IsVisibleAsync())
        {
            boton = Page.Locator(
                "input[name='submit.add-to-cart']"
            );
        }


        if (!await boton.IsVisibleAsync())
        {
            boton = Page.GetByRole(
                AriaRole.Button,
                new() { Name = "Agregar al carrito" }
            ).First;
        }


        await boton.WaitForAsync(new LocatorWaitForOptions
        {
            Timeout = 10000,
            State = WaitForSelectorState.Visible
        });


        await boton.ClickAsync();


        Console.WriteLine("Agregado al carrito");
    }
}