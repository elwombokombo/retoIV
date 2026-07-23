using Microsoft.Playwright;
using TechTalk.SpecFlow;

namespace AmazonE2ETests.Hooks;

[Binding]
public class PlaywrightHooks
{
    public static IPage Page { get; private set; } = null!;

    private static IPlaywright _playwright = null!;
    private static IBrowser _browser = null!;


    [BeforeScenario]
    public async Task BeforeScenario()
    {
        _playwright = await Playwright.CreateAsync();

        _browser = await _playwright.Chromium.LaunchAsync(
            new BrowserTypeLaunchOptions
            {
                Headless = false,
                SlowMo = 500
            });

        Page = await _browser.NewPageAsync();
    }


    [AfterScenario]
    public async Task AfterScenario()
    {
        Console.WriteLine("========== AFTER SCENARIO EJECUTADO ==========");

        try
        {
            if (Page != null && !Page.IsClosed)
            {
                var carpetaProyecto = Directory.GetParent(
                    Directory.GetCurrentDirectory()
                )!
                .Parent!
                .Parent!
                .Parent!
                .FullName;


                var carpetaCapturas = Path.Combine(
                    carpetaProyecto,
                    "Capturas"
                );


                Directory.CreateDirectory(carpetaCapturas);


                var archivo = Path.Combine(
                    carpetaCapturas,
                    $"captura_{DateTime.Now:yyyyMMdd_HHmmss}.png"
                );


                await Page.ScreenshotAsync(
                    new PageScreenshotOptions
                    {
                        Path = archivo,
                        FullPage = true
                    });


                Console.WriteLine(
                    $"Captura creada: {archivo}"
                );
            }
        }
        catch(Exception ex)
        {
            Console.WriteLine(
                $"Error tomando captura: {ex.Message}"
            );
        }


        if (_browser != null)
        {
            await _browser.CloseAsync();
        }

        _playwright?.Dispose();
    }
}