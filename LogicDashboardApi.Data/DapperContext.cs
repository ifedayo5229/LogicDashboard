using LogicDashboardApi.Core.Interfaces.Repositories;

using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Extensions.Configuration;
using System.Data.SqlClient;
using Npgsql;

namespace LogicDashboardApi.Data
{
    public class DapperContext : IDapperContext
    {
        private readonly IConfiguration _configuration;
        public DapperContext(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IDbConnection GetDbConnection()
        {
            string _connectionString = _configuration.GetConnectionString("DefaultConnection");
            return new SqlConnection(_connectionString);
        }

        public IDbConnection GetAuthServiceDbConnection()
        {
            string _connectionString = _configuration.GetConnectionString("AuthServiceConnection");
            return new SqlConnection(_connectionString);
        }

        public IDbConnection GetHbmReportingDbConnection()
        {
            string _connectionString = _configuration.GetConnectionString("HbmReportingConnection");
            return new NpgsqlConnection(_connectionString);
        }
    }
}
