using Microsoft.Playwright;

namespace AmazonE2ETests.Paginas;

public class AmazonHomePage
{
    private readonly IPage _page;

    public AmazonHomePage(IPage page)
    {
        _page = page;
    }


    public async Task IrAmazon()
    {
        await _page.GotoAsync(
            "https://www.amazon.com",
            new PageGotoOptions
            {
                WaitUntil = WaitUntilState.DOMContentLoaded,
                Timeout = 60000
            });

        await _page.WaitForTimeoutAsync(2000);
    }


    public async Task Buscar(string producto)
    {
        Console.WriteLine("Esperando barra de búsqueda...");

        var buscador = _page.Locator("#twotabsearchtextbox");


        try
        {
            await buscador.WaitForAsync(
                new LocatorWaitForOptions
                {
                    State = WaitForSelectorState.Visible,
                    Timeout = 10000
                });
        }
        catch
        {
            Console.WriteLine("Selector principal falló, buscando alternativa");


            buscador = _page.Locator(
                "input[name='field-keywords']"
            );


            await buscador.WaitForAsync(
                new LocatorWaitForOptions
                {
                    State = WaitForSelectorState.Visible,
                    Timeout = 10000
                });
        }


        await buscador.FillAsync(producto);

        await buscador.PressAsync("Enter");


        await _page.WaitForLoadStateAsync(
            LoadState.DOMContentLoaded,
            new PageWaitForLoadStateOptions
            {
                Timeout = 30000
            });


        Console.WriteLine(
            $"URL ACTUAL:\n{_page.Url}"
        );


        Console.WriteLine(
            $"TITULO:\n{await _page.TitleAsync()}"
        );
    }
}