namespace USS.StockMarket.Web
{
    public static class ServiceDI
    {
        public static void AddServiceDI(this IServiceCollection services)
        {
            services.AddSingleton<CustomerService>();
            services.AddScoped<ExchangeService>();
            services.AddScoped<InstrumentService>();
            services.AddScoped<StockService>();
            services.AddSingleton<StockDetailService>();
            services.AddSingleton<StockMasterService>();
        }
    }
}
