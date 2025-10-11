using BirthdayApp.Db;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace BirthdayAppAsp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Логгер для вывода в консоль
            var logger = LoggerFactory.Create(logging =>
            {
                logging.AddConsole();
                logging.SetMinimumLevel(LogLevel.Debug);
            }).CreateLogger<Program>();

            // Получение строки подключения к базе данных
            var connection = builder.Configuration.GetConnectionString("BirthdayContext");
            logger.LogInformation("Database connection string: {Connection}", connection);

            // Получение строки подключения к Redis
            var redisConnection = builder.Configuration.GetConnectionString("Redis");
            logger.LogInformation("Redis connection string: {RedisConnection}", redisConnection);

            // Регистрация подключения к Redis, если строка подключения задана
            if (!string.IsNullOrEmpty(redisConnection))
            {
                try
                {
                    var redisConfig = ConfigurationOptions.Parse(redisConnection);
                    redisConfig.AbortOnConnectFail = false;
                    redisConfig.ConnectTimeout = 5000; // 5 секунд

                    builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
                        ConnectionMultiplexer.Connect(redisConfig));

                    logger.LogInformation("Redis connection multiplexer registered successfully.");
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Failed to connect to Redis.");
                    throw;
                }
            }
            else
            {
                logger.LogWarning("Redis connection string is empty or null. Redis will not be used.");
            }

            // Регистрация контекста базы данных PostgreSQL
            builder.Services.AddDbContext<DatabaseContext>(options =>
                options.UseNpgsql(connection));

            // Регистрация пользовательских сервисов
            builder.Services.AddScoped<IUsersRepository, UsersRepository>();
            builder.Services.AddScoped<Redis.RedisCacheService>();

            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            app.UseStaticFiles();

            // Конфигурация HTTP конвейера
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Base}/{action=BirthToday}/{id?}");

            logger.LogInformation("Application started.");
            app.Run();
        }
    }
}