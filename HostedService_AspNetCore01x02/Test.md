hexo 博客文章标题：在AspNetCore中使用托管服务
指令:hexo new 在AspNetCore中使用托管服务
托管服务主要用于那些不便于运行在前台，不便于写在控制器中的代码。比如服务器启动的时候在后台预先加载数据到缓存，
每天凌晨3点把数据导出到备份数据库，每隔5秒在两张表之间同步一些数据，定时清理过期数据等等。

托管服务的两种方式：
第一种：创建一个类实现IHostedService接口，这个方法完全自定义，需要注意生命周期管理，然后还要实现三个方法
StartAsync(),StopAsync(),DoWork(),前两者为开始停止，DoWork为任务逻辑。
最后在Program.cs中把服务注册到依赖注入容器。

第二种：创建一个类，然后继承BackgroundService类，BackgroundService是官方提供的实现了IHostedService接口的抽象类。
然后去重写ExecuteAsync()方法，这个方法用于定义任务逻辑。



除了这些，在使用托管服务的时候需要注意生命周期的冲突。

我们都知道托管服务是Singleton服务，而DbContext是Scoped服务。
所以直接把DbContext依赖注入到托管服务中会报错。
因为DbContext本来是在一个作用域（如一次 HTTP 请求、一个手动 CreateScope）内创建，作用域结束时自动释放;
但托管服务是单例周期会一直存在，导致托管服务会一直持有这一个DbContext而不会释放，一直到进程退出，
这就是连接泄漏、内存泄漏的根源。

//而解决这个问题的办法是使用 IServiceScopeFactory 来创建一个作用域，
//然后在这个作用域内获取 DbContext 实例。

下面是一个使用托管服务的例子(这个例子里面未注入Scoped服务)：
```csharp
namespace HostedService_AspNetCore01x02;
public class TestHostedService : BackgroundService
{
    private readonly ILogger<TestHostedService> _logger;
    private int _executionCount;

    public TestHostedService(ILogger<TestHostedService> logger)
    {
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("定时托管服务启动.");
        await DoWork();
        using PeriodicTimer timer = new(TimeSpan.FromSeconds(10));//这里可以改时间间隔，秒，分，时，天
        try
        {
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                await DoWork();
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("定时托管服务已停止.");
        }
    }

    private async Task DoWork()
    {
        int count = Interlocked.Increment(ref _executionCount);
        await Task.Delay(TimeSpan.FromSeconds(2));
        _logger.LogInformation("定时托管服务运行 {Count}", count);
    }
}
```
然后在Program.cs中注册托管服务：

```csharp
builder.Services.AddHostedService<TestHostedService>();
```
//感觉这个总结可有可无
总结：
1. 托管服务适用于后台任务，不适合放在控制器中的逻辑。
2. 使用 IServiceScopeFactory 创建作用域，避免生命周期冲突。
3. 选择继承 BackgroundService 更加简洁方便。

