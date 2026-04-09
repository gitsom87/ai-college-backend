using System.Data;
using Microsoft.Data.SqlClient;
using ai_college_backend.Models.College;
using ai_college_backend.Services.Interfaces;

namespace ai_college_backend.Services.College
{
    public class RankService : IRankService
    {
        private readonly string _connectionString;
        private readonly ILogger<RankService> _logger;

        public RankService(IConfiguration config, ILogger<RankService> logger)
        {
            _connectionString = config.GetConnectionString("DefaultConnection");
            _logger = logger;
        }

        public async Task<List<CollegeRankResult>> GetCollegeRanks(string college)
        {
            var result = new List<CollegeRankResult>();

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    await conn.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand("GetCollegeRankSummary", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@College", college);

                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                result.Add(new CollegeRankResult
                                {
                                    Year = Convert.ToInt32(reader["Year"]),
                                    Quota = reader["Quota"]?.ToString(),
                                    Category = reader["Category"]?.ToString(),
                                    PH = Convert.ToInt32(reader["PH"]),
                                    MinRank = Convert.ToInt32(reader["MinRank"]),
                                    MaxRank = Convert.ToInt32(reader["MaxRank"])
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching college rank data for College: {College}", college);
                return new List<CollegeRankResult>();
            }

            return result;
        }
    }
}