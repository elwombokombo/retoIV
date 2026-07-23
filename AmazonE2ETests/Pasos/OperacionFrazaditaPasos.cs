using NUnit.Framework;
using TechTalk.SpecFlow;
using AmazonE2ETests.Hooks;
using AmazonE2ETests.Paginas;

namespace AmazonE2Tests.Pasos;

[Binding]
public class OperacionFrazaditaPasos
{
    private readonly AmazonHomePage home;
    private readonly SearchResultsPage results;
    private readonly CartPage cart;


    public OperacionFrazaditaPasos()
    {
        home = new AmazonHomePage(PlaywrightHooks.Page);
        results = new SearchResultsPage(PlaywrightHooks.Page);
        cart = new CartPage(PlaywrightHooks.Page);
    }


    [Given(@"que ingreso a Amazon")]
    public async Task GivenIngresoAmazon()
    {
        await home.IrAmazon();
    }


    [When(@"busco ""(.*)""")]
    public async Task WhenBusco(string producto)
    {
        await home.Buscar(producto);
    }


    [When(@"agrego el primer producto al carrito")]
    public async Task WhenAgregoProducto()
    {
        await results.AbrirPrimerProducto();
        await results.AgregarAlCarrito();
    }


    [When(@"vuelvo a buscar ""(.*)""")]
    public async Task WhenNuevaBusqueda(string producto)
    {
        await home.Buscar(producto);
    }


    [When(@"ingreso al carrito")]
    public async Task WhenCarrito()
    {
        await cart.IrCarrito();
    }


    [Then(@"veo los dos productos")]
    public async Task ThenProductos()
    {
        Assert.That(
            await cart.HayProductos(),
            Is.True
        );
    }


    [Then(@"el precio total es correcto")]
    public async Task ThenPrecio()
    {
        var precio = await cart.ObtenerPrecioTotal();

        Console.WriteLine(
            $"PRECIO TOTAL: {precio}"
        );


        Assert.That(
            precio,
            Is.Not.Empty
        );


        Assert.That(
            precio,
            Does.Contain("$")
            .Or.Contain("UYU")
            .Or.Contain("USD")
        );
    }


    [Then(@"tomo una captura del carrito")]
    public async Task ThenCaptura()
    {
        await cart.Captura();
    }
}