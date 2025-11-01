using System;
using System.Threading.Tasks;
using Microsoft.Playwright;



class Program
{
    public static async Task Main(string[] args)
    {
        var browserArg = args.Length > 0 ? args[0] : "chromium";
        var browserType = browserArg.ToLower();

        using var playwright = await Playwright.CreateAsync();

        IBrowser browser;
        if (browserType.Contains("firefox"))
        {
            browser = await playwright.Firefox.LaunchAsync(new BrowserTypeLaunchOptions { Headless = true });
        }
        else
        {
            browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = true });
        }

        var context = await browser.NewContextAsync(new BrowserNewContextOptions { RecordVideoDir = "videos" });
        var page = await context.NewPageAsync();

        var url = "http://localhost:5000";
        Console.WriteLine($"Navigating to {url} using {browserType}");
        await page.GotoAsync(url);

        await page.ClickAsync("#play");
        var text = await page.InnerTextAsync("#result");
        Console.WriteLine("Play result: " + text);
        if (!text.Contains("Playing")) Environment.Exit(1);

        await page.ClickAsync("#pause");
        var t2 = await page.InnerTextAsync("#result");
        Console.WriteLine("Pause result: " + t2);
        if (!t2.Contains("Pausing")) Environment.Exit(1);

        await page.ClickAsync("#skip");
        var t3 = await page.InnerTextAsync("#result");
        Console.WriteLine("Skip result: " + t3);
        if (!t3.Contains("Skipping")) Environment.Exit(1);

        await context.CloseAsync();
        await browser.CloseAsync();
    }
}
