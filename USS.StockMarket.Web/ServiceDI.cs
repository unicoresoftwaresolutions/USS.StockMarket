namespace USS.StockMarket.Web
{
    public static class ServiceDI
    {
        public static void AddServiceDI(this IServiceCollection services)
        {
                        services.AddScoped<CustomerService>();
            services.AddScoped<ExchangeService>();
            services.AddScoped<GrowwAcService>();
            services.AddScoped<InstrumentService>();
            services.AddScoped<OrderService>();
            services.AddScoped<StockService>();
            services.AddScoped<StockDetailService>();
            services.AddScoped<StockMasterService>();
        }
    }
}
