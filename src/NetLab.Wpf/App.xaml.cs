using System.IO;
using System.Net.Http;
using System.Windows;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using NetLab.Wpf.Services;
using NetLab.Wpf.Services.Contracts;
using NetLab.Wpf.ViewModels;
using NetLab.Wpf.Views;
using Serilog;
using Serilog.Extensions.Logging;
using ILogger = Serilog.ILogger;

namespace NetLab.Wpf;

/// <summary>
/// WPF Prism应用程序启动顺序详解:
/// 1. App.Main() - .NET应用程序入口点 (系统自动调用)
/// 2. App.Startup - WPF启动事件 (系统自动触发)
/// 3. PrismApplication.Initialize() - Prism框架初始化 (框架内部调用)
/// 4. ConfigureModuleCatalog() - 配置模块目录
/// 5. RegisterTypes() - 注册依赖注入类型
/// 6. CreateShell() - 创建主窗口
/// 7. OnStartup() - 启动完成回调
/// 8. OnInitialized() - 初始化完成回调
/// </summary>
public partial class App : PrismApplication
{
	private ILogger _logger;
	private IConfiguration _configuration;
	private IRegionManager _regionManager;

	/// <summary>
	/// 第1步: 构造函数
	/// 应用程序实例创建时首先执行
	/// </summary>
	public App()
	{
		// 在这里可以设置一些基本属性
		// 但此时Prism框架还未初始化
		// 配置Serilog日志记录器
		InitializeConfiguration();
		InitializeSeriLog();

		// 记录应用程序启动
		Log.Information("应用程序正在启动...");
	}

	/// <summary>
	/// 第4步: 配置模块目录
	/// 在Prism框架初始化过程中调用
	/// 用于注册应用程序的所有模块
	/// </summary>
	/// <param name="moduleCatalog">模块目录接口</param>
	protected override void ConfigureModuleCatalog(IModuleCatalog moduleCatalog)
	{
		try
		{
			Log.Information("开始配置模块目录...");

			// 注册RBAC模块到应用程序模块目录
			//moduleCatalog.AddModule<RbcaModule>();
			//moduleCatalog.AddModule<DialogsModule>();

			Log.Information("模块目录配置完成");
		}
		catch (Exception ex)
		{
			Log.Error(ex, "配置模块目录时发生错误");
			throw;
		}
	}

	/// <summary>
	/// 第5步: 注册依赖注入类型
	/// 在Prism框架初始化过程中调用
	/// 用于配置服务依赖注入容器
	/// Singleton（单例）：服务在整个应用生命周期中只需一个实例	  适合工具类服务、缓存服务
	/// Transient（瞬态）：每次解析都创建新实例  适合轻量级服务、无状态服务
	/// Scoped（作用域） ：在同一个作用域（如Web请求）内共享实例  主要用于Web API场景		不适合种子数据服务
	/// </summary>
	/// <param name="containerRegistry">容器注册表接口</param>
	protected override void RegisterTypes(IContainerRegistry containerRegistry)
	{
		try
		{
			Log.Information("开始注册依赖注入类型...");
			// 1. 基础配置
			containerRegistry.RegisterInstance(_configuration);
			// 2. 日志服务（基础设施）
			ILogger serilogLogger = Log.Logger;
			var loggerFactory = new SerilogLoggerFactory(serilogLogger);
			containerRegistry.RegisterInstance<ILoggerFactory>(loggerFactory);
			containerRegistry.RegisterInstance(serilogLogger);

			// 3. 全局上下文服务
			containerRegistry.RegisterSingleton<IUserContext, UserContext>();

			// 注册 HttpClient（可选：带自动 Token 拦截器）
			containerRegistry.Register<HttpClient>(provider =>
			{
				var httpClient = new HttpClient();
				var userContext = provider.Resolve<IUserContext>();

				// 自动附加 Authorization 头
				httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
				if (userContext.IsAuthenticated)
				{
					httpClient.DefaultRequestHeaders.Authorization =
							new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", userContext.AccessToken);
				}

				return httpClient;
			});

			// 4. 数据访问层（依赖日志）
			//containerRegistry.RegisterSingleton<ISqlSugarClient>(provider =>
			//{
			//	var connectionString = GetConnectionString();
			//	return CreateSqlSugarScope(connectionString, _logger);
			//});

			// 5. 数据访问包装器（依赖SqlSugarClient）
			//containerRegistry.RegisterSingleton<SugarDbContext>(provider =>
			//{
			//	var sqlSugarClient = provider.Resolve<ISqlSugarClient>();
			//	return new SugarDbContext(sqlSugarClient, _logger);
			//});

			// 6. 业务逻辑服务（依赖数据访问）

			//containerRegistry.RegisterSingleton<IRbacService, RbacService>();
			//containerRegistry.RegisterSingleton<IMessageService, MessageService>();

			// 7. 种子数据服务（依赖数据访问）
			//containerRegistry.RegisterSingleton<SeedDataService>();

			// 8. UI层（依赖业务服务）
			containerRegistry.RegisterDialog<LoginView, LoginViewModel>();
			containerRegistry.RegisterForNavigation<HomeView, HomeViewModel>();

			Log.Information("注册依赖注入类型结束。");
		}
		catch (Exception ex)
		{
			Log.Error(ex, "注册依赖注入类型时发生错误");
			throw;
		}
	}

