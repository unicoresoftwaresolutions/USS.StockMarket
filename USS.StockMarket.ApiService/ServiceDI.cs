

using USS.StockMarket.Business;
using USS.StockMarket.Business.Interface;
using USS.StockMarket.Data;
using USS.StockMarket.Data.Interface;

namespace USS.StockMarket.ApiService
{
    public static class ServiceDI
    {
        public static void AddServiceDI(this IServiceCollection services)
        {

            
            services.AddScoped<ICustomerData, CustomerData>();
            services.AddScoped<ICustomerBusiness, CustomerBusiness>();
            
            services.AddScoped<IExchangeData, ExchangeData>();
            services.AddScoped<IExchangeBusiness, ExchangeBusiness>();
            
            services.AddScoped<IGrowwAcData, GrowwAcData>();
            services.AddScoped<IGrowwAcBusiness, GrowwAcBusiness>();
            
            services.AddScoped<IInstrumentData, InstrumentData>();
            services.AddScoped<IInstrumentBusiness, InstrumentBusiness>();
            
            services.AddScoped<IOrderData, OrderData>();
            services.AddScoped<IOrderBusiness, OrderBusiness>();
            
            services.AddScoped<IStockData, StockData>();
            services.AddScoped<IStockBusiness, StockBusiness>();
            
            services.AddScoped<IStockDetailData, StockDetailData>();
            services.AddScoped<IStockDetailBusiness, StockDetailBusiness>();
            
            services.AddScoped<IStockMasterData, StockMasterData>();
            services.AddScoped<IStockMasterBusiness, StockMasterBusiness>();
            
        }
    }
}
