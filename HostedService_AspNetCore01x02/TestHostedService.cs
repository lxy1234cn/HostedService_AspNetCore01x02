//使用BackgroundService接口实现定时托管服务
//namespace HostedService_AspNetCore01x02;
//public class TestHostedService : BackgroundService
//{
//    private readonly ILogger<TestHostedService> _logger;
//    private int _executionCount;

//    public TestHostedService(ILogger<TestHostedService> logger)
//    {
//        _logger = logger;
//    }

//    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
//    {
//        _logger.LogInformation("定时托管服务启动.");
//        await DoWork();
//        using PeriodicTimer timer = new(TimeSpan.FromSeconds(10));//可以在这里改时间间隔，秒，分，时，天
//        try
//        {
//            while (await timer.WaitForNextTickAsync(stoppingToken))
//            {
//                await DoWork();
//            }
//        }
//        catch (OperationCanceledException)
//        {
//            _logger.LogInformation("定时托管服务已停止.");
//        }
//    }

//    private async Task DoWork()
//    {
//        int count = Interlocked.Increment(ref _executionCount);
//        await Task.Delay(TimeSpan.FromSeconds(2));
//        _logger.LogInformation("定时托管服务运行 {Count}", count);
//    }
//}

//使用IHostedService接口实现定时托管服务
namespace HostedService_AspNetCore01x02;
public class TestHostedService : IHostedService
{
    private readonly ILogger<TestHostedService> _logger;
    private Timer _timer;
    private int _executionCount;
    public TestHostedService(ILogger<TestHostedService> logger)
    {
        _logger = logger;
    }
    public Task StartAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("定时托管服务启动.");
        _timer = new Timer(DoWork, null, TimeSpan.Zero, TimeSpan.FromSeconds(10));
        return Task.CompletedTask;
    }
    private void DoWork(object state)
    {
        int count = Interlocked.Increment(ref _executionCount);
        _logger.LogInformation("定时托管服务运行 {Count}", count);
    }
    public Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("定时托管服务已停止.");
        _timer?.Change(Timeout.Infinite, 0);
        return Task.CompletedTask;
    }

}