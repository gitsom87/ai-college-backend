using ai_college_backend.Models.College;

namespace ai_college_backend.Services.Interfaces
{
    public interface IRankService
    {
        Task<List<CollegeRankResult>> GetCollegeRanks(string college);
    }
}