	/// <summary>
	/// 第6步: 创建Shell主窗口
	/// 在Prism框架初始化完成后调用
	/// 用于创建应用程序的主窗口
	/// </summary>
	/// <returns>返回主窗口实例</returns>
	protected override Window CreateShell()
	{
		return Container.Resolve<MainWindow>();
	}

	/// <summary>
	/// 第7步: 启动完成回调
	/// 在所有初始化完成后调用
	/// 用于执行应用程序启动后的逻辑
	/// </summary>
	/// <param name="e">启动事件参数</param>
	protected override async void OnStartup(StartupEventArgs e)
	{
		try
		{
			Log.Information("应用程序启动回调开始执行...");

			// 订阅全局异常处理事件
			SubscribeGlobalExceptionHandlers();

			// 调用基类的启动逻辑，完成Prism框架的最终初始化
			// 这会触发CreateShell()并设置MainWindow作为Application.MainWindow
			base.OnStartup(e);
		}
		catch (Exception ex)
		{
			Log.Fatal(ex, "应用程序启动过程中发生致命错误");
			MessageBox.Show($"应用程序启动失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
			Shutdown(1);
		}
	}

	/// <summary>
	/// 第8步: 初始化完成回调
	/// 在主窗口创建并显示后调用
	/// 用于执行最后的初始化逻辑
	/// </summary>
	protected override async void OnInitialized()
	{
		try
		{
			Log.Information("应用程序初始化完成回调执行...");

			// 在这里可以执行应用程序完全启动后的逻辑
			// 此时主窗口已创建并显示

			// 初始化数据库（包含种子数据初始化）
			// await InitializeDatabaseAsync();

			var dialogService = Container.Resolve<IDialogService>();
			// 显示登录对话框
			var loginResult = await dialogService.ShowDialogAsync(nameof(LoginView), null);
			if (loginResult?.Result == ButtonResult.OK)
			{
				// 最后才调用基类初始化，确保认证完成后再进行框架初始化
				base.OnInitialized();
				NavigateToMainPage();
			}
			else
			{
				// 登录失败或取消，退出应用程序
				Log.Information("用户取消登录，应用程序退出");
				Shutdown();
			}

			Log.Information("应用程序完全启动");
		}
		catch (Exception ex)
		{
			Log.Error(ex, "初始化完成回调执行时发生错误");
		}
	}

	/// <summary>
	/// 应用程序退出处理
	/// 在应用程序关闭时调用
	/// 用于清理资源和执行退出逻辑
	/// </summary>
	/// <param name="e">退出事件参数</param>
	protected override void OnExit(ExitEventArgs e)
	{
		// 关闭并释放Serilog记录器
		Log.CloseAndFlush();

		// 调用基类的退出逻辑
		base.OnExit(e);
	}

	#region 私有方法

	/// <summary>
	/// 订阅全局异常处理事件
	/// 包括UI线程异常和非UI线程异常
	/// </summary>
	private void SubscribeGlobalExceptionHandlers()
	{
		// 订阅UI线程异常处理
		DispatcherUnhandledException += (sender, e) =>
		{
			try
			{
				Log.Fatal(e.Exception, "UI线程未处理异常");

				// 显示错误信息给用户
				MessageBox.Show(
						$"应用程序发生未处理的异常: {e.Exception.Message}\n\n请查看日志文件获取详细信息。",
						"未处理的异常",
						MessageBoxButton.OK,
						MessageBoxImage.Error);

				// 标记异常已处理，防止应用程序崩溃
				e.Handled = true;
			}
			catch (Exception logEx)
			{
				Log.Error(logEx, "处理UI线程异常时发生错误");
			}
		};

		// 订阅非UI线程异常处理
		AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
		{
			try
			{
				var exception = e.ExceptionObject as Exception;
				if (exception != null)
				{
					Log.Fatal(exception, "非UI线程未处理异常 - IsTerminating: {IsTerminating}", e.IsTerminating);

					if (e.IsTerminating)
					{
						MessageBox.Show(
								$"应用程序发生严重错误，即将关闭: {exception.Message}\n\n请查看日志文件获取详细信息。",
								"严重错误",
								MessageBoxButton.OK,
								MessageBoxImage.Error);
					}
				}
			}
			catch (Exception logEx)
			{
				Log.Error(logEx, "处理非UI线程异常时发生错误");
			}
		};

		// 订阅Task线程异常处理
		TaskScheduler.UnobservedTaskException += (sender, e) =>
		{
			try
			{
				Log.Error(e.Exception, "Task线程未观察到的异常");

				// 标记异常已处理，防止应用程序崩溃
				e.SetObserved();
			}
			catch (Exception logEx)
			{
				Log.Error(logEx, "处理Task线程异常时发生错误");
			}
		};

		Log.Information("全局异常处理事件订阅完成");
	}

	private void NavigateToMainPage()
	{
		//// 确保区域管理器可用
		_regionManager ??= Container.Resolve<IRegionManager>();
		// 导航到主页面
		_regionManager.RequestNavigate("ContentRegion", nameof(HomeView));
	}

	private void InitializeConfiguration()
	{
		try
		{
			var environment = GetEnvironment();
			_configuration = new ConfigurationBuilder()
							.SetBasePath(Directory.GetCurrentDirectory())
							.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
							.AddEnvironmentVariables()
							.Build();

			Log.Debug("配置初始化完成，环境: {Environment}", environment);
		}
		catch (Exception ex)
		{
			Console.WriteLine($"配置初始化失败: {ex.Message}");
			throw;
		}
	}

	private void InitializeSeriLog()
	{
		try
		{
			var environment = GetEnvironment();
			// 设置全局 Serilog 日志记录器
			//_logger = new LoggerConfiguration()
			//						 //由于后端处理请求中，前端请求已经结束，此类日志可不记录
			//						 .Filter.ByExcluding(log => log.Exception?.GetType() == typeof(TaskCanceledException) || log.MessageTemplate.Text.Contains("\"message\": \"A task was canceled.\""))
			//						 .MinimumLevel.Debug()
			//						 .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
			//						 .MinimumLevel.Override("Microsoft.AspNetCore.Hosting.Diagnostics", LogEventLevel.Error)
			//						 .MinimumLevel.Override("Quartz", LogEventLevel.Warning)
			//						 .Enrich.FromLogContext()
			//						 .WriteTo.Async(c => c.File("logs/all/log-.txt", rollingInterval: RollingInterval.Day, restrictedToMinimumLevel: LogEventLevel.Debug))
			//						 .WriteTo.Async(c => c.File("logs/error/errorlog-.txt", rollingInterval: RollingInterval.Day, restrictedToMinimumLevel: LogEventLevel.Error))
			//						 .WriteTo.Async(c => c.Console())
			//						 .CreateLogger();

			_logger = new LoggerConfiguration()
					 .ReadFrom.Configuration(_configuration) // 👈 从 appsettings.json 读取配置
					 .Filter.ByExcluding(log =>
							 log.Exception?.GetType() == typeof(TaskCanceledException) ||
							 log.MessageTemplate.Text.Contains("\"message\": \"A task was canceled.\""))
					 .CreateLogger();

			Log.Logger = _logger;
			_logger.Information("日志记录器初始化完成");
			_logger.Information("运行环境: {Environment}", environment);
		}
		catch (Exception ex)
		{
			// 如果日志初始化失败，创建最基本的控制台日志记录器
			_logger = new LoggerConfiguration()
								.MinimumLevel.Debug()
								.WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
								.CreateLogger();

			Log.Logger = _logger;
			_logger.Error(ex, "日志记录器初始化失败，使用控制台日志");
			throw;
		}
	}

	private bool IsDevelopmentEnvironment()
	{
		// 检查调试器是否附加
		if (System.Diagnostics.Debugger.IsAttached)
			return true;

		// 检查编译符号
#if DEBUG
		return true;
#else
        return false;
#endif
	}

	private string GetEnvironment()
	{
		return IsDevelopmentEnvironment() ? "Development" : "Production";
	}

	private void ShowCriticalError(string title, Exception ex)
	{
		var message = FormatExceptionMessage(ex);

		Application.Current.Dispatcher.Invoke(() =>
		{
			MessageBox.Show(message, title,
							MessageBoxButton.OK, MessageBoxImage.Error);
		});
	}

	private string FormatExceptionMessage(Exception ex)
	{
		var message = ex.Message;

		// 如果是调试模式，显示更多详细信息
		if (System.Diagnostics.Debugger.IsAttached)
		{
			message += $"\n\n详细信息:\n{ex}";
		}

		return message;
	}

	#endregion 私有方法
}
