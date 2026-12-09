using System;
using System.Collections.Generic;
using System.Text;
using USS.StockMarket.GrowwAppModel;

namespace USS.StockMarket.GrowwApp
{
    public class User
    {
        GrowwHTTPClient client;
        public User(GrowwHTTPClient growwClient)
        {
            this.client = growwClient;
        }
        public async Task<UserDetail> GetDetail()
        {
            var response = await client.GetAsync<UserDetail>("user/detail");
            return response;
        }
        public async Task<UserMargin> GetMargin()
        {
            var response = await client.GetAsync<UserMargin>("margins/detail/user");
            return response;
        }
    }
}
