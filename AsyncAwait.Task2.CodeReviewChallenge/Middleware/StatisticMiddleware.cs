using System;
using System.Threading;
using System.Threading.Tasks;
using AsyncAwait.Task2.CodeReviewChallenge.Headers;
using CloudServices.Interfaces;
using Microsoft.AspNetCore.Http;

namespace AsyncAwait.Task2.CodeReviewChallenge.Middleware;

public class StatisticMiddleware
{
    private readonly RequestDelegate _next;

    private readonly IStatisticService _statisticService;

    public StatisticMiddleware(RequestDelegate next, IStatisticService statisticService)
    {
        _next = next;
        _statisticService = statisticService ?? throw new ArgumentNullException(nameof(statisticService));
    }

    public async Task InvokeAsync(HttpContext context)
    {
        string path = context.Request.Path;

        var pageVisitsCount = await _statisticService.GetVisitsCountAsync(path);
        
        context.Response.Headers.Add(
                CustomHttpHeaders.TotalPageVisits, (pageVisitsCount + 1).ToString());

        RegisterPageVisit(path);

        await _next(context);
    }

    private async Task RegisterPageVisit(string path)
    {
        try
        {
            await _statisticService.RegisterVisitAsync(path);
        } catch (Exception e)
        {
            Console.WriteLine($"Failed to register page visit for page={path}: {e.Message}");
        }
    }
}
