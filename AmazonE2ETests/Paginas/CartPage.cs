using Microsoft.Playwright;

namespace AmazonE2ETests.Paginas;

public class CartPage
{
    private readonly IPage _page;


    public CartPage(IPage page)
    {
        _page = page;
    }


    public async Task IrCarrito()
    {
        await _page.ClickAsync("#nav-cart");

        await _page.WaitForLoadStateAsync(
            LoadState.DOMContentLoaded
        );
    }


    public async Task<bool> HayProductos()
    {
        var productos = await _page
            .Locator("[data-name='Active Items']")
            .CountAsync();

        return productos > 0;
    }


    public async Task<string> ObtenerPrecioTotal()
    {
        Console.WriteLine("Buscando precio total...");


        var selectores = new[]
        {
            ".sc-cart-summary-price",
            "#sc-subtotal-amount-activecart",
            ".sc-subtotal-price",
            "[data-testid='subtotal']",
            ".a-color-price"
        };


        foreach(var selector in selectores)
        {
            var elemento = _page.Locator(selector).First;


            if(await elemento.CountAsync() > 0)
            {
                try
                {
                    var texto = await elemento.InnerTextAsync(
                        new LocatorInnerTextOptions
                        {
                            Timeout = 5000
                        });


                    if(!string.IsNullOrWhiteSpace(texto))
                    {
                        Console.WriteLine(
                            $"Precio encontrado con {selector}: {texto}"
                        );

                        return texto;
                    }
                }
                catch
                {

                }
            }
        }


        // Último intento: buscar cualquier texto con moneda
        var pagina = await _page.InnerTextAsync("body");


        if(pagina.Contains("UYU"))
        {
            var indice = pagina.IndexOf("UYU");

            var texto = pagina.Substring(
                indice,
                Math.Min(20, pagina.Length - indice)
            );


            Console.WriteLine(
                $"Precio encontrado en página: {texto}"
            );


            return texto;
        }


        return pagina;
    }



    public async Task Captura()
    {
        await _page.ScreenshotAsync(
            new PageScreenshotOptions
            {
                Path = "carrito.png",
                FullPage = true
            }
        );
    }
